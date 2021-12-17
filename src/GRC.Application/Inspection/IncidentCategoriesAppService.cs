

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
	[AbpAuthorize(AppPermissions.Pages_IncidentCategories)]
    public class IncidentCategoriesAppService : GRCAppServiceBase, IIncidentCategoriesAppService
    {
		 private readonly IRepository<IncidentCategory> _incidentCategoryRepository;
		 private readonly IIncidentCategoriesExcelExporter _incidentCategoriesExcelExporter;
		 

		  public IncidentCategoriesAppService(IRepository<IncidentCategory> incidentCategoryRepository, IIncidentCategoriesExcelExporter incidentCategoriesExcelExporter ) 
		  {
			_incidentCategoryRepository = incidentCategoryRepository;
			_incidentCategoriesExcelExporter = incidentCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentCategoryForViewDto>> GetAll(GetAllIncidentCategoriesInput input)
         {
			
			var filteredIncidentCategories = _incidentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.CategoryName.Contains(input.Filter) || e.Fonticon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CategoryNameFilter),  e => e.CategoryName == input.CategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FonticonFilter),  e => e.Fonticon == input.FonticonFilter)
						.WhereIf(input.IsShowFilter > -1,  e => (input.IsShowFilter == 1 && e.IsShow) || (input.IsShowFilter == 0 && !e.IsShow) )
						.WhereIf(input.FavoriteFilter > -1,  e => (input.FavoriteFilter == 1 && e.Favorite) || (input.FavoriteFilter == 0 && !e.Favorite) )
						.WhereIf(input.LinkedImageFilter > -1,  e => (input.LinkedImageFilter == 1 && e.LinkedImage) || (input.LinkedImageFilter == 0 && !e.LinkedImage) );

			var pagedAndFilteredIncidentCategories = filteredIncidentCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentCategories = from o in pagedAndFilteredIncidentCategories
                         select new GetIncidentCategoryForViewDto() {
							IncidentCategory = new IncidentCategoryDto
							{
                                CategoryName = o.CategoryName,
                                Fonticon = o.Fonticon,
                                IsShow = o.IsShow,
                                Favorite = o.Favorite,
                                LinkedImage = o.LinkedImage,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentCategories.CountAsync();

            return new PagedResultDto<GetIncidentCategoryForViewDto>(
                totalCount,
                await incidentCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentCategoryForViewDto> GetIncidentCategoryForView(int id)
         {
            var incidentCategory = await _incidentCategoryRepository.GetAsync(id);

            var output = new GetIncidentCategoryForViewDto { IncidentCategory = ObjectMapper.Map<IncidentCategoryDto>(incidentCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentCategories_Edit)]
		 public async Task<GetIncidentCategoryForEditOutput> GetIncidentCategoryForEdit(EntityDto input)
         {
            var incidentCategory = await _incidentCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentCategoryForEditOutput {IncidentCategory = ObjectMapper.Map<CreateOrEditIncidentCategoryDto>(incidentCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCategories_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentCategoryDto input)
         {
            var incidentCategory = ObjectMapper.Map<IncidentCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentCategoryRepository.InsertAsync(incidentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentCategoryDto input)
         {
            var incidentCategory = await _incidentCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentCategoriesToExcel(GetAllIncidentCategoriesForExcelInput input)
         {
			
			var filteredIncidentCategories = _incidentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.CategoryName.Contains(input.Filter) || e.Fonticon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CategoryNameFilter),  e => e.CategoryName == input.CategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FonticonFilter),  e => e.Fonticon == input.FonticonFilter)
						.WhereIf(input.IsShowFilter > -1,  e => (input.IsShowFilter == 1 && e.IsShow) || (input.IsShowFilter == 0 && !e.IsShow) )
						.WhereIf(input.FavoriteFilter > -1,  e => (input.FavoriteFilter == 1 && e.Favorite) || (input.FavoriteFilter == 0 && !e.Favorite) )
						.WhereIf(input.LinkedImageFilter > -1,  e => (input.LinkedImageFilter == 1 && e.LinkedImage) || (input.LinkedImageFilter == 0 && !e.LinkedImage) );

			var query = (from o in filteredIncidentCategories
                         select new GetIncidentCategoryForViewDto() { 
							IncidentCategory = new IncidentCategoryDto
							{
                                CategoryName = o.CategoryName,
                                Fonticon = o.Fonticon,
                                IsShow = o.IsShow,
                                Favorite = o.Favorite,
                                LinkedImage = o.LinkedImage,
                                Id = o.Id
							}
						 });


            var incidentCategoryListDtos = await query.ToListAsync();

            return _incidentCategoriesExcelExporter.ExportToFile(incidentCategoryListDtos);
         }


    }
}