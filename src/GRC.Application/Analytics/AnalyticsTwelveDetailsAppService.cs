using GRC.Analytics;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Analytics.Exporting;
using GRC.Analytics.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Analytics
{
	[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails)]
    public class AnalyticsTwelveDetailsAppService : GRCAppServiceBase, IAnalyticsTwelveDetailsAppService
    {
		 private readonly IRepository<AnalyticsTwelveDetail> _analyticsTwelveDetailRepository;
		 private readonly IAnalyticsTwelveDetailsExcelExporter _analyticsTwelveDetailsExcelExporter;
		 private readonly IRepository<AnalyticsTwelve,int> _lookup_analyticsTwelveRepository;
		 private readonly IRepository<AnayticsCategory,int> _lookup_anayticsCategoryRepository;
		 

		  public AnalyticsTwelveDetailsAppService(IRepository<AnalyticsTwelveDetail> analyticsTwelveDetailRepository, IAnalyticsTwelveDetailsExcelExporter analyticsTwelveDetailsExcelExporter , IRepository<AnalyticsTwelve, int> lookup_analyticsTwelveRepository, IRepository<AnayticsCategory, int> lookup_anayticsCategoryRepository) 
		  {
			_analyticsTwelveDetailRepository = analyticsTwelveDetailRepository;
			_analyticsTwelveDetailsExcelExporter = analyticsTwelveDetailsExcelExporter;
			_lookup_analyticsTwelveRepository = lookup_analyticsTwelveRepository;
		_lookup_anayticsCategoryRepository = lookup_anayticsCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetAnalyticsTwelveDetailForViewDto>> GetAll(GetAllAnalyticsTwelveDetailsInput input)
         {
			
			var filteredAnalyticsTwelveDetails = _analyticsTwelveDetailRepository.GetAll()
						.Include( e => e.AnalyticsTwelveFk)
						.Include( e => e.AnayticsCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Value.Contains(input.Filter))
						.WhereIf(input.MinCountFilter != null, e => e.Count >= input.MinCountFilter)
						.WhereIf(input.MaxCountFilter != null, e => e.Count <= input.MaxCountFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ValueFilter),  e => e.Value == input.ValueFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticsTwelveTitleFilter), e => e.AnalyticsTwelveFk != null && e.AnalyticsTwelveFk.Title == input.AnalyticsTwelveTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnayticsCategoryDisplayNameFilter), e => e.AnayticsCategoryFk != null && e.AnayticsCategoryFk.DisplayName == input.AnayticsCategoryDisplayNameFilter);

			var pagedAndFilteredAnalyticsTwelveDetails = filteredAnalyticsTwelveDetails
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var analyticsTwelveDetails = from o in pagedAndFilteredAnalyticsTwelveDetails
                         join o1 in _lookup_analyticsTwelveRepository.GetAll() on o.AnalyticsTwelveId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_anayticsCategoryRepository.GetAll() on o.AnayticsCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAnalyticsTwelveDetailForViewDto() {
							AnalyticsTwelveDetail = new AnalyticsTwelveDetailDto
							{
                                Count = o.Count,
                                Value = o.Value,
                                Id = o.Id
							},
                         	AnalyticsTwelveTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	AnayticsCategoryDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString()
						};

            var totalCount = await filteredAnalyticsTwelveDetails.CountAsync();

            return new PagedResultDto<GetAnalyticsTwelveDetailForViewDto>(
                totalCount,
                await analyticsTwelveDetails.ToListAsync()
            );
         }
		 
		 public async Task<GetAnalyticsTwelveDetailForViewDto> GetAnalyticsTwelveDetailForView(int id)
         {
            var analyticsTwelveDetail = await _analyticsTwelveDetailRepository.GetAsync(id);

            var output = new GetAnalyticsTwelveDetailForViewDto { AnalyticsTwelveDetail = ObjectMapper.Map<AnalyticsTwelveDetailDto>(analyticsTwelveDetail) };

		    if (output.AnalyticsTwelveDetail.AnalyticsTwelveId != null)
            {
                var _lookupAnalyticsTwelve = await _lookup_analyticsTwelveRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelveDetail.AnalyticsTwelveId);
                output.AnalyticsTwelveTitle = _lookupAnalyticsTwelve?.Title?.ToString();
            }

		    if (output.AnalyticsTwelveDetail.AnayticsCategoryId != null)
            {
                var _lookupAnayticsCategory = await _lookup_anayticsCategoryRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelveDetail.AnayticsCategoryId);
                output.AnayticsCategoryDisplayName = _lookupAnayticsCategory?.DisplayName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails_Edit)]
		 public async Task<GetAnalyticsTwelveDetailForEditOutput> GetAnalyticsTwelveDetailForEdit(EntityDto input)
         {
            var analyticsTwelveDetail = await _analyticsTwelveDetailRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAnalyticsTwelveDetailForEditOutput {AnalyticsTwelveDetail = ObjectMapper.Map<CreateOrEditAnalyticsTwelveDetailDto>(analyticsTwelveDetail)};

		    if (output.AnalyticsTwelveDetail.AnalyticsTwelveId != null)
            {
                var _lookupAnalyticsTwelve = await _lookup_analyticsTwelveRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelveDetail.AnalyticsTwelveId);
                output.AnalyticsTwelveTitle = _lookupAnalyticsTwelve?.Title?.ToString();
            }

		    if (output.AnalyticsTwelveDetail.AnayticsCategoryId != null)
            {
                var _lookupAnayticsCategory = await _lookup_anayticsCategoryRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelveDetail.AnayticsCategoryId);
                output.AnayticsCategoryDisplayName = _lookupAnayticsCategory?.DisplayName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditAnalyticsTwelveDetailDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails_Create)]
		 protected virtual async Task Create(CreateOrEditAnalyticsTwelveDetailDto input)
         {
            var analyticsTwelveDetail = ObjectMapper.Map<AnalyticsTwelveDetail>(input);

			
			if (AbpSession.TenantId != null)
			{
				analyticsTwelveDetail.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _analyticsTwelveDetailRepository.InsertAsync(analyticsTwelveDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails_Edit)]
		 protected virtual async Task Update(CreateOrEditAnalyticsTwelveDetailDto input)
         {
            var analyticsTwelveDetail = await _analyticsTwelveDetailRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, analyticsTwelveDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _analyticsTwelveDetailRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAnalyticsTwelveDetailsToExcel(GetAllAnalyticsTwelveDetailsForExcelInput input)
         {
			
			var filteredAnalyticsTwelveDetails = _analyticsTwelveDetailRepository.GetAll()
						.Include( e => e.AnalyticsTwelveFk)
						.Include( e => e.AnayticsCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Value.Contains(input.Filter))
						.WhereIf(input.MinCountFilter != null, e => e.Count >= input.MinCountFilter)
						.WhereIf(input.MaxCountFilter != null, e => e.Count <= input.MaxCountFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ValueFilter),  e => e.Value == input.ValueFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticsTwelveTitleFilter), e => e.AnalyticsTwelveFk != null && e.AnalyticsTwelveFk.Title == input.AnalyticsTwelveTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnayticsCategoryDisplayNameFilter), e => e.AnayticsCategoryFk != null && e.AnayticsCategoryFk.DisplayName == input.AnayticsCategoryDisplayNameFilter);

			var query = (from o in filteredAnalyticsTwelveDetails
                         join o1 in _lookup_analyticsTwelveRepository.GetAll() on o.AnalyticsTwelveId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_anayticsCategoryRepository.GetAll() on o.AnayticsCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAnalyticsTwelveDetailForViewDto() { 
							AnalyticsTwelveDetail = new AnalyticsTwelveDetailDto
							{
                                Count = o.Count,
                                Value = o.Value,
                                Id = o.Id
							},
                         	AnalyticsTwelveTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	AnayticsCategoryDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString()
						 });


            var analyticsTwelveDetailListDtos = await query.ToListAsync();

            return _analyticsTwelveDetailsExcelExporter.ExportToFile(analyticsTwelveDetailListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails)]
			public async Task<List<AnalyticsTwelveDetailAnalyticsTwelveLookupTableDto>> GetAllAnalyticsTwelveForTableDropdown()
			{
				return await _lookup_analyticsTwelveRepository.GetAll()
					.Select(analyticsTwelve => new AnalyticsTwelveDetailAnalyticsTwelveLookupTableDto
					{
						Id = analyticsTwelve.Id,
						DisplayName = analyticsTwelve == null || analyticsTwelve.Title == null ? "" : analyticsTwelve.Title.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails)]
			public async Task<List<AnalyticsTwelveDetailAnayticsCategoryLookupTableDto>> GetAllAnayticsCategoryForTableDropdown()
			{
				return await _lookup_anayticsCategoryRepository.GetAll()
					.Select(anayticsCategory => new AnalyticsTwelveDetailAnayticsCategoryLookupTableDto
					{
						Id = anayticsCategory.Id,
						DisplayName = anayticsCategory == null || anayticsCategory.DisplayName == null ? "" : anayticsCategory.DisplayName.ToString()
					}).ToListAsync();
			}
							
    }
}