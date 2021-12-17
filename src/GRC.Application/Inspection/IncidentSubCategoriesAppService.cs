using GRC.Inspection;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_IncidentSubCategories)]
    public class IncidentSubCategoriesAppService : GRCAppServiceBase, IIncidentSubCategoriesAppService
    {
		 private readonly IRepository<IncidentSubCategory> _incidentSubCategoryRepository;
		 private readonly IIncidentSubCategoriesExcelExporter _incidentSubCategoriesExcelExporter;
		 private readonly IRepository<IncidentCategory,int> _lookup_incidentCategoryRepository;
		 

		  public IncidentSubCategoriesAppService(IRepository<IncidentSubCategory> incidentSubCategoryRepository, IIncidentSubCategoriesExcelExporter incidentSubCategoriesExcelExporter , IRepository<IncidentCategory, int> lookup_incidentCategoryRepository) 
		  {
			_incidentSubCategoryRepository = incidentSubCategoryRepository;
			_incidentSubCategoriesExcelExporter = incidentSubCategoriesExcelExporter;
			_lookup_incidentCategoryRepository = lookup_incidentCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentSubCategoryForViewDto>> GetAll(GetAllIncidentSubCategoriesInput input)
         {
			
			var filteredIncidentSubCategories = _incidentSubCategoryRepository.GetAll()
						.Include( e => e.IncidentCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Fonticon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FonticonFilter),  e => e.Fonticon == input.FonticonFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryCategoryNameFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.CategoryName == input.IncidentCategoryCategoryNameFilter);

			var pagedAndFilteredIncidentSubCategories = filteredIncidentSubCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentSubCategories = from o in pagedAndFilteredIncidentSubCategories
                         join o1 in _lookup_incidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentSubCategoryForViewDto() {
							IncidentSubCategory = new IncidentSubCategoryDto
							{
                                Name = o.Name,
                                Fonticon = o.Fonticon,
                                Id = o.Id
							},
                         	IncidentCategoryCategoryName = s1 == null || s1.CategoryName == null ? "" : s1.CategoryName.ToString()
						};

            var totalCount = await filteredIncidentSubCategories.CountAsync();

            return new PagedResultDto<GetIncidentSubCategoryForViewDto>(
                totalCount,
                await incidentSubCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentSubCategoryForViewDto> GetIncidentSubCategoryForView(int id)
         {
            var incidentSubCategory = await _incidentSubCategoryRepository.GetAsync(id);

            var output = new GetIncidentSubCategoryForViewDto { IncidentSubCategory = ObjectMapper.Map<IncidentSubCategoryDto>(incidentSubCategory) };

		    if (output.IncidentSubCategory.IncidentCategoryId != null)
            {
                var _lookupIncidentCategory = await _lookup_incidentCategoryRepository.FirstOrDefaultAsync((int)output.IncidentSubCategory.IncidentCategoryId);
                output.IncidentCategoryCategoryName = _lookupIncidentCategory?.CategoryName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentSubCategories_Edit)]
		 public async Task<GetIncidentSubCategoryForEditOutput> GetIncidentSubCategoryForEdit(EntityDto input)
         {
            var incidentSubCategory = await _incidentSubCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentSubCategoryForEditOutput {IncidentSubCategory = ObjectMapper.Map<CreateOrEditIncidentSubCategoryDto>(incidentSubCategory)};

		    if (output.IncidentSubCategory.IncidentCategoryId != null)
            {
                var _lookupIncidentCategory = await _lookup_incidentCategoryRepository.FirstOrDefaultAsync((int)output.IncidentSubCategory.IncidentCategoryId);
                output.IncidentCategoryCategoryName = _lookupIncidentCategory?.CategoryName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentSubCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentSubCategories_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentSubCategoryDto input)
         {
            var incidentSubCategory = ObjectMapper.Map<IncidentSubCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentSubCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentSubCategoryRepository.InsertAsync(incidentSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentSubCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentSubCategoryDto input)
         {
            var incidentSubCategory = await _incidentSubCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentSubCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentSubCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentSubCategoriesToExcel(GetAllIncidentSubCategoriesForExcelInput input)
         {
			
			var filteredIncidentSubCategories = _incidentSubCategoryRepository.GetAll()
						.Include( e => e.IncidentCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Fonticon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FonticonFilter),  e => e.Fonticon == input.FonticonFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryCategoryNameFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.CategoryName == input.IncidentCategoryCategoryNameFilter);

			var query = (from o in filteredIncidentSubCategories
                         join o1 in _lookup_incidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentSubCategoryForViewDto() { 
							IncidentSubCategory = new IncidentSubCategoryDto
							{
                                Name = o.Name,
                                Fonticon = o.Fonticon,
                                Id = o.Id
							},
                         	IncidentCategoryCategoryName = s1 == null || s1.CategoryName == null ? "" : s1.CategoryName.ToString()
						 });


            var incidentSubCategoryListDtos = await query.ToListAsync();

            return _incidentSubCategoriesExcelExporter.ExportToFile(incidentSubCategoryListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentSubCategories)]
			public async Task<List<IncidentSubCategoryIncidentCategoryLookupTableDto>> GetAllIncidentCategoryForTableDropdown()
			{
				return await _lookup_incidentCategoryRepository.GetAll()
					.Select(incidentCategory => new IncidentSubCategoryIncidentCategoryLookupTableDto
					{
						Id = incidentCategory.Id,
						DisplayName = incidentCategory == null || incidentCategory.CategoryName == null ? "" : incidentCategory.CategoryName.ToString()
					}).ToListAsync();
			}
							
    }
}