using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using App;
using App.Domain.Entities.Auditing;
using App.Domain.Entities;
using DocumentFormat.OpenXml.Office2010.Excel;


namespace Template.Authorization.Users
{
    [Table("AppRecentPasswords")]
    public class RecentPassword : CreationAuditedEntity<Guid>, IMayHaveTenant
    {
        public virtual int? TenantId { get; set; }

        [Required]
        public virtual long UserId { get; set; }

        [Required]
        public virtual string Password { get; set; }

        public RecentPassword()
        {
            Id = SequentialGuidGenerator.Instance.Create();
        }
    }
}
