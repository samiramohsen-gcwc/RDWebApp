using System;
using System.Threading.Tasks;
using App.Application.Services;
using Template.Authorization.Users.Dto;
using Template.Authorization.Users.Profile.Dto;

namespace Template.Authorization.Users.Profile
{
    public interface IProfileAppService : IApplicationService
    {
        Task<CurrentUserProfileEditDto> GetCurrentUserProfileForEdit();
        Task UpdateCurrentUserProfile(CurrentUserProfileEditDto input);
        Task ChangePassword(ChangePasswordInput input);
        Task UpdateProfilePicture(UpdateProfilePictureInput input);
        Task<GetSignatureOutput> GetSignature();
        Task UpdateSignature(UpdateSignatureInput input);
        Task<GetPasswordComplexitySettingOutput> GetPasswordComplexitySetting();
        Task<GetProfilePictureOutput> GetProfilePicture();
        Task<GetProfilePictureOutput> GetProfilePictureByUser(long userId);
        Task<GetProfilePictureOutput> GetProfilePictureByUserName(string username);
        Task ChangeLanguage(ChangeUserLanguageDto input);
        Task SendVerificationSms(SendVerificationSmsInputDto input);
        Task VerifySmsCode(VerifySmsCodeInputDto input);
    }
}
