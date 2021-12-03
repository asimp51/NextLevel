using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.HSE
{
    public interface IHSESubsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetHSESubForViewDto>> GetAll(GetAllHSESubsInput input);

        Task<GetHSESubForViewDto> GetHSESubForView(int id);

		Task<GetHSESubForEditOutput> GetHSESubForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditHSESubDto input);

		Task Delete(EntityDto input);

		//Task<FileDto> GetHSESubsToExcel(GetAllHSESubsForExcelInput input);

		
		Task<List<HSESubHSECategoryLookupTableDto>> GetAllHSECategoryForTableDropdown();
		
    }
}