using System.ComponentModel.DataAnnotations;
using App.Application.Services.Dto;
using App.AutoMapper;
using App.MultiTenancy;

namespace Template.MultiTenancy.Dto
{
    [AutoMapFrom(typeof(Tenant))]
    public class TenantDto : EntityDto
    {
        [Required]
        [StringLength(AppTenantBase.MaxTenancyNameLength)]
        [RegularExpression(AppTenantBase.TenancyNameRegex)]
        public string TenancyName { get; set; }

        [Required]
        [StringLength(AppTenantBase.MaxNameLength)]
        public string Name { get; set; }        
        
        public bool IsActive {get; set;}
    }
}
