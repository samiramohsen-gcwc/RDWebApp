using App.Application.Services.Dto;
using App.AutoMapper;
using App.Organizations;
using Template.Organizations;

namespace Template.Organizations.Dto
{
    public class OrganizationUnitDto : AuditedEntityDto<long>
    {
        public long? ParentId { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string Prefix { get; set; }
        public int MemberCount { get; set; }
        public int RoleCount { get; set; }
        public long? ManagerId { get; set; }
        public long? ViceManagerId { get; set; }
    }
}