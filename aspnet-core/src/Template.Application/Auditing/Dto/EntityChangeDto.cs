using System;
using App.Application.Services.Dto;
using App.Events.Bus.Entities;

namespace Template.Auditing.Dto
{
    public class EntityChangeDto:EntityDto<long>
    {
        public DateTime ChangeTime { get; set; }

        public EntityChangeType ChangeType { get; set; }

        public long EntityChangeSetId { get; set; }
        
        public string EntityId { get; set; }

        public string EntityTypeFullName { get; set; }

        public int? TenantId { get; set; }

        public object EntityEntry { get; set; }
    }
}