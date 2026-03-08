using System.ComponentModel.DataAnnotations;
using App.Auditing;
using App.Authorization.Users;
using App.Domain.Entities;

namespace Template.Authorization.Users.Dto
{
    //Mapped to/from User in CustomDtoMapper
    public class UserEditDto : IPassivable
    {
        /// <summary>
        /// Set null to create a new user. Set user's Id to update a user
        /// </summary>
        public const int MaxPhoneNumberLength = 15;
        public long? Id { get; set; }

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

        [StringLength(MaxPhoneNumberLength)]
        public string PhoneNumber { get; set; }

        // Not used "Required" attribute since empty value is used to 'not change password'
        [StringLength(AppUserBase.MaxPlainPasswordLength)]
        [DisableAuditing]
        public string Password { get; set; }

        public bool IsActive { get; set; }

        public bool ShouldChangePasswordOnNextLogin { get; set; }

        public virtual bool IsTwoFactorEnabled { get; set; }

        public virtual bool IsLockoutEnabled { get; set; }

    }
}