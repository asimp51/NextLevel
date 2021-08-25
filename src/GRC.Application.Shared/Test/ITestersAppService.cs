using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Test.Dtos;
using GRC.Dto;


namespace GRC.Test
{
    public interface ITestersAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTesterForViewDto>> GetAll(GetAllTestersInput input);

        Task<GetTesterForViewDto> GetTesterForView(int id);

		Task<GetTesterForEditOutput> GetTesterForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTesterDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTestersToExcel(GetAllTestersForExcelInput input);

		
    }
}