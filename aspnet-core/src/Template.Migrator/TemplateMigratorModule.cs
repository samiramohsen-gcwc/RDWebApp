using Microsoft.Extensions.Configuration;
using Castle.MicroKernel.Registration;
using App.Events.Bus;
using App.Modules;
using App.Reflection.Extensions;
using Template.Configuration;
using Template.EntityFrameworkCore;
using Template.Migrator.DependencyInjection;

namespace Template.Migrator
{
    [DependsOn(typeof(TemplateEntityFrameworkModule))]
    public class TemplateMigratorModule : AppModule
    {
        private readonly IConfigurationRoot _appConfiguration;

        public TemplateMigratorModule(TemplateEntityFrameworkModule appProjectNameEntityFrameworkModule)
        {
            appProjectNameEntityFrameworkModule.SkipDbSeed = true;

            _appConfiguration = AppConfigurations.Get(
                typeof(TemplateMigratorModule).GetAssembly().GetDirectoryPathOrNull()
            );
        }

        public override void PreInitialize()
        {
            Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
                TemplateConsts.ConnectionStringName
            );

            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
            Configuration.ReplaceService(
                typeof(IEventBus), 
                () => IocManager.IocContainer.Register(
                    Component.For<IEventBus>().Instance(NullEventBus.Instance)
                )
            );
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(TemplateMigratorModule).GetAssembly());
            ServiceCollectionRegistrar.Register(IocManager);
        }
    }
}
