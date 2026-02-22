using System;
using System.Collections.Generic;
using System.Text;

namespace Causelists.Common.DTO
{
   public  class AuthorizationRequestResult
    {
        public RequestState State { get; set; }
        public string Msg { get; set; }
        public Object Data { get; set; }
    }

    public enum RequestState
    {
        Failed = -1,
        NotAuth = 0,
        Success = 1
    }
}
