using System.ComponentModel.DataAnnotations;
using App.Authorization.Users;

namespace Template.Authorization.Accounts.Dto
{
    public class SendPasswordResetCodeInput
    {
        [Required]
        [MaxLength(AppUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }
    }
}