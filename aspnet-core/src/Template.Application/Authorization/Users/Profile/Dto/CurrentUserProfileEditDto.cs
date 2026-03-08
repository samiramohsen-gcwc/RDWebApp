using System.ComponentModel.DataAnnotations;
using App.Authorization.Users;

namespace Template.Authorization.Users.Profile.Dto
{
    public class CurrentUserProfileEditDto
    {
        public const int MaxPhoneNumberLength = 15;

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
        [StringLength(AppUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }

        [StringLength(MaxPhoneNumberLength)]
        public string PhoneNumber { get; set; }

        public virtual bool IsPhoneNumberConfirmed { get; set; }

        public string Timezone { get; set; }

        public string QrCodeSetupImageUrl { get; set; }

        public bool IsGoogleAuthenticatorEnabled { get; set; }
    }
}