using System.Collections.Generic;
using App.Configuration;
using App.Dependency;
using App.Extensions;
using App.Json;
using App.Runtime.Caching;
using App.Runtime.Session;
using Template.Authentication;
using Template.Authentication.External;
using Template.Configuration;
using Template.Web.Authentication.External.OpenIdConnect;
using Template.Web.Host.Startup.ExternalLoginInfoProviders;

namespace Cosmos.Web.Startup.ExternalLoginInfoProviders
{
    public class TenantBasedOpenIdConnectExternalLoginInfoProvider : TenantBasedExternalLoginInfoProviderBase, ISingletonDependency
    {
        private readonly ISettingManager _settingManager;
        private readonly IAppSession _appSession;
        public override string Name { get; } = OpenIdConnectAuthProviderApi.Name;

        public TenantBasedOpenIdConnectExternalLoginInfoProvider(
            ISettingManager settingManager,
            IAppSession appSession,
            ICacheManager cacheManager) : base(appSession, cacheManager)
        {
            _settingManager = settingManager;
            _appSession = appSession;
        }

        private ExternalLoginProviderInfo CreateExternalLoginInfo(OpenIdConnectExternalLoginProviderSettings settings)
        {
            var mappingSettings = _settingManager.GetSettingValue(AppSettingNames.ExternalLoginProvider.OpenIdConnectMappedClaims);
            var jsonClaimMappings = mappingSettings.FromJsonString<List<JsonClaimMap>>();

            return new ExternalLoginProviderInfo(
                OpenIdConnectAuthProviderApi.Name,
                settings.ClientId,
                settings.ClientSecret,
                typeof(OpenIdConnectAuthProviderApi),
                new Dictionary<string, string>
                {
                    {"Authority", settings.Authority},
                    {"LoginUrl", settings.LoginUrl},
                    {"ValidateIssuer", settings.ValidateIssuer.ToString()}
                },
                jsonClaimMappings
            );
        }

        protected override bool TenantHasSettings()
        {
            var settingValue = _settingManager.GetSettingValueForTenant(AppSettingNames.ExternalLoginProvider.Tenant.OpenIdConnect, _appSession.TenantId.Value);
            return !settingValue.IsNullOrWhiteSpace();
        }

        protected override ExternalLoginProviderInfo GetTenantInformation()
        {
            string settingValue = _settingManager.GetSettingValueForTenant(AppSettingNames.ExternalLoginProvider.Tenant.OpenIdConnect, _appSession.TenantId.Value);
            var settings = settingValue.FromJsonString<OpenIdConnectExternalLoginProviderSettings>();
            return CreateExternalLoginInfo(settings);
        }

        protected override ExternalLoginProviderInfo GetHostInformation()
        {
            string settingValue = _settingManager.GetSettingValueForApplication(AppSettingNames.ExternalLoginProvider.Host.OpenIdConnect);
            var settings = settingValue.FromJsonString<OpenIdConnectExternalLoginProviderSettings>();
            return CreateExternalLoginInfo(settings);
        }
    }
}