using System.Threading.Tasks;
using App.Authorization;
using App.Runtime.Session;
using Template.Configuration.Dto;

namespace Template.Configuration
{
    [AppAuthorize]
    public class ConfigurationAppService : TemplateAppServiceBase, IConfigurationAppService
    {
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AppSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
    }
}
