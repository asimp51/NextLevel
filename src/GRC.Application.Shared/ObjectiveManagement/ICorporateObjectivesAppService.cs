using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.ObjectiveManagement
{
    public interface ICorporateObjectivesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetCorporateObjectiveForViewDto>> GetAll(GetAllCorporateObjectivesInput input);

        Task<GetCorporateObjectiveForViewDto> GetCorporateObjectiveForView(int id);

		Task<GetCorporateObjectiveForEditOutput> GetCorporateObjectiveForEdit(EntityDto input);

		Task CreateOrEdit(List<CreateOrEditCorporateObjectiveDto> input);

		Task Delete(EntityDto input);

		Task<FileDto> GetCorporateObjectivesToExcel(GetAllCorporateObjectivesForExcelInput input);

		
    }
}