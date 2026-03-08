using App.Data;
using App.EntityFrameworkCore;
using App.Organizations;
using Template.Organizations.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Template.EntityFrameworkCore.Repositories
{
    public class OrganizationUnitRepository : TemplateRepositoryBase<OrganizationUnit, long>, IOrganizationUnitRepository
    {
        private DbContext Context { get { return GetContext(); } }
        public OrganizationUnitRepository(IDbContextProvider<TemplateDbContext> dbContextProvider) 
            : base(dbContextProvider)
        {
        }
        public async Task<List<OrganizationUnit>> OrganizationUnitsManagedByUser(long userId)
        {
            var organizationUnits = Context.Set<OrganizationUnit>();
            var query = string.Format(@";WITH CTE_ORG AS (SELECT ou1.*
                                                         FROM OrganizationUnits ou1
                                                         WHERE ou1.ManagerId = '{0}'
                                                            OR ou1.ViceManagerId = '{0}'
                                                         UNION ALL
                                                         SELECT ou2.*
                                                         FROM OrganizationUnits ou2
                                                                  INNER JOIN CTE_ORG o
                                                                             ON o.id = ou2.ParentId)
                                        SELECT *
                                        FROM CTE_ORG
                                        WHERE IsDeleted <> 1", userId);
            return await organizationUnits.FromSqlRaw(query)
                .IgnoreAutoIncludes()
                .IgnoreQueryFilters()
                .ToListAsync();

        }
        public async Task<List<OrganizationUnit>> GetOrganizationUnitsWithChildren(long id)
        {
            var organizationUnits = GetContext().Set<OrganizationUnit>();
            var query = string.Format(@";WITH CTE_ORG AS (SELECT ou1.*
                                             FROM OrganizationUnits ou1
                                             WHERE ou1.DepartmentId = '{0}'
                                             UNION ALL
                                             SELECT ou2.*
                                             FROM OrganizationUnits ou2
                                                      INNER JOIN CTE_ORG o
                                                                 ON o.id = ou2.ParentId)
                            SELECT * FROM CTE_ORG WHERE DepartmentId IS NOT NULL AND IsDeleted <> 1", id);
            var result = await organizationUnits
                .FromSqlRaw(query)
                .IgnoreAutoIncludes()
                .IgnoreQueryFilters().ToListAsync();

            return result;

        }
    }
}
