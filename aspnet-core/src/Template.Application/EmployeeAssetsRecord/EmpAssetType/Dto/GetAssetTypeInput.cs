using System;
using System.Collections.Generic;
using System.Text;
using Template.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetType.Dto
{
    public class GetAssetTypeInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
