using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface ILTProcessesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLTProcessForViewDto>> GetAll(GetAllLTProcessesInput input);

        Task<GetLTProcessForViewDto> GetLTProcessForView(int id);

		Task<GetLTProcessForEditOutput> GetLTProcessForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLTProcessDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLTProcessesToExcel(GetAllLTProcessesForExcelInput input);

		
    }
}