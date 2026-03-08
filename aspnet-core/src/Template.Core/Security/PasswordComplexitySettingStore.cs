using System.Threading.Tasks;
using App.Configuration;
using App.Dependency;
using App.Zero.Configuration;

namespace Template.Security
{
    public class PasswordComplexitySettingStore : IPasswordComplexitySettingStore, ITransientDependency
    {
        private readonly ISettingManager _settingManager;

        public PasswordComplexitySettingStore(ISettingManager settingManager)
        {
            _settingManager = settingManager;
        }

        public async Task<PasswordComplexitySetting> GetSettingsAsync()
        {
            return new PasswordComplexitySetting
            {
                RequireDigit = await _settingManager.GetSettingValueAsync<bool>(AppZeroSettingNames.UserManagement.PasswordComplexity.RequireDigit),
                RequireLowercase = await _settingManager.GetSettingValueAsync<bool>(AppZeroSettingNames.UserManagement.PasswordComplexity.RequireLowercase),
                RequireNonAlphanumeric = await _settingManager.GetSettingValueAsync<bool>(AppZeroSettingNames.UserManagement.PasswordComplexity.RequireNonAlphanumeric),
                RequireUppercase = await _settingManager.GetSettingValueAsync<bool>(AppZeroSettingNames.UserManagement.PasswordComplexity.RequireUppercase),
                RequiredLength = await _settingManager.GetSettingValueAsync<int>(AppZeroSettingNames.UserManagement.PasswordComplexity.RequiredLength)
            };
        }
    }
}