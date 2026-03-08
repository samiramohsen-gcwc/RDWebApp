using System.Threading.Tasks;
using App;
using App.Configuration;
using App.Dependency;
using Template.Configuration;

namespace Template.Authorization.Users.Profile
{
    public class ProfileImageServiceFactory : ITransientDependency
    {
        private readonly ISettingManager _settingManager;
        private readonly IIocResolver _iocResolver;

        public ProfileImageServiceFactory(
            ISettingManager settingManager,
            IIocResolver iocResolver)
        {
            _settingManager = settingManager;
            _iocResolver = iocResolver;
        }

        public async Task<IDisposableDependencyObjectWrapper<IProfileImageService>> Get(UserIdentifier userIdentifier)
        {
            if (await _settingManager.GetSettingValueForUserAsync<bool>(AppSettingNames.UserManagement.UseGravatarProfilePicture, userIdentifier))
            {
                return _iocResolver.ResolveAsDisposable<GravatarProfileImageService>();
            }

            return _iocResolver.ResolveAsDisposable<LocalProfileImageService>();
        }
    }
}