using System.Collections.Generic;

namespace Template.ExternalServices.HRServices.Entities
{
    public class UserListResponse
    {
        public IList<EmployeesList> EmployeesList { get; set; }
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public object ErrorMessage { get; set; }
        public int ItemsCount { get; set; }
    }
}
