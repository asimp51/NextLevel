using Abp.Organizations;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Exporting;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using GRC.Authorization.Users;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.Authorization.Users.Dto;
using Abp.Domain.Uow;
using System.ComponentModel;

namespace GRC.RiskManagement
{
	[AbpAuthorize(AppPermissions.Pages_Risks)]
    public class RisksAppService : GRCAppServiceBase, IRisksAppService
    {
		 private readonly IRepository<Risk> _riskRepository;
		private readonly IRepository<RiskActivity> _riskActivityRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IRepository<RiskMatrix> _riskMatrixRepository;

		private readonly IRisksExcelExporter _risksExcelExporter;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		private readonly IRepository<IssueType, int> _lookup_issueTypeRepository;
		private readonly IRepository<IssueCategory, int> _lookup_issueCategoryRepository;
		private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IUnitOfWorkManager _unitOfWorkManager;

		public RisksAppService(IUnitOfWorkManager unitOfWorkManager, IRepository<RiskMatrix> riskMatrixRepository,IRepository<User, long> lookup_userRepository,IRepository<IssueCategory, int> lookup_issueCategoryRepository,IRepository<IssueType, int> lookup_issueTypeRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<RiskActivity> riskActivityRepository,IRepository<Risk> riskRepository, IRisksExcelExporter risksExcelExporter , IRepository<OrganizationUnit, long> lookup_organizationUnitRepository) 
		  {
			_riskRepository = riskRepository;
			_lookup_userRepository = lookup_userRepository;
			_risksExcelExporter = risksExcelExporter;
			_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
			_riskActivityRepository = riskActivityRepository;
			_lookup_issueTypeRepository = lookup_issueTypeRepository;
			_lookup_issueCategoryRepository = lookup_issueCategoryRepository;
			_storeProcedureRepository = storeProcedureRepository;
			_riskMatrixRepository = riskMatrixRepository;
			_unitOfWorkManager = unitOfWorkManager;

		}

		public async Task<PagedResultDto<GetRiskForViewDto>> GetAll(GetAllRisksInput input)
		{
			//int?[] ids = { 2,4};
			//         using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
			//         {
			//             var phones = _riskRepository.GetAllList(c=> ids.Contains(c.TenantId));
			//         }

			if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
			{
                var filteredRisks = _riskRepository.GetAll()
                    .Include(e => e.OrganizationUnitFk)
                    .Include(e => e.UserFk)
                    .Include(e => e.RiskActivities)
                     .ThenInclude(e => e.RiskHazards)
                    .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                    .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                    .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                    .WhereIf(input.MinRiskTypeFilter != null, e => e.RiskType >= input.MinRiskTypeFilter)
                    .WhereIf(input.MaxRiskTypeFilter != null, e => e.RiskType <= input.MaxRiskTypeFilter)
                    .WhereIf(input.MinRiskScopeFilter != null, e => e.RiskScope >= input.MinRiskScopeFilter)
                    .WhereIf(input.MaxRiskScopeFilter != null, e => e.RiskScope <= input.MaxRiskScopeFilter)
                    .WhereIf(input.MinDueDateFilter != null, e => e.NextRiskDate >= input.MinDueDateFilter)
                    .WhereIf(input.MaxDueDateFilter != null, e => e.NextRiskDate <= input.MaxDueDateFilter)
                    .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

                var pagedAndFilteredRisks = filteredRisks
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var risks = from o in pagedAndFilteredRisks
                            join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            join o2 in _lookup_userRepository.GetAll() on o.ApprovalId equals o2.Id into j2
                            from s2 in j2.DefaultIfEmpty()

                            join o3 in _riskMatrixRepository.GetAll() on o.RiskMatrixToolId equals o3.Id into j3
                            from s3 in j3.DefaultIfEmpty()

                            select new GetRiskForViewDto()
                            {
                                Risk = new RiskDto
                                {
                                    AutoCode = o.AutoCode,
                                    Title = o.Title,
                                    Description = o.Description,
                                    RiskType = o.RiskType,
                                    RiskScope = o.RiskScope,
                                    DueDate = o.DueDate,
                                    Id = o.Id,
                                    CreationTime = o.CreationTime,
                                    ApprovalId = o.ApprovalId,
                                    NextRiskDate = o.NextRiskDate,
                                    RiskMatrixToolId = o.RiskMatrixToolId,

                                },
                                UserName = s2 == null || s2.FullName == null ? "" : s2.FullName.ToString(),
                                ToolName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                                OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString()
                            };

                var totalCount = await filteredRisks.CountAsync();

                return new PagedResultDto<GetRiskForViewDto>(
                    totalCount,
                    await risks.ToListAsync()
                );
            }
			else
			{
			
                using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                {
                    var filteredRisks = _riskRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.UserFk)
                        .Include(e => e.RiskActivities)
                         .ThenInclude(e => e.RiskHazards)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.MinRiskTypeFilter != null, e => e.RiskType >= input.MinRiskTypeFilter)
                        .WhereIf(input.MaxRiskTypeFilter != null, e => e.RiskType <= input.MaxRiskTypeFilter)
                        .WhereIf(input.MinRiskScopeFilter != null, e => e.RiskScope >= input.MinRiskScopeFilter)
                        .WhereIf(input.MaxRiskScopeFilter != null, e => e.RiskScope <= input.MaxRiskScopeFilter)
                        .WhereIf(input.MinDueDateFilter != null, e => e.NextRiskDate >= input.MinDueDateFilter)
                        .WhereIf(input.MaxDueDateFilter != null, e => e.NextRiskDate <= input.MaxDueDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

                    var pagedAndFilteredRisks = filteredRisks
                        .OrderBy(input.Sorting ?? "id asc")
                        .PageBy(input);

                    var risks = from o in pagedAndFilteredRisks
                                join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                join o2 in _lookup_userRepository.GetAll() on o.ApprovalId equals o2.Id into j2
                                from s2 in j2.DefaultIfEmpty()

                                join o3 in _riskMatrixRepository.GetAll() on o.RiskMatrixToolId equals o3.Id into j3
                                from s3 in j3.DefaultIfEmpty()

                                select new GetRiskForViewDto()
                                {
                                    Risk = new RiskDto
                                    {
                                        AutoCode = o.AutoCode,
                                        Title = o.Title,
                                        Description = o.Description,
                                        RiskType = o.RiskType,
                                        RiskScope = o.RiskScope,
                                        DueDate = o.DueDate,
                                        Id = o.Id,
                                        CreationTime = o.CreationTime,
                                        ApprovalId = o.ApprovalId,
                                        NextRiskDate = o.NextRiskDate,
                                        RiskMatrixToolId = o.RiskMatrixToolId,

                                    },
                                    UserName = s2 == null || s2.FullName == null ? "" : s2.FullName.ToString(),
                                    ToolName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                                    OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString()
                                };

                    var totalCount = await filteredRisks.CountAsync();

                    return new PagedResultDto<GetRiskForViewDto>(
                        totalCount,
                        await risks.ToListAsync()
                    );
                }

            }
        }
		 public async Task<GetRiskForViewDto> GetRiskForView(int id)
         {
            var risk = await _riskRepository.GetAsync(id);

            var output = new GetRiskForViewDto { Risk = ObjectMapper.Map<RiskDto>(risk) };

		    if (output.Risk.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Risk.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
			
            return output;
         }

		public async Task<dynamic> GetRiskAssessment(int id)
		{

			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new  SqlParameter("@Id", id)
			};

			var risk = await _storeProcedureRepository.GetStoreProcedureService("GetRiskAssessment", parameters);


			return risk;
		}

		public async Task<dynamic> BaseRiskChartForReport(int id)
		{

			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
				new  SqlParameter("@RiskId", id)
			};

			var risk = await _storeProcedureRepository.GetStoreProcedureService("BaseRiskChartForReport", parameters);


