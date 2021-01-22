using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IExternalIssueImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetExternalIssueImpactForViewDto>> GetAll(GetAllExternalIssueImpactsInput input);

        Task<GetExternalIssueImpactForViewDto> GetExternalIssueImpactForView(int id);

		Task<GetExternalIssueImpactForEditOutput> GetExternalIssueImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditExternalIssueImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetExternalIssueImpactsToExcel(GetAllExternalIssueImpactsForExcelInput input);

		
    }
}