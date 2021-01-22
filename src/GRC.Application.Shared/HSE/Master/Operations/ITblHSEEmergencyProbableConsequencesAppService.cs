using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyProbableConsequencesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyProbableConsequenceForViewDto>> GetAll(GetAllTblHSEEmergencyProbableConsequencesInput input);

        Task<GetTblHSEEmergencyProbableConsequenceForViewDto> GetTblHSEEmergencyProbableConsequenceForView(int id);

		Task<GetTblHSEEmergencyProbableConsequenceForEditOutput> GetTblHSEEmergencyProbableConsequenceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyProbableConsequenceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyProbableConsequencesToExcel(GetAllTblHSEEmergencyProbableConsequencesForExcelInput input);

		
    }
}