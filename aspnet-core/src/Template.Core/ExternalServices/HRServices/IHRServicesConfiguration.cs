using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.ExternalServices.HRServices
{
    public interface IHRServicesConfiguration
    {
        string BaseUrl { get; }
        string UserName { get; }
        string Password { get; }
        string DefaultDepartmentId { get; }
        string GetMainDepartments { get; }
        string GetAllDepartments { get; }
        string GetDepartmentEmployees { get; }
    }
}
