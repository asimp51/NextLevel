using GRC.Authorization.Users;
					using System.Collections.Generic;
using Abp.Organizations;
using GRC.HSE;
using GRC.Analytics;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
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
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using Abp.Domain.Uow;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;
using GRC.MRM.Dtos;
using NPOI.POIFS.Crypt.Dsig;
using static Abp.Domain.Uow.AbpDataFilters;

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
		 private readonly IRepository<AnalyticReport,int> _lookup_analyticReportRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;


        public AnalyticsTwelvesAppService(IUnitOfWorkManager unitOfWorkManager, IStoreProcedureRepository storeProcedureRepository,IRepository<AnalyticsTwelve> analyticsTwelveRepository, IAnalyticsTwelvesExcelExporter analyticsTwelvesExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<HSESite, int> lookup_hseSiteRepository, IRepository<AnalyticReport, int> lookup_analyticReportRepository) 
		  {
			_analyticsTwelveRepository = analyticsTwelveRepository;
			_analyticsTwelvesExcelExporter = analyticsTwelvesExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_hseSiteRepository = lookup_hseSiteRepository;
		_lookup_analyticReportRepository = lookup_analyticReportRepository;
			_storeProcedureRepository = storeProcedureRepository;
            _unitOfWorkManager = unitOfWorkManager;


        }

        public async Task<PagedResultDto<GetAnalyticsTwelveForViewDto>> GetAll(GetAllAnalyticsTwelvesInput input)
         {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                using (_unitOfWorkManager.Current.DisableFilter("MayHaveOrganizationUnit"))
                {
                    var filteredAnalyticsTwelves = _analyticsTwelveRepository.GetAll()
                     .Include(e => e.UserFk)
                     .Include(e => e.OrganizationUnitFk)
                     .Include(e => e.HSESiteFk)
                     .Include(e => e.AnalyticReportFk)
                     .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Period.Contains(input.Filter))
                     .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                     .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                     .WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
                     .WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
                     .WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
                     .WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
                     .WhereIf(!string.IsNullOrWhiteSpace(input.PeriodFilter), e => e.Period == input.PeriodFilter)
                     .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                     .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                     .WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter)
                     .WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticReportReportNameFilter), e => e.AnalyticReportFk != null && e.AnalyticReportFk.ReportName == input.AnalyticReportReportNameFilter);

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

                                           join o4 in _lookup_analyticReportRepository.GetAll() on o.AnalyticReportId equals o4.Id into j4
                                           from s4 in j4.DefaultIfEmpty()

                                           select new GetAnalyticsTwelveForViewDto()
                                           {
                                               AnalyticsTwelve = new AnalyticsTwelveDto
                                               {
                                                   Title = o.Title,
                                                   Description = o.Description,
                                                   StartDate = o.StartDate,
                                                   EndDate = o.EndDate,
                                                   Period = o.Period,
                                                   Id = o.Id,
                                                   UserId = o.UserId
                                               },
                                               UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                               OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                                               HSESiteSiteName = s3 == null || s3.SiteName == null ? "" : s3.SiteName.ToString(),
                                               AnalyticReportReportName = s4 == null || s4.ReportName == null ? "" : s4.ReportName.ToString()
                                           };

                    var totalCount = await filteredAnalyticsTwelves.CountAsync();

                    return new PagedResultDto<GetAnalyticsTwelveForViewDto>(
                        totalCount,
                        await analyticsTwelves.ToListAsync()
                    );
                }
            }
            else
            {
                var filteredAnalyticsTwelves = _analyticsTwelveRepository.GetAll()
                       .Include(e => e.UserFk)
                       .Include(e => e.OrganizationUnitFk)
                       .Include(e => e.HSESiteFk)
                       .Include(e => e.AnalyticReportFk)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Period.Contains(input.Filter))
                       .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                       .WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
                       .WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
                       .WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
                       .WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.PeriodFilter), e => e.Period == input.PeriodFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticReportReportNameFilter), e => e.AnalyticReportFk != null && e.AnalyticReportFk.ReportName == input.AnalyticReportReportNameFilter);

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

                                       join o4 in _lookup_analyticReportRepository.GetAll() on o.AnalyticReportId equals o4.Id into j4
                                       from s4 in j4.DefaultIfEmpty()

                                       select new GetAnalyticsTwelveForViewDto()
                                       {
                                           AnalyticsTwelve = new AnalyticsTwelveDto
                                           {
                                               Title = o.Title,
                                               Description = o.Description,
                                               StartDate = o.StartDate,
                                               EndDate = o.EndDate,
                                               Period = o.Period,
                                               Id = o.Id,
                                               UserId = o.UserId
                                           },
                                           UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                           OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                                           HSESiteSiteName = s3 == null || s3.SiteName == null ? "" : s3.SiteName.ToString(),
                                           AnalyticReportReportName = s4 == null || s4.ReportName == null ? "" : s4.ReportName.ToString()
                                       };

                var totalCount = await filteredAnalyticsTwelves.CountAsync();

                return new PagedResultDto<GetAnalyticsTwelveForViewDto>(
                    totalCount,
                    await analyticsTwelves.ToListAsync()
                );

            }
         
         }

        public async Task<PagedResultDto<GetAnalyticsTwelveForViewDto>> GetAllForProject(GetAllAnalyticsTwelvesInput input)
        {

			var filteredAnalyticsTwelves = _analyticsTwelveRepository.GetAll()
						.Include(e => e.UserFk)
						.Include(e => e.OrganizationUnitFk)
						.Include(e => e.HSESiteFk)
						.Include(e => e.AnalyticReportFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Period.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PeriodFilter), e => e.Period == input.PeriodFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticReportReportNameFilter), e => e.AnalyticReportFk != null && e.AnalyticReportFk.ReportName == input.AnalyticReportReportNameFilter)
						.Where(c => c.MasterRecordId == input.Id);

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

                                   join o4 in _lookup_analyticReportRepository.GetAll() on o.AnalyticReportId equals o4.Id into j4
                                   from s4 in j4.DefaultIfEmpty()

                                   select new GetAnalyticsTwelveForViewDto()
                                   {
                                       AnalyticsTwelve = new AnalyticsTwelveDto
                                       {
                                           Title = o.Title,
                                           Description = o.Description,
                                           StartDate = o.StartDate,
                                           EndDate = o.EndDate,
                                           Period = o.Period,
                                           Id = o.Id,
                                           UserId = o.UserId
                                       },
                                       UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                       OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                                       HSESiteSiteName = s3 == null || s3.SiteName == null ? "" : s3.SiteName.ToString(),
                                       AnalyticReportReportName = s4 == null || s4.ReportName == null ? "" : s4.ReportName.ToString()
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

		    if (output.AnalyticsTwelve.AnalyticReportId != null)
            {
                var _lookupAnalyticReport = await _lookup_analyticReportRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelve.AnalyticReportId);
                output.AnalyticReportReportName = _lookupAnalyticReport?.ReportName?.ToString();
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

		    if (output.AnalyticsTwelve.AnalyticReportId != null)
            {
                var _lookupAnalyticReport = await _lookup_analyticReportRepository.FirstOrDefaultAsync((int)output.AnalyticsTwelve.AnalyticReportId);
                output.AnalyticReportReportName = _lookupAnalyticReport?.ReportName?.ToString();
            }
			
            return output;
         }

        public async Task<GetAnalyticsTwelveForEditOutput> GetProjectAnalyticsTwelveForEdit(EntityDto input)
        {
            var analyticsTwelve = await _analyticsTwelveRepository.FirstOrDefaultAsync(c=>c.MasterRecordId==input.Id);

            var output = new GetAnalyticsTwelveForEditOutput { AnalyticsTwelve = ObjectMapper.Map<CreateOrEditAnalyticsTwelveDto>(analyticsTwelve) };

          

           

            return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditAnalyticsTwelveDto input)
         {
			int Id ;
            if(input.Id == null){
				Id=await Create(input);
			}
			else{
				await Update(input);
				Id = input.Id.Value;
			}
			return Id;
         }

		 [AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves_Create)]
		 protected virtual async Task<int> Create(CreateOrEditAnalyticsTwelveDto input)
         {
            var analyticsTwelve = ObjectMapper.Map<AnalyticsTwelve>(input);

			
			if (AbpSession.TenantId != null)
			{
				analyticsTwelve.TenantId = (int?) AbpSession.TenantId;
			}
		

           return await _analyticsTwelveRepository.InsertAndGetIdAsync(analyticsTwelve);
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
						.Include( e => e.AnalyticReportFk)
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
						.WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AnalyticReportReportNameFilter), e => e.AnalyticReportFk != null && e.AnalyticReportFk.ReportName == input.AnalyticReportReportNameFilter);

			var query = (from o in filteredAnalyticsTwelves
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_hseSiteRepository.GetAll() on o.HSESiteId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_analyticReportRepository.GetAll() on o.AnalyticReportId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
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
                         	HSESiteSiteName = s3 == null || s3.SiteName == null ? "" : s3.SiteName.ToString(),
                         	AnalyticReportReportName = s4 == null || s4.ReportName == null ? "" : s4.ReportName.ToString()
						 });


            var analyticsTwelveListDtos = await query.ToListAsync();

            return _analyticsTwelvesExcelExporter.ExportToFile(analyticsTwelveListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
			public async Task<List<AnalyticsTwelveUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new AnalyticsTwelveUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
					}).ToListAsync();
			}
							

			public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


            var selectListGroups = data
            .Where(c => c.ParentId == null)
            .Select(i => new
            {
                Code = i.Code,
                Group = new SelectListGroup { Name = i.DisplayName }
            })
            .ToDictionary(x => x.Code, x => x.Group);

            // Create the SelectListItems with appropriate groups  
            var selectListItems = data
            .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
            .Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.DisplayName,
                Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            })
            .ToList();
            //var selectListItems = data
            //    .Where(user => user.ParentId != null || data.Any(child => child.ParentId == user.Id))
            //    .Select(user => new SelectListItem
            //    {
            //        Value = user.Id.ToString(),
            //        Text = user.DisplayName,
            //        Group = user.ParentId == null ? null : selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            //    })
            //    .ToList();

            return selectListItems;
        }
							
			[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
			public async Task<List<AnalyticsTwelveHSESiteLookupTableDto>> GetAllHSESiteForTableDropdown()
			{
				return await _lookup_hseSiteRepository.GetAll()
					.Select(hseSite => new AnalyticsTwelveHSESiteLookupTableDto
					{
						Id = hseSite.Id,
						DisplayName = hseSite == null || hseSite.SiteName == null ? "" : hseSite.SiteName.ToString()
					}).ToListAsync();
			}

		public async Task<IEnumerable<Employee>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = true,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
              

            }
            return result;

        }

		[AbpAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
			public async Task<List<AnalyticsTwelveAnalyticReportLookupTableDto>> GetAllAnalyticReportForTableDropdown()
			{
				return await _lookup_analyticReportRepository.GetAll()
					.Select(analyticReport => new AnalyticsTwelveAnalyticReportLookupTableDto
					{
						Id = analyticReport.Id,
						DisplayName = analyticReport == null || analyticReport.ReportName == null ? "" : analyticReport.ReportName.ToString()
					}).ToListAsync();
			}


		public async Task<List<AnalyticsTwelveAnalyticReportLookupTableDto>> GetAllAnalyticForTableDropdown()
		{
			return await _analyticsTwelveRepository.GetAll()
				.Select(analyticReport => new AnalyticsTwelveAnalyticReportLookupTableDto
				{
					Id = analyticReport.Id,
					DisplayName = analyticReport == null || analyticReport.Title == null ? "" : analyticReport.Title.ToString()
				}).ToListAsync();
		}

		public async Task<dynamic> GetReportTemplate(int Id)
		{
			var analyticsTwelveReport = await _lookup_analyticReportRepository.FirstOrDefaultAsync((int)Id);
			
			if(analyticsTwelveReport.To >= DateTime.Now)
            {
				var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
				new  SqlParameter("@Id", Id),
				new  SqlParameter("@StartDate", analyticsTwelveReport.From)
			};

				var data = await _storeProcedureRepository.GetStoreProcedureService("AnalyticsReportByMonthWise", parameters);

				return data;
			}
            else 
			{

				var diff = GetMonthDifference(analyticsTwelveReport.From.Value, DateTime.Now);
				var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
				new  SqlParameter("@Id", Id),
				new  SqlParameter("@StartDate", analyticsTwelveReport.From.Value.AddMonths(diff))
			};

				var data = await _storeProcedureRepository.GetStoreProcedureService("AnalyticsReportByMonthWise", parameters);

				return data;
			}



		}
		public static int GetMonthDifference(DateTime startDate, DateTime endDate)
		{
			int monthsApart = 12 * (startDate.Year - endDate.Year) + startDate.Month - endDate.Month;
			return Math.Abs(monthsApart);
		}

	}
	public static class Extensions
	{
		public static ExpandoObject ToExpando(this object anonymousObject)
		{
			IDictionary<string, object> anonymousDictionary = Microsoft.AspNetCore.Mvc.ViewFeatures.HtmlHelper.AnonymousObjectToHtmlAttributes(anonymousObject);
			IDictionary<string, object> expando = new ExpandoObject();
			foreach (var item in anonymousDictionary)
				expando.Add(item);
			return (ExpandoObject)expando;
		}
	}
}