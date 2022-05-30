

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
	[AbpAuthorize(AppPermissions.Pages_AnalyticReports)]
    public class AnalyticReportsAppService : GRCAppServiceBase, IAnalyticReportsAppService
    {
		 private readonly IRepository<AnalyticReport> _analyticReportRepository;
		 private readonly IAnalyticReportsExcelExporter _analyticReportsExcelExporter;

        private readonly IRepository<AnalyticReportDetail> _analyticReportDetailRepository;

        private readonly IRepository<AnayticsCategory> _anayticsCategoryRepository;


        public AnalyticReportsAppService(IRepository<AnayticsCategory> anayticsCategoryRepository,IRepository<AnalyticReportDetail> analyticReportDetailRepository,IRepository<AnalyticReport> analyticReportRepository, IAnalyticReportsExcelExporter analyticReportsExcelExporter ) 
		  {
			_analyticReportRepository = analyticReportRepository;
			_analyticReportsExcelExporter = analyticReportsExcelExporter;
            _analyticReportDetailRepository = analyticReportDetailRepository;
            _anayticsCategoryRepository = anayticsCategoryRepository;


          }

		 public async Task<PagedResultDto<GetAnalyticReportForViewDto>> GetAll(GetAllAnalyticReportsInput input)
         {
			
			var filteredAnalyticReports = _analyticReportRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ReportName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ReportNameFilter),  e => e.ReportName == input.ReportNameFilter);

			var pagedAndFilteredAnalyticReports = filteredAnalyticReports
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var analyticReports = from o in pagedAndFilteredAnalyticReports
                         select new GetAnalyticReportForViewDto() {
							AnalyticReport = new AnalyticReportDto
							{
                                ReportName = o.ReportName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredAnalyticReports.CountAsync();

            return new PagedResultDto<GetAnalyticReportForViewDto>(
                totalCount,
                await analyticReports.ToListAsync()
            );
         }

        public async Task<ListResultDto<AnayticsCategoryDto>> GetAllCategory(int id)
        {
            var anayticsCategory = await (from ar in _analyticReportRepository.GetAll()
                                    join ard in _analyticReportDetailRepository.GetAll() on ar.Id equals ard.AnalyticReportId
                                    join ac in _anayticsCategoryRepository.GetAll() on ard.AnayticsCategoryId equals ac.Id
                                    select new AnayticsCategoryDto
                                    {
                                        DisplayName = ac.DisplayName,
                                        Description = ac.Description,
                                        Id = ac.Id
                                    }).ToListAsync();


            return new ListResultDto<AnayticsCategoryDto>(anayticsCategory);
        }

        public async Task<GetAnalyticReportForViewDto> GetAnalyticReportForView(int id)
         {
            var analyticReport = await _analyticReportRepository.GetAsync(id);

            var output = new GetAnalyticReportForViewDto { AnalyticReport = ObjectMapper.Map<AnalyticReportDto>(analyticReport) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AnalyticReports_Edit)]
		 public async Task<GetAnalyticReportForEditOutput> GetAnalyticReportForEdit(EntityDto input)
         {
            var analyticReport = await _analyticReportRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAnalyticReportForEditOutput {AnalyticReport = ObjectMapper.Map<CreateOrEditAnalyticReportDto>(analyticReport)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditAnalyticReportDto input)
         {
            //         if(input.Id == null){
            //	await Create(input);
            //}
            //else{
            //	await Update(input);
            //}

            var analyticReport = ObjectMapper.Map<AnalyticReport>(input);


            if (AbpSession.TenantId != null)
            {
                analyticReport.TenantId = (int?)AbpSession.TenantId;
            }


            var id = await _analyticReportRepository.InsertOrUpdateAndGetIdAsync(analyticReport);
            foreach (var item in input.MemberedTeam)
            {


                var AnalyticReportDetail = new AnalyticReportDetail();
                AnalyticReportDetail.AnalyticReportId = id;
                AnalyticReportDetail.AnayticsCategoryId = Convert.ToInt32(item);
                if (AbpSession.TenantId != null)
                {
                    AnalyticReportDetail.TenantId = (int?)AbpSession.TenantId;
                }

                await _analyticReportDetailRepository.InsertOrUpdateAsync(AnalyticReportDetail);
            }
            return id;
        }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticReports_Create)]
		 protected virtual async Task Create(CreateOrEditAnalyticReportDto input)
         {
            var analyticReport = ObjectMapper.Map<AnalyticReport>(input);

			
			if (AbpSession.TenantId != null)
			{
				analyticReport.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _analyticReportRepository.InsertAsync(analyticReport);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticReports_Edit)]
		 protected virtual async Task Update(CreateOrEditAnalyticReportDto input)
         {
            var analyticReport = await _analyticReportRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, analyticReport);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticReports_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _analyticReportRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAnalyticReportsToExcel(GetAllAnalyticReportsForExcelInput input)
         {
			
			var filteredAnalyticReports = _analyticReportRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ReportName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ReportNameFilter),  e => e.ReportName == input.ReportNameFilter);

			var query = (from o in filteredAnalyticReports
                         select new GetAnalyticReportForViewDto() { 
							AnalyticReport = new AnalyticReportDto
							{
                                ReportName = o.ReportName,
                                Id = o.Id
							}
						 });


            var analyticReportListDtos = await query.ToListAsync();

            return _analyticReportsExcelExporter.ExportToFile(analyticReportListDtos);
         }


    }
}