using App.Organizations;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Template.Organizations.Repositories
{
    public interface IOrganizationUnitRepository
    {
        Task<List<OrganizationUnit>> OrganizationUnitsManagedByUser(long userId);
        Task<List<OrganizationUnit>> GetOrganizationUnitsWithChildren(long id);
    }
}
