using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Template.Authentication.External;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Castle.Core.Logging;
using App.UI;

namespace Template.Web.Authentication.External.OpenIdConnect
{
    public class OpenIdConnectAuthProviderApi : ExternalAuthProviderApiBase
    {
        public const string Name = "OpenIdConnect";
        public ILogger Logger { get; set; }

        public OpenIdConnectAuthProviderApi()
        {
            Logger = NullLogger.Instance;
        }
        public override async Task<ExternalAuthUserInfo> GetUserInfo(string token)
        {
            string text = base.ProviderInfo.AdditionalParams["Authority"];
            string baseUrl = $"{text}.well-known/openid-configuration";
            if (string.IsNullOrEmpty(text))
            {
                throw new ApplicationException("Authentication:OpenId:Issuer configuration is required.");
            }
            ConfigurationManager<OpenIdConnectConfiguration> configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(baseUrl, new OpenIdConnectConfigurationRetriever(), new HttpDocumentRetriever());
            var val = await ValidateToken(token, text, configurationManager);
            var fullNameClaim = GetFullNameClaim(val);
            var emailClaim = GetEmailClaim(val);
            string[] array = fullNameClaim.Value.Split(' ');
            return new ExternalAuthUserInfo
            {
                Provider = "OpenIdConnect",
                ProviderKey = val.Token.Subject,
                Name = array[0],
                Surname = array[1],
                EmailAddress = emailClaim.Value,
            };
        }

        private async Task<ValidateTokenResult> ValidateToken(string token, string issuer, IConfigurationManager<OpenIdConnectConfiguration> configurationManager, CancellationToken ct = default(CancellationToken))
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new ArgumentNullException("token");
            }
            if (string.IsNullOrEmpty(issuer))
            {
                throw new ArgumentNullException("issuer");
            }
            ICollection<SecurityKey> signingKeys = (await configurationManager.GetConfigurationAsync(ct)).SigningKeys;
            TokenValidationParameters val = new TokenValidationParameters();
            val.ValidateIssuer = true;
            val.ValidIssuer = issuer;
            val.ValidateIssuerSigningKey = true;
            val.IssuerSigningKeys = signingKeys;
            val.ValidateLifetime = true;
            val.ClockSkew = TimeSpan.FromMinutes(5.0);
            val.ValidateAudience = false;
            TokenValidationParameters val2 = val;
            SecurityToken val3 = default(SecurityToken);
            ClaimsPrincipal claimsPrincipal = new JwtSecurityTokenHandler().ValidateToken(token, val2, out val3);
            if (base.ProviderInfo.ClientId != claimsPrincipal.Claims.First((Claim c) => c.Type == "aud").Value)
            {
                throw new ApplicationException("ClientId couldn't verified.");
            }
            claimsPrincipal.AddMappedClaims(ProviderInfo.ClaimMappings);
            return new ValidateTokenResult((JwtSecurityToken)val3, claimsPrincipal);
        }

        private Claim GetFullNameClaim(ValidateTokenResult validatedTokenResult)
        {
            Claim claim = validatedTokenResult.Principal.Claims.FirstOrDefault((Claim c) => c.Type == "name");
            Claim result;
            if (claim != null)
            {
                result = claim;
            }
            else
            {
                Logger.Warn("name claim is missing! You can use claims mapping to map one of the retrieved claims to name claim.");
                Logger.Info("Looking for http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name claim");
                claim = validatedTokenResult.Principal.Claims.FirstOrDefault((Claim c) => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name");
                if (claim == null)
                {
                    throw new UserFriendlyException("Both name and http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name claims are missing! You can use claims mapping to map one of the retrieved claims to name or http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name claim.");
                }
                result = claim;
            }
            return result;
        }

        private Claim GetEmailClaim(ValidateTokenResult validatedTokenResult)
        {
            Claim claim = validatedTokenResult.Principal.Claims.FirstOrDefault((Claim c) => c.Type == "unique_name");
            Claim result;
            if (claim != null)
            {
                result = claim;
            }
            else
            {
                Logger.Warn("unique_name claim is missing! You can use claims mapping to map one of the retrieved claims to unique_name claim.");
                Logger.Info("Looking for http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress claim");
                claim = validatedTokenResult.Principal.Claims.FirstOrDefault((Claim c) => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress");
                if (claim == null)
                {
                    throw new UserFriendlyException("Both name and http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress claims are missing! You can use claims mapping to map one of the retrieved claims to name or http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress claim.");
                }
                result = claim;
            }
            return result;
        }

        private class ValidateTokenResult
        {
            public JwtSecurityToken Token { get; set; }
            public ClaimsPrincipal Principal { get; set; }
            public ValidateTokenResult(JwtSecurityToken token, ClaimsPrincipal principal)
            {
                Token = token;
                Principal = principal;
            }
        }
    }

}
