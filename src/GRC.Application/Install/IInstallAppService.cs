using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.Install.Dto;

namespace GRC.Install
{
    public interface IInstallAppService : IApplicationService
    {
        Task Setup(InstallDto input);

        AppSettingsJsonDto GetAppSettingsJson();

        CheckDatabaseOutput CheckDatabase();
    }
}