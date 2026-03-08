using System;

namespace Template.ExternalServices.TaskServices.Entities
{
    public class CreateOrUpdateTask
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int TenantId { get; set; }
        public long? OrganizationUnitId { get; set; }
        public string OrganizationUnitName { get; set; }
        public int? TaskTypeId { get; set; }
        public long? AssignedToId { get; set; }
        public string AssignedToName { get; set; }

        public SchedulingType? SchedulingTypeId { get; set; }
        public DailySchedulingType? DailySchedulingTypeId { get; set; }
        public int[] SchedulingDays { get; set; }
        public int[] SchedulingMonths { get; set; }
        public TimeSpan? SchedulingTime { get; set; }
        public Status? StatusId { get; set; } = Status.New;
        public Source SourceId { get; set; }
        public int Progress { get; set; }
        public bool IsDraft { get; set; }
    }
}
