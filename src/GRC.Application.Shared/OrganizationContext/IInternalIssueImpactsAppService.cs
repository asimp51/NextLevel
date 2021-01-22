using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IInternalIssueImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalIssueImpactForViewDto>> GetAll(GetAllInternalIssueImpactsInput input);

        Task<GetInternalIssueImpactForViewDto> GetInternalIssueImpactForView(int id);

		Task<GetInternalIssueImpactForEditOutput> GetInternalIssueImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalIssueImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalIssueImpactsToExcel(GetAllInternalIssueImpactsForExcelInput input);

		
    }
}