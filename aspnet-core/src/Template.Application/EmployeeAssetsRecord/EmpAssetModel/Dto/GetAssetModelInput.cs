using System;
using System.Collections.Generic;
using System.Text;
using Template.Dto;

namespace Template.EmployeeAssetsRecord.EmpAssetModel.Dto
{
    public class GetAssetModelInput : PagedAndSortedInputDto
    {
        public string Filter { get; set; }
    }
}
