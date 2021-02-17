using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;


namespace GRC.ObjectiveManagement
{
    public interface IObjectiveHintsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetObjectiveHintForViewDto>> GetAll(GetAllObjectiveHintsInput input);

        Task<GetObjectiveHintForViewDto> GetObjectiveHintForView(int id);

		Task<GetObjectiveHintForEditOutput> GetObjectiveHintForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditObjectiveHintDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetObjectiveHintsToExcel(GetAllObjectiveHintsForExcelInput input);

		
    }
}