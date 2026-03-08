using App.Domain.Uow;
using App.EntityFrameworkCore;
using App.EntityFrameworkCore.Configuration;
using App.Modules;
using App.MultiTenancy;
using App.Reflection.Extensions;
using App.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Template.EntityFrameworkCore.Seed;

namespace Template.EntityFrameworkCore
{
    [DependsOn(
        typeof(TemplateCoreModule), 
        typeof(AppZeroCoreEntityFrameworkCoreModule))]
    public class TemplateEntityFrameworkModule : AppModule
    {
        /* Used it tests to skip dbcontext registration, in order to use in-memory database of EF Core */
        public bool SkipDbContextRegistration { get; set; }

        public bool SkipDbSeed { get; set; }

        public override void PreInitialize()
        {
            if (!SkipDbContextRegistration)
            {
                Configuration.Modules.AppEfCore().AddDbContext<TemplateDbContext>(options =>
                {
                    if (options.ExistingConnection != null)
                    {
                        TemplateDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
                    }
                    else
                    {
                        TemplateDbContextConfigurer.Configure(options.DbContextOptions, options.ConnectionString);
                    }
                });
            }
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(TemplateEntityFrameworkModule).GetAssembly());
        }

        public override void PostInitialize()
        {
            var dbContextProvider = IocManager.Resolve<IDbContextProvider<TemplateDbContext>>();
            var unitOfWorkManager = IocManager.Resolve<IUnitOfWorkManager>();

            using (var unitOfWork = unitOfWorkManager.Begin())
            {
                var context = dbContextProvider.GetDbContext(MultiTenancySides.Host);

                //Removes actual connection as it has been enlisted in a non needed transaction for migration
                context.Database.CloseConnection();
                context.Database.Migrate();
            }
            if (!SkipDbSeed)
            {
                SeedHelper.SeedHostDb(IocManager);
            }
        }
    }
}
