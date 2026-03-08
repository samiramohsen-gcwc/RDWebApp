using App.Dependency;
using App.Runtime.Caching;
using App.Runtime.Session;
using Template.Configuration;
using Template.Web.Authentication.External.Google;
using Template.Web.Authentication.External.OpenIdConnect;
using Template.Web.Authentication.External.WsFederation;

namespace Template.Web.Host.Startup.ExternalLoginInfoProviders
{
    public class ExternalLoginOptionsCacheManager : IExternalLoginOptionsCacheManager, ITransientDependency
    {
        private readonly ICacheManager _cacheManager;
        private readonly IAppSession _appSession;

        public ExternalLoginOptionsCacheManager(ICacheManager cacheManager, IAppSession appSession)
        {
            _cacheManager = cacheManager;
            _appSession = appSession;
        }

        public void ClearCache()
        {
            _cacheManager.GetExternalLoginInfoProviderCache().Remove(GetCacheKey(GoogleAuthProviderApi.Name));
            _cacheManager.GetExternalLoginInfoProviderCache().Remove(GetCacheKey(OpenIdConnectAuthProviderApi.Name));
            _cacheManager.GetExternalLoginInfoProviderCache().Remove(GetCacheKey(WsFederationAuthProviderApi.Name));
        }

        private string GetCacheKey(string name)
        {
            if (_appSession.TenantId.HasValue)
            {
                return $"{name}-{_appSession.TenantId.Value}";
            }

            return $"{name}";
        }
    }
}