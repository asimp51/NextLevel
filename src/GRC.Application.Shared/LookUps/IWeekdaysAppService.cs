using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface IWeekdaysAppService : IApplicationService 
    {
        Task<PagedResultDto<GetWeekdayForViewDto>> GetAll(GetAllWeekdaysInput input);

        Task<GetWeekdayForViewDto> GetWeekdayForView(int id);

		Task<GetWeekdayForEditOutput> GetWeekdayForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditWeekdayDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetWeekdaysToExcel(GetAllWeekdaysForExcelInput input);

		
    }
}