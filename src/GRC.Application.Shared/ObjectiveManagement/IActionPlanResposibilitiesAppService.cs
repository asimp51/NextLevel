using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;


namespace GRC.ObjectiveManagement
{
    public interface IActionPlanResposibilitiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetActionPlanResposibilityForViewDto>> GetAll(GetAllActionPlanResposibilitiesInput input);

        Task<GetActionPlanResposibilityForViewDto> GetActionPlanResposibilityForView(int id);

		Task<GetActionPlanResposibilityForEditOutput> GetActionPlanResposibilityForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditActionPlanResposibilityDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetActionPlanResposibilitiesToExcel(GetAllActionPlanResposibilitiesForExcelInput input);

		
    }
}