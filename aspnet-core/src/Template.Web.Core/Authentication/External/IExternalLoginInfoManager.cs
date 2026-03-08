using System.Collections.Generic;
using System.Security.Claims;
using App.Dependency;
using Template.Authentication.External;
using Microsoft.AspNetCore.Identity;

namespace Template.Web.Authentication.External
{
    public interface IExternalLoginInfoManager : ITransientDependency
    {
        string GetUserNameFromClaims(List<Claim> claims);

        string GetUserNameFromExternalAuthUserInfo(ExternalAuthUserInfo userInfo);

        (string name, string surname) GetNameAndSurnameFromClaims(List<Claim> claims, IdentityOptions identityOptions);
    }
}
