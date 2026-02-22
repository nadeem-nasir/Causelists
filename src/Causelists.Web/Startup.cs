using Causelists.Common.AppSettings;
using Causelists.Service.Extensions;
using Causelists.Web.Filters;
using Causelists.Web.Helpers;
using Causelists.Web.Identity;
using Causelists.Web.Emails;
using Causelists.Web.ScheduleTasks;
using Hangfire;
using Hangfire.SqlServer;
using Identity.Dapper;
using Identity.Dapper.Models;
using Identity.Dapper.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.SpaServices.Webpack;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.PlatformAbstractions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.WindowsAzure.Storage;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.IO;
using System.Text;
using dto = Causelists.Common.DTO;
using Microsoft.AspNetCore.Rewrite;

namespace Causelists
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();
            Configuration = builder.Build();
        }

        public IConfiguration Configuration { get; }
        //public IAppSettings GetAppSettings { get; }
        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Add detection services container and device resolver service.
            services.AddDetection()
                .AddDevice();
            //
            //Response cache
            services.AddResponseCaching();

            services.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ApiVersionReader = new HeaderApiVersionReader("api-version");
            });

            //connections local
            //var appSettings = Configuration.GetSection("AppSettings");
            

            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
            services.AddScoped<IAppSettings, AppSettings>();
            services.AddSingleton(c => new ConnectionString(Configuration["AppSettings:DataBaseSettings:ConnectionString"]));
            services.AddTransient<IEmailSender, MessageSender>();
            //for push notifications
            services.AddTransient<IPushNotifications, PushNotifications>();
            services.AddCauselistsServices();

            //schedul emails 

            services.AddTransient<ICaseScheduleEmails, CaseScheduleEmails>();
            services.AddTransient<ICauselistsIdentityUserScheduleEmails, CauselistsIdentityUserScheduleEmails>();
            //check current user expire date time using filters
            services.AddScoped<CheckCurrentUserExpiryDateTime>();

            //connection for dapper identity
            services.ConfigureDapperSqlServerConnectionProvider(Configuration.GetSection("AppSettings:DataBaseSettings"))
                   .ConfigureDapperIdentityCryptography(Configuration.GetSection("DapperIdentityCryptography"))
                   .ConfigureDapperIdentityOptions(new DapperIdentityOptions { UseTransactionalBehavior = false });

            //Change to True to use Transactions in all operations
          
            //services.AddIdentityCore<CauselistsIdentityUser>().Services.ConfigureDapperSqlServerConnectionProvider().
            services.AddIdentity<CauselistsIdentityUser, CauselistsIdentityRole>(x =>
            {
                x.Password.RequiredLength = 1;
                x.Password.RequireLowercase = false;
                x.Password.RequireNonAlphanumeric = false;
                x.Password.RequireUppercase = false;
            }).AddDapperIdentityForSqlServer().AddDefaultTokenProviders();

            ConfigureJwtAuthService(services);

           

            //services.conf
            services.AddMvc(options =>
            {
               
            }).AddJsonOptions(options =>
            {
                options.SerializerSettings.Formatting = Formatting.Indented;
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                
            });
            // Register the Swagger generator, defining one or more Swagger documents
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info { Title = "My API", Version = "v1" });

                //var basePath = PlatformServices.Default.Application.ApplicationBasePath;
                //var xmlPath = Path.Combine(basePath, "Causelists.Web.xml");
                //c.IncludeXmlComments(xmlPath);

            });

           
            //hangFire 
            var optionsHangFire = new SqlServerStorageOptions
            {
                PrepareSchemaIfNecessary = false
            };

            services.AddHangfire(config => config.UseSqlServerStorage((Configuration["AppSettings:DataBaseSettings:ConnectionString"]), optionsHangFire));


        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, IServiceProvider serviceProvider)
        {

            if (env.IsDevelopment())
            {
                app.UseBrowserLink();
                app.UseDeveloperExceptionPage();
               

                //no need to use in production
                app.UseWebpackDevMiddleware(new WebpackDevMiddlewareOptions
                {
                    HotModuleReplacement = true,
                    HotModuleReplacementEndpoint = "/dist/__webpack_hmr"
                });
            }
            else
            {
                //app.UseDeveloperExceptionPage();
                app.UseExceptionHandler("/Home/Error");

                var options = new RewriteOptions();
                options.Add(new RedirectToWwwRule());
                options.AddRedirectToHttps();


                app.UseRewriter(options);
            }

            #region static files
            app.UseStaticFiles();
            //node_modules not available in production
            if (env.IsDevelopment())
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "node_modules")),
                    RequestPath = "/node_modules"
                });
            }

            //Case notes, Serving Static Files Outside wwwroot

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Uploads")),
                RequestPath = "/content"
            });

            #endregion

            #region Handle Exception
            app.UseExceptionHandler(appBuilder =>
            {
                appBuilder.Use(async (context, next) =>
                {
                    var error = context.Features[typeof(IExceptionHandlerFeature)] as IExceptionHandlerFeature;
                    //when authorization has failed, should retrun a json message to client
                    if (error != null && error.Error is SecurityTokenExpiredException)
                    {
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";

                        await context.Response.WriteAsync(JsonConvert.SerializeObject(new  dto.AuthorizationRequestResult
                        {
                            State = dto.RequestState.NotAuth,
                            Msg = "token expired"
                        }));
                    }
                    //when orther error, retrun a error message json to client
                    else if (error != null && error.Error != null)
                    {
                        context.Response.StatusCode = 500;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsync(JsonConvert.SerializeObject(new dto.AuthorizationRequestResult
                        {
                            State = dto.RequestState.Failed,
                            Msg = error.Error.Message
                        }));
                    }
                    //when no error, do next.
                    else await next();
                });
            });
            #endregion
            //Response cache 
            app.UseResponseCaching();
            //token 
            app.UseAuthentication();
            //HangFire 

            GlobalConfiguration.Configuration.UseActivator(new HangfireActivator(serviceProvider));
            app.UseHangfireDashboard("/hangfire/jobs", new DashboardOptions()
            {
                Authorization = new[] { new HangfireAuthorizationFilter() }
            });
            app.UseHangfireServer();

            //secure swagger ui
            app.UseSwaggerAuthorized();
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS etc.), specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

                // Set the comments path for the Swagger JSON and UI.
                
            });

            
            app.UseMvc(routes =>
            {
                routes.MapRoute(
                   name: "default_route",
                   template: "{controller}/{action}/{id?}");
                 
                routes.MapRoute(
                    name: "default",              
                    template: "{controller=Home}/{action=About}/{id?}");

                // when the user types in a link handled by client side routing to the address bar 
                // or refreshes the page, that triggers the server routing. The server should pass 
                // that onto the client, so Angular can handle the route
                
                routes.MapSpaFallbackRoute("spa-fallback",  new { controller = "Home", action = "Index" });
                // Catch all Route - catches anything not caught be other routes
                routes.MapRoute(
                    name: "catch-all",
                    template: "{*url}",
                    defaults: new { controller = "Home", action = "Index" });
            });

            //HangfireExtensions.RemoveIfExistsAll();
            //RecurringJob.
            //CaseScheduleType.After15days
            
            RecurringJob.AddOrUpdate<CaseScheduleEmails>("caseScheduleEmailsAfter15daysjob", x => x.After15days(), Cron.DayInterval(15));
            RecurringJob.AddOrUpdate<CaseScheduleEmails>("caseScheduleEmailsAfter30daysjob", x => x.After30days(), Cron.DayInterval(30));
            RecurringJob.AddOrUpdate<CaseScheduleEmails>("caseScheduleEmailsAfter45daysjob", x => x.After45days(), Cron.DayInterval(45));
            RecurringJob.AddOrUpdate<CaseScheduleEmails>("caseScheduleEmailsAfter60daysjob", x => x.After60days(), Cron.DayInterval(60));
            RecurringJob.AddOrUpdate<CaseScheduleEmails>("caseScheduleEmailsAfter90daysJob", x => x.After90days(), Cron.DayInterval(90));
            // RecurringJob.AddOrUpdate<CaseScheduleEmails>("DailyEmailsDailyCauseListJob", x => x.DailyCauseList(), Cron.Daily());

            //Causelist app subscription expiration reminders
            RecurringJob.AddOrUpdate<CauselistsIdentityUserScheduleEmails>("Causelistapptrialexpirationreminders22Job", x => x.Before22days(), Cron.Daily(02));
            RecurringJob.AddOrUpdate<CauselistsIdentityUserScheduleEmails>("Causelistapptrialexpirationreminders15Job", x => x.Before15days(), Cron.Daily(03));
            RecurringJob.AddOrUpdate<CauselistsIdentityUserScheduleEmails>("Causelistapptrialexpirationreminders07Job", x => x.Before7days(), Cron.DayInterval(04));
           


            /* 
            app.UseXsrf();
            app.UseStaticFiles();
            app.UseIdentity();
            app.UseOpenIddict();         
             */
        }


        /// <summary>
        ///  // Enable the use of an  [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]   
        ///     attribute on methods and classes to protect.
        /// </summary>
        /// <param name="services"></param>
        private void ConfigureJwtAuthService(IServiceCollection services)
        {
            var audienceConfig = Configuration.GetSection("AppSettings:JWTSettings");
            var symmetricKeyAsBase64 = audienceConfig["Secret"];
            var keyByteArray = Encoding.ASCII.GetBytes(symmetricKeyAsBase64);
            var signingKey = new SymmetricSecurityKey(keyByteArray);
            var tokenValidationParameters = new TokenValidationParameters
            {
                // The signing key must match!  
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                // Validate the JWT Issuer (iss) claim  
                ValidateIssuer = true,
                ValidIssuer = audienceConfig["Issuer"],
                // Validate the JWT Audience (aud) claim  
                ValidateAudience = true,
                ValidAudience = audienceConfig["Audience"], 
                // Validate the token expiry  
                ValidateLifetime = true,

                ClockSkew = TimeSpan.Zero
            };
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                
                o.SaveToken = true;
                o.TokenValidationParameters = tokenValidationParameters;
            });

            //services.UseCookieAuthentication(new CookieAuthenticationOptions
            //{
            //    AutomaticAuthenticate = false,
            //    AutomaticChallenge = false
            //});
        }
    }
}


