using App.Dependency;
using Microsoft.Extensions.Configuration;
using Template.Configuration;

namespace Template.Authorization.Raqamy
{
    public interface IRaqamyConfiguration
    {
        public string GetAccessToken_Endpoint { get; }
        public string GetEmployeeInfo_Endpoint { get; }
        public string UserName { get; }
        public string Password { get; }
    }

    public class RaqamyConfiguration : IRaqamyConfiguration, ITransientDependency
    {
        private readonly IConfigurationRoot _appConfiguration;
        public RaqamyConfiguration(IAppConfigurationAccessor configurationAccessor)
        {
            _appConfiguration = configurationAccessor.Configuration;
        }
        public string GetAccessToken_Endpoint => _appConfiguration["Authentication:Raqamy:GetAccessToken_Endpoint"];
        public string GetEmployeeInfo_Endpoint => _appConfiguration["Authentication:Raqamy:GetEmployeeInfo_Endpoint"];
        public string UserName => _appConfiguration["Authentication:Raqamy:UserName"];
        public string Password => _appConfiguration["Authentication:Raqamy:UserName"];
    }
}
