using App.Authorization.Users;
using App.Dependency;
using Newtonsoft.Json;
using Template.Authorization.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Template.Configuration;
using App.Domain.Repositories;
using Template.Organizations;
using Microsoft.EntityFrameworkCore;
using Template.Authorization.Roles;
using Template.Organizations.Dto;
using App.UI;
using Template.ExternalServices.HRServices.Entities;
using Template.ExternalServices.HRServices;
using Template.Sessions;
using App.Runtime.Session;
using App.Auditing;

namespace Template.Jobs
{
    public class SyncOrganizationUnits : TemplateDomainServiceBase, ITransientDependency
    {
        public IAppSession AppSession { get; set; }
        private readonly IHRServicesClient _hrServicesClient;
        private readonly IOrganizationUnitAppService _organizationUnitAppService;
        private readonly IRepository<OrganizationUnitExtended, long> _organizationUnitRepository;
        public SyncOrganizationUnits(
            IHRServicesClient hrServicesClient,
            IOrganizationUnitAppService organizationUnitAppService,
            IRepository<OrganizationUnitExtended, long> organizationUnitRepository)
        {
            _hrServicesClient = hrServicesClient;
            _organizationUnitAppService = organizationUnitAppService;
            _organizationUnitRepository = organizationUnitRepository;
            AppSession = NullAppSession.Instance;
        }

        [Audited]
        public async Task DownloadOrganizationUnitsFromExtrnalSource()
        {
            using (var uow = UnitOfWorkManager.Begin())
            {
                using (UnitOfWorkManager.Current.SetTenantId(1))
                {
                    var mainResult = await _hrServicesClient.GetMainDepartments();
                    var allResult = await _hrServicesClient.GetAllDepartments();

                    Logger.Info($"sync hr ou: main departments response with count: {mainResult.Count}");
                    Logger.Info($"sync hr ou: all departments response with count: {allResult.Count}");

                    var mainResultIds = mainResult.Select(u => u.DepartmentID).ToArray();
                    allResult = allResult.Where(u => !mainResultIds.Contains(u.DepartmentID)).ToList();

                    if (mainResult.Count <= 0 || allResult.Count <= 0)
                    {
                        return;
                    }
                    foreach (var item in mainResult.OrderBy(u => u.DepartmentID))
                    {
                        Logger.Info($"sync hr ou: try to add or update department {item.DepartmentID}: {item.DepartmentName}");
                        try
                        {
                            AppSession.Use(1, 2);
                            var isExist = await _organizationUnitRepository.GetAll().AnyAsync(u => u.DepartmentId == item.DepartmentID);
                            if (!isExist)
                            {
                                var ou = await _organizationUnitAppService.CreateOrganizationUnit(new CreateOrganizationUnitInput()
                                {
                                    DisplayName = item.DepartmentName,
                                    DepartmentId = item.DepartmentID
                                });
                                Logger.Info($"sync hr ou: department {item.DepartmentName} added successfully");
                                await GetChildrenUnitsFromExtrnalSource(ou.Id, allResult);
                            }
                            else
                            {
                                var ou = await _organizationUnitRepository.GetAll().FirstOrDefaultAsync(u => u.DepartmentId == item.DepartmentID);
                                if (ou.DisplayName != item.DepartmentName)
                                {
                                    await _organizationUnitAppService.UpdateOrganizationUnit(new UpdateOrganizationUnitInput()
                                    {
                                        Id = ou.Id,
                                        DisplayName = item.DepartmentName,
                                        ManagerId = ou.ManagerId,
                                        ViceManagerId = ou.ViceManagerId,
                                    });
                                }
                                ou.ParentId = null;
                                Logger.Info($"sync hr ou: department {item.DepartmentName} updated successfully");
                                await GetChildrenUnitsFromExtrnalSource(ou.Id, allResult);
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error(ex.Message);
                        }
                    }
                    await CurrentUnitOfWork.SaveChangesAsync();
                    await uow.CompleteAsync();
                }
            }
        }
        private async Task GetChildrenUnitsFromExtrnalSource(long id, List<DepartmentsList> departmentsList)
        {
            Logger.Info($"sync hr ou: start sync children for departmentId: ${id}");
            var mainOu = await _organizationUnitRepository.GetAsync(id);
            foreach (var item in departmentsList.OrderBy(u => u.DepartmentID).Where(u => u.ParentID == mainOu.DepartmentId))
            {
                var departmentName = item.DepartmentName.Trim();

                var isExist = await _organizationUnitRepository.GetAll().AnyAsync(u => u.DepartmentId == item.DepartmentID);
                if (!isExist)
                {
                    try
                    {

                        var ou = await _organizationUnitAppService.CreateOrganizationUnit(new CreateOrganizationUnitInput()
                        {
                            DisplayName = departmentName,
                            DepartmentId = item.DepartmentID,
                            ParentId = id
                        });
                        await GetChildrenUnitsFromExtrnalSource(ou.Id, departmentsList);
                    }
                    catch (Exception ex)
                    {
                        throw new UserFriendlyException(ex.Message);
                    }
                }
                else
                {
                    try
                    {
                        var ou = await _organizationUnitRepository.GetAll().FirstOrDefaultAsync(u => u.DepartmentId == item.DepartmentID);
                        if (ou.DisplayName != departmentName)
                        {
                            await _organizationUnitAppService.UpdateOrganizationUnit(new UpdateOrganizationUnitInput()
                            {
                                Id = ou.Id,
                                DisplayName = departmentName,
                                ManagerId = ou.ManagerId,
                                ViceManagerId = ou.ViceManagerId,
                            });
                        }
                        if (ou.ParentId.HasValue && ou.ParentId != id)
                        {
                            await _organizationUnitAppService.MoveOrganizationUnit(new MoveOrganizationUnitInput()
                            {
                                Id = ou.Id,
                                NewParentId = id,
                            });
                        }
                        await GetChildrenUnitsFromExtrnalSource(ou.Id, departmentsList);

                    }
                    catch (Exception ex)
                    {
                        throw new UserFriendlyException(ex.Message);
                    }
                }
            }
        }
    }
}
