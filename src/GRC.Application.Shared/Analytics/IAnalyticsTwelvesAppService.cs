using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Analytics.Dtos;
using GRC.Dto;


namespace GRC.Analytics
{
    public interface IAnalyticsTwelvesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAnalyticsTwelveForViewDto>> GetAll(GetAllAnalyticsTwelvesInput input);

        Task<GetAnalyticsTwelveForViewDto> GetAnalyticsTwelveForView(int id);

		Task<GetAnalyticsTwelveForEditOutput> GetAnalyticsTwelveForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditAnalyticsTwelveDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAnalyticsTwelvesToExcel(GetAllAnalyticsTwelvesForExcelInput input);

		
		Task<PagedResultDto<AnalyticsTwelveUserLookupTableDto>> GetAllUserForLookupTable(GetAllForLookupTableInput input);
		
		Task<PagedResultDto<AnalyticsTwelveOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForLookupTable(GetAllForLookupTableInput input);
		
		Task<PagedResultDto<AnalyticsTwelveHSESiteLookupTableDto>> GetAllHSESiteForLookupTable(GetAllForLookupTableInput input);
		
    }
}