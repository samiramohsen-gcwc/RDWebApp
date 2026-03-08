using App.AspNetCore;
using App.AspNetCore.TestBase;
using App.Modules;
using App.Reflection.Extensions;
using Template.EntityFrameworkCore;
using Template.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace Template.Web.Tests
{
    [DependsOn(
        typeof(TemplateWebMvcModule),
        typeof(AppAspNetCoreTestBaseModule)
    )]
    public class TemplateWebTestModule : AppModule
    {
        public TemplateWebTestModule(TemplateEntityFrameworkModule appProjectNameEntityFrameworkModule)
        {
            appProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(TemplateWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(TemplateWebMvcModule).Assembly);
        }
    }
}