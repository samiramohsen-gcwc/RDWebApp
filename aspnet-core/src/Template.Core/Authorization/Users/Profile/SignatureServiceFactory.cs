using System.Threading.Tasks;
using App;
using App.Configuration;
using App.Dependency;

namespace Template.Authorization.Users.Profile
{
    public class SignatureServiceFactory : ITransientDependency
    {
        private readonly ISettingManager _settingManager;
        private readonly IIocResolver _iocResolver;

        public SignatureServiceFactory(
            ISettingManager settingManager,
            IIocResolver iocResolver)
        {
            _settingManager = settingManager;
            _iocResolver = iocResolver;
        }

        public async Task<IDisposableDependencyObjectWrapper<ISignatureService>> Get(UserIdentifier userIdentifier)
        {
            return _iocResolver.ResolveAsDisposable<LocalSignatureService>();
        }
    }
}