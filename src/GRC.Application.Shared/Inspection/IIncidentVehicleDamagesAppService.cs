using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentVehicleDamagesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentVehicleDamageForViewDto>> GetAll(GetAllIncidentVehicleDamagesInput input);

        Task<GetIncidentVehicleDamageForViewDto> GetIncidentVehicleDamageForView(int id);

		Task<GetIncidentVehicleDamageForEditOutput> GetIncidentVehicleDamageForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentVehicleDamageDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentVehicleDamagesToExcel(GetAllIncidentVehicleDamagesForExcelInput input);

		
		Task<List<IncidentVehicleDamageIncidentVehicleLookupTableDto>> GetAllIncidentVehicleForTableDropdown();
		
    }
}