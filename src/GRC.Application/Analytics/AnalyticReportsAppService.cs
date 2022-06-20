using GRC.Authorization.Users;
					using System.Collections.Generic;
using Abp.Organizations;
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
	[AbpAuthorize(AppPermissions.Pages_AnalyticReports)]
    public class AnalyticReportsAppService : GRCAppServiceBase, IAnalyticReportsAppService
    {
		 private readonly IRepository<AnalyticReport> _analyticReportRepository;
		 private readonly IAnalyticReportsExcelExporter _analyticReportsExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		private readonly IRepository<AnalyticReportDetail> _analyticReportDetailRepository;

		private readonly IRepository<AnayticsCategory> _anayticsCategoryRepository;

		public AnalyticReportsAppService(IRepository<AnayticsCategory> anayticsCategoryRepository, IRepository<AnalyticReportDetail> analyticReportDetailRepository,IRepository<AnalyticReport> analyticReportRepository, IAnalyticReportsExcelExporter analyticReportsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository) 
		  {
			_analyticReportRepository = analyticReportRepository;
			_analyticReportsExcelExporter = analyticReportsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
			_analyticReportDetailRepository = analyticReportDetailRepository;
			_anayticsCategoryRepository = anayticsCategoryRepository;


		}

		public async Task<PagedResultDto<GetAnalyticReportForViewDto>> GetAll(GetAllAnalyticReportsInput input)
         {
			
			var filteredAnalyticReports = _analyticReportRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ReportName.Contains(input.Filter) || e.StartPeriod.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ReportNameFilter),  e => e.ReportName == input.ReportNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.StartPeriodFilter),  e => e.StartPeriod == input.StartPeriodFilter)
						.WhereIf(input.MinFromFilter != null, e => e.From >= input.MinFromFilter)
						.WhereIf(input.MaxFromFilter != null, e => e.From <= input.MaxFromFilter)
						.WhereIf(input.MinToFilter != null, e => e.To >= input.MinToFilter)
						.WhereIf(input.MaxToFilter != null, e => e.To <= input.MaxToFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

			var pagedAndFilteredAnalyticReports = filteredAnalyticReports
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var analyticReports = from o in pagedAndFilteredAnalyticReports
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAnalyticReportForViewDto() {
							AnalyticReport = new AnalyticReportDto
							{
                                ReportName = o.ReportName,
                                StartPeriod = o.StartPeriod,
                                From = o.From,
                                To = o.To,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString()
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
										  where ar.Id==id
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

		    if (output.AnalyticReport.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AnalyticReport.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.AnalyticReport.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.AnalyticReport.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AnalyticReports_Edit)]
		 public async Task<GetAnalyticReportForEditOutput> GetAnalyticReportForEdit(EntityDto input)
         {
            var analyticReport = await _analyticReportRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAnalyticReportForEditOutput {AnalyticReport = ObjectMapper.Map<CreateOrEditAnalyticReportDto>(analyticReport)};

		    if (output.AnalyticReport.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AnalyticReport.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.AnalyticReport.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.AnalyticReport.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
			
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
			var detail = (from ar in _analyticReportDetailRepository.GetAll()
						  where ar.AnalyticReportId == input.Id
						  select ar).ToList();
			foreach(var itm in detail)
            {
				await _analyticReportDetailRepository.DeleteAsync(itm);

			}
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
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ReportName.Contains(input.Filter) || e.StartPeriod.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ReportNameFilter),  e => e.ReportName == input.ReportNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.StartPeriodFilter),  e => e.StartPeriod == input.StartPeriodFilter)
						.WhereIf(input.MinFromFilter != null, e => e.From >= input.MinFromFilter)
						.WhereIf(input.MaxFromFilter != null, e => e.From <= input.MaxFromFilter)
						.WhereIf(input.MinToFilter != null, e => e.To >= input.MinToFilter)
						.WhereIf(input.MaxToFilter != null, e => e.To <= input.MaxToFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

			var query = (from o in filteredAnalyticReports
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAnalyticReportForViewDto() { 
							AnalyticReport = new AnalyticReportDto
							{
                                ReportName = o.ReportName,
                                StartPeriod = o.StartPeriod,
                                From = o.From,
                                To = o.To,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString()
						 });


            var analyticReportListDtos = await query.ToListAsync();

            return _analyticReportsExcelExporter.ExportToFile(analyticReportListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_AnalyticReports)]
			public async Task<List<AnalyticReportUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new AnalyticReportUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_AnalyticReports)]
			public async Task<List<AnalyticReportOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new AnalyticReportOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}
							
    }
}