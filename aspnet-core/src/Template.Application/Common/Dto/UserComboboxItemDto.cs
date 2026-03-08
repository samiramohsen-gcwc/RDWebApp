using App.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.Authorization.Users.Dto
{
    public class UserComboboxItemDto : ComboboxItemDto
    {
        public string EmailAddress { get; set; }
        public long? OrganizationUnitId { get; set; }
        public UserComboboxItemDto(string value, string displayText, long? organizationUnitId) : base(value, displayText)
        {            
            OrganizationUnitId = organizationUnitId;
        }
    }
}
