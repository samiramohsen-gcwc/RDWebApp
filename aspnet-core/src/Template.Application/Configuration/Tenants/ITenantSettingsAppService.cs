using System.Threading.Tasks;
using App.Application.Services;
using Template.Configuration.Tenants.Dto;

namespace Template.Configuration.Tenants
{
    public interface ITenantSettingsAppService : IApplicationService
    {
        Task<TenantSettingsEditDto> GetAllSettings();

        Task UpdateAllSettings(TenantSettingsEditDto input);

        //Task ClearLogo();

        //Task ClearCustomCss();
    }
}
