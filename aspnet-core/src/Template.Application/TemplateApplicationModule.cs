using App.AutoMapper;
using App.Modules;
using App.Reflection.Extensions;
using Template.Authorization;

namespace Template
{
    [DependsOn(
        typeof(TemplateCoreModule), 
        typeof(AppAutoMapperModule))]
    public class TemplateApplicationModule : AppModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<AppAuthorizationProvider>();
            Configuration.Modules.AppAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(TemplateApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            Configuration.Modules.AppAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
            );
        }
    }
}
