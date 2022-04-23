using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;


namespace GRC.MRM
{
    public interface ITodoPrioritiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTodoPriorityForViewDto>> GetAll(GetAllTodoPrioritiesInput input);

        Task<GetTodoPriorityForViewDto> GetTodoPriorityForView(int id);

		Task<GetTodoPriorityForEditOutput> GetTodoPriorityForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTodoPriorityDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTodoPrioritiesToExcel(GetAllTodoPrioritiesForExcelInput input);

		
    }
}