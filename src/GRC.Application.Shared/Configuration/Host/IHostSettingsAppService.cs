using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.Configuration.Host.Dto;

namespace GRC.Configuration.Host
{
    public interface IHostSettingsAppService : IApplicationService
    {
        Task<HostSettingsEditDto> GetAllSettings();

        Task UpdateAllSettings(HostSettingsEditDto input);

        Task SendTestEmail(SendTestEmailInput input);
    }
}
