using App.Runtime.Caching;
using App.Runtime.Session;
using Template.Authentication.External;

namespace Template.Web.Host.Startup.ExternalLoginInfoProviders
{
    public abstract class TenantBasedExternalLoginInfoProviderBase: IExternalLoginInfoProvider
    {
        private readonly IAppSession _appSession;
        private readonly ICacheManager _cacheManager;
        public abstract string Name { get; }
        
        protected TenantBasedExternalLoginInfoProviderBase(
            IAppSession appSession,
            ICacheManager cacheManager)
        {
            _appSession = appSession;
            _cacheManager = cacheManager;
        }
        
        protected abstract bool TenantHasSettings();
        
        protected abstract ExternalLoginProviderInfo GetTenantInformation();
        
        protected abstract ExternalLoginProviderInfo GetHostInformation();
        
        public virtual ExternalLoginProviderInfo GetExternalLoginInfo()
        {
            if (_appSession.TenantId.HasValue && TenantHasSettings())
            {
                return _cacheManager.GetExternalLoginInfoProviderCache()
                    .Get(GetCacheKey(), GetTenantInformation);
            }
            
            return _cacheManager.GetExternalLoginInfoProviderCache()
                    .Get(GetCacheKey(), GetHostInformation);
        }
        
        private string GetCacheKey()
        {
            if (_appSession.TenantId.HasValue)
            {
                return $"{Name}-{_appSession.TenantId.Value}";
            }

            return $"{Name}";
        }
    }
}