using System;

namespace Template.ExternalServices.TaskServices.Entities
{
    public class TaskInfoOutput
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int TenantId { get; set; }
        public string OrganizationUnit { get; set; }
        public int TaskTypeId { get; set; }
        public string AssignedTo { get; set; }
        public Status? StatusId { get; set; }
        public Source SourceId { get; set; }
        public int Progress { get; set; }
        public string AssignedToFullName { get; set; }
    }
}
