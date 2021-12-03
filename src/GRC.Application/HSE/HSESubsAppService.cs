using GRC.HSE;
					using System.Collections.Generic;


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

namespace GRC.HSE
{
	[AbpAuthorize(AppPermissions.Pages_HSESubs)]
    public class HSESubsAppService : GRCAppServiceBase, IHSESubsAppService
    {
		 private readonly IRepository<HSESub> _hseSubRepository;
		 private readonly IHSESubsExcelExporter _hseSubsExcelExporter;
		 private readonly IRepository<HSECategory,int> _lookup_hseCategoryRepository;
		 

		  public HSESubsAppService(IRepository<HSESub> hseSubRepository, IHSESubsExcelExporter hseSubsExcelExporter , IRepository<HSECategory, int> lookup_hseCategoryRepository) 
		  {
			_hseSubRepository = hseSubRepository;
			_hseSubsExcelExporter = hseSubsExcelExporter;
			_lookup_hseCategoryRepository = lookup_hseCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetHSESubForViewDto>> GetAll(GetAllHSESubsInput input)
         {
			
			var filteredHSESubs = _hseSubRepository.GetAll()
						.Include( e => e.HSECategoryFk)
						//.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Unit.Contains(input.Filter))
						.WhereIf(input.MinHSEMainIdFilter != null, e => e.HSEMainId >= input.MinHSEMainIdFilter)
						.WhereIf(input.MaxHSEMainIdFilter != null, e => e.HSEMainId <= input.MaxHSEMainIdFilter)
						.WhereIf(input.UnitFilter != null,  e => e.Unit == input.UnitFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.HSECategoryNameFilter), e => e.HSECategoryFk != null && e.HSECategoryFk.Name == input.HSECategoryNameFilter);

			var pagedAndFilteredHSESubs = filteredHSESubs
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var hseSubs = from o in pagedAndFilteredHSESubs
                         join o1 in _lookup_hseCategoryRepository.GetAll() on o.HSECategoryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetHSESubForViewDto() {
							HSESub = new HSESubDto
							{
                                HSEMainId = o.HSEMainId,
                                Unit = o.Unit,
                                Id = o.Id
							},
                         	HSECategoryName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						};

            var totalCount = await filteredHSESubs.CountAsync();

            return new PagedResultDto<GetHSESubForViewDto>(
                totalCount,
                await hseSubs.ToListAsync()
            );
         }
		 
		 public async Task<GetHSESubForViewDto> GetHSESubForView(int id)
         {
            var hseSub = await _hseSubRepository.GetAsync(id);

            var output = new GetHSESubForViewDto { HSESub = ObjectMapper.Map<HSESubDto>(hseSub) };

		    if (output.HSESub.HSECategoryId != null)
            {
                var _lookupHSECategory = await _lookup_hseCategoryRepository.FirstOrDefaultAsync((int)output.HSESub.HSECategoryId);
                output.HSECategoryName = _lookupHSECategory?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_HSESubs_Edit)]
		 public async Task<GetHSESubForEditOutput> GetHSESubForEdit(EntityDto input)
         {
            var hseSub = await _hseSubRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetHSESubForEditOutput {HSESub = ObjectMapper.Map<CreateOrEditHSESubDto>(hseSub)};

		    if (output.HSESub.HSECategoryId != null)
            {
                var _lookupHSECategory = await _lookup_hseCategoryRepository.FirstOrDefaultAsync((int)output.HSESub.HSECategoryId);
                output.HSECategoryName = _lookupHSECategory?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditHSESubDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_HSESubs_Create)]
		 protected virtual async Task Create(CreateOrEditHSESubDto input)
         {
            var hseSub = ObjectMapper.Map<HSESub>(input);

			
			if (AbpSession.TenantId != null)
			{
				hseSub.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _hseSubRepository.InsertAsync(hseSub);
         }

		 [AbpAuthorize(AppPermissions.Pages_HSESubs_Edit)]
		 protected virtual async Task Update(CreateOrEditHSESubDto input)
         {
            var hseSub = await _hseSubRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, hseSub);
         }

		 [AbpAuthorize(AppPermissions.Pages_HSESubs_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _hseSubRepository.DeleteAsync(input.Id);
         } 

		//public async Task<FileDto> GetHSESubsToExcel(GetAllHSESubsForExcelInput input)
  //       {
			
		//	var filteredHSESubs = _hseSubRepository.GetAll()
		//				.Include( e => e.HSECategoryFk)
		//				.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Unit.Contains(input.Filter))
		//				.WhereIf(input.MinHSEMainIdFilter != null, e => e.HSEMainId >= input.MinHSEMainIdFilter)
		//				.WhereIf(input.MaxHSEMainIdFilter != null, e => e.HSEMainId <= input.MaxHSEMainIdFilter)
		//				.WhereIf(!string.IsNullOrWhiteSpace(input.UnitFilter),  e => e.Unit == input.UnitFilter)
		//				.WhereIf(!string.IsNullOrWhiteSpace(input.HSECategoryNameFilter), e => e.HSECategoryFk != null && e.HSECategoryFk.Name == input.HSECategoryNameFilter);

		//	var query = (from o in filteredHSESubs
  //                       join o1 in _lookup_hseCategoryRepository.GetAll() on o.HSECategoryId equals o1.Id into j1
  //                       from s1 in j1.DefaultIfEmpty()
                         
  //                       select new GetHSESubForViewDto() { 
		//					HSESub = new HSESubDto
		//					{
  //                              HSEMainId = o.HSEMainId,
  //                              Unit = o.Unit,
  //                              Id = o.Id
		//					},
  //                       	HSECategoryName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
		//				 });


  //          var hseSubListDtos = await query.ToListAsync();

  //          return _hseSubsExcelExporter.ExportToFile(hseSubListDtos);
  //       }


			[AbpAuthorize(AppPermissions.Pages_HSESubs)]
			public async Task<List<HSESubHSECategoryLookupTableDto>> GetAllHSECategoryForTableDropdown()
			{
				return await _lookup_hseCategoryRepository.GetAll()
					.Select(hseCategory => new HSESubHSECategoryLookupTableDto
					{
						Id = hseCategory.Id,
						DisplayName = hseCategory == null || hseCategory.Name == null ? "" : hseCategory.Name.ToString()
					}).ToListAsync();
			}
							
    }
}