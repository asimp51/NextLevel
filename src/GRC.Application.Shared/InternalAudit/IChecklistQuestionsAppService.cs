using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IChecklistQuestionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetChecklistQuestionForViewDto>> GetAll(GetAllChecklistQuestionsInput input);

        Task<GetChecklistQuestionForViewDto> GetChecklistQuestionForView(int id);

		Task<GetChecklistQuestionForEditOutput> GetChecklistQuestionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditChecklistQuestionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetChecklistQuestionsToExcel(GetAllChecklistQuestionsForExcelInput input);

		
    }
}