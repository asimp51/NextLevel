using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IIssueTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIssueTypeForViewDto>> GetAll(GetAllIssueTypesInput input);

        Task<GetIssueTypeForViewDto> GetIssueTypeForView(int id);

		Task<GetIssueTypeForEditOutput> GetIssueTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIssueTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIssueTypesToExcel(GetAllIssueTypesForExcelInput input);

		
    }
}