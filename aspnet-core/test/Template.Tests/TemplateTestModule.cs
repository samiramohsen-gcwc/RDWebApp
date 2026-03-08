using System;
using Castle.MicroKernel.Registration;
using NSubstitute;
using App.AutoMapper;
using App.Dependency;
using App.Modules;
using App.Configuration.Startup;
using App.Net.Mail;
using App.TestBase;
using App.Zero.Configuration;
using App.Zero.EntityFrameworkCore;
using Template.EntityFrameworkCore;
using Template.Tests.DependencyInjection;

namespace Template.Tests
{
    [DependsOn(
        typeof(TemplateApplicationModule),
        typeof(TemplateEntityFrameworkModule),
        typeof(AppTestBaseModule)
        )]
    public class TemplateTestModule : AppModule
    {
        public TemplateTestModule(TemplateEntityFrameworkModule appProjectNameEntityFrameworkModule)
        {
            appProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
            appProjectNameEntityFrameworkModule.SkipDbSeed = true;
        }

        public override void PreInitialize()
        {
            Configuration.UnitOfWork.Timeout = TimeSpan.FromMinutes(30);
            Configuration.UnitOfWork.IsTransactional = false;

            // Disable static mapper usage since it breaks unit tests (see https://github.com/aspnetboilerplate/aspnetboilerplate/issues/2052)
            Configuration.Modules.AppAutoMapper().UseStaticMapper = false;

            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;

            // Use database for language management
            Configuration.Modules.Zero().LanguageManagement.EnableDbLocalization();

            RegisterFakeService<AppZeroDbMigrator<TemplateDbContext>>();

            Configuration.ReplaceService<IEmailSender, NullEmailSender>(DependencyLifeStyle.Transient);
        }

        public override void Initialize()
        {
            ServiceCollectionRegistrar.Register(IocManager);
        }

        private void RegisterFakeService<TService>() where TService : class
        {
            IocManager.IocContainer.Register(
                Component.For<TService>()
                    .UsingFactoryMethod(() => Substitute.For<TService>())
                    .LifestyleSingleton()
            );
        }
    }
}
