using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ISMS.App.Asset.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.ISMS.App.Asset
{
    public interface ITblITAssetRegistersAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblITAssetRegisterForViewDto>> GetAll(GetAllTblITAssetRegistersInput input);

        Task<GetTblITAssetRegisterForViewDto> GetTblITAssetRegisterForView(int id);

		Task<GetTblITAssetRegisterForEditOutput> GetTblITAssetRegisterForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblITAssetRegisterDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblITAssetRegistersToExcel(GetAllTblITAssetRegistersForExcelInput input);

		
		Task<List<TblITAssetRegisterTblITAssetCategoryLookupTableDto>> GetAllTblITAssetCategoryForTableDropdown();
		
		Task<List<TblITAssetRegisterTblITAssetSubCategoryLookupTableDto>> GetAllTblITAssetSubCategoryForTableDropdown();
		
		Task<List<TblITAssetRegisterUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}