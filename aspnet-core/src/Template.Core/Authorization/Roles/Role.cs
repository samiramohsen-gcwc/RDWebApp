using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using App.Authorization.Roles;
using Template.Authorization.Users;


namespace Template.Authorization.Roles
{
    public class Role : AppRole<User>
    {
        public const int MaxDescriptionLength = 5000;

        public Role()
        {
        }

        public Role(int? tenantId, string displayName)
            : base(tenantId, displayName)
        {
        }

        public Role(int? tenantId, string name, string displayName)
            : base(tenantId, name, displayName)
        {
        }

        [StringLength(MaxDescriptionLength)]
        public string Description {get; set;}

    }
}
