using App.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Template.Authorization.Users;

namespace Template.EmployeeAssetsRecord
{
    public  class AssetAssignment : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public int EmployeeINum { get; set; }
        
        [Required]
        public Guid AssetId { get; set; }
        [ForeignKey("AssetId")]
        public virtual Asset Asset { get; set; }

        public DateTime AssignmentDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public void Update(AssetAssignment src)
        {
            AssetId = src.AssetId;
            EmployeeINum = src.EmployeeINum;
            AssignmentDate = src.AssignmentDate;
            ReturnDate = src.ReturnDate;
        }
    }
}
