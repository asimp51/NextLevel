using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;


namespace GRC.CalibrationManagement
{
    public interface IAssetTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAssetTypeForViewDto>> GetAll(GetAllAssetTypesInput input);

        Task<GetAssetTypeForViewDto> GetAssetTypeForView(int id);

		Task<GetAssetTypeForEditOutput> GetAssetTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditAssetTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAssetTypesToExcel(GetAllAssetTypesForExcelInput input);

		
    }
}