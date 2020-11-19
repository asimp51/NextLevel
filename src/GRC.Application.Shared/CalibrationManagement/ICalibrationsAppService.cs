using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;


namespace GRC.CalibrationManagement
{
    public interface ICalibrationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetCalibrationForViewDto>> GetAll(GetAllCalibrationsInput input);

        Task<GetCalibrationForViewDto> GetCalibrationForView(int id);

		Task<GetCalibrationForEditOutput> GetCalibrationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditCalibrationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetCalibrationsToExcel(GetAllCalibrationsForExcelInput input);

		
    }
}