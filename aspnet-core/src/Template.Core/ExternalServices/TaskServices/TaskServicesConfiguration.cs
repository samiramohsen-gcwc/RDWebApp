using App.Dependency;
using Microsoft.Extensions.Configuration;
using Template.Configuration;
using System;

namespace Template.ExternalServices.TaskServices
{
    public class TaskServicesConfiguration : ITransientDependency, ITaskServicesConfiguration
    {
        public string ServerRootAddress => _appConfiguration["ExternalEndPoints:TMS:ServerRootAddress"];
        public string ClientRootAddress => _appConfiguration["ExternalEndPoints:TMS:ClientRootAddress"];
        public string UserName => _appConfiguration["ExternalEndPoints:TMS:Authentication:UserName"];
        public string Password => _appConfiguration["ExternalEndPoints:TMS:Authentication:Password"];
        public string GetUserIdByEmail => _appConfiguration["ExternalEndPoints:TMS:EndPoints:GetUserIdByEmail"];
        public string CreateTask => _appConfiguration["ExternalEndPoints:TMS:EndPoints:CreateTask"];
        public string GetTaskInfo => _appConfiguration["ExternalEndPoints:TMS:EndPoints:GetTaskInfo"];

        readonly IConfigurationRoot _appConfiguration;
        public TaskServicesConfiguration(IAppConfigurationAccessor configurationAccessor)
        {
            _appConfiguration = configurationAccessor.Configuration;
        }
    }
}
