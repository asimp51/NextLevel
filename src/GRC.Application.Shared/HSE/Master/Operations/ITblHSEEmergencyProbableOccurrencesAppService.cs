using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyProbableOccurrencesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyProbableOccurrenceForViewDto>> GetAll(GetAllTblHSEEmergencyProbableOccurrencesInput input);

        Task<GetTblHSEEmergencyProbableOccurrenceForViewDto> GetTblHSEEmergencyProbableOccurrenceForView(int id);

		Task<GetTblHSEEmergencyProbableOccurrenceForEditOutput> GetTblHSEEmergencyProbableOccurrenceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyProbableOccurrenceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyProbableOccurrencesToExcel(GetAllTblHSEEmergencyProbableOccurrencesForExcelInput input);

		
    }
}