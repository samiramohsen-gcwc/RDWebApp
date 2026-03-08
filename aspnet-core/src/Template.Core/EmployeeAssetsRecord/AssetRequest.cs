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
    [Table("AssetRequest")]
    public class AssetRequest : FullAuditedAggregateRoot<Guid, User>
    {
        [Required]
        public int EmployeeINum { get; set; }

        [Required]
        public Guid AssetId { get; set; }
        [ForeignKey("AssetId")]
        public virtual Asset Asset { get; set; }

        public RequestType RequestType { get; set; }

        public RequestStatus RequestStatus { get; set; }

        public DateTime RequestDate { get; set; }

        public void Update(AssetRequest src)
        {
            EmployeeINum = src.EmployeeINum;
            AssetId = src.AssetId;
            RequestType = src.RequestType;
            RequestDate = src.RequestDate;
        }
    }
}
