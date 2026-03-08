using App.Auditing;
using App.Authorization;
using App.Authorization.Users;
using App.EntityHistory;
using App.Notifications;
using App.Organizations;
using AutoMapper;
using Template.Auditing.Dto;
using Template.Authorization.Permissions.Dto;
using Template.Authorization.Roles;
using Template.Authorization.Roles.Dto;
using Template.Authorization.Users;
using Template.Authorization.Users.Dto;
using Template.Authorization.Users.Importing.Dto;
using Template.Authorization.Users.Profile.Dto;
using Template.Notifications.Dto;
using Template.Organizations;
using Template.Organizations.Dto;

using Template.Sessions.Dto;


namespace Template
{
    internal static class CustomDtoMapper
    {
        public static void CreateMappings(IMapperConfigurationExpression configuration)
        {

            // Users
            configuration.CreateMap<User, OrganizationUnitUserListDto>();
            configuration.CreateMap<Role, OrganizationUnitRoleListDto>();
            configuration.CreateMap<User, UserInfoDto>();
            //OrganizationUnit
            configuration.CreateMap<OrganizationUnit, OrganizationUnitDto>();
            configuration.CreateMap<OrganizationUnitExtended, OrganizationUnitDto>();
            //AuditLog
            configuration.CreateMap<AuditLog, AuditLogListDto>();
            configuration.CreateMap<EntityChange, EntityChangeListDto>();
            configuration.CreateMap<EntityPropertyChange, EntityPropertyChangeDto>();

            configuration.CreateMap<NotificationDefinition, NotificationSubscriptionWithDisplayNameDto>();

            //User
            configuration.CreateMap<User, UserEditDto>()
                .ForMember(dto => dto.Password, options => options.Ignore())
                .ReverseMap()
                .ForMember(user => user.Password, options => options.Ignore());
            configuration.CreateMap<User, UserLoginInfoDto>();
            configuration.CreateMap<User, UserListDto>();
            //configuration.CreateMap<User, ChatUserDto>();
            configuration.CreateMap<User, OrganizationUnitUserListDto>();
            configuration.CreateMap<Role, OrganizationUnitRoleListDto>();
            configuration.CreateMap<CurrentUserProfileEditDto, User>().ReverseMap();
            configuration.CreateMap<UserLoginAttemptDto, UserLoginAttempt>().ReverseMap();
            configuration.CreateMap<ImportUserDto, User>();

            //Role
            configuration.CreateMap<RoleEditDto, Role>().ReverseMap();
            configuration.CreateMap<Role, RoleListDto>();
            configuration.CreateMap<UserRole, UserListRoleDto>();

            //Permission
            configuration.CreateMap<Permission, FlatPermissionDto>();
            configuration.CreateMap<Permission, FlatPermissionWithLevelDto>();
        }
    }
}
