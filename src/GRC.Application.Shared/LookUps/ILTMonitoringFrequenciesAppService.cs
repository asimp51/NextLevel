using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface ILTMonitoringFrequenciesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLTMonitoringFrequencyForViewDto>> GetAll(GetAllLTMonitoringFrequenciesInput input);

        Task<GetLTMonitoringFrequencyForViewDto> GetLTMonitoringFrequencyForView(int id);

		Task<GetLTMonitoringFrequencyForEditOutput> GetLTMonitoringFrequencyForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLTMonitoringFrequencyDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLTMonitoringFrequenciesToExcel(GetAllLTMonitoringFrequenciesForExcelInput input);

		
    }
}