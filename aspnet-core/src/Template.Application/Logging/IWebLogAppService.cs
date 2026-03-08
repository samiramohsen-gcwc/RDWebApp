using App.Application.Services;
using Template.Dto;
using Template.Logging.Dto;

namespace Template.Logging
{
    public interface IWebLogAppService : IApplicationService
    {
        GetLatestWebLogsOutput GetLatestWebLogs();

        FileDto DownloadWebLogs();
    }
}
