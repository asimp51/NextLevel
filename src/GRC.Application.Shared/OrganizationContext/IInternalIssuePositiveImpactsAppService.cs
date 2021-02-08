using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IInternalIssuePositiveImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalIssuePositiveImpactForViewDto>> GetAll(GetAllInternalIssuePositiveImpactsInput input);

        Task<GetInternalIssuePositiveImpactForViewDto> GetInternalIssuePositiveImpactForView(int id);

		Task<GetInternalIssuePositiveImpactForEditOutput> GetInternalIssuePositiveImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalIssuePositiveImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalIssuePositiveImpactsToExcel(GetAllInternalIssuePositiveImpactsForExcelInput input);

		
    }
}