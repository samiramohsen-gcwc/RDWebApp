using System.Collections.Generic;
using Template.Authentication;

namespace Template.Configuration.Dto
{
    public class ExternalLoginProviderSettingsEditDto
    {
        public bool Google_IsDeactivated { get; set; }
        
        public GoogleExternalLoginProviderSettings Google { get; set; }
        
        public bool OpenIdConnect_IsDeactivated { get; set; }
        
        public OpenIdConnectExternalLoginProviderSettings OpenIdConnect { get; set; }
        
        public List<JsonClaimMapDto> OpenIdConnectClaimsMapping { get; set; }
        
        public bool WsFederation_IsDeactivated { get; set; }
        
        public WsFederationExternalLoginProviderSettings WsFederation { get; set; }
        
        public List<JsonClaimMapDto> WsFederationClaimsMapping { get; set; }
    }
}
