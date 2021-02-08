using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IExternalIssueNegativeImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetExternalIssueNegativeImpactForViewDto>> GetAll(GetAllExternalIssueNegativeImpactsInput input);

        Task<GetExternalIssueNegativeImpactForViewDto> GetExternalIssueNegativeImpactForView(int id);

		Task<GetExternalIssueNegativeImpactForEditOutput> GetExternalIssueNegativeImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditExternalIssueNegativeImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetExternalIssueNegativeImpactsToExcel(GetAllExternalIssueNegativeImpactsForExcelInput input);

		
    }
}