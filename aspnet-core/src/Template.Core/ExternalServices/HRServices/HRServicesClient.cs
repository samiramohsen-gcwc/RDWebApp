using Newtonsoft.Json;
using Template.ExternalServices.HRServices.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Template.ExternalServices.HRServices
{
    public class HRServicesClient : TemplateDomainServiceBase, IHRServicesClient
    {
        private readonly HttpClient _client;
        private readonly IHRServicesConfiguration _hrServicesConfiguration;
        public HRServicesClient(HttpClient client, IHRServicesConfiguration hrServicesConfiguration)
        {
            _client = client;
            _hrServicesConfiguration = hrServicesConfiguration;
        }

        public async Task<List<DepartmentsList>> GetAllDepartments()
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_hrServicesConfiguration.BaseUrl != null
                ? _hrServicesConfiguration.BaseUrl.TrimEnd('/')
                : "");
            urlBuilder.Append(_hrServicesConfiguration.GetAllDepartments);

            var response = await _client.GetAsync(urlBuilder.ToString());
            if (response.IsSuccessStatusCode)
            {
                var stringData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<DepartmentListResponse>(stringData);
                return result.DepartmentsList.ToList();
            }
            else
            {
                throw new ApplicationException($"get all departments request failed with status code {response.StatusCode}");
            }
        }

        public async Task<List<DepartmentsList>> GetMainDepartments()
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_hrServicesConfiguration.BaseUrl != null
                ? _hrServicesConfiguration.BaseUrl.TrimEnd('/')
                : "");
            urlBuilder.Append(_hrServicesConfiguration.GetMainDepartments);

            var response = await _client.GetAsync(urlBuilder.ToString());
            if (response.IsSuccessStatusCode)
            {
                var stringData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<DepartmentListResponse>(stringData);
                return result.DepartmentsList.ToList();
            }
            else
            {
                throw new ApplicationException($"get main departments request failed with status code {response.StatusCode}");
            }
        }

        public async Task<List<EmployeesList>> GetDepartmentEmployees(long DepartmentId)
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_hrServicesConfiguration.BaseUrl != null
                ? _hrServicesConfiguration.BaseUrl.TrimEnd('/')
                : "");
            urlBuilder.Append(_hrServicesConfiguration.GetAllDepartments);

            var response = await _client.GetAsync($"{urlBuilder}/{DepartmentId}");
            if (response.IsSuccessStatusCode)
            {
                var stringData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<UserListResponse>(stringData);
                return result.EmployeesList.ToList();
            }
            else
            {
                throw new ApplicationException($"get employees list request failed with status code {response.StatusCode}");
            }
        }
    }
}
