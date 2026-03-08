using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.EmployeeAssetsRecord.EmpAssetModel.Dto
{
    public class AssetModelDto : EntityDto<Guid>
    {
        public string Name { get; set; }
        public Guid AssetTypeId { get; set; }
        public string AssetTypeName { get; set; }
    }
}
