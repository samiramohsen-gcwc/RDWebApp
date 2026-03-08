using App.Dependency;
using Microsoft.Extensions.Configuration;
using Template.Configuration;

namespace Template.ExternalServices.HRServices
{
    public class HRServicesConfiguration : IHRServicesConfiguration, ITransientDependency
    {
        public string BaseUrl => _appConfiguration["ExternalEndPoints:EAMANA:BaseUrl"];
        public string GetMainDepartments => _appConfiguration["ExternalEndPoints:EAMANA:EndPoints:HR:GetMainDepartments"];
        public string GetAllDepartments => _appConfiguration["ExternalEndPoints:EAMANA:EndPoints:HR:GetAllDepartments"];
        public string GetDepartmentEmployees => _appConfiguration["ExternalEndPoints:EAMANA:EndPoints:HR:GetDepartmentEmployees"];
        public string UserName => _appConfiguration["ExternalEndPoints:EAMANA:Authentication:username"];
        public string Password => _appConfiguration["ExternalEndPoints:EAMANA:Authentication:password"];
        public string DefaultDepartmentId => _appConfiguration["ExternalEndPoints:EAMANA:DefaultDepartmentId"];

        readonly IConfigurationRoot _appConfiguration;
        public HRServicesConfiguration(IAppConfigurationAccessor configurationAccessor)
        {
            _appConfiguration = configurationAccessor.Configuration;
        }
    }
}
