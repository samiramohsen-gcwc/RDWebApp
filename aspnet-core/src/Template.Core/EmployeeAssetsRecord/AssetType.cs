using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Template.Authorization.Users;

namespace Template.EmployeeAssetsRecord
{
    [Table("AssetType")]
    public class AssetType : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public string Name { get; set; }

        public virtual ICollection<AssetModel> AssetModels { get; set; }

        public void Update(AssetType src)
        {
            Name = src.Name;
        }
    }
}
