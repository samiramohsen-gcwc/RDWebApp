using System;
using App;
using App.Authorization;
using App.Dependency;
using App.UI;

namespace Template.Authorization
{
    public class AppLoginResultTypeHelper : AppServiceBase, ITransientDependency
    {
        public AppLoginResultTypeHelper()
        {
            LocalizationSourceName = TemplateConsts.LocalizationSourceName;
        }

        public Exception CreateExceptionForFailedLoginAttempt(AppLoginResultType result, string usernameOrEmailAddress, string tenancyName)
        {
            switch (result)
            {
                case AppLoginResultType.Success:
                    return new Exception("Don't call this method with a success result!");
                case AppLoginResultType.InvalidUserNameOrEmailAddress:
                case AppLoginResultType.InvalidPassword:
                    return new UserFriendlyException(L("LoginFailed"), L("InvalidUserNameOrPassword"));
                case AppLoginResultType.InvalidTenancyName:
                    return new UserFriendlyException(L("LoginFailed"), L("ThereIsNoTenantDefinedWithName{0}", tenancyName));
                case AppLoginResultType.TenantIsNotActive:
                    return new UserFriendlyException(L("LoginFailed"), L("TenantIsNotActive", tenancyName));
                case AppLoginResultType.UserIsNotActive:
                    return new UserFriendlyException(L("LoginFailed"), L("UserIsNotActiveAndCanNotLogin", usernameOrEmailAddress));
                case AppLoginResultType.UserEmailIsNotConfirmed:
                    return new UserFriendlyException(L("LoginFailed"), L("UserEmailIsNotConfirmedAndCanNotLogin"));
                case AppLoginResultType.LockedOut:
                    return new UserFriendlyException(L("LoginFailed"), L("UserLockedOutMessage"));
                default: // Can not fall to default actually. But other result types can be added in the future and we may forget to handle it
                    Logger.Warn("Unhandled login fail reason: " + result);
                    return new UserFriendlyException(L("LoginFailed"));
            }
        }

        public string CreateLocalizedMessageForFailedLoginAttempt(AppLoginResultType result, string usernameOrEmailAddress, string tenancyName)
        {
            switch (result)
            {
                case AppLoginResultType.Success:
                    throw new Exception("Don't call this method with a success result!");
                case AppLoginResultType.InvalidUserNameOrEmailAddress:
                case AppLoginResultType.InvalidPassword:
                    return L("InvalidUserNameOrPassword");
                case AppLoginResultType.InvalidTenancyName:
                    return L("ThereIsNoTenantDefinedWithName{0}", tenancyName);
                case AppLoginResultType.TenantIsNotActive:
                    return L("TenantIsNotActive", tenancyName);
                case AppLoginResultType.UserIsNotActive:
                    return L("UserIsNotActiveAndCanNotLogin", usernameOrEmailAddress);
                case AppLoginResultType.UserEmailIsNotConfirmed:
                    return L("UserEmailIsNotConfirmedAndCanNotLogin");
                default: // Can not fall to default actually. But other result types can be added in the future and we may forget to handle it
                    Logger.Warn("Unhandled login fail reason: " + result);
                    return L("LoginFailed");
            }
        }
    }
}
