using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Template.Authorization.Users;

namespace Template.EmployeeAssetsRecord
{
    [Table("AssetAttribute")]
    public class AssetAttribute : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public string Name { get; set; }

        public virtual ICollection<AssetAttributeValue> AssetAttributeValues { get; set; }

        public void Update(AssetAttribute src)
        {
            Name = src.Name;
        }
    }
}

