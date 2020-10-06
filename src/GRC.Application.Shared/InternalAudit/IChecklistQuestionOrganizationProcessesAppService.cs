using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IChecklistQuestionOrganizationProcessesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetChecklistQuestionOrganizationProcessForViewDto>> GetAll(GetAllChecklistQuestionOrganizationProcessesInput input);

        Task<GetChecklistQuestionOrganizationProcessForViewDto> GetChecklistQuestionOrganizationProcessForView(int id);

		Task<GetChecklistQuestionOrganizationProcessForEditOutput> GetChecklistQuestionOrganizationProcessForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditChecklistQuestionOrganizationProcessDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetChecklistQuestionOrganizationProcessesToExcel(GetAllChecklistQuestionOrganizationProcessesForExcelInput input);

		
    }
}