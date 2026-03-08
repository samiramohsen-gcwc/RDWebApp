using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.ExternalServices.HRServices.Entities
{
    public class DepartmentListResponse
    {
        public IList<DepartmentsList> DepartmentsList { get; set; }
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public object ErrorMessage { get; set; }
        public int ItemsCount { get; set; }
    }
}
