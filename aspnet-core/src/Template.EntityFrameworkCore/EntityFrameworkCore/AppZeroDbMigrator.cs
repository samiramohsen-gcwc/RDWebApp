using App.Domain.Uow;
using App.EntityFrameworkCore;
using App.MultiTenancy;
using App.Zero.EntityFrameworkCore;

namespace Template.EntityFrameworkCore
{
    public class AppZeroDbMigrator : AppZeroDbMigrator<TemplateDbContext>
    {
        public AppZeroDbMigrator(
            IUnitOfWorkManager unitOfWorkManager,
            IDbPerTenantConnectionStringResolver connectionStringResolver,
            IDbContextResolver dbContextResolver)
            : base(
                unitOfWorkManager,
                connectionStringResolver,
                dbContextResolver)
        {
        }
    }
}