/* 
 https://www.humankode.com/asp-net-core/asp-net-core-configuration-best-practices-for-keeping-secrets-out-of-source-control
 ASPNETCORE_ENVIRONMENT : Development
 ASPNETCORE_ENVIRONMENT :Production
 ASPNETCORE_ENVIRONMENT :Staging
*/

//Save token 
//http://www.jerriepelser.com/blog/aspnetcore-jwt-saving-bearer-token-as-claim/
//https://github.com/wilsonwu/netcoreauth/blob/master/netcoreauth.api/Startup.cs
//https://pioneercode.com/post/authentication-in-an-asp-dot-net-core-api-part-3-json-web-token
//https://stackoverflow.com/questions/30546542/token-based-authentication-in-asp-net-core-refreshed
//http://www.mithunvp.com/create-aspnet-mvc-6-web-api-visual-studio-2017/
//app.UseJwtBearerAuthentication(new JwtBearerOptions
//{
//    AutomaticAuthenticate = true,
//    AutomaticChallenge = true,
//    TokenValidationParameters = new TokenValidationParameters
//    {
//        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.GetSection("AppConfiguration:Key").Value)),
//        ValidAudience = Configuration.GetSection("AppConfiguration:SiteUrl").Value,
//        ValidateIssuerSigningKey = true,
//        ValidateLifetime = true,
//        ValidIssuer = Configuration.GetSection("AppConfiguration:SiteUrl").Value
//    }
//});


