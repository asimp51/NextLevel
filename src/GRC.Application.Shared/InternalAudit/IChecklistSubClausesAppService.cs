using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IChecklistSubClausesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetChecklistSubClauseForViewDto>> GetAll(GetAllChecklistSubClausesInput input);

        Task<GetChecklistSubClauseForViewDto> GetChecklistSubClauseForView(int id);

		Task<GetChecklistSubClauseForEditOutput> GetChecklistSubClauseForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditChecklistSubClauseDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetChecklistSubClausesToExcel(GetAllChecklistSubClausesForExcelInput input);

		
    }
}