using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditActivityAuditorsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditActivityAuditorForViewDto>> GetAll(GetAllInternalAuditActivityAuditorsInput input);

        Task<GetInternalAuditActivityAuditorForViewDto> GetInternalAuditActivityAuditorForView(int id);

		Task<GetInternalAuditActivityAuditorForEditOutput> GetInternalAuditActivityAuditorForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditActivityAuditorDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditActivityAuditorsToExcel(GetAllInternalAuditActivityAuditorsForExcelInput input);

		
    }
}