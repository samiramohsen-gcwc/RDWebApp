using System.Collections.Generic;
using App.Configuration;
using App.Dependency;
using App.Extensions;
using App.Json;
using App.Runtime.Caching;
using App.Runtime.Session;
using Template.Authentication;
using Template.Configuration;
using Template.Authentication.External;
using Template.Web.Authentication.External.Google;

namespace Template.Web.Host.Startup.ExternalLoginInfoProviders
{
    public class TenantBasedGoogleExternalLoginInfoProvider : TenantBasedExternalLoginInfoProviderBase,
        ISingletonDependency
    {
        private readonly ISettingManager _settingManager;
        private readonly IAppSession _appSession;
        public override string Name { get; } = GoogleAuthProviderApi.Name;

        public TenantBasedGoogleExternalLoginInfoProvider(
            ISettingManager settingManager,
            IAppSession appSession,
            ICacheManager cacheManager) : base(appSession, cacheManager)
        {
            _settingManager = settingManager;
            _appSession = appSession;
        }

        private ExternalLoginProviderInfo CreateExternalLoginInfo(GoogleExternalLoginProviderSettings settings)
        {
            return new ExternalLoginProviderInfo(
                GoogleAuthProviderApi.Name,
                settings.ClientId,
                settings.ClientSecret,
                typeof(GoogleAuthProviderApi),
                new Dictionary<string, string>
                {
                    {"UserInfoEndpoint", settings.UserInfoEndpoint}
                }
            );
        }

        protected override bool TenantHasSettings()
        {
            var settingValue = _settingManager.GetSettingValueForTenant(AppSettingNames.ExternalLoginProvider.Tenant.Google, _appSession.TenantId.Value);
            return !settingValue.IsNullOrWhiteSpace();
        }

        protected override ExternalLoginProviderInfo GetTenantInformation()
        {
            string settingValue = _settingManager.GetSettingValueForTenant(AppSettingNames.ExternalLoginProvider.Tenant.Google, _appSession.TenantId.Value);
            var settings = settingValue.FromJsonString<GoogleExternalLoginProviderSettings>();
            return CreateExternalLoginInfo(settings);
        }

        protected override ExternalLoginProviderInfo GetHostInformation()
        {
            string settingValue = _settingManager.GetSettingValueForApplication(AppSettingNames.ExternalLoginProvider.Host.Google);
            var settings = settingValue.FromJsonString<GoogleExternalLoginProviderSettings>();
            return CreateExternalLoginInfo(settings);
        }
    }
}