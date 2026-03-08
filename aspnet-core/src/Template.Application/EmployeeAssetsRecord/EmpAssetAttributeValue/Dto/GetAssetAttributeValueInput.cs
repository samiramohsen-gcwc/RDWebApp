using System;
using System.Collections.Generic;
using System.Text;
using Template.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetAttributeValue.Dto
{
    public class GetAssetAttributeValueInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
