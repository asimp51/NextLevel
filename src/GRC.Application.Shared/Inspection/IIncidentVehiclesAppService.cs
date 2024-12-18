using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentVehiclesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentVehicleForViewDto>> GetAll(GetAllIncidentVehiclesInput input);

        Task<GetIncidentVehicleForViewDto> GetIncidentVehicleForView(int id);

		Task<GetIncidentVehicleForEditOutput> GetIncidentVehicleForEdit(EntityDto input);

        Task<List<CreateOrEditIncidentVehicleDto>> GetVehicles(int incidentId);


        Task CreateOrEdit(CreateOrEditIncidentVehicleDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentVehiclesToExcel(GetAllIncidentVehiclesForExcelInput input);

		
		Task<List<IncidentVehicleIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}