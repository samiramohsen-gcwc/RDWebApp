using System.Collections.Generic;
using App.Dependency;

namespace Template.Authentication.External
{
    public class ExternalAuthConfiguration : IExternalAuthConfiguration, ISingletonDependency
    {
        public List<ExternalLoginProviderInfo> Providers { get; }
        public List<IExternalLoginInfoProvider> ExternalLoginInfoProviders { get; }

        public ExternalAuthConfiguration()
        {
            Providers = new List<ExternalLoginProviderInfo>();
            ExternalLoginInfoProviders = new List<IExternalLoginInfoProvider>();
        }
    }
}