//services.AddIdentity().
//.AddDapperIdentityForSqlServer()
//.AddDefaultTokenProviders();
//services.add
//services.AddAuthentication(options =>
//        {
//            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//        })

//    .AddJwtBearer(options =>
//    {
//        options.Authority = Configuration.GetSection("AppSettings:JWTSettings:Authority").Value;
//        options.Audience = Configuration.GetSection("AppSettings:JWTSettings:Audience").Value; 
//        options.ClaimsIssuer= Configuration.GetSection("AppSettings:JWTSettings:ClaimsIssuer").Value;
//        options.RequireHttpsMetadata = false;              
//    });
//services.AddAuthentication(options =>
//        {
//            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//        })

//    .AddJwtBearer(options =>
//    {
//        options.Authority = Configuration.GetSection("AppSettings:JWTSettings:Authority").Value;
//        options.Audience = Configuration.GetSection("AppSettings:JWTSettings:Audience").Value; 
//        options.ClaimsIssuer= Configuration.GetSection("AppSettings:JWTSettings:ClaimsIssuer").Value;
//        options.RequireHttpsMetadata = false;              
//    });

//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.SpaServices.Webpack;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;

//namespace Causelists_Client_Web
//{
//    public class Startup
//    {
//        public Startup(IConfiguration configuration)
//        {
//            Configuration = configuration;
//        }

//        public IConfiguration Configuration { get; }

//        // This method gets called by the runtime. Use this method to add services to the container.
//        public void ConfigureServices(IServiceCollection services)
//        {
//            services.AddMvc();
//        }

//        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
//        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
//        {
//            if (env.IsDevelopment())
//            {
//                app.UseDeveloperExceptionPage();
//                app.UseWebpackDevMiddleware(new WebpackDevMiddlewareOptions
//                {
//                    HotModuleReplacement = true
//                });
//            }
//            else
//            {
//                app.UseExceptionHandler("/Home/Error");
//            }

//            app.UseStaticFiles();

//            app.UseMvc(routes =>
//            {
//                routes.MapRoute(
//                    name: "default",
//                    template: "{controller=Home}/{action=Index}/{id?}");

//                routes.MapSpaFallbackRoute(
//                    name: "spa-fallback",
//                    defaults: new { controller = "Home", action = "Index" });
//            });
//        }
//    }
//}
