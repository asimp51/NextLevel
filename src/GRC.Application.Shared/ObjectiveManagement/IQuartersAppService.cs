using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;


namespace GRC.ObjectiveManagement
{
    public interface IQuartersAppService : IApplicationService 
    {
        Task<PagedResultDto<GetQuarterForViewDto>> GetAll(GetAllQuartersInput input);

        Task<GetQuarterForViewDto> GetQuarterForView(int id);

		Task<GetQuarterForEditOutput> GetQuarterForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditQuarterDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetQuartersToExcel(GetAllQuartersForExcelInput input);

		
    }
}