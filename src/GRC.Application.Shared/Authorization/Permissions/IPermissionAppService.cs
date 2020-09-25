using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Authorization.Permissions.Dto;

namespace GRC.Authorization.Permissions
{
    public interface IPermissionAppService : IApplicationService
    {
        ListResultDto<FlatPermissionWithLevelDto> GetAllPermissions();
    }
}
