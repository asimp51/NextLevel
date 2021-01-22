using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;


namespace GRC.CalibrationManagement
{
    public interface IEquipmentsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetEquipmentForViewDto>> GetAll(GetAllEquipmentsInput input);

        Task<GetEquipmentForViewDto> GetEquipmentForView(int id);

		Task<GetEquipmentForEditOutput> GetEquipmentForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditEquipmentDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetEquipmentsToExcel(GetAllEquipmentsForExcelInput input);

		
    }
}