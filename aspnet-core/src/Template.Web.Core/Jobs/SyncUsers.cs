using App.Dependency;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Template.Configuration;
using Template.Organizations;
using Template.Organizations.Repositories;
using Template.ExternalServices.HRServices.Jobs;
using App.BackgroundJobs;
using Template.ExternalServices.HRServices;

namespace Template.Jobs
{
    public class SyncUsers : TemplateDomainServiceBase, ITransientDependency
    {
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly IOrganizationUnitRepository _organizationUnitRepository;
        private readonly IHRServicesConfiguration _hrServicesConfiguration;
        public SyncUsers(
            IBackgroundJobManager backgroundJobManager,
            IOrganizationUnitRepository organizationUnitRepository,
            IHRServicesConfiguration hrServicesConfiguration)
        {
            _backgroundJobManager = backgroundJobManager;
            _organizationUnitRepository = organizationUnitRepository;
            _hrServicesConfiguration = hrServicesConfiguration;
        }


        public async Task DownloadUsersFromExtrnalSource(long? departmentId)
        {
            departmentId = departmentId.HasValue ? departmentId : Convert.ToInt64(_hrServicesConfiguration.DefaultDepartmentId);
            using (var uow = UnitOfWorkManager.Begin())
            {
                using (UnitOfWorkManager.Current.SetTenantId(1))
                {
                    var ou = await _organizationUnitRepository.GetOrganizationUnitsWithChildren(departmentId.Value);
                    foreach (OrganizationUnitExtended item in ou)
                    {
                        if (item.DepartmentId.HasValue)
                        {
                            _backgroundJobManager.Enqueue<UpdateDepartmentEmployees, long>(item.DepartmentId.Value);
                        }
                    }
                    await uow.CompleteAsync();
                }
            }
        }
    }
}
