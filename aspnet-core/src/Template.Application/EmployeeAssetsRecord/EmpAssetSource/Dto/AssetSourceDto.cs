using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.EmployeeAssetsRecord.EmpAssetSource.Dto
{
    public class AssetSourceDto : EntityDto<Guid>
    {
        public string Name { get; set; }
    }
}
