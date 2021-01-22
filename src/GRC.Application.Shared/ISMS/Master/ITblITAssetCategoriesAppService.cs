using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;


namespace GRC.ISMS.Master
{
    public interface ITblITAssetCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblITAssetCategoryForViewDto>> GetAll(GetAllTblITAssetCategoriesInput input);

        Task<GetTblITAssetCategoryForViewDto> GetTblITAssetCategoryForView(int id);

		Task<GetTblITAssetCategoryForEditOutput> GetTblITAssetCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblITAssetCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblITAssetCategoriesToExcel(GetAllTblITAssetCategoriesForExcelInput input);

		
    }
}