namespace Template.ExternalServices.HRServices.Entities
{
    public class DepartmentsList
    {
        public long? DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public long? ParentID { get; set; }
        public string ParentName { get; set; }
        public string MangerName { get; set; }
        public long? MangerEmployeeNumber { get; set; }
    }
}
