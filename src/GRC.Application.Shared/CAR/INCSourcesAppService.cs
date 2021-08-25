using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CAR.Dtos;
using GRC.Dto;


namespace GRC.CAR
{
    public interface INCSourcesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetNCSourceForViewDto>> GetAll(GetAllNCSourcesInput input);

        Task<GetNCSourceForViewDto> GetNCSourceForView(int id);

		Task<GetNCSourceForEditOutput> GetNCSourceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditNCSourceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetNCSourcesToExcel(GetAllNCSourcesForExcelInput input);

		
    }
}