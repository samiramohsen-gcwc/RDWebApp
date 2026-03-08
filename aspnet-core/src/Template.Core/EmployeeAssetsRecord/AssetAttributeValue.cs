using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Template.Authorization.Users;

namespace Template.EmployeeAssetsRecord
{
    [Table("AssetAttributeValue")]
    public class AssetAttributeValue : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public Guid AssetId { get; set; }
        [ForeignKey("AssetId")]
        public virtual Asset Asset { get; set; }

        [Required]
        public Guid AttributeId { get; set; }
        [ForeignKey("AttributeId")]
        public virtual AssetAttribute AssetAttribute { get; set; }

        [Required]
        public string AttributeValue {  get; set; }

        public void Update(AssetAttributeValue src)
        {
            AssetId = src.AssetId;
            AttributeId = src.AttributeId;
            AttributeValue = src.AttributeValue;
        }
    }
}
