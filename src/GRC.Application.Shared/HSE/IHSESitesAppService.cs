using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Dtos;
using GRC.Dto;


namespace GRC.HSE
{
    public interface IHSESitesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetHSESiteForViewDto>> GetAll(GetAllHSESitesInput input);

        Task<GetHSESiteForViewDto> GetHSESiteForView(int id);

		Task<GetHSESiteForEditOutput> GetHSESiteForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditHSESiteDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetHSESitesToExcel(GetAllHSESitesForExcelInput input);

		
    }
}