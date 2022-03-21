using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.ObjectiveManagement
{
    public interface ILinkedCorporateObjectivesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLinkedCorporateObjectiveForViewDto>> GetAll(GetAllLinkedCorporateObjectivesInput input);

        Task<GetLinkedCorporateObjectiveForViewDto> GetLinkedCorporateObjectiveForView(int id);

		Task<GetLinkedCorporateObjectiveForEditOutput> GetLinkedCorporateObjectiveForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLinkedCorporateObjectiveDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLinkedCorporateObjectivesToExcel(GetAllLinkedCorporateObjectivesForExcelInput input);

		
		Task<List<LinkedCorporateObjectiveObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown();
		
		Task<List<LinkedCorporateObjectiveCorporateObjectiveLookupTableDto>> GetAllCorporateObjectiveForTableDropdown();
		
    }
}