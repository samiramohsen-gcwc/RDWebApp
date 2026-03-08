using System;
using System.Collections.Generic;
using System.Text;
using Template.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetSource.Dto
{
    public class GetAssetSourceInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
