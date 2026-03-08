using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Threading;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using System;
using Newtonsoft.Json;
using Template.ExternalServices.TaskServices.Entities;
using App.Web.Models;

namespace Template.ExternalServices.TaskServices.Handlers
{
    public class AuthTaskDelegatingHandler : DelegatingHandler
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _memoryCache;
        private readonly ITaskServicesConfiguration _taskServicesConfiguration;
        public AuthTaskDelegatingHandler(
            HttpClient httpClient,
            IMemoryCache memoryCache, 
            ITaskServicesConfiguration taskServicesConfiguration)
        {
            _httpClient = httpClient;
            _memoryCache = memoryCache;
            _taskServicesConfiguration = taskServicesConfiguration;
        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!_memoryCache.TryGetValue("Task.Management.Token", out string token))
                token = await GetTokenAsync();

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
            {
                token = await GetTokenAsync();
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                response = await base.SendAsync(request, cancellationToken);
            }

            return response;
        }

        private async Task<string> GetTokenAsync()
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_taskServicesConfiguration.ServerRootAddress != null
                ? _taskServicesConfiguration.ServerRootAddress.TrimEnd('/')
                : "https://localhost:44301");
            urlBuilder.Append("/api/TokenAuth/Authenticate");

            var content = new StringContent(JsonConvert.SerializeObject(new
            {
                userNameOrEmailAddress = _taskServicesConfiguration.UserName,
                password = _taskServicesConfiguration.Password,
            }), Encoding.UTF8, "application/json");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.PostAsync(urlBuilder.ToString(), content);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                var resultModel = JsonConvert.DeserializeObject<AjaxResponse<AuthenticateResultModel>>(result);
                _memoryCache.Set("Task.Management.Token", resultModel.Result.AccessToken, TimeSpan.FromMinutes(60));
                return resultModel.Result.AccessToken;
            }
            else
            {
                return "";
            }   
        }
    }
}
