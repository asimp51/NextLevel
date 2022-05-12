using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.ObjectiveManagement
{
    public interface ILinkedObjectivesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLinkedObjectiveForViewDto>> GetAll(GetAllLinkedObjectivesInput input);

        Task<GetLinkedObjectiveForViewDto> GetLinkedObjectiveForView(int id);

		Task<GetLinkedObjectiveForEditOutput> GetLinkedObjectiveForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLinkedObjectiveDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLinkedObjectivesToExcel(GetAllLinkedObjectivesForExcelInput input);

		
		Task<List<LinkedObjectiveObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown();
		
    }
}