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
using Template.Web.Authentication.External.WsFederation;
using Template.Web.Host.Startup.ExternalLoginInfoProviders;

namespace Cosmos.Web.Startup.ExternalLoginInfoProviders
{
    public class TenantBasedWsFederationExternalLoginInfoProvider : TenantBasedExternalLoginInfoProviderBase,
        ISingletonDependency
    {
        private readonly ISettingManager _settingManager;
        private readonly IAppSession _appSession;
        public override string Name { get; } = WsFederationAuthProviderApi.Name;

        public TenantBasedWsFederationExternalLoginInfoProvider(
            ISettingManager settingManager,
            IAppSession appSession,
            ICacheManager cacheManager) : base(appSession, cacheManager)
        {
            _settingManager = settingManager;
            _appSession = appSession;
        }

        private ExternalLoginProviderInfo CreateExternalLoginInfo(WsFederationExternalLoginProviderSettings settings)
        {
            var mappingSettings = _settingManager.GetSettingValue(AppSettingNames.ExternalLoginProvider.WsFederationMappedClaims);
            var jsonClaimMappings = mappingSettings.FromJsonString<List<JsonClaimMap>>();

            return new ExternalLoginProviderInfo(
                WsFederationAuthProviderApi.Name,
                settings.ClientId,
                "",
                typeof(WsFederationAuthProviderApi),
                new Dictionary<string, string>
                {
                    {"Tenant", settings.Tenant},
                    {"MetaDataAddress", settings.MetaDataAddress},
                    {"Authority", settings.Authority}
                },
                jsonClaimMappings
            );
        }

        protected override bool TenantHasSettings()
        {
            var settingValue = _settingManager.GetSettingValueForTenant(AppSettingNames.ExternalLoginProvider.Tenant.WsFederation, _appSession.TenantId.Value);
            return !settingValue.IsNullOrWhiteSpace();
        }

        protected override ExternalLoginProviderInfo GetTenantInformation()
        {
            string settingValue = _settingManager.GetSettingValueForTenant(AppSettingNames.ExternalLoginProvider.Tenant.WsFederation, _appSession.TenantId.Value);
            var settings = settingValue.FromJsonString<WsFederationExternalLoginProviderSettings>();
            return CreateExternalLoginInfo(settings);
        }

        protected override ExternalLoginProviderInfo GetHostInformation()
        {
            string settingValue = _settingManager.GetSettingValueForApplication(AppSettingNames.ExternalLoginProvider.Host.WsFederation);
            var settings = settingValue.FromJsonString<WsFederationExternalLoginProviderSettings>();
            return CreateExternalLoginInfo(settings);
        }
    }
}