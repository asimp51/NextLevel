using GRC.ISMS.Master;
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
	[AbpAuthorize(AppPermissions.Pages_TblITIncidentSubCategories)]
    public class TblITIncidentSubCategoriesAppService : GRCAppServiceBase, ITblITIncidentSubCategoriesAppService
    {
		 private readonly IRepository<TblITIncidentSubCategory> _tblITIncidentSubCategoryRepository;
		 private readonly ITblITIncidentSubCategoriesExcelExporter _tblITIncidentSubCategoriesExcelExporter;
		 private readonly IRepository<TblITIncidentCategory,int> _lookup_tblITIncidentCategoryRepository;
		 

		  public TblITIncidentSubCategoriesAppService(IRepository<TblITIncidentSubCategory> tblITIncidentSubCategoryRepository, ITblITIncidentSubCategoriesExcelExporter tblITIncidentSubCategoriesExcelExporter , IRepository<TblITIncidentCategory, int> lookup_tblITIncidentCategoryRepository) 
		  {
			_tblITIncidentSubCategoryRepository = tblITIncidentSubCategoryRepository;
			_tblITIncidentSubCategoriesExcelExporter = tblITIncidentSubCategoriesExcelExporter;
			_lookup_tblITIncidentCategoryRepository = lookup_tblITIncidentCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetTblITIncidentSubCategoryForViewDto>> GetAll(GetAllTblITIncidentSubCategoriesInput input)
         {
			
			var filteredTblITIncidentSubCategories = _tblITIncidentSubCategoryRepository.GetAll()
						.Include( e => e.IncidentCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentSubCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentSubCategoryFilter),  e => e.IncidentSubCategory == input.IncidentSubCategoryFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblITIncidentCategoryIncidentCategoryFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.IncidentCategory == input.TblITIncidentCategoryIncidentCategoryFilter);

			var pagedAndFilteredTblITIncidentSubCategories = filteredTblITIncidentSubCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblITIncidentSubCategories = from o in pagedAndFilteredTblITIncidentSubCategories
                         join o1 in _lookup_tblITIncidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblITIncidentSubCategoryForViewDto() {
							TblITIncidentSubCategory = new TblITIncidentSubCategoryDto
							{
                                IncidentSubCategory = o.IncidentSubCategory,
                                Id = o.Id
							},
                         	TblITIncidentCategoryIncidentCategory = s1 == null || s1.IncidentCategory == null ? "" : s1.IncidentCategory.ToString()
						};

            var totalCount = await filteredTblITIncidentSubCategories.CountAsync();

            return new PagedResultDto<GetTblITIncidentSubCategoryForViewDto>(
                totalCount,
                await tblITIncidentSubCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblITIncidentSubCategoryForViewDto> GetTblITIncidentSubCategoryForView(int id)
         {
            var tblITIncidentSubCategory = await _tblITIncidentSubCategoryRepository.GetAsync(id);

            var output = new GetTblITIncidentSubCategoryForViewDto { TblITIncidentSubCategory = ObjectMapper.Map<TblITIncidentSubCategoryDto>(tblITIncidentSubCategory) };

		    if (output.TblITIncidentSubCategory.IncidentCategoryId != null)
            {
                var _lookupTblITIncidentCategory = await _lookup_tblITIncidentCategoryRepository.FirstOrDefaultAsync((int)output.TblITIncidentSubCategory.IncidentCategoryId);
                output.TblITIncidentCategoryIncidentCategory = _lookupTblITIncidentCategory?.IncidentCategory?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentSubCategories_Edit)]
		 public async Task<GetTblITIncidentSubCategoryForEditOutput> GetTblITIncidentSubCategoryForEdit(EntityDto input)
         {
            var tblITIncidentSubCategory = await _tblITIncidentSubCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblITIncidentSubCategoryForEditOutput {TblITIncidentSubCategory = ObjectMapper.Map<CreateOrEditTblITIncidentSubCategoryDto>(tblITIncidentSubCategory)};

		    if (output.TblITIncidentSubCategory.IncidentCategoryId != null)
            {
                var _lookupTblITIncidentCategory = await _lookup_tblITIncidentCategoryRepository.FirstOrDefaultAsync((int)output.TblITIncidentSubCategory.IncidentCategoryId);
                output.TblITIncidentCategoryIncidentCategory = _lookupTblITIncidentCategory?.IncidentCategory?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblITIncidentSubCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentSubCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblITIncidentSubCategoryDto input)
         {
            var tblITIncidentSubCategory = ObjectMapper.Map<TblITIncidentSubCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblITIncidentSubCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblITIncidentSubCategoryRepository.InsertAsync(tblITIncidentSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentSubCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblITIncidentSubCategoryDto input)
         {
            var tblITIncidentSubCategory = await _tblITIncidentSubCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblITIncidentSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentSubCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblITIncidentSubCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblITIncidentSubCategoriesToExcel(GetAllTblITIncidentSubCategoriesForExcelInput input)
         {
			
			var filteredTblITIncidentSubCategories = _tblITIncidentSubCategoryRepository.GetAll()
						.Include( e => e.IncidentCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentSubCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentSubCategoryFilter),  e => e.IncidentSubCategory == input.IncidentSubCategoryFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblITIncidentCategoryIncidentCategoryFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.IncidentCategory == input.TblITIncidentCategoryIncidentCategoryFilter);

			var query = (from o in filteredTblITIncidentSubCategories
                         join o1 in _lookup_tblITIncidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblITIncidentSubCategoryForViewDto() { 
							TblITIncidentSubCategory = new TblITIncidentSubCategoryDto
							{
                                IncidentSubCategory = o.IncidentSubCategory,
                                Id = o.Id
							},
                         	TblITIncidentCategoryIncidentCategory = s1 == null || s1.IncidentCategory == null ? "" : s1.IncidentCategory.ToString()
						 });


            var tblITIncidentSubCategoryListDtos = await query.ToListAsync();

            return _tblITIncidentSubCategoriesExcelExporter.ExportToFile(tblITIncidentSubCategoryListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TblITIncidentSubCategories)]
			public async Task<List<TblITIncidentSubCategoryTblITIncidentCategoryLookupTableDto>> GetAllTblITIncidentCategoryForTableDropdown()
			{
				return await _lookup_tblITIncidentCategoryRepository.GetAll()
					.Select(tblITIncidentCategory => new TblITIncidentSubCategoryTblITIncidentCategoryLookupTableDto
					{
						Id = tblITIncidentCategory.Id,
						DisplayName = tblITIncidentCategory == null || tblITIncidentCategory.IncidentCategory == null ? "" : tblITIncidentCategory.IncidentCategory.ToString()
					}).ToListAsync();
			}
							
    }
}