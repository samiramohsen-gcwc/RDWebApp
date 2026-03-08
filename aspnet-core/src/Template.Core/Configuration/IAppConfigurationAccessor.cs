using Microsoft.Extensions.Configuration;

namespace Template.Configuration
{
    public interface IAppConfigurationAccessor
    {
        IConfigurationRoot Configuration { get; }
    }
}
