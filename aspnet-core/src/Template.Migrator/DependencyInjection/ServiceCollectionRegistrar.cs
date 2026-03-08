using Microsoft.Extensions.DependencyInjection;
using Castle.Windsor.MsDependencyInjection;
using App.Dependency;
using Template.Identity;

namespace Template.Migrator.DependencyInjection
{
    public static class ServiceCollectionRegistrar
    {
        public static void Register(IIocManager iocManager)
        {
            var services = new ServiceCollection();

            IdentityRegistrar.Register(services);

            WindsorRegistrationHelper.CreateServiceProvider(iocManager.IocContainer, services);
        }
    }
}
