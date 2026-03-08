using App;
using App.Application.Services.Dto;
using App.Web.Models;
using Newtonsoft.Json;
using Template.ExternalServices.TaskServices.Entities;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Template.ExternalServices.TaskServices
{
    public class TaskServicesClient : TemplateDomainServiceBase, ITaskServicesClient
    {
        private readonly HttpClient _client;
        private readonly ITaskServicesConfiguration _taskServicesConfiguration;
        public TaskServicesClient(HttpClient client, ITaskServicesConfiguration taskServicesConfiguration)
        {
            _client = client;
            _taskServicesConfiguration = taskServicesConfiguration;
        }

        public async Task<long?> GetUserIdByEmail(string EmailAddress)
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_taskServicesConfiguration.ServerRootAddress != null
                ? _taskServicesConfiguration.ServerRootAddress.TrimEnd('/')
                : "");
            urlBuilder.Append(_taskServicesConfiguration.GetUserIdByEmail);
            var body = new { tenantId = 1, excludeCurrentUser = true, maxResultCount = 1, skipCount = 0, filter = EmailAddress };
            var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

            var url = urlBuilder.ToString();
            var response = await _client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var stringData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<AjaxResponse<PagedResultDto<NameValue>>>(stringData);
                if (result.Result.Items.Count > 0)
                {
                    return Convert.ToInt64(result.Result.Items.FirstOrDefault().Value);
                }
                else
                {
                    return null;
                }
            }
            else
            {
                throw new ApplicationException($"create task request failed with status code {response.StatusCode}");
            }
        }
        public async Task<long> CreateTask(CreateOrUpdateTaskInput task)
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_taskServicesConfiguration.ServerRootAddress != null
                ? _taskServicesConfiguration.ServerRootAddress.TrimEnd('/')
                : "");
            urlBuilder.Append(_taskServicesConfiguration.CreateTask);

            var content = new StringContent(JsonConvert.SerializeObject(task), Encoding.UTF8, "application/json");

            var url = urlBuilder.ToString();
            var response = await _client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var stringData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<AjaxResponse<long>>(stringData);
                return result.Result;
            }
            else
            {
                throw new ApplicationException($"create task request failed with status code {response.StatusCode}");
            }
        }

        public async Task<TaskInfoOutput> GetTaskInfo(long taskId)
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_taskServicesConfiguration.ServerRootAddress != null
                ? _taskServicesConfiguration.ServerRootAddress.TrimEnd('/')
                : "");
            urlBuilder.Append(_taskServicesConfiguration.GetTaskInfo);
            urlBuilder.Append($"?Id={taskId}");
            var url = urlBuilder.ToString();
            var response = await _client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var stringData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<AjaxResponse<TaskInfoOutput>>(stringData);
                return result.Result;
            }
            else
            {
                throw new ApplicationException($"get task info request failed with status code {response.StatusCode}");
            }
        }
    }
}
