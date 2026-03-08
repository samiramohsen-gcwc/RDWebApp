using App.Domain.Entities.Auditing;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Template.Authorization.Users;

namespace Template.EmployeeAssetsRecord
{
    [Table("Asset")]
    public class Asset : FullAuditedAggregateRoot<Guid, User>
    {
        public string SerialNumber { get; set; }

        public DateTime PurchaseDate { get; set; }

        public DateTime WarrantyExpiryDate { get; set; }

        public AssetStatus Status { get; set; }

        [Required]
        public Guid SourceId { get; set; }
        [ForeignKey("SourceId")]
        public virtual AssetSource AssetSource { get; set; }

        [Required]
        public Guid ModelId { get; set; }
        [ForeignKey("ModelId")]
        public virtual AssetModel AssetModel { get; set; }

        public virtual ICollection<AssetAttributeValue> AssetAttributeValues { get; set; }

        public void Update(Asset src)
        {
            SerialNumber = src.SerialNumber;
            SourceId = src.SourceId;
            ModelId = src.ModelId;
            PurchaseDate = src.PurchaseDate;
            WarrantyExpiryDate = src.WarrantyExpiryDate;
        }
    }
}
