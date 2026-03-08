using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.EmployeeAssetsRecord.EmpAsset.Dto
{
    public class AssetDto : EntityDto<Guid>
    {
        public string SerialNumber { get; set; }

        public DateTime PurchaseDate { get; set; }

        public DateTime WarrantyExpiryDate { get; set; }

        public AssetStatus Status { get; set; }
        public string StatusName { get; set; }
        public Guid SourceId { get; set; }
        public string SourceName { get; set; }

        public Guid ModelId { get; set; }
        public string ModelName { get; set; }
    }
}
