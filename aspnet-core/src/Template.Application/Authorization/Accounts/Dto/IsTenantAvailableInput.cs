using System.ComponentModel.DataAnnotations;
using App.MultiTenancy;

namespace Template.Authorization.Accounts.Dto
{
    public class IsTenantAvailableInput
    {
        [Required]
        [StringLength(AppTenantBase.MaxTenancyNameLength)]
        public string TenancyName { get; set; }
    }
}
