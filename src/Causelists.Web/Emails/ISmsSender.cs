using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Causelists.Web.Emails
{
    public interface ISmsSender
    {
        Task SendSmsAsync(string number, string message);
    }
}
