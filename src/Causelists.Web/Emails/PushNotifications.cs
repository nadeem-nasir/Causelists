using Causelists.Common.AppSettings;
//using FirebaseNet.Messaging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Causelists.Web.Emails
{
    public interface IPushNotifications
    {
        void SendSingleAsync();

    }

    public class PushNotifications : IPushNotifications
    {
        private readonly IOptions<AppSettings> _appSettings;
        private IHostingEnvironment _env;

        public PushNotifications(IOptions<AppSettings> appSettings, IHostingEnvironment env)
        {
            _appSettings = appSettings;
            _env = env;

        }

        public async void SendSingleAsync()
        {
            try
            {
                var serverKey = _appSettings.Value.PushNotification.FirebaseCloudMessaging.ServerKey;
                var senderKey = _appSettings.Value.PushNotification.FirebaseCloudMessaging.SenderID;

                // PushNotificationManager client = new PushNotificationManager(serverKey, senderKey);

                //await client.NotifyAsync("dfMpMTdmPwc:APA91bFkVTB_JXoTTCMFFmwwU7VmsjASyZgHWj3P6njvey9iiB9G0Vx-XRIrc5N2nLCa0OSPhefEIjmegBY0xt1mGTifv0N4gGVrCrFt6W4MkSaCiu_1qqXyeJIv-LknxY5_sUZawAj3", "Portugal vss Denmark", "great match!");
                //    FCMClient client = new FCMClient(serverKey);

                /* 
                 dfMpMTdmPwc:APA91bFkVTB_JXoTTCMFFmwwU7VmsjASyZgHWj3P6njvey9iiB9G0Vx-XRIrc5N2nLCa0OSPhefEIjmegBY0xt1mGTifv0N4gGVrCrFt6W4MkSaCiu_1qqXyeJIv-LknxY5_sUZawAj3
                 */
                //var message = new Message()
                //{
                //    To = "dfMpMTdmPwc:APA91bFkVTB_JXoTTCMFFmwwU7VmsjASyZgHWj3P6njvey9iiB9G0Vx-XRIrc5N2nLCa0OSPhefEIjmegBY0xt1mGTifv0N4gGVrCrFt6W4MkSaCiu_1qqXyeJIv-LknxY5_sUZawAj3", 
                //    Notification = new AndroidNotification()
                //    {
                //        Body = "great match!",
                //        Title = "Portugal vss Denmark",
                //        Icon = "myIcon"
                //    },
                //    Data = new Dictionary<string, string>
                //            {
                //                { "score", "5x1" },
                //                { "time", "15:10" }
                //            }

                //};

                //var result = await client.SendMessageAsync(message);

                // var settings = FileBasedFcmClientSettings.CreateFromFile(GetProjectId(), GetFilePath());

                // Construct the Client:
                //using (var client = new  FCMClient("your-server-key"))
                //{
                //    // Construct the Data Payload to send:
                //    var data = new Dictionary<string, string>()
                //{
                //    {"A", "B"},
                //    {"C", "D"}
                //};

                //    // The Message should be sent to the News Topic:
                //    var message = new FcmMessage()
                //    {
                //        ValidateOnly = false,
                //        Message = new Message
                //        {

                //            Data = data, 
                //            Token= "dfMpMTdmPwc:APA91bFkVTB_JXoTTCMFFmwwU7VmsjASyZgHWj3P6njvey9iiB9G0Vx-XRIrc5N2nLCa0OSPhefEIjmegBY0xt1mGTifv0N4gGVrCrFt6W4MkSaCiu_1qqXyeJIv-LknxY5_sUZawAj3",
                //           }, 

                //    };
                //    //https://github.com/tiagomtotti/firebaseNet

                //    // Finally send the Message and wait for the Result:
                //    CancellationTokenSource cts = new CancellationTokenSource( );

                //    // Send the Message and wait synchronously:
                //    var result = client.SendAsync(message, cts.Token).GetAwaiter().GetResult();

                //}
            }

            catch (Exception ex)
            {

            }
        }

        private string GetFilePath()
        {
            var pathToFile = $"{_env.ContentRootPath}/FirebaseKey/causelistserviceAccountKey.json";
            return pathToFile;
        }

        private string GetProjectId()
        {
            return _appSettings.Value.PushNotification.FirebaseCloudMessaging.ProjectID;
        }
    }

}

//https://github.com/bytefish/FcmSharp
/* https://github.com/bytefish/FcmSharp*/


// //var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";
//$"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/ResetPassword.html";

// FileBasedFcmClientSettings.CreateFromFile("", )
//var settings = 