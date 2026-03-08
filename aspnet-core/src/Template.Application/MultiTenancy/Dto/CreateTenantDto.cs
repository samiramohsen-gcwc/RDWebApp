using System.ComponentModel.DataAnnotations;
using App.Authorization.Users;
using App.AutoMapper;
using App.MultiTenancy;

namespace Template.MultiTenancy.Dto
{
    [AutoMapTo(typeof(Tenant))]
    public class CreateTenantDto
    {
        [Required]
        [StringLength(AppTenantBase.MaxTenancyNameLength)]
        [RegularExpression(AppTenantBase.TenancyNameRegex)]
        public string TenancyName { get; set; }

        [Required]
        [StringLength(AppTenantBase.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(AppUserBase.MaxEmailAddressLength)]
        public string AdminEmailAddress { get; set; }

        [StringLength(AppTenantBase.MaxConnectionStringLength)]
        public string ConnectionString { get; set; }

        public bool IsActive {get; set;}
    }
}
