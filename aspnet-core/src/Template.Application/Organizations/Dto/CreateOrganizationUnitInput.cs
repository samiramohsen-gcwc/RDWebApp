using System.ComponentModel.DataAnnotations;
using App.Organizations;

namespace Template.Organizations.Dto
{
    public class CreateOrganizationUnitInput
    {
        public long? ParentId { get; set; }

        [Required]
        [StringLength(OrganizationUnit.MaxDisplayNameLength)]
        public string DisplayName { get; set; }
        public string  Prefix { get; set; }
        public long? ManagerId { get; set; }
        public long? ViceManagerId { get; set; }
        public long? DepartmentId { get; set; }
    }
}