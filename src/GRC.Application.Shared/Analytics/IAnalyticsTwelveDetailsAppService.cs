using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Analytics.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Analytics
{
    public interface IAnalyticsTwelveDetailsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAnalyticsTwelveDetailForViewDto>> GetAll(GetAllAnalyticsTwelveDetailsInput input);

        Task<GetAnalyticsTwelveDetailForViewDto> GetAnalyticsTwelveDetailForView(int id);

		Task<GetAnalyticsTwelveDetailForEditOutput> GetAnalyticsTwelveDetailForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditAnalyticsTwelveDetailDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAnalyticsTwelveDetailsToExcel(GetAllAnalyticsTwelveDetailsForExcelInput input);

		
		Task<List<AnalyticsTwelveDetailAnalyticsTwelveLookupTableDto>> GetAllAnalyticsTwelveForTableDropdown();
		
		Task<List<AnalyticsTwelveDetailAnayticsCategoryLookupTableDto>> GetAllAnayticsCategoryForTableDropdown();
		
    }
}