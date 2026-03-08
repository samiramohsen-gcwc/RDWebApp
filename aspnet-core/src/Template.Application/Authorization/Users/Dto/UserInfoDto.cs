using App.Application.Services.Dto;

namespace Template.Authorization.Users.Dto
{
    public class UserInfoDto : EntityDto<long>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string UserName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public long[] OrganizationUnits { get; set; }
        public long? ManagerId { get; set; }
        public string ManagerName { get; set; }
        public string OrganizationUnitName { get; set; }
    }
}