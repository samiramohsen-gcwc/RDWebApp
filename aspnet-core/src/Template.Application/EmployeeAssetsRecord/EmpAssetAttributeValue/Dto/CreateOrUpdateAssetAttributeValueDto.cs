using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.EmployeeAssetsRecord.EmpAssetAttributeValue.Dto
{
    public class CreateOrUpdateAssetAttributeValueDto : EntityDto<Guid?>
    {
        public Guid AssetAttributeId { get; set; }
        public Guid AssetId { get; set; }
        public string AttributeValue { get; set; }
    }
}
