using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Auditing.Dto;
using GRC.Dto;

namespace GRC.Auditing
{
    public interface IAuditLogAppService : IApplicationService
    {
        Task<PagedResultDto<AuditLogListDto>> GetAuditLogs(GetAuditLogsInput input);

        Task<FileDto> GetAuditLogsToExcel(GetAuditLogsInput input);

        Task<PagedResultDto<EntityChangeListDto>> GetEntityChanges(GetEntityChangeInput input);

        Task<PagedResultDto<EntityChangeListDto>> GetEntityTypeChanges(GetEntityTypeChangeInput input);

        Task<FileDto> GetEntityChangesToExcel(GetEntityChangeInput input);
        Task<object> GetAllEntityTypeChanges(string EntityId, string EntityTypeFullName);
        Task<List<EntityPropertyChangeDto>> GetEntityPropertyChanges(long entityChangeId);

    //    List<NameValueDto> GetEntityHistoryObjectTypes();
    }
}