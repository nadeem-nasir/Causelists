using System;
using System.Collections.Generic;
using System.Text;
using Causelists.Common.Interfaces;
using Causelists.Common.AppSettings;
using Microsoft.Extensions.Options;

namespace Causelists.Repository
{
    public class RepositoryBase : IRepositoryBase
    {
        private ConnectionString _connectionString;

        public RepositoryBase(ConnectionString connectionString)
        {

            _connectionString = connectionString;
        }

        public string GetConnectionString
        {
            get { return _connectionString.GetConnectionString; }
        }


    }

}
    //private  IOptions<AppSettings> _appSettings;
    //public void ServiceLocatorController(IOptions<AppSettings> appSettings)
    //{
    //    _appSettings = appSettings;
    //    var tt = _appSettings.Value.DataBaseSettings.DefaultConnectionString;
    //    this._connectionString = _appSettings.Value.DataBaseSettings.DefaultConnectionString;
    //}       
    //public string GetConnectionString()
    //{
    //     return this._connectionString; 
    //}

    //public RepositoryBase()
    //{

    //}

    //public RepositoryBase(IOptions<AppSettings> appSettings)
    //{
    //    //provider.GetService(typeof();

    //    var test = appSettings.Value.BaseUrls.Api;
    //    this._connectionString = appSettings.Value.DataBaseSettings.DefaultConnectionString;

    //}
    //}
    //public IServiceProvider Provider { get; set; }
    //public IAppSettings InjectedService { get; set; }
    //public RepositoryBase(IServiceProvider provider)
    //{

    //    Provider = provider;
    //    var InjectedService = Provider.GetService(typeof(IAppSettings));
    //}
    //private readonly Connection conn;
    //public  ReposBase(Connection connection)
    //{
    //    conn = connection;
    //}
    //public string GetConnectionString
    //{
    //    get { return conn.getConnection; }
    //}



