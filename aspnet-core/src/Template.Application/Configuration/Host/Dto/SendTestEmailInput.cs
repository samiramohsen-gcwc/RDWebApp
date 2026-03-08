using System.ComponentModel.DataAnnotations;
using App.Authorization.Users;

namespace Template.Configuration.Host.Dto
{
    public class SendTestEmailInput
    {
        [Required]
        [MaxLength(AppUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }
    }
}