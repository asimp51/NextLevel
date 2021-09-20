using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.Dto;


namespace GRC.QMS.InternalAudit.Question
{
    public interface IAuditQuestionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAuditQuestionForViewDto>> GetAll(GetAllAuditQuestionsInput input);

        Task<GetAuditQuestionForViewDto> GetAuditQuestionForView(int id);

		Task<GetAuditQuestionForEditOutput> GetAuditQuestionForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditAuditQuestionDto input);

		Task Delete(EntityDto input);

		
    }
}