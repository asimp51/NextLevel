using Abp.Application.Services;
using GRC.Dto;
using GRC.Logging.Dto;

namespace GRC.Logging
{
    public interface IWebLogAppService : IApplicationService
    {
        GetLatestWebLogsOutput GetLatestWebLogs();

        FileDto DownloadWebLogs();
    }
}
