using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IOrganizationProcessesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetOrganizationProcessForViewDto>> GetAll(GetAllOrganizationProcessesInput input);

        Task<GetOrganizationProcessForViewDto> GetOrganizationProcessForView(int id);

		Task<GetOrganizationProcessForEditOutput> GetOrganizationProcessForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditOrganizationProcessDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetOrganizationProcessesToExcel(GetAllOrganizationProcessesForExcelInput input);

		
    }
}