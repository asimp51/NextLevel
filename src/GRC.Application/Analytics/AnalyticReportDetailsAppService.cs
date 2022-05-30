using GRC.Analytics;
					using System.Collections.Generic;
using GRC.Analytics;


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
	[AbpAuthorize(AppPermissions.Pages_AnalyticReportDetails)]
    public class AnalyticReportDetailsAppService : GRCAppServiceBase, IAnalyticReportDetailsAppService
    {
		 private readonly IRepository<AnalyticReportDetail> _analyticReportDetailRepository;
		 private readonly IAnalyticReportDetailsExcelExporter _analyticReportDetailsExcelExporter;
		 private readonly IRepository<AnalyticReport,int> _lookup_analyticReportRepository;
		 private readonly IRepository<AnayticsCategory,int> _lookup_anayticsCategoryRepository;
		 

		  public AnalyticReportDetailsAppService(IRepository<AnalyticReportDetail> analyticReportDetailRepository, IAnalyticReportDetailsExcelExporter analyticReportDetailsExcelExporter , IRepository<AnalyticReport, int> lookup_analyticReportRepository, IRepository<AnayticsCategory, int> lookup_anayticsCategoryRepository) 
		  {
			_analyticReportDetailRepository = analyticReportDetailRepository;
			_analyticReportDetailsExcelExporter = analyticReportDetailsExcelExporter;
			_lookup_analyticReportRepository = lookup_analyticReportRepository;
		_lookup_anayticsCategoryRepository = lookup_anayticsCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetAnalyticReportDetailForViewDto>> GetAll(GetAllAnalyticReportDetailsInput input)
         {
			
			var filteredAnalyticReportDetails = _analyticReportDetailRepository.GetAll()
						.Include( e => e.AnalyticReportFk)
						.Include( e => e.AnayticsCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticReportReportNameFilter), e => e.AnalyticReportFk != null && e.AnalyticReportFk.ReportName == input.AnalyticReportReportNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnayticsCategoryDisplayNameFilter), e => e.AnayticsCategoryFk != null && e.AnayticsCategoryFk.DisplayName == input.AnayticsCategoryDisplayNameFilter);

			var pagedAndFilteredAnalyticReportDetails = filteredAnalyticReportDetails
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var analyticReportDetails = from o in pagedAndFilteredAnalyticReportDetails
                         join o1 in _lookup_analyticReportRepository.GetAll() on o.AnalyticReportId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_anayticsCategoryRepository.GetAll() on o.AnayticsCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAnalyticReportDetailForViewDto() {
							AnalyticReportDetail = new AnalyticReportDetailDto
							{
                                Id = o.Id
							},
                         	AnalyticReportReportName = s1 == null || s1.ReportName == null ? "" : s1.ReportName.ToString(),
                         	AnayticsCategoryDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString()
						};

            var totalCount = await filteredAnalyticReportDetails.CountAsync();

            return new PagedResultDto<GetAnalyticReportDetailForViewDto>(
                totalCount,
                await analyticReportDetails.ToListAsync()
            );
         }
		 
		 public async Task<GetAnalyticReportDetailForViewDto> GetAnalyticReportDetailForView(int id)
         {
            var analyticReportDetail = await _analyticReportDetailRepository.GetAsync(id);

            var output = new GetAnalyticReportDetailForViewDto { AnalyticReportDetail = ObjectMapper.Map<AnalyticReportDetailDto>(analyticReportDetail) };

		    if (output.AnalyticReportDetail.AnalyticReportId != null)
            {
                var _lookupAnalyticReport = await _lookup_analyticReportRepository.FirstOrDefaultAsync((int)output.AnalyticReportDetail.AnalyticReportId);
                output.AnalyticReportReportName = _lookupAnalyticReport?.ReportName?.ToString();
            }

		    if (output.AnalyticReportDetail.AnayticsCategoryId != null)
            {
                var _lookupAnayticsCategory = await _lookup_anayticsCategoryRepository.FirstOrDefaultAsync((int)output.AnalyticReportDetail.AnayticsCategoryId);
                output.AnayticsCategoryDisplayName = _lookupAnayticsCategory?.DisplayName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AnalyticReportDetails_Edit)]
		 public async Task<GetAnalyticReportDetailForEditOutput> GetAnalyticReportDetailForEdit(EntityDto input)
         {
            var analyticReportDetail = await _analyticReportDetailRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAnalyticReportDetailForEditOutput {AnalyticReportDetail = ObjectMapper.Map<CreateOrEditAnalyticReportDetailDto>(analyticReportDetail)};

		    if (output.AnalyticReportDetail.AnalyticReportId != null)
            {
                var _lookupAnalyticReport = await _lookup_analyticReportRepository.FirstOrDefaultAsync((int)output.AnalyticReportDetail.AnalyticReportId);
                output.AnalyticReportReportName = _lookupAnalyticReport?.ReportName?.ToString();
            }

		    if (output.AnalyticReportDetail.AnayticsCategoryId != null)
            {
                var _lookupAnayticsCategory = await _lookup_anayticsCategoryRepository.FirstOrDefaultAsync((int)output.AnalyticReportDetail.AnayticsCategoryId);
                output.AnayticsCategoryDisplayName = _lookupAnayticsCategory?.DisplayName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditAnalyticReportDetailDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticReportDetails_Create)]
		 protected virtual async Task Create(CreateOrEditAnalyticReportDetailDto input)
         {
            var analyticReportDetail = ObjectMapper.Map<AnalyticReportDetail>(input);

			
			if (AbpSession.TenantId != null)
			{
				analyticReportDetail.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _analyticReportDetailRepository.InsertAsync(analyticReportDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticReportDetails_Edit)]
		 protected virtual async Task Update(CreateOrEditAnalyticReportDetailDto input)
         {
            var analyticReportDetail = await _analyticReportDetailRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, analyticReportDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticReportDetails_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _analyticReportDetailRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAnalyticReportDetailsToExcel(GetAllAnalyticReportDetailsForExcelInput input)
         {
			
			var filteredAnalyticReportDetails = _analyticReportDetailRepository.GetAll()
						.Include( e => e.AnalyticReportFk)
						.Include( e => e.AnayticsCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticReportReportNameFilter), e => e.AnalyticReportFk != null && e.AnalyticReportFk.ReportName == input.AnalyticReportReportNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnayticsCategoryDisplayNameFilter), e => e.AnayticsCategoryFk != null && e.AnayticsCategoryFk.DisplayName == input.AnayticsCategoryDisplayNameFilter);

			var query = (from o in filteredAnalyticReportDetails
                         join o1 in _lookup_analyticReportRepository.GetAll() on o.AnalyticReportId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_anayticsCategoryRepository.GetAll() on o.AnayticsCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAnalyticReportDetailForViewDto() { 
							AnalyticReportDetail = new AnalyticReportDetailDto
							{
                                Id = o.Id
							},
                         	AnalyticReportReportName = s1 == null || s1.ReportName == null ? "" : s1.ReportName.ToString(),
                         	AnayticsCategoryDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString()
						 });


            var analyticReportDetailListDtos = await query.ToListAsync();

            return _analyticReportDetailsExcelExporter.ExportToFile(analyticReportDetailListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_AnalyticReportDetails)]
			public async Task<List<AnalyticReportDetailAnalyticReportLookupTableDto>> GetAllAnalyticReportForTableDropdown()
			{
				return await _lookup_analyticReportRepository.GetAll()
					.Select(analyticReport => new AnalyticReportDetailAnalyticReportLookupTableDto
					{
						Id = analyticReport.Id,
						DisplayName = analyticReport == null || analyticReport.ReportName == null ? "" : analyticReport.ReportName.ToString()
					}).ToListAsync();
			}
							

		[AbpAuthorize(AppPermissions.Pages_AnalyticReportDetails)]
         public async Task<PagedResultDto<AnalyticReportDetailAnayticsCategoryLookupTableDto>> GetAllAnayticsCategoryForLookupTable(GetAllForLookupTableInput input)
         {
             var query = _lookup_anayticsCategoryRepository.GetAll().WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                   e=> e.DisplayName != null && e.DisplayName.Contains(input.Filter)
                );

            var totalCount = await query.CountAsync();

            var anayticsCategoryList = await query
                .PageBy(input)
                .ToListAsync();

			var lookupTableDtoList = new List<AnalyticReportDetailAnayticsCategoryLookupTableDto>();
			foreach(var anayticsCategory in anayticsCategoryList){
				lookupTableDtoList.Add(new AnalyticReportDetailAnayticsCategoryLookupTableDto
				{
					Id = anayticsCategory.Id,
					DisplayName = anayticsCategory.DisplayName?.ToString()
				});
			}

            return new PagedResultDto<AnalyticReportDetailAnayticsCategoryLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
         }
    }
}