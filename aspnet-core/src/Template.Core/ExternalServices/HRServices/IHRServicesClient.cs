using App.Domain.Services;
using IdentityModel;
using IdentityServer4.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Template.Authorization.Users;
using Template.Configuration;
using Template.ExternalServices.HRServices.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Template.ExternalServices.HRServices
{
    public interface IHRServicesClient : IDomainService
    {
        Task<List<DepartmentsList>> GetMainDepartments();
        Task<List<DepartmentsList>> GetAllDepartments();
        Task<List<EmployeesList>> GetDepartmentEmployees(long DepartmentId);
    }
}
