using System;
using System.Collections.Generic;
using System.Text;

namespace Causelists.Common.DTO
{
    public class ResponseData
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public UserToken Data { get; set; }
    }

    public class UserToken
    {
        public string access_token { get; set; }
        public int  expires_in { get; set; }
        public string tokey_type { get; set; }
        public string refresh_token { get; set; }
    }
}