			return risk;
		}

		public async Task<dynamic> ResidualeRiskChartForReport(int id)
		{

			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
				new  SqlParameter("@RiskId", id)
			};

			var risk = await _storeProcedureRepository.GetStoreProcedureService("ResidualeRiskChartForReport", parameters);


			return risk;
		}

		public async Task<dynamic> RiskTypeByBaseRiskReport(int id)
		{

			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
				new  SqlParameter("@RiskId", id)
			};

			var risk = await _storeProcedureRepository.GetStoreProcedureService("RiskTypeByBaseRiskReport", parameters);


			return risk;
		}

		[AbpAuthorize(AppPermissions.Pages_Risks_Edit)]
		 public async Task<GetRiskForEditOutput> GetRiskForEdit(EntityDto input)
         {
			

				var risk = await _riskRepository.FirstOrDefaultAsync(input.Id);

				var output = new GetRiskForEditOutput { Risk = ObjectMapper.Map<CreateOrEditRiskDto>(risk) };

				if (output.Risk.OrganizationUnitId != null)
				{
					var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Risk.OrganizationUnitId);
					output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
				}

				return output;
			
         }
        [AbpAuthorize(AppPermissions.Pages_Risks_Edit)]
        public async Task<GetRiskForEditOutput> GetProjectRiskForEdit(EntityDto input)
        {
		
				var risk = await _riskRepository.FirstOrDefaultAsync(c => c.MasterRecordId == input.Id);

				var output = new GetRiskForEditOutput { Risk = ObjectMapper.Map<CreateOrEditRiskDto>(risk) };

				//if (output.Risk != null)
				//{
				//    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Risk.OrganizationUnitId);
				//    output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
				//}

				return output;
			
        }

        public async Task<object> CreateOrEdit(CreateOrEditRiskDto input)
         {
			int? id = 0;
            if (input.Id == null)
            {
              id=  await Create(input);
            }
            else
            {
                await Update(input);
				id = input.Id;
            }

          			
			return id;

		}

		[AbpAuthorize(AppPermissions.Pages_Risks_Create)]
		 protected virtual async Task<int> Create(CreateOrEditRiskDto input)
         {
			

				var risk = ObjectMapper.Map<Risk>(input);


				if (AbpSession.TenantId != null)
				{
					risk.TenantId = (int?)AbpSession.TenantId;
				}


				var id = await _riskRepository.InsertOrUpdateAndGetIdAsync(risk);

				foreach (var itm in input.Activity)
				{
					var RiskActivity = ObjectMapper.Map<RiskActivity>(itm);
					if (AbpSession.TenantId != null)
					{
						RiskActivity.TenantId = (int?)AbpSession.TenantId;
					}
					RiskActivity.RiskId = id;


					await _riskActivityRepository.InsertOrUpdateAsync(RiskActivity);
				}
				return id;
			
		}

		 [AbpAuthorize(AppPermissions.Pages_Risks_Edit)]
		 protected virtual async Task Update(CreateOrEditRiskDto input)
         {
			

				var risk = await _riskRepository.FirstOrDefaultAsync((int)input.Id);
				ObjectMapper.Map(input, risk);
				foreach (var itm in input.Activity)
				{
					var RiskActivity = ObjectMapper.Map<RiskActivity>(itm);
					if (AbpSession.TenantId != null)
					{
						RiskActivity.TenantId = (int?)AbpSession.TenantId;
					}
					RiskActivity.RiskId = input.Id;


					await _riskActivityRepository.InsertOrUpdateAsync(RiskActivity);
				}
			
		}

		 [AbpAuthorize(AppPermissions.Pages_Risks_Delete)]
         public async Task Delete(EntityDto input)
         {
			

				await _riskRepository.DeleteAsync(input.Id);
			
         }
		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
			var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);
            var selectListGroups = data
                    .Select(i => i.Department)
                    .Distinct()
                    .ToDictionary(i => i,
                        i => new SelectListGroup
                        {
                            Name = i
                        });
			return data
					   .Select(user => new SelectListItem
					   {
						   Value = user.Id.ToString(),
						   Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
						   Group = selectListGroups[user.Department],
						   Disabled = !user.ActivateLogin
					   });


			//return data
			//		   .Select(user => new SelectListItem
			//		   {
			//			   Value = user.Id.ToString(),
			//			   Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
			//			   Group = new SelectListGroup { Name = user.Department },
			//			   Disabled = !user.ActivateLogin
			//		   }).OrderBy(c=>c.Group.Name);
			//var User = new List<SelectListItem>();

			//         var department = data.GroupBy(x => x.Department); // group by department
			//         foreach (var group in department)
			//         {
			//             // Create a SelectListGroup
			//             var optionGroup = new SelectListGroup() { Name = group.Key };
			//             // Add SelectListItem's
			//             foreach (var user in group)
			//             {
			//		User.Add(new SelectListItem()
			//		{
			//			Value = user.Id.ToString(),
			//			Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
			//			Group = optionGroup,
			//			Disabled = !user.ActivateLogin
			//		});
			//             }
			//         }

			//return User;


		}

        [DisplayName("RiskReport")]
        public async Task<GetRiskForViewDto> GetRiskReport(List<int?> ids)
		{
		
				var filteredRiskActivities = await _riskRepository.GetAll()
							.Include(e => e.UserFk)
							.Include(e => e.OrganizationUnitFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskImpactFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskTypeFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskMitigations).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskControls).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskHazardResponsibilties).ThenInclude(e => e.UserFk)
							.Where(e => ids.Contains(e.Id)).ToListAsync();
				string toolname = (from a in filteredRiskActivities
								   join o3 in _riskMatrixRepository.GetAll() on a.RiskMatrixToolId equals o3.Id into j3
								   from s3 in j3.DefaultIfEmpty()
								   select s3.Name).FirstOrDefault();

				var output = new GetRiskForViewDto { Risks = ObjectMapper.Map<List<RiskDto>>(filteredRiskActivities), ToolName = toolname };
				return output;
			
		}

		public async Task <GetRiskForViewDto> RiskRegister(int[] id)
		{
		

				if (id.Count() == 0)
				{
					var filteredRiskActivities = _riskRepository.GetAll()
							 .Include(e => e.UserFk)
							.Include(e => e.OrganizationUnitFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskImpactFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskTypeFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskMitigations).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskControls).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskHazardResponsibilties).ThenInclude(e => e.UserFk);

					var output = new GetRiskForViewDto { Risks = ObjectMapper.Map<List<RiskDto>>(filteredRiskActivities) };
					return output;
				}
				else

				{
					var filteredRiskActivities = _riskRepository.GetAll()
							.Include(e => e.OrganizationUnitFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskImpactFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskTypeFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskMitigations).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskControls).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskHazardResponsibilties).ThenInclude(e => e.UserFk)
							.Where(e => id.Contains(e.Id));

					var output = new GetRiskForViewDto { Risks = ObjectMapper.Map<List<RiskDto>>(filteredRiskActivities) };
					return output;
				}
			
		}

		public async Task<FileDto> GetRisksToExcel(GetAllRisksForExcelInput input)
         {
			
			var filteredRisks = _riskRepository.GetAll()
						.Include( e => e.OrganizationUnitFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinRiskTypeFilter != null, e => e.RiskType >= input.MinRiskTypeFilter)
						.WhereIf(input.MaxRiskTypeFilter != null, e => e.RiskType <= input.MaxRiskTypeFilter)
						.WhereIf(input.MinRiskScopeFilter != null, e => e.RiskScope >= input.MinRiskScopeFilter)
						.WhereIf(input.MaxRiskScopeFilter != null, e => e.RiskScope <= input.MaxRiskScopeFilter)
						.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
						.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

			var query = (from o in filteredRisks
                         join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetRiskForViewDto() { 
							Risk = new RiskDto
							{
								AutoCode=o.AutoCode,
                                Title = o.Title,
                                Description = o.Description,
                                RiskType = o.RiskType,
                                RiskScope = o.RiskScope,
                                DueDate = o.DueDate,
                                Id = o.Id
							},
                         	OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString()
						 });


            var riskListDtos = await query.ToListAsync();

            return _risksExcelExporter.ExportToFile(riskListDtos);
         }
		public async Task<dynamic> ByRiskDepartmentCount()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByRiskDepartmentCount", parameters);

			return data;

		}

        public async Task<dynamic> RiskByRiskTypeCount(int RiskId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@RiskId",RiskId )
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("RiskByRiskType", parameters);

            return data;

        }


        [AbpAuthorize(AppPermissions.Pages_Risks)]
			public async Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new RiskOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}


		public async Task<List<ContextIssueIssueTypeLookupTableDto>> GetAllIssueTypeForTableDropdown()
		{
			return await _lookup_issueTypeRepository.GetAll()
				.Select(issueType => new ContextIssueIssueTypeLookupTableDto
				{
					Id = issueType.Id,
					DisplayName = issueType == null || issueType.IssueTypeName == null ? "" : issueType.IssueTypeName.ToString()
				}).ToListAsync();
		}


		
		public async Task<List<ContextIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown()
		{
			return await _lookup_issueCategoryRepository.GetAll()
				.Select(issueCategory => new ContextIssueIssueCategoryLookupTableDto
				{
					Id = issueCategory.Id,
					DisplayName = issueCategory == null || issueCategory.IssueCategoryName == null ? "" : issueCategory.IssueCategoryName.ToString()
				}).ToListAsync();
		}

	}
}