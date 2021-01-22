using GRC.ISMS;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ISMS.Master.Exporting;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.ISMS.Master
{
	[AbpAuthorize(AppPermissions.Pages_TblAssetSubCategories)]
    public class TblAssetSubCategoriesAppService : GRCAppServiceBase, ITblAssetSubCategoriesAppService
    {
		 private readonly IRepository<TblAssetSubCategory> _tblAssetSubCategoryRepository;
		 private readonly ITblAssetSubCategoriesExcelExporter _tblAssetSubCategoriesExcelExporter;
		 private readonly IRepository<TblAssetCategory,int> _lookup_tblAssetCategoryRepository;
		 

		  public TblAssetSubCategoriesAppService(IRepository<TblAssetSubCategory> tblAssetSubCategoryRepository, ITblAssetSubCategoriesExcelExporter tblAssetSubCategoriesExcelExporter , IRepository<TblAssetCategory, int> lookup_tblAssetCategoryRepository) 
		  {
			_tblAssetSubCategoryRepository = tblAssetSubCategoryRepository;
			_tblAssetSubCategoriesExcelExporter = tblAssetSubCategoriesExcelExporter;
			_lookup_tblAssetCategoryRepository = lookup_tblAssetCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetTblAssetSubCategoryForViewDto>> GetAll(GetAllTblAssetSubCategoriesInput input)
         {
			
			var filteredTblAssetSubCategories = _tblAssetSubCategoryRepository.GetAll()
						.Include( e => e.TblAssetCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetSubCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetSubCategoryNameFilter),  e => e.AssetSubCategoryName == input.AssetSubCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblAssetCategoryAssetCategoryFilter), e => e.TblAssetCategoryFk != null && e.TblAssetCategoryFk.AssetCategory == input.TblAssetCategoryAssetCategoryFilter);

			var pagedAndFilteredTblAssetSubCategories = filteredTblAssetSubCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblAssetSubCategories = from o in pagedAndFilteredTblAssetSubCategories
                         join o1 in _lookup_tblAssetCategoryRepository.GetAll() on o.TblAssetCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblAssetSubCategoryForViewDto() {
							TblAssetSubCategory = new TblAssetSubCategoryDto
							{
                                AssetSubCategoryName = o.AssetSubCategoryName,
                                Id = o.Id
							},
                         	TblAssetCategoryAssetCategory = s1 == null || s1.AssetCategory == null ? "" : s1.AssetCategory.ToString()
						};

            var totalCount = await filteredTblAssetSubCategories.CountAsync();

            return new PagedResultDto<GetTblAssetSubCategoryForViewDto>(
                totalCount,
                await tblAssetSubCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblAssetSubCategoryForViewDto> GetTblAssetSubCategoryForView(int id)
         {
            var tblAssetSubCategory = await _tblAssetSubCategoryRepository.GetAsync(id);

            var output = new GetTblAssetSubCategoryForViewDto { TblAssetSubCategory = ObjectMapper.Map<TblAssetSubCategoryDto>(tblAssetSubCategory) };

		    if (output.TblAssetSubCategory.TblAssetCategoryId != null)
            {
                var _lookupTblAssetCategory = await _lookup_tblAssetCategoryRepository.FirstOrDefaultAsync((int)output.TblAssetSubCategory.TblAssetCategoryId);
                output.TblAssetCategoryAssetCategory = _lookupTblAssetCategory?.AssetCategory?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblAssetSubCategories_Edit)]
		 public async Task<GetTblAssetSubCategoryForEditOutput> GetTblAssetSubCategoryForEdit(EntityDto input)
         {
            var tblAssetSubCategory = await _tblAssetSubCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblAssetSubCategoryForEditOutput {TblAssetSubCategory = ObjectMapper.Map<CreateOrEditTblAssetSubCategoryDto>(tblAssetSubCategory)};

		    if (output.TblAssetSubCategory.TblAssetCategoryId != null)
            {
                var _lookupTblAssetCategory = await _lookup_tblAssetCategoryRepository.FirstOrDefaultAsync((int)output.TblAssetSubCategory.TblAssetCategoryId);
                output.TblAssetCategoryAssetCategory = _lookupTblAssetCategory?.AssetCategory?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblAssetSubCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblAssetSubCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblAssetSubCategoryDto input)
         {
            var tblAssetSubCategory = ObjectMapper.Map<TblAssetSubCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblAssetSubCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblAssetSubCategoryRepository.InsertAsync(tblAssetSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblAssetSubCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblAssetSubCategoryDto input)
         {
            var tblAssetSubCategory = await _tblAssetSubCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblAssetSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblAssetSubCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblAssetSubCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblAssetSubCategoriesToExcel(GetAllTblAssetSubCategoriesForExcelInput input)
         {
			
			var filteredTblAssetSubCategories = _tblAssetSubCategoryRepository.GetAll()
						.Include( e => e.TblAssetCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetSubCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetSubCategoryNameFilter),  e => e.AssetSubCategoryName == input.AssetSubCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblAssetCategoryAssetCategoryFilter), e => e.TblAssetCategoryFk != null && e.TblAssetCategoryFk.AssetCategory == input.TblAssetCategoryAssetCategoryFilter);

			var query = (from o in filteredTblAssetSubCategories
                         join o1 in _lookup_tblAssetCategoryRepository.GetAll() on o.TblAssetCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblAssetSubCategoryForViewDto() { 
							TblAssetSubCategory = new TblAssetSubCategoryDto
							{
                                AssetSubCategoryName = o.AssetSubCategoryName,
                                Id = o.Id
							},
                         	TblAssetCategoryAssetCategory = s1 == null || s1.AssetCategory == null ? "" : s1.AssetCategory.ToString()
						 });


            var tblAssetSubCategoryListDtos = await query.ToListAsync();

            return _tblAssetSubCategoriesExcelExporter.ExportToFile(tblAssetSubCategoryListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TblAssetSubCategories)]
			public async Task<List<TblAssetSubCategoryTblAssetCategoryLookupTableDto>> GetAllTblAssetCategoryForTableDropdown()
			{
				return await _lookup_tblAssetCategoryRepository.GetAll()
					.Select(tblAssetCategory => new TblAssetSubCategoryTblAssetCategoryLookupTableDto
					{
						Id = tblAssetCategory.Id,
						DisplayName = tblAssetCategory == null || tblAssetCategory.AssetCategory == null ? "" : tblAssetCategory.AssetCategory.ToString()
					}).ToListAsync();
			}
							
    }
}