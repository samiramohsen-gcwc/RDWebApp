using System.ComponentModel.DataAnnotations;
using App.Auditing;
using App.Authorization.Users;

namespace Template.Models.TokenAuth
{
    public class AuthenticateModel
    {
        [Required]
        [MaxLength(AppUserBase.MaxEmailAddressLength)]
        public string UserNameOrEmailAddress { get; set; }

        [Required]
        [MaxLength(AppUserBase.MaxPlainPasswordLength)]
        [DisableAuditing]
        public string Password { get; set; }

        public string TwoFactorVerificationCode { get; set; }

        public bool RememberClient { get; set; }

        public string TwoFactorRememberClientToken { get; set; }

        public bool? SingleSignIn { get; set; }

        public string ReturnUrl { get; set; }

        [DisableAuditing]
        public string CaptchaResponse { get; set; }
    }

    public class RaqamyAuthenticateModel
    {
        public string s { get; set; }
        public string i { get; set; }
        public string ReturnUrl { get; set; }
    }

}
