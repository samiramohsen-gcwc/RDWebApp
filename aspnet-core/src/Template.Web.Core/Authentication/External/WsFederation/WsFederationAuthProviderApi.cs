using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.WsFederation;
using Microsoft.IdentityModel.Tokens;
using Template.Authentication.External;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace Template.Web.Authentication.External.WsFederation
{
    public class WsFederationAuthProviderApi : ExternalAuthProviderApiBase
    {
        public const string Name = "WsFederation";

        public override async Task<ExternalAuthUserInfo> GetUserInfo(string token)
        {
            WsFederationAuthProviderApi federationAuthProviderApi = this;
            // ISSUE: explicit non-virtual call
            string additionalParam1 = base.ProviderInfo.AdditionalParams["Authority"];
            if (string.IsNullOrEmpty(additionalParam1))
                throw new ApplicationException("Authentication:WsFederation:Issuer configuration is required.");
            // ISSUE: explicit non-virtual call
            string additionalParam2 = base.ProviderInfo.AdditionalParams["MetaDataAddress"];
            if (string.IsNullOrEmpty(additionalParam1))
                throw new ApplicationException("Authentication:WsFederation:MetaDataAddress configuration is required.");
            WsFederationConfigurationRetriever configurationRetriever = new WsFederationConfigurationRetriever();
            HttpDocumentRetriever documentRetriever = new HttpDocumentRetriever();
            ConfigurationManager<WsFederationConfiguration> configurationManager = new ConfigurationManager<WsFederationConfiguration>(additionalParam2, (IConfigurationRetriever<WsFederationConfiguration>)configurationRetriever, (IDocumentRetriever)documentRetriever);
            JwtSecurityToken jwtSecurityToken = await federationAuthProviderApi.ValidateToken(token, additionalParam1, (IConfigurationManager<WsFederationConfiguration>)configurationManager, new CancellationToken());
            string str1 = jwtSecurityToken.Claims.First<Claim>((Func<Claim, bool>)(claim_0 => claim_0.Type == "name")).Value;
            string str2 = jwtSecurityToken.Claims.First<Claim>((Func<Claim, bool>)(claim_0 => claim_0.Type == "email")).Value;
            int num1 = 32;
            int num2 = 0;
            string[] strArray = null;
            ///TODO:��ʱע��
            //string[] strArray = str1.Split((char)num1, (StringSplitOptions)num2);
            //string[] strArray = Enumerable.First<Claim>(result.get_Claims(), WsFederationAuthProviderApi.<> c.<> 9__1_0 ?? (WsFederationAuthProviderApi.<> c.<> 9__1_0 = new Func<Claim, bool>(WsFederationAuthProviderApi.<> c.<> 9.< GetUserInfo > b__1_0))).Value.Split(' ', (StringSplitOptions)StringSplitOptions.None);
            return new ExternalAuthUserInfo()
            {
                Provider = "WsFederation",
                ProviderKey = jwtSecurityToken.Subject,
                Name = strArray[0],
                Surname = strArray.Length > 1 ? strArray[1] : strArray[0],
                EmailAddress = str2
            };
        }

        private async Task<JwtSecurityToken> ValidateToken(string token, string issuer, IConfigurationManager<WsFederationConfiguration> configurationManager, CancellationToken cancellationToken_0 = default(CancellationToken))
        {
            WsFederationAuthProviderApi federationAuthProviderApi = this;
            if (string.IsNullOrEmpty(token))
                throw new ArgumentNullException(nameof(token));
            if (string.IsNullOrEmpty(issuer))
                throw new ArgumentNullException(nameof(issuer));
            ICollection<SecurityKey> signingKeys = (await configurationManager.GetConfigurationAsync(cancellationToken_0)).SigningKeys;
            SecurityToken validatedToken;
            ClaimsPrincipal claimsPrincipal = new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = (IEnumerable<SecurityKey>)signingKeys,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(5.0),
                ValidateAudience = false
            }, out validatedToken);
            // ISSUE: explicit non-virtual call
            if (base.ProviderInfo.ClientId != claimsPrincipal.Claims.First<Claim>((Func<Claim, bool>)(claim_0 => claim_0.Type == "aud")).Value)
                throw new ApplicationException("ClientId couldn't verified.");
            return (JwtSecurityToken)validatedToken;
        }
    }
}