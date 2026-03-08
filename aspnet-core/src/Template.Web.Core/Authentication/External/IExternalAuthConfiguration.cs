using System;
using System.Collections.Generic;

namespace Template.Authentication.External
{
    public interface IExternalAuthConfiguration
    {
        [Obsolete("Use IExternalLoginInfoProviders")]
        List<ExternalLoginProviderInfo> Providers { get; }
        List<IExternalLoginInfoProvider> ExternalLoginInfoProviders { get; }
    }
}
