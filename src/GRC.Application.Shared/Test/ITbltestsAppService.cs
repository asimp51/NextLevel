using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Test.Dtos;
using GRC.Dto;


namespace GRC.Test
{
    public interface ITbltestsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTbltestForViewDto>> GetAll(GetAllTbltestsInput input);

		Task<GetTbltestForEditOutput> GetTbltestForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTbltestDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTbltestsToExcel(GetAllTbltestsForExcelInput input);

		
    }
}