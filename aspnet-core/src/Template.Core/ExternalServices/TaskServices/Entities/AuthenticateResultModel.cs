using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.ExternalServices.TaskServices.Entities
{
    public class AuthenticateResultModel
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
