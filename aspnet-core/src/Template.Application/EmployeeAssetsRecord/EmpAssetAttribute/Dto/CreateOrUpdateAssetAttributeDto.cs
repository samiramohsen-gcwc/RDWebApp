using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.EmployeeAssetsRecord.EmpAssetAttribute.Dto
{
    public class CreateOrUpdateAssetAttributeDto : EntityDto<Guid?>
    {
        public string Name { get; set; }
    }
}
