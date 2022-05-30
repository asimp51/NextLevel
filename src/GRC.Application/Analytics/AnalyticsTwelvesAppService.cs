using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.HSE;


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
	[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
    public class AnalyticsTwelvesAppService : GRCAppServiceBase, IAnalyticsTwelvesAppService
    {
		 private readonly IRepository<AnalyticsTwelve> _analyticsTwelveRepository;
		 private readonly IAnalyticsTwelvesExcelExporter _analyticsTwelvesExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 private readonly IRepository<HSESite,int> _lookup_hseSiteRepository;
		 

		  public AnalyticsTwelvesAppService(IRepository<AnalyticsTwelve> analyticsTwelveRepository, IAnalyticsTwelvesExcelExporter analyticsTwelvesExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<HSESite, int> lookup_hseSiteRepository) 
		  {
			_analyticsTwelveRepository = analyticsTwelveRepository;
			_analyticsTwelvesExcelExporter = analyticsTwelvesExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_hseSiteRepository = lookup_hseSiteRepository;
		
		  }

		 public async Task<PagedResultDto<GetAnalyticsTwelveForViewDto>> GetAll(GetAllAnalyticsTwelvesInput input)
         {
			
			var filteredAnalyticsTwelves = _analyticsTwelveRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.HSESiteFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Period.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PeriodFilter),  e => e.Period == input.PeriodFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter);

			var pagedAndFilteredAnalyticsTwelves = filteredAnalyticsTwelves
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var analyticsTwelves = from o in pagedAndFilteredAnalyticsTwelves
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_hseSiteRepository.GetAll() on o.HSESiteId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetAnalyticsTwelveForViewDto() {
							AnalyticsTwelve = new AnalyticsTwelveDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Period = o.Period,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	HSESiteSiteName = s3 == null || s3.SiteName == null ? "" : s3.SiteName.ToString()
						};

            var totalCount = await filteredAnalyticsTwelves.CountAsync();

            return new PagedResultDto<GetAnalyticsTwelveForViewDto>(
                totalCount,
                await analyticsTwelves.ToListAsync()
            );
         }
		 
		 public async Task<GetAnalyticsTwelveForViewDto> GetAnalyticsTwelveForView(int id)
         {
            var analyticsTwelve = await _analyticsTwelveRepository.GetAsync(id);

            var output = new GetAnalyticsTwelveForViewDto { AnalyticsTwelve = ObjectMapper.Map<AnalyticsTwelveDto>(analyticsTwelve) };

		    if (output.AnalyticsTwelve.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AnalyticsTwelve.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.AnalyticsTwelve.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.AnalyticsTwelve.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.AnalyticsTwelve.HSESiteId != null)
            {
                var _lookupHSESite = await _lookup_hseSiteRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelve.HSESiteId);
                output.HSESiteSiteName = _lookupHSESite?.SiteName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves_Edit)]
		 public async Task<GetAnalyticsTwelveForEditOutput> GetAnalyticsTwelveForEdit(EntityDto input)
         {
            var analyticsTwelve = await _analyticsTwelveRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAnalyticsTwelveForEditOutput {AnalyticsTwelve = ObjectMapper.Map<CreateOrEditAnalyticsTwelveDto>(analyticsTwelve)};

		    if (output.AnalyticsTwelve.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AnalyticsTwelve.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.AnalyticsTwelve.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.AnalyticsTwelve.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.AnalyticsTwelve.HSESiteId != null)
            {
                var _lookupHSESite = await _lookup_hseSiteRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelve.HSESiteId);
                output.HSESiteSiteName = _lookupHSESite?.SiteName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditAnalyticsTwelveDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves_Create)]
		 protected virtual async Task Create(CreateOrEditAnalyticsTwelveDto input)
         {
            var analyticsTwelve = ObjectMapper.Map<AnalyticsTwelve>(input);

			
			if (AbpSession.TenantId != null)
			{
				analyticsTwelve.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _analyticsTwelveRepository.InsertAsync(analyticsTwelve);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves_Edit)]
		 protected virtual async Task Update(CreateOrEditAnalyticsTwelveDto input)
         {
            var analyticsTwelve = await _analyticsTwelveRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, analyticsTwelve);
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _analyticsTwelveRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAnalyticsTwelvesToExcel(GetAllAnalyticsTwelvesForExcelInput input)
         {
			
			var filteredAnalyticsTwelves = _analyticsTwelveRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.HSESiteFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Period.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PeriodFilter),  e => e.Period == input.PeriodFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter);

			var query = (from o in filteredAnalyticsTwelves
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_hseSiteRepository.GetAll() on o.HSESiteId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetAnalyticsTwelveForViewDto() { 
							AnalyticsTwelve = new AnalyticsTwelveDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Period = o.Period,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	HSESiteSiteName = s3 == null || s3.SiteName == null ? "" : s3.SiteName.ToString()
						 });


            var analyticsTwelveListDtos = await query.ToListAsync();

            return _analyticsTwelvesExcelExporter.ExportToFile(analyticsTwelveListDtos);
         }



		[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
         public async Task<PagedResultDto<AnalyticsTwelveUserLookupTableDto>> GetAllUserForLookupTable(GetAllForLookupTableInput input)
         {
             var query = _lookup_userRepository.GetAll().WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                   e=> e.Name != null && e.Name.Contains(input.Filter)
                );

            var totalCount = await query.CountAsync();

            var userList = await query
                .PageBy(input)
                .ToListAsync();

			var lookupTableDtoList = new List<AnalyticsTwelveUserLookupTableDto>();
			foreach(var user in userList){
				lookupTableDtoList.Add(new AnalyticsTwelveUserLookupTableDto
				{
					Id = user.Id,
					DisplayName = user.Name?.ToString()
				});
			}

            return new PagedResultDto<AnalyticsTwelveUserLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
         }

		[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
         public async Task<PagedResultDto<AnalyticsTwelveOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForLookupTable(GetAllForLookupTableInput input)
         {
             var query = _lookup_organizationUnitRepository.GetAll().WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                   e=> e.DisplayName != null && e.DisplayName.Contains(input.Filter)
                );

            var totalCount = await query.CountAsync();

            var organizationUnitList = await query
                .PageBy(input)
                .ToListAsync();

			var lookupTableDtoList = new List<AnalyticsTwelveOrganizationUnitLookupTableDto>();
			foreach(var organizationUnit in organizationUnitList){
				lookupTableDtoList.Add(new AnalyticsTwelveOrganizationUnitLookupTableDto
				{
					Id = organizationUnit.Id,
					DisplayName = organizationUnit.DisplayName?.ToString()
				});
			}

            return new PagedResultDto<AnalyticsTwelveOrganizationUnitLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
         }

		[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
         public async Task<PagedResultDto<AnalyticsTwelveHSESiteLookupTableDto>> GetAllHSESiteForLookupTable(GetAllForLookupTableInput input)
         {
             var query = _lookup_hseSiteRepository.GetAll().WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                   e=> e.SiteName != null && e.SiteName.Contains(input.Filter)
                );

            var totalCount = await query.CountAsync();

            var hseSiteList = await query
                .PageBy(input)
                .ToListAsync();

			var lookupTableDtoList = new List<AnalyticsTwelveHSESiteLookupTableDto>();
			foreach(var hseSite in hseSiteList){
				lookupTableDtoList.Add(new AnalyticsTwelveHSESiteLookupTableDto
				{
					Id = hseSite.Id,
					DisplayName = hseSite.SiteName?.ToString()
				});
			}

            return new PagedResultDto<AnalyticsTwelveHSESiteLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
         }
    }
}