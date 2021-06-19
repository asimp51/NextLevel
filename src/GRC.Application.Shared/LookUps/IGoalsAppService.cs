using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.LookUps
{
    public interface IGoalsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetGoalForViewDto>> GetAll(GetAllGoalsInput input);

        Task<GetGoalForViewDto> GetGoalForView(int id);


        Task<GetGoalForEditOutput> GetGoalForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditGoalDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetGoalsToExcel(GetAllGoalsForExcelInput input);

		
    }
}