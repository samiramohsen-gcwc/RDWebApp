using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using App.Auditing;
using App.Authorization.Users;
using App.Extensions;
using Template.Validation;

namespace Template.Authorization.Accounts.Dto
{
    public class RegisterInput : IValidatableObject
    {
        [Required]
        [StringLength(AppUserBase.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(AppUserBase.MaxSurnameLength)]
        public string Surname { get; set; }

        [Required]
        [StringLength(AppUserBase.MaxUserNameLength)]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(AppUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }

        [Required]
        [StringLength(AppUserBase.MaxPlainPasswordLength)]
        [DisableAuditing]
        public string Password { get; set; }

        [DisableAuditing]
        public string CaptchaResponse { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!UserName.IsNullOrEmpty())
            {
                if (!UserName.Equals(EmailAddress) && ValidationHelper.IsEmail(UserName))
                {
                    yield return new ValidationResult("Username cannot be an email address unless it's the same as your email address!");
                }
            }
        }
    }
}
