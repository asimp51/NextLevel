using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;


namespace GRC.ObjectiveManagement
{
    public interface IObjectivesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetObjectiveForViewDto>> GetAll(GetAllObjectivesInput input);

        Task<GetObjectiveForViewDto> GetObjectiveForView(int id);

		Task<GetObjectiveForEditOutput> GetObjectiveForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditObjectiveDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetObjectivesToExcel(GetAllObjectivesForExcelInput input);

		
    }
}