using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.HSE
{
    public interface IHSEMainsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetHSEMainForViewDto>> GetAll(GetAllHSEMainsInput input);

        Task<GetHSEMainForViewDto> GetHSEMainForView(int id);

		Task<GetHSEMainForEditOutput> GetHSEMainForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditHSEMainDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetHSEMainsToExcel(GetAllHSEMainsForExcelInput input);

		
		Task<List<HSEMainHSESiteLookupTableDto>> GetAllHSESiteForTableDropdown();
		
    }
}