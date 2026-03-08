using App.MultiTenancy;
using Template.Authorization.Users;

namespace Template.MultiTenancy
{
    public class Tenant : AppTenant<User>
    {
        public Tenant()
        {            
        }

        public Tenant(string tenancyName, string name)
            : base(tenancyName, name)
        {
        }
    }
}
