using App.Dependency;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Template.Authorization.Raqamy
{
    public interface IRaqamyServices
    {
        Task<bool> Validate(string sessionId, string privateToken);
        Task<UserInformation> GetUserInformation(string sessionId, string privateToken);
    }

    
}
