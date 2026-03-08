namespace Template.Authorization.Raqamy
{
    public class UserInformationOutput
    {
        public UserInformation EmpInfo { get; set; }
        public long StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public object ErrorMessage { get; set; }
        public long ItemsCount { get; set; }
    }

    public class UserInformation
    {
        public long EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public long DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string Email { get; set; }
        public long empTypeID { get; set; }
        public string empTypeName { get; set; }
        public long StatusCode { get; set; }
        public string StatusName { get; set; }
        public bool IsMandated { get; set; }
        public string UserIdentityNumber { get; set; }
        public string MobileNumber { get; set; }
        public long UserTypeID { get; set; }
        public long VacationBalance { get; set; }
        public string JobName { get; set; }
        public string ImageURL { get; set; }
        public string Title { get; set; }
        public string DirectManagerName { get; set; }
        public long DirectManagerEmployeeNumber { get; set; }
        public string GeneralManagerName { get; set; }
        public long GeneralManagerEmployeeNumber { get; set; }
        public long MainDepartmentID { get; set; }
        public string MainDepartmentName { get; set; }
        public long Extension { get; set; }
        public long GenderID { get; set; }
        public long GradeID { get; set; }
        public long ClassID { get; set; }
        public string MoamalatToken { get; set; }
        public string MobileToken { get; set; }
        public string HireDate { get; set; }
        public string EducationalQualification { get; set; }
    }
}
