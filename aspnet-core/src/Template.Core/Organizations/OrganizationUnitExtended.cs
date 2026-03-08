using Template.Authorization.Users;
using App.Organizations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.Organizations
{
    [Table("OrganizationUnits")]
    public class OrganizationUnitExtended : OrganizationUnit
    {
        public OrganizationUnitExtended(int? tenantId, string displayName, string prefix, long? parentId = null, long? managerId = null, long? viceManagerId = null, long? departmentId = null)
        {
            TenantId = tenantId;
            DisplayName = displayName;
            Prefix = prefix;
            ParentId = parentId;
            ManagerId = managerId;
            ViceManagerId = viceManagerId;
            DepartmentId = departmentId;
        }

        public string Prefix { get; set; }

        [ForeignKey("Manager")]
        public long? ManagerId { get; set; }
        public virtual User Manager { get; set; }

        [ForeignKey("ViceManager")]
        public long? ViceManagerId { get; set; }
        public virtual User ViceManager { get; set; }
        public long? DepartmentId { get; set; }
    }
}
