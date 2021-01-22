using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.OrganizationContext
{
    public interface ITblQMSIssueTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSIssueTypeForViewDto>> GetAll(GetAllTblQMSIssueTypesInput input);

        Task<GetTblQMSIssueTypeForViewDto> GetTblQMSIssueTypeForView(int id);

		Task<GetTblQMSIssueTypeForEditOutput> GetTblQMSIssueTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSIssueTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSIssueTypesToExcel(GetAllTblQMSIssueTypesForExcelInput input);

		
    }
}