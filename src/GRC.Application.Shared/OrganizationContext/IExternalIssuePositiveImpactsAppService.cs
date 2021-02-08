using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IExternalIssuePositiveImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetExternalIssuePositiveImpactForViewDto>> GetAll(GetAllExternalIssuePositiveImpactsInput input);

        Task<GetExternalIssuePositiveImpactForViewDto> GetExternalIssuePositiveImpactForView(int id);

		Task<GetExternalIssuePositiveImpactForEditOutput> GetExternalIssuePositiveImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditExternalIssuePositiveImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetExternalIssuePositiveImpactsToExcel(GetAllExternalIssuePositiveImpactsForExcelInput input);

		
    }
}