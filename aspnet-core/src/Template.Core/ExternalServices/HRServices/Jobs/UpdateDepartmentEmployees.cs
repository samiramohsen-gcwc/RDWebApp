using App.Authorization.Users;
using App.BackgroundJobs;
using App.Dependency;
using App.Domain.Repositories;
using App.Notifications;
using App.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Template.Authorization.Users;
using Template.Organizations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using App.IdentityFramework;
using Template.Authorization.Roles;
using Microsoft.EntityFrameworkCore;
using Template.ExternalServices.HRServices.Entities;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Template.ExternalServices.HRServices.Jobs
{
    public class UpdateDepartmentEmployees : AsyncBackgroundJob<long>, ITransientDependency
    {
        private IAppSession AppSession { get; set; }
        private readonly IConfigurationRoot _appConfiguration;

        private readonly UserManager _userManager;
        private readonly RoleManager _roleManager;
        private readonly IRepository<OrganizationUnitExtended, long> _organizationUnitRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly INotificationSubscriptionManager _notificationSubscriptionManager;

        private readonly HttpClient _client;
        private readonly IHRServicesConfiguration _hrServicesConfiguration;
        public UpdateDepartmentEmployees(
            HttpClient client,
            UserManager userManager,
            RoleManager roleManager,
            IRepository<OrganizationUnitExtended, long> organizationUnitRepository,
            IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository,
            INotificationSubscriptionManager notificationSubscriptionManager,
            IHRServicesConfiguration hrServicesConfiguration)
        {
            AppSession = NullAppSession.Instance;

            _userManager = userManager;
            _roleManager = roleManager;
            _organizationUnitRepository = organizationUnitRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _notificationSubscriptionManager = notificationSubscriptionManager;

            _client = client;
            _hrServicesConfiguration = hrServicesConfiguration;

            _client.BaseAddress = new Uri(_hrServicesConfiguration.BaseUrl);
            _client.DefaultRequestHeaders.Add("Accept", "application/json");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                 Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_hrServicesConfiguration.UserName}:{_hrServicesConfiguration.Password}")));
        }
        public override async Task ExecuteAsync(long departmentId)
        {
            using (var uow = UnitOfWorkManager.Begin())
            {
                using (UnitOfWorkManager.Current.SetTenantId(1))
                {
                    AppSession.Use(1, 2);

                    var organizationsUnit = await _organizationUnitRepository
                        .FirstOrDefaultAsync(u => u.DepartmentId == departmentId && u.IsDeleted != true);
                    if (organizationsUnit != null)
                    {
                        var employees = await GetEmployeesList(departmentId);
                        Logger.Info($"sync hr users: for department: {organizationsUnit.DisplayName}");

                        if (employees != null && employees.Count > 0)
                        {
                            Logger.Info($"sync hr users: total users to sync: {employees.Count}");

                            await DeleteAllMembers(organizationsUnit.Id);
                            var defaultRole = _roleManager.Roles.FirstOrDefault(u => u.IsDefault);
                            foreach (var employee in employees)
                            {
                                var firstName = employee.EmployeeName.Split(' ').FirstOrDefault();
                                var surName = employee.EmployeeName.Replace(firstName, "");

                                var user = await _userManager.FindByNameOrEmailAsync(employee.Email);
                                if (user != null)
                                {
                                    await RemoveUserFromOrganizationsUnit(user.Id);

                                    if (!user.IsActive)
                                        user.IsActive = true;
                                    if (user.Name != firstName)
                                        user.Name = firstName;
                                    if (user.Surname != surName)
                                        user.Surname = surName;

                                    await _userOrganizationUnitRepository
                                            .InsertAsync(new UserOrganizationUnit { UserId = user.Id, OrganizationUnitId = organizationsUnit.Id });
                                }
                                else
                                {
                                    user = new User();
                                    user.Name = firstName;
                                    user.Surname = surName;
                                    user.UserName = employee.Email;
                                    user.EmailAddress = $"{employee.Email}@eamana.gov.sa";
                                    user.Password = new PasswordHasher<User>(new OptionsWrapper<PasswordHasherOptions>(new PasswordHasherOptions())).HashPassword(user, "123qwe");
                                    user.AuthenticationSource = "LDAP";
                                    user.IsEmailConfirmed = true;
                                    user.ShouldChangePasswordOnNextLogin = false;
                                    user.IsActive = true;

                                    CheckErrors(await _userManager.CreateAsync(user));
                                    await CurrentUnitOfWork.SaveChangesAsync();

                                    await _userManager.AddToOrganizationUnitAsync(user.Id, organizationsUnit.Id);
                                    await _userManager.AddToRoleAsync(user, defaultRole.Name);
                                    await _notificationSubscriptionManager.SubscribeToAllAvailableNotificationsAsync(user.ToUserIdentifier());
                                }
                            }
                        }
                    }
                    await uow.CompleteAsync();
                }
            }
        }

        private async Task<List<EmployeesList>> GetEmployeesList(long departmentId)
        {
            var urlBuilder = new StringBuilder();
            urlBuilder.Append(_hrServicesConfiguration.BaseUrl != null
                ? _hrServicesConfiguration.BaseUrl.TrimEnd('/')
                : "");
            urlBuilder.Append(_hrServicesConfiguration.GetDepartmentEmployees);
            urlBuilder.Append($"/{departmentId}");

            var response = await _client.GetAsync(urlBuilder.ToString());
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var responseDeserialized = JsonConvert.DeserializeObject<UserListResponse>(content);

                if (responseDeserialized.EmployeesList != null)
                    return responseDeserialized.EmployeesList.Where(u => !string.IsNullOrEmpty(u.Email)).ToList();
                else
                    return null;
            }
            else
            {
                return null;
            }

        }
        private async Task DeleteAllMembers(long organizationsUnitId)
        {
            try
            {
                await _userOrganizationUnitRepository
                    .HardDeleteAsync(u => u.OrganizationUnitId == organizationsUnitId);
                await CurrentUnitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Logger.Error($"deleting ou users failed for ou: {organizationsUnitId}");
            }
        }
        private async Task RemoveUserFromOrganizationsUnit(long userId)
        {
            try
            {
                await _userOrganizationUnitRepository
                 .HardDeleteAsync(u => u.UserId == userId);
                await CurrentUnitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Logger.Error($"removing user from organization units failed for userId: {userId}");
            }
        }
        protected virtual void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
