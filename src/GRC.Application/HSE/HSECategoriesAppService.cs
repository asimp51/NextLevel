

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Exporting;
using GRC.HSE.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;

namespace GRC.HSE
{
	[AbpAuthorize(AppPermissions.Pages_HSECategories)]
    public class HSECategoriesAppService : GRCAppServiceBase, IHSECategoriesAppService
    {
		 private readonly IRepository<HSECategory> _hseCategoryRepository;
		 private readonly IHSECategoriesExcelExporter _hseCategoriesExcelExporter;
		 

		  public HSECategoriesAppService(IRepository<HSECategory> hseCategoryRepository, IHSECategoriesExcelExporter hseCategoriesExcelExporter ) 
		  {
			_hseCategoryRepository = hseCategoryRepository;
			_hseCategoriesExcelExporter = hseCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetHSECategoryForViewDto>> GetAll(GetAllHSECategoriesInput input)
         {
			
			var filteredHSECategories = _hseCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Unit.Contains(input.Filter) || e.Fonticon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
						.WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UnitFilter),  e => e.Unit == input.UnitFilter);
			//	.WhereIf(!string.IsNullOrWhiteSpace(input.FonticonFilter),  e => e.Fonticon == input.FonticonFilter)
			//	.WhereIf(input.IsShowFilter > -1,  e => (input.IsShowFilter == 1 && e.IsShow) || (input.IsShowFilter == 0 && !e.IsShow) )

			var pagedAndFilteredHSECategories = filteredHSECategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var hseCategories = from o in pagedAndFilteredHSECategories
                         select new GetHSECategoryForViewDto() {
							HSECategory = new HSECategoryDto
							{
                                Name = o.Name,
                                Type = o.Type,
                                Unit = o.Unit,
                                Fonticon = o.Fonticon,
                                IsShow = o.IsShow,
                                Id = o.Id,
								Favorite=o.Favorite,
								Impact=o.Impact,
								Frequency=o.Frequency,
								Goal=o.Goal
							}
						};

            var totalCount = await filteredHSECategories.CountAsync();

            return new PagedResultDto<GetHSECategoryForViewDto>(
                totalCount,
                await hseCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetHSECategoryForViewDto> GetHSECategoryForView(int id)
         {
            var hseCategory = await _hseCategoryRepository.GetAsync(id);

            var output = new GetHSECategoryForViewDto { HSECategory = ObjectMapper.Map<HSECategoryDto>(hseCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_HSECategories_Edit)]
		 public async Task<GetHSECategoryForEditOutput> GetHSECategoryForEdit(EntityDto input)
         {
            var hseCategory = await _hseCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetHSECategoryForEditOutput {HSECategory = ObjectMapper.Map<CreateOrEditHSECategoryDto>(hseCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditHSECategoryDto input)
         {
			var FavCount = await _hseCategoryRepository.GetAll().Where(c => c.Favorite == true).CountAsync();
			if (FavCount < 6 || input.Id!=null)
			{
				if (input.Id == null)
				{
					await Create(input);
				}
				else
				{
					await Update(input);
				}
			}
            else
            {
				throw new UserFriendlyException(L("YouCannotAddMoreThan6ToFavorite"));
			}
		}

		 [AbpAuthorize(AppPermissions.Pages_HSECategories_Create)]
		 protected virtual async Task Create(CreateOrEditHSECategoryDto input)
         {
            var hseCategory = ObjectMapper.Map<HSECategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				hseCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _hseCategoryRepository.InsertAsync(hseCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_HSECategories_Edit)]
		 protected virtual async Task Update(CreateOrEditHSECategoryDto input)
         {
            var hseCategory = await _hseCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, hseCategory);
         }

		public async Task<object> UpdateCategory(CreateOrEditHSECategoryDto input)
		{
			var hseCategory = await _hseCategoryRepository.FirstOrDefaultAsync((int)input.Id);
			hseCategory.IsShow = input.IsShow;
			return await _hseCategoryRepository.InsertOrUpdateAsync(hseCategory);
		}
		public async Task<object> UpdateCategory1(CreateOrEditHSECategoryDto input)
		{
			var hseCategory = await _hseCategoryRepository.FirstOrDefaultAsync((int)input.Id);
			var FavCount = await _hseCategoryRepository.GetAll().Where(c => c.Favorite == true).CountAsync();
			if (FavCount < 6 ||  hseCategory.Favorite==true)
			{
				hseCategory.Favorite = input.Favorite;
				return await _hseCategoryRepository.InsertOrUpdateAsync(hseCategory);
			}
			else
			{
				return  new UserFriendlyException(L("YouCannotAddMoreThan6ToFavorite"));
			}
		}
		[AbpAuthorize(AppPermissions.Pages_HSECategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _hseCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetHSECategoriesToExcel(GetAllHSECategoriesForExcelInput input)
         {
			
			var filteredHSECategories = _hseCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Unit.Contains(input.Filter) || e.Fonticon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
						.WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UnitFilter),  e => e.Unit == input.UnitFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FonticonFilter),  e => e.Fonticon == input.FonticonFilter)
						.WhereIf(input.IsShowFilter > -1,  e => (input.IsShowFilter == 1 && e.IsShow) || (input.IsShowFilter == 0 && !e.IsShow) );

			var query = (from o in filteredHSECategories
                         select new GetHSECategoryForViewDto() { 
							HSECategory = new HSECategoryDto
							{
                                Name = o.Name,
                                Type = o.Type,
                                Unit = o.Unit,
                                Fonticon = o.Fonticon,
                                IsShow = o.IsShow,
                                Id = o.Id
							}
						 });


            var hseCategoryListDtos = await query.ToListAsync();

            return _hseCategoriesExcelExporter.ExportToFile(hseCategoryListDtos);
         }


    }
}