using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Telerik.Reporting;
using Template.Authorization.Users;

namespace Template.EmployeeAssetsRecord
{
    [Table("AssetModel")]
    public class AssetModel : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public string Name { get; set; }

        public Guid? AssetTyepId { get; set; }
        [ForeignKey("AssetTyepId")]
        public virtual AssetType AssetType { get; set; }

        public void Update(AssetModel src)
        {
            Name = src.Name;
            AssetTyepId = src.AssetTyepId;
        }
    }
}
