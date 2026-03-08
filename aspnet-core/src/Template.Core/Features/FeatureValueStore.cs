using App.Application.Features;
using App.Domain.Repositories;
using App.Domain.Uow;
using App.MultiTenancy;
using App.Runtime.Caching;
using Template.Authorization.Users;
using Template.MultiTenancy;

namespace Template.Features
{
    public class FeatureValueStore : AppFeatureValueStore<Tenant, User>
    {
        public FeatureValueStore(
            ICacheManager cacheManager, 
            IRepository<TenantFeatureSetting, long> tenantFeatureRepository, 
            IRepository<Tenant> tenantRepository, 
            IRepository<EditionFeatureSetting, long> editionFeatureRepository, 
            IFeatureManager featureManager, 
            IUnitOfWorkManager unitOfWorkManager) 
            : base(
                  cacheManager, 
                  tenantFeatureRepository, 
                  tenantRepository, 
                  editionFeatureRepository, 
                  featureManager, 
                  unitOfWorkManager)
        {
        }
    }
}
