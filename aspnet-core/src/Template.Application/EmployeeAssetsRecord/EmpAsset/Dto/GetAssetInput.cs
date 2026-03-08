using System;
using System.Collections.Generic;
using System.Text;
using Template.Dto;

namespace Template.EmployeeAssetsRecord.EmpAsset.Dto
{
    public class GetAssetInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
