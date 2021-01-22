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
	[AbpAuthorize(AppPermissions.Pages_TblITAssetSubCategories)]
    public class TblITAssetSubCategoriesAppService : GRCAppServiceBase, ITblITAssetSubCategoriesAppService
    {
		 private readonly IRepository<TblITAssetSubCategory> _tblITAssetSubCategoryRepository;
		 private readonly ITblITAssetSubCategoriesExcelExporter _tblITAssetSubCategoriesExcelExporter;
		 private readonly IRepository<TblAssetCategory,int> _lookup_tblAssetCategoryRepository;
		 

		  public TblITAssetSubCategoriesAppService(IRepository<TblITAssetSubCategory> tblITAssetSubCategoryRepository, ITblITAssetSubCategoriesExcelExporter tblITAssetSubCategoriesExcelExporter , IRepository<TblAssetCategory, int> lookup_tblAssetCategoryRepository) 
		  {
			_tblITAssetSubCategoryRepository = tblITAssetSubCategoryRepository;
			_tblITAssetSubCategoriesExcelExporter = tblITAssetSubCategoriesExcelExporter;
			_lookup_tblAssetCategoryRepository = lookup_tblAssetCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetTblITAssetSubCategoryForViewDto>> GetAll(GetAllTblITAssetSubCategoriesInput input)
         {
			
			var filteredTblITAssetSubCategories = _tblITAssetSubCategoryRepository.GetAll()
						.Include( e => e.AssetCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetSubCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetSubCategoryNameFilter),  e => e.AssetSubCategoryName == input.AssetSubCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblAssetCategoryAssetCategoryFilter), e => e.AssetCategoryFk != null && e.AssetCategoryFk.AssetCategory == input.TblAssetCategoryAssetCategoryFilter);

			var pagedAndFilteredTblITAssetSubCategories = filteredTblITAssetSubCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblITAssetSubCategories = from o in pagedAndFilteredTblITAssetSubCategories
                         join o1 in _lookup_tblAssetCategoryRepository.GetAll() on o.AssetCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblITAssetSubCategoryForViewDto() {
							TblITAssetSubCategory = new TblITAssetSubCategoryDto
							{
                                AssetSubCategoryName = o.AssetSubCategoryName,
                                Id = o.Id
							},
                         	TblAssetCategoryAssetCategory = s1 == null || s1.AssetCategory == null ? "" : s1.AssetCategory.ToString()
						};

            var totalCount = await filteredTblITAssetSubCategories.CountAsync();

            return new PagedResultDto<GetTblITAssetSubCategoryForViewDto>(
                totalCount,
                await tblITAssetSubCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblITAssetSubCategoryForViewDto> GetTblITAssetSubCategoryForView(int id)
         {
            var tblITAssetSubCategory = await _tblITAssetSubCategoryRepository.GetAsync(id);

            var output = new GetTblITAssetSubCategoryForViewDto { TblITAssetSubCategory = ObjectMapper.Map<TblITAssetSubCategoryDto>(tblITAssetSubCategory) };

		    if (output.TblITAssetSubCategory.AssetCategoryId != null)
            {
                var _lookupTblAssetCategory = await _lookup_tblAssetCategoryRepository.FirstOrDefaultAsync((int)output.TblITAssetSubCategory.AssetCategoryId);
                output.TblAssetCategoryAssetCategory = _lookupTblAssetCategory?.AssetCategory?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblITAssetSubCategories_Edit)]
		 public async Task<GetTblITAssetSubCategoryForEditOutput> GetTblITAssetSubCategoryForEdit(EntityDto input)
         {
            var tblITAssetSubCategory = await _tblITAssetSubCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblITAssetSubCategoryForEditOutput {TblITAssetSubCategory = ObjectMapper.Map<CreateOrEditTblITAssetSubCategoryDto>(tblITAssetSubCategory)};

		    if (output.TblITAssetSubCategory.AssetCategoryId != null)
            {
                var _lookupTblAssetCategory = await _lookup_tblAssetCategoryRepository.FirstOrDefaultAsync((int)output.TblITAssetSubCategory.AssetCategoryId);
                output.TblAssetCategoryAssetCategory = _lookupTblAssetCategory?.AssetCategory?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblITAssetSubCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITAssetSubCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblITAssetSubCategoryDto input)
         {
            var tblITAssetSubCategory = ObjectMapper.Map<TblITAssetSubCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblITAssetSubCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblITAssetSubCategoryRepository.InsertAsync(tblITAssetSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITAssetSubCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblITAssetSubCategoryDto input)
         {
            var tblITAssetSubCategory = await _tblITAssetSubCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblITAssetSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITAssetSubCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblITAssetSubCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblITAssetSubCategoriesToExcel(GetAllTblITAssetSubCategoriesForExcelInput input)
         {
			
			var filteredTblITAssetSubCategories = _tblITAssetSubCategoryRepository.GetAll()
						.Include( e => e.AssetCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetSubCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetSubCategoryNameFilter),  e => e.AssetSubCategoryName == input.AssetSubCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblAssetCategoryAssetCategoryFilter), e => e.AssetCategoryFk != null && e.AssetCategoryFk.AssetCategory == input.TblAssetCategoryAssetCategoryFilter);

			var query = (from o in filteredTblITAssetSubCategories
                         join o1 in _lookup_tblAssetCategoryRepository.GetAll() on o.AssetCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblITAssetSubCategoryForViewDto() { 
							TblITAssetSubCategory = new TblITAssetSubCategoryDto
							{
                                AssetSubCategoryName = o.AssetSubCategoryName,
                                Id = o.Id
							},
                         	TblAssetCategoryAssetCategory = s1 == null || s1.AssetCategory == null ? "" : s1.AssetCategory.ToString()
						 });


            var tblITAssetSubCategoryListDtos = await query.ToListAsync();

            return _tblITAssetSubCategoriesExcelExporter.ExportToFile(tblITAssetSubCategoryListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TblITAssetSubCategories)]
			public async Task<List<TblITAssetSubCategoryTblAssetCategoryLookupTableDto>> GetAllTblAssetCategoryForTableDropdown()
			{
				return await _lookup_tblAssetCategoryRepository.GetAll()
					.Select(tblAssetCategory => new TblITAssetSubCategoryTblAssetCategoryLookupTableDto
					{
						Id = tblAssetCategory.Id,
						DisplayName = tblAssetCategory == null || tblAssetCategory.AssetCategory == null ? "" : tblAssetCategory.AssetCategory.ToString()
					}).ToListAsync();
			}
							
    }
}