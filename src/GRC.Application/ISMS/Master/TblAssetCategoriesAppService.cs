

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ISMS.Master.Exporting;
using GRC.ISMS.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.ISMS.Master
{
	[AbpAuthorize(AppPermissions.Pages_TblAssetCategories)]
    public class TblAssetCategoriesAppService : GRCAppServiceBase, ITblAssetCategoriesAppService
    {
		 private readonly IRepository<TblAssetCategory> _tblAssetCategoryRepository;
		 private readonly ITblAssetCategoriesExcelExporter _tblAssetCategoriesExcelExporter;
		 

		  public TblAssetCategoriesAppService(IRepository<TblAssetCategory> tblAssetCategoryRepository, ITblAssetCategoriesExcelExporter tblAssetCategoriesExcelExporter ) 
		  {
			_tblAssetCategoryRepository = tblAssetCategoryRepository;
			_tblAssetCategoriesExcelExporter = tblAssetCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblAssetCategoryForViewDto>> GetAll(GetAllTblAssetCategoriesInput input)
         {
			
			var filteredTblAssetCategories = _tblAssetCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetCategoryFilter),  e => e.AssetCategory == input.AssetCategoryFilter);

			var pagedAndFilteredTblAssetCategories = filteredTblAssetCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblAssetCategories = from o in pagedAndFilteredTblAssetCategories
                         select new GetTblAssetCategoryForViewDto() {
							TblAssetCategory = new TblAssetCategoryDto
							{
                                AssetCategory = o.AssetCategory,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblAssetCategories.CountAsync();

            return new PagedResultDto<GetTblAssetCategoryForViewDto>(
                totalCount,
                await tblAssetCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblAssetCategoryForViewDto> GetTblAssetCategoryForView(int id)
         {
            var tblAssetCategory = await _tblAssetCategoryRepository.GetAsync(id);

            var output = new GetTblAssetCategoryForViewDto { TblAssetCategory = ObjectMapper.Map<TblAssetCategoryDto>(tblAssetCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblAssetCategories_Edit)]
		 public async Task<GetTblAssetCategoryForEditOutput> GetTblAssetCategoryForEdit(EntityDto input)
         {
            var tblAssetCategory = await _tblAssetCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblAssetCategoryForEditOutput {TblAssetCategory = ObjectMapper.Map<CreateOrEditTblAssetCategoryDto>(tblAssetCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblAssetCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblAssetCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblAssetCategoryDto input)
         {
            var tblAssetCategory = ObjectMapper.Map<TblAssetCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblAssetCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblAssetCategoryRepository.InsertAsync(tblAssetCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblAssetCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblAssetCategoryDto input)
         {
            var tblAssetCategory = await _tblAssetCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblAssetCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblAssetCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblAssetCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblAssetCategoriesToExcel(GetAllTblAssetCategoriesForExcelInput input)
         {
			
			var filteredTblAssetCategories = _tblAssetCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetCategoryFilter),  e => e.AssetCategory == input.AssetCategoryFilter);

			var query = (from o in filteredTblAssetCategories
                         select new GetTblAssetCategoryForViewDto() { 
							TblAssetCategory = new TblAssetCategoryDto
							{
                                AssetCategory = o.AssetCategory,
                                Id = o.Id
							}
						 });


            var tblAssetCategoryListDtos = await query.ToListAsync();

            return _tblAssetCategoriesExcelExporter.ExportToFile(tblAssetCategoryListDtos);
         }


    }
}