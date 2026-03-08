using System.Threading.Tasks;
using App.Dependency;

namespace Template.Authentication.External
{
    public abstract class ExternalAuthProviderApiBase : IExternalAuthProviderApi, ITransientDependency
    {
        public ExternalLoginProviderInfo ProviderInfo { get; set; }

        public void Initialize(ExternalLoginProviderInfo providerInfo)
        {
            ProviderInfo = providerInfo;
        }

        public async Task<bool> IsValidUser(string userId, string accessCode)
        {
            ExternalAuthUserInfo externalAuthUserInfo = await GetUserInfo(accessCode);
            ExternalAuthUserInfo externalAuthUserInfo2 = externalAuthUserInfo;
            return externalAuthUserInfo2.ProviderKey == userId;
        }

        public abstract Task<ExternalAuthUserInfo> GetUserInfo(string accessCode);
    }
}
