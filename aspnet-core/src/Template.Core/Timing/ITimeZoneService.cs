using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using App.Application.Services.Dto;
using App.Configuration;

namespace Template.Timing
{
    public interface ITimeZoneService
    {
        Task<string> GetDefaultTimezoneAsync(SettingScopes scope, int? tenantId);

        TimeZoneInfo FindTimeZoneById(string timezoneId);
        
        List<NameValueDto> GetWindowsTimezones();
    }
}
