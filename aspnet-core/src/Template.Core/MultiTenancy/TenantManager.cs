using App.Application.Features;
using App.Domain.Repositories;
using App.MultiTenancy;
using Template.Authorization.Users;
using Template.Editions;

namespace Template.MultiTenancy
{
    public class TenantManager : AppTenantManager<Tenant, User>
    {
        public TenantManager(
            IRepository<Tenant> tenantRepository, 
            IRepository<TenantFeatureSetting, long> tenantFeatureRepository, 
            EditionManager editionManager,
            IAppZeroFeatureValueStore featureValueStore) 
            : base(
                tenantRepository, 
                tenantFeatureRepository, 
                editionManager,
                featureValueStore)
        {
        }
    }
}
