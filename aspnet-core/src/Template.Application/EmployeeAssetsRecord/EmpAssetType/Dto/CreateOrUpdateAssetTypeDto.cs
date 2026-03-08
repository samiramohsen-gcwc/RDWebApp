using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.EmployeeAssetsRecord.EmpAssetType.Dto
{
    public class CreateOrUpdateAssetTypeDto : EntityDto<Guid?>
    {
        public string Name { get; set; }
    }
}
