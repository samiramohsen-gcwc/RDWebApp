using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Template.Authorization.Users;

namespace Template.EmployeeAssetsRecord
{
    [Table("AssetSource")]
    public class AssetSource : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public string Name { get; set; }

        public void Update(AssetSource src)
        {
            Name = src.Name;
        }
    }
}
