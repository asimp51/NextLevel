using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.LookUps
{
    public interface IOrganizationalChartsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetOrganizationalChartForViewDto>> GetAll(GetAllOrganizationalChartsInput input);

        Task<object> GetOrganizationalChartForView();

		Task<List<OrganizationalChartDto>> GetAllList();

		Task<GetOrganizationalChartForEditOutput> GetOrganizationalChartForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditOrganizationalChartDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetOrganizationalChartsToExcel(GetAllOrganizationalChartsForExcelInput input);

		
		Task<List<OrganizationalChartUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}