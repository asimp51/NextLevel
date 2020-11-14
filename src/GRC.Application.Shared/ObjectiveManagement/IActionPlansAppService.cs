using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;


namespace GRC.ObjectiveManagement
{
    public interface IActionPlansAppService : IApplicationService 
    {
        Task<PagedResultDto<GetActionPlanForViewDto>> GetAll(GetAllActionPlansInput input);

        Task<GetActionPlanForViewDto> GetActionPlanForView(int id);

		Task<GetActionPlanForEditOutput> GetActionPlanForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditActionPlanDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetActionPlansToExcel(GetAllActionPlansForExcelInput input);

		
    }
}