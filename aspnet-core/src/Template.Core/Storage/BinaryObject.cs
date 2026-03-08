using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using App;
using App.Domain.Entities;

namespace Template.Storage
{
    [Table("BinaryObjects")]
    public class BinaryObject : Entity<Guid>, IMayHaveTenant
    {
        public const int BytesMaxSize = 10240;
        public virtual int? TenantId { get; set; }

        public virtual string Description { get; set; }

        [Required]
        [MaxLength(BytesMaxSize)]
        public virtual byte[] Bytes { get; set; }

        public BinaryObject()
        {
            Id = SequentialGuidGenerator.Instance.Create();
        }

        public BinaryObject(int? tenantId, byte[] bytes, string description = null)
            : this()
        {
            TenantId = tenantId;
            Bytes = bytes;
            Description = description;
        }
    }
}
