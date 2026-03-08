using System;
using System.Collections.Generic;
using System.Text;
using Template.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttribute.Dto
{
    public class GetAssetAttributeInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
