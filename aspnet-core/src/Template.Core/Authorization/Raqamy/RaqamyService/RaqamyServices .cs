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
    public class RaqamyServices : IRaqamyServices, ITransientDependency
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IRaqamyConfiguration _raqamyConfiguration;
        public RaqamyServices(IRaqamyConfiguration raqamyConfiguration, IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            _raqamyConfiguration = raqamyConfiguration;
        }
        public async Task<bool> Validate(string sessionId, string privateToken)
        {
            using (HttpClient client = new HttpClient())
            {
                var content = new StringContent(JsonConvert.SerializeObject(new
                {
                    SessionID = sessionId,
                    PrivateToken = privateToken,
                    UserName = _raqamyConfiguration.UserName,
                    Password = _raqamyConfiguration.Password
                }), Encoding.UTF8, "application/json");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.PostAsync(_raqamyConfiguration.GetAccessToken_Endpoint, content);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var accessTokenOutput = JsonConvert.DeserializeObject<AccessTokenOutput>(result);
                    _memoryCache.Set("raqamy_access_token", accessTokenOutput.AccessToken, TimeSpan.FromMinutes(1));
                    return true;
                }
                else
                {
                    throw new ApplicationException($"raqamy_service: generate token failed with status code: {response.StatusCode}");
                }
            }
        }

        public async Task<UserInformation> GetUserInformation(string sessionId, string privateToken)
        {
            using (HttpClient client = new HttpClient())
            {
                if (_memoryCache.TryGetValue("raqamy_access_token", out string token))
                {
                    var content = new StringContent(JsonConvert.SerializeObject(new
                    {
                        SessionID = sessionId,
                        PrivateToken = privateToken,
                    }), Encoding.UTF8, "application/json");
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var response = await client.PostAsync(_raqamyConfiguration.GetEmployeeInfo_Endpoint, content);
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        var userInformationOutput = JsonConvert.DeserializeObject<UserInformationOutput>(result);
                        if (userInformationOutput.StatusMessage == "Succeeded")
                            return userInformationOutput.EmpInfo;
                        else
                            throw new ApplicationException($"raqamy_service: fetch user information failed with error code: {userInformationOutput.StatusCode}");
                    }
                    else
                    {
                        throw new ApplicationException($"raqamy_service: fetch user information failed with status code: {response.StatusCode}");
                    }
                }
                else
                {
                    throw new ApplicationException("raqamy_service: token expired");
                }
            }
        }
    }
}
