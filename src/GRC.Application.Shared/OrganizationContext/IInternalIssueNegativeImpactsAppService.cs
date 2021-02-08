using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IInternalIssueNegativeImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalIssueNegativeImpactForViewDto>> GetAll(GetAllInternalIssueNegativeImpactsInput input);

        Task<GetInternalIssueNegativeImpactForViewDto> GetInternalIssueNegativeImpactForView(int id);

		Task<GetInternalIssueNegativeImpactForEditOutput> GetInternalIssueNegativeImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalIssueNegativeImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalIssueNegativeImpactsToExcel(GetAllInternalIssueNegativeImpactsForExcelInput input);

		
    }
}