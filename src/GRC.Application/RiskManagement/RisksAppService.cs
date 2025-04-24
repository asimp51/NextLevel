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
using GRC.Sessions.Dto;
using GRC.Notifications;
using GRC.MRM;
using JetBrains.Annotations;
using GRC.Organizations.Dto;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Inspection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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


        private readonly IRepository<RiskHazard> _riskHazardRepository;
        private readonly IRepository<RiskImpact, int> _lookup_riskImpactRepository;
        private readonly IRepository<RiskType, int> _lookup_riskTypeRepository;
        private readonly IRepository<RiskMitigation> _riskMitigationRepository;
        private readonly IRepository<RiskControl> _riskControlRepository;
        private readonly IRepository<Todolist> _todolistRepository;


        private readonly IRepository<RiskHazardResponsibilty> _riskHazardResponsibiltyRepository;
        private readonly IRepository<RiskPostMitigation> _riskPostMitigationRepository;
        private readonly IRepository<Likelihood> _likelihoodRepository;
        private readonly IRepository<Consequence> _consequenceRepository;
        private readonly IRepository<LegendKey> _legendKeyRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRepository<Report> _reportRepository;

        public RisksAppService(IRepository<Report> reportRepository,IHttpContextAccessor httpContextAccessor,IRepository<Todolist> todolistRepository,IRepository<LegendKey> legendKeyRepository,IRepository<Consequence> consequenceRepository,IRepository<Likelihood> likelihoodRepository,IRepository<RiskPostMitigation> riskPostMitigationRepository,IRepository<RiskHazardResponsibilty> riskHazardResponsibiltyRepository,IRepository<RiskControl> riskControlRepository,IRepository<RiskMitigation> riskMitigationRepository,IRepository<RiskType, int> lookup_riskTypeRepository,IRepository<RiskImpact, int> lookup_riskImpactRepository,IRepository<RiskHazard> riskHazardRepository,IUnitOfWorkManager unitOfWorkManager, IRepository<RiskMatrix> riskMatrixRepository,IRepository<User, long> lookup_userRepository,IRepository<IssueCategory, int> lookup_issueCategoryRepository,IRepository<IssueType, int> lookup_issueTypeRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<RiskActivity> riskActivityRepository,IRepository<Risk> riskRepository, IRisksExcelExporter risksExcelExporter , IRepository<OrganizationUnit, long> lookup_organizationUnitRepository) 
		  {
            _reportRepository = reportRepository;
            _httpContextAccessor = httpContextAccessor;
            _todolistRepository = todolistRepository;
            _likelihoodRepository = likelihoodRepository;
            _consequenceRepository = consequenceRepository;
            _legendKeyRepository = legendKeyRepository;
            _riskHazardRepository = riskHazardRepository;
			_lookup_riskImpactRepository = lookup_riskImpactRepository;
			_lookup_riskTypeRepository = lookup_riskTypeRepository;
			_riskMitigationRepository = riskMitigationRepository;
			_riskControlRepository = riskControlRepository;
			_riskHazardResponsibiltyRepository = riskHazardResponsibiltyRepository;
			_riskPostMitigationRepository = riskPostMitigationRepository;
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
                    //.Include(e => e.OrganizationUnitFk)
                    //.Include(e => e.UserFk)
                    .Include(e => e.RiskActivities)
                     .ThenInclude(e => e.RiskHazards)
                     .ThenInclude(e => e.RiskControls)
                     .ThenInclude(e => e.RiskHazardFk)
                     .ThenInclude(e => e.RiskMitigations)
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

                var risksList = pagedAndFilteredRisks
           .ToList() // Materialize the query to avoid issues with EF Core and LINQ limitations  
           .Select(o => new
           {
               Risk = o,
               OrganizationUnit = _lookup_organizationUnitRepository.FirstOrDefault(ou => ou.Id == o.OrganizationUnitId),
               RiskMatrixTool = _riskMatrixRepository.FirstOrDefault(rm => rm.Id == o.RiskMatrixToolId),
               TeamIds = o.RiskTeam != null
                   ? o.RiskTeam.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(id => long.Parse(id.Trim())).ToArray()
                   : new long[0],
               RiskActivities = o.RiskActivities != null ? o.RiskActivities.Select(e => new RiskActivityDto
               {
                   Id = e.Id,
                   Activity = e.Activity,
                   RiskHazards = e.RiskHazards != null ? e.RiskHazards.Select(rh => new RiskHazardDto
                   {
                       Id = rh.Id,
                       Description = rh.Description,
                       BaseMatrixScore = rh.BaseMatrixScore,
                       BaseRiskRatingColor = rh.BaseRiskRatingColor,
                       BaseRiskRatingName = rh.BaseRiskRatingName,
                       ContigencyPlan = rh.ContigencyPlan,
                       ExistingControls = rh.ExistingControls,
                       IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
                       IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
                       NextRiskDate = rh.NextRiskDate,
                       Progress = rh.Progress,
                       ResidualMatrixScore = rh.ResidualMatrixScore,
                       ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
                       ResidualRiskRatingName = rh.ResidualRiskRatingName,
                       CurrentMatrixScore = rh.CurrentMatrixScore,
                       CurrentRiskRatingColor = rh.CurrentRiskRatingColor,
                       CurrentRiskRatingName = rh.CurrentRiskRatingName,
                       RiskMitigations = rh.RiskMitigations != null ? rh.RiskMitigations.Select(rm => new RiskMitigationDto
                       {
                           Id = rm.Id,
                           Description = rm.Description,
                           ControlId = rm.ControlId,
                           ControlLimit = rm.ControlLimit
                       }).ToList() : new List<RiskMitigationDto>(),
                       RiskControls = rh.RiskControls!= null ? rh.RiskControls.Select(rc => new RiskControlDto
                       {
                           Id = rc.Id,
                           Description = rc.Description,
                           ControlLimit = rc.ControlLimit
                       }).ToList() : new List<RiskControlDto>(),
                       Todolists = e.RiskHazards != null ? _todolistRepository.GetAll()
                           .Where(t => t.MasterRecordId == rh.Id && t.ModuleId == 9)
                           .Include(t => t.TodoAssignees)
                         //      .ThenInclude(ta => ta.UserFk)
                           .Select(t => new TodolistDto
                           {
                               Id = t.Id,
                               Title = t.Title,
                               Description = t.Description,
                               Status = t.Status,
                               Priority = t.Priority,
                               CreationTime = t.CreationTime,
                               CreatorUserId = t.CreatorUserId,
                        //       Assignees = ObjectMapper.Map<List<UserListDto>>(t.TodoAssignees.Select(c => c.UserFk)),
                        //       AssigneeName = string.Join(", ", t.TodoAssignees.Select(c => c.UserFk.FullName))
                           }).ToList() : new List<TodolistDto>()
                   }).ToList() : new List<RiskHazardDto>()
               }).ToList() : new List<RiskActivityDto>()
           }).ToList();
                //   var organizationUnits = _lookup_organizationUnitRepository.GetAll().ToList();
                //  var users = _lookup_userRepository.GetAll().ToList();
                //  var riskMatrices = _riskMatrixRepository.GetAll().ToList();

                // Step 2: Perform the operations in-memory  
                //var risksWithTeams = risksList.Select(o => new
                //{
                //    Risk = o,
                //    OrganizationUnit = _lookup_organizationUnitRepository.FirstOrDefault(ou => ou.Id == o.Risk.OrganizationUnitId),
                //    RiskMatrixTool = _riskMatrixRepository.FirstOrDefault(rm => rm.Id == o.Risk.RiskMatrixToolId),
                //    TeamIds = o.Risk.RiskTeam?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                //                        .Select(id => long.Parse(id.Trim())).ToArray() ?? new long[0]
                //}).ToList();

                var risks = risksList.Select(o => new GetRiskForViewDto
                {
                    Risk = new RiskDto
                    {
                        AutoCode = o.Risk.AutoCode,
                        Title = o.Risk.Title,
                        Description = o.Risk.Description,
                        RiskType = o.Risk.RiskType,
                        RiskScope = o.Risk.RiskScope,
                        DueDate = o.Risk.DueDate,
                        Id = o.Risk.Id,
                        CreationTime = o.Risk.CreationTime,
                        ApprovalId = o.Risk.ApprovalId,
                        NextRiskDate = o.Risk.NextRiskDate,
                        RiskMatrixToolId = o.Risk.RiskMatrixToolId,
                    },
                    Team = ObjectMapper.Map<List<UserListDto>>(_lookup_userRepository.GetAll().Where(u => o.TeamIds.Contains(u.Id)).ToList()),
                    ToolName = o.RiskMatrixTool?.Name ?? string.Empty,
                    OrganizationUnitDisplayName = o.OrganizationUnit?.DisplayName ?? string.Empty,
                    RiskActivities = ObjectMapper.Map<List<RiskActivityDto>>(o.RiskActivities)
                }).ToList();


                var totalCount = await filteredRisks.CountAsync();

                return new PagedResultDto<GetRiskForViewDto>(
                    totalCount,
                     risks
                );
            }
			else
			{
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                var parentOrganizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_ParentOrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                organizationUnitsClaims.Concat(parentOrganizationUnitsClaims).ToList();
                var parentOrganizationUnitClaims = claims
                   .Where(c => c.Type == "Application_UserParentOrganizationUnit")
                   .Select(c => Convert.ToInt64(c.Value));
                organizationUnitsClaims.Concat(parentOrganizationUnitClaims).ToList();


                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();

           
                //   using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                //   {
                var filteredRisks = _riskRepository.GetAll()
                    .Include(e => e.OrganizationUnitFk)
                    .Include(e => e.UserFk)
                     .Include(e => e.RiskActivities)
                     .ThenInclude(e => e.RiskHazards)
                     .ThenInclude(e => e.RiskControls)
                     .ThenInclude(e => e.RiskHazardFk)
                     .ThenInclude(e => e.RiskMitigations)
                    .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                    .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                    .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                    .WhereIf(input.MinRiskTypeFilter != null, e => e.RiskType >= input.MinRiskTypeFilter)
                    .WhereIf(input.MaxRiskTypeFilter != null, e => e.RiskType <= input.MaxRiskTypeFilter)
                    .WhereIf(input.MinRiskScopeFilter != null, e => e.RiskScope >= input.MinRiskScopeFilter)
                    .WhereIf(input.MaxRiskScopeFilter != null, e => e.RiskScope <= input.MaxRiskScopeFilter)
                    .WhereIf(input.MinDueDateFilter != null, e => e.NextRiskDate >= input.MinDueDateFilter)
                    .WhereIf(input.MaxDueDateFilter != null, e => e.NextRiskDate <= input.MaxDueDateFilter)
                    .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                    .Where(c => organizationUnitIds.Contains((long)c.OrganizationUnitId));

                var pagedAndFilteredRisks = filteredRisks
                    .OrderBy(input.Sorting ?? "id asc")
                  .PageBy(input);

                var risksList = pagedAndFilteredRisks
           .ToList() // Materialize the query to avoid issues with EF Core and LINQ limitations  
           .Select(o => new
           {
               Risk = o,
               OrganizationUnit = _lookup_organizationUnitRepository.FirstOrDefault(ou => ou.Id == o.OrganizationUnitId),
               RiskMatrixTool = _riskMatrixRepository.FirstOrDefault(rm => rm.Id == o.RiskMatrixToolId),
               TeamIds = o.RiskTeam != null
                   ? o.RiskTeam.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(id => long.Parse(id.Trim())).ToArray()
                   : new long[0],
               RiskActivities = o.RiskActivities != null ? o.RiskActivities.Select(e => new RiskActivityDto
               {
                   Id = e.Id,
                   Activity = e.Activity,
                   RiskHazards = e.RiskHazards != null ? e.RiskHazards.Select(rh => new RiskHazardDto
                   {
                       Id = rh.Id,
                       Description = rh.Description,
                       BaseMatrixScore = rh.BaseMatrixScore,
                       BaseRiskRatingColor = rh.BaseRiskRatingColor,
                       BaseRiskRatingName = rh.BaseRiskRatingName,
                       ContigencyPlan = rh.ContigencyPlan,
                       ExistingControls = rh.ExistingControls,
                       IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
                       IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
                       NextRiskDate = rh.NextRiskDate,
                       Progress = rh.Progress,
                       ResidualMatrixScore = rh.ResidualMatrixScore,
                       ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
                       ResidualRiskRatingName = rh.ResidualRiskRatingName,
                       CurrentMatrixScore = rh.CurrentMatrixScore,
                       CurrentRiskRatingColor = rh.CurrentRiskRatingColor,
                       CurrentRiskRatingName = rh.CurrentRiskRatingName,
                       RiskMitigations = rh.RiskMitigations != null ? rh.RiskMitigations.Select(rm => new RiskMitigationDto
                       {
                           Id = rm.Id,
                           Description = rm.Description,
                           ControlId = rm.ControlId,
                           ControlLimit = rm.ControlLimit
                       }).ToList() : new List<RiskMitigationDto>(),
                       RiskControls = rh.RiskControls != null ? rh.RiskControls.Select(rc => new RiskControlDto
                       {
                           Id = rc.Id,
                           Description = rc.Description,
                           ControlLimit = rc.ControlLimit
                       }).ToList() : new List<RiskControlDto>(),
                       Todolists = e.RiskHazards != null ? _todolistRepository.GetAll()
                           .Where(t => t.MasterRecordId == rh.Id && t.ModuleId == 9)
                           .Include(t => t.TodoAssignees)
                           //      .ThenInclude(ta => ta.UserFk)
                           .Select(t => new TodolistDto
                           {
                               Id = t.Id,
                               Title = t.Title,
                               Description = t.Description,
                               Status = t.Status,
                               Priority = t.Priority,
                               CreationTime = t.CreationTime,
                               CreatorUserId = t.CreatorUserId,
                               //       Assignees = ObjectMapper.Map<List<UserListDto>>(t.TodoAssignees.Select(c => c.UserFk)),
                               //       AssigneeName = string.Join(", ", t.TodoAssignees.Select(c => c.UserFk.FullName))
                           }).ToList() : new List<TodolistDto>()
                   }).ToList() : new List<RiskHazardDto>()
               }).ToList() : new List<RiskActivityDto>()
           }).ToList();
                //   var organizationUnits = _lookup_organizationUnitRepository.GetAll().ToList();
                //  var users = _lookup_userRepository.GetAll().ToList();
                //  var riskMatrices = _riskMatrixRepository.GetAll().ToList();

                // Step 2: Perform the operations in-memory  
                //var risksWithTeams = risksList.Select(o => new
                //{
                //    Risk = o,
                //    OrganizationUnit = _lookup_organizationUnitRepository.FirstOrDefault(ou => ou.Id == o.Risk.OrganizationUnitId),
                //    RiskMatrixTool = _riskMatrixRepository.FirstOrDefault(rm => rm.Id == o.Risk.RiskMatrixToolId),
                //    TeamIds = o.Risk.RiskTeam?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                //                        .Select(id => long.Parse(id.Trim())).ToArray() ?? new long[0]
                //}).ToList();

                var risks = risksList.Select(o => new GetRiskForViewDto
                {
                    Risk = new RiskDto
                    {
                        AutoCode = o.Risk.AutoCode,
                        Title = o.Risk.Title,
                        Description = o.Risk.Description,
                        RiskType = o.Risk.RiskType,
                        RiskScope = o.Risk.RiskScope,
                        DueDate = o.Risk.DueDate,
                        Id = o.Risk.Id,
                        CreationTime = o.Risk.CreationTime,
                        ApprovalId = o.Risk.ApprovalId,
                        NextRiskDate = o.Risk.NextRiskDate,
                        RiskMatrixToolId = o.Risk.RiskMatrixToolId,
                    },
                    Team = ObjectMapper.Map<List<UserListDto>>(_lookup_userRepository.GetAll().Where(u => o.TeamIds.Contains(u.Id)).ToList()),
                    ToolName = o.RiskMatrixTool?.Name ?? string.Empty,
                    OrganizationUnitDisplayName = o.OrganizationUnit?.DisplayName ?? string.Empty,
                    RiskActivities = ObjectMapper.Map<List<RiskActivityDto>>(o.RiskActivities)
                }).ToList();


                var totalCount = await filteredRisks.CountAsync();

                return new PagedResultDto<GetRiskForViewDto>(
                    totalCount,
                     risks
                );
            }

           // }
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
            if (input.Team != null)
            {
                risk.RiskTeam = string.Join(",", input.Team);

            }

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

            if (input.Team != null)
            {
                input.RiskTeam = string.Join(",", input.Team);

            }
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

        public async Task<GetReportForViewDto> GetReport()
        {
            var report = await _reportRepository.FirstOrDefaultAsync(c=>c.Title== "RiskReport");

            var output = new GetReportForViewDto { Report = ObjectMapper.Map<ReportDto>(report) };

            //if (output.Report.UserId != null)
            //{
            //    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Report.UserId);
            //    output.UserName = _lookupUser?.Name?.ToString();
            //}

            return output;
        }

        public async Task<GetRiskForViewDto> GetRiskReport(int? id)
		{
			var output = new GetRiskForViewDto();

            if (id == null)
			{
                var filteredRiskActivities = await _riskRepository.GetAll()
                            .Include(e => e.UserFk)
                            .Include(e => e.OrganizationUnitFk).Include(e => e.RiskActivities)
                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskImpactFk).Include(e => e.RiskActivities)
                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskTypeFk).Include(e => e.RiskActivities)
                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskMitigations).Include(e => e.RiskActivities)
                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskControls).Include(e => e.RiskActivities)
                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskHazardResponsibilties).ThenInclude(e => e.UserFk)
                            .FirstOrDefaultAsync();
                string toolname = (from a in _riskMatrixRepository.GetAll()
                                   where a.Id == filteredRiskActivities.RiskMatrixToolId
                                   select a.Name).FirstOrDefault();
                 output = new GetRiskForViewDto { Risk = ObjectMapper.Map<RiskDto>(filteredRiskActivities), ToolName = toolname };


            }
            else
			{
                var filteredRiskActivities = await _riskRepository.GetAll()
                                            .Include(e => e.UserFk)
                                            .Include(e => e.OrganizationUnitFk).Include(e => e.RiskActivities)
                                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskImpactFk).Include(e => e.RiskActivities)
                                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskTypeFk).Include(e => e.RiskActivities)
                                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskMitigations).Include(e => e.RiskActivities)
                                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskControls).Include(e => e.RiskActivities)
                                            .ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskHazardResponsibilties).ThenInclude(e => e.UserFk)
                                            .Where(e => e.Id == id).FirstOrDefaultAsync();
                string toolname = (from a in _riskMatrixRepository.GetAll()
								   where a.Id== filteredRiskActivities.RiskMatrixToolId
                                   select a.Name).FirstOrDefault();
                 output = new GetRiskForViewDto { Risk = ObjectMapper.Map<RiskDto>(filteredRiskActivities), ToolName = toolname };

            }


            return output;
			
		}

        public async Task<List<RiskDto>> GetNewRiskReport(int? Id)
        {
			//if (Id == null)
			//{

   //             var viewModel = (from o in _riskRepository.GetAll()
   //                         join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
   //                         from s1 in j1.DefaultIfEmpty()
   //                         join o2 in _lookup_userRepository.GetAll() on o.ApprovalId equals o2.Id into j2
   //                         from s2 in j2.DefaultIfEmpty()
   //                         join o3 in _riskMatrixRepository.GetAll() on o.RiskMatrixToolId equals o3.Id into j3
   //                         from s3 in j3.DefaultIfEmpty()

                                
   //                              let Activities = _riskActivityRepository.GetAll()
   //                             .Where(e => e.RiskId == o.Id)
   //                             .Select(e => new RiskActivityDto
   //                             {
   //                                 Id = e.Id,
   //                                 Activity = e.Activity,
   //                                 RiskHazards = e.RiskHazards.Select(rh => new RiskHazardDto
   //                                 {
   //                                     Id = rh.Id,
   //                                     Description = rh.Description,
   //                                     BaseMatrixScore = rh.BaseMatrixScore,
   //                                     BaseRiskRatingColor = rh.BaseRiskRatingColor,
   //                                     BaseRiskRatingName = rh.BaseRiskRatingName,
   //                                     ContigencyPlan = rh.ContigencyPlan,
   //                                     ExistingControls = rh.ExistingControls,
   //                                     IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
   //                                     IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
   //                                     NextRiskDate = rh.NextRiskDate,
   //                                     Progress = rh.Progress,
   //                                     ResidualMatrixScore = rh.ResidualMatrixScore,
   //                                     ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
   //                                     ResidualRiskRatingName = rh.ResidualRiskRatingName,
   //                                     RiskTypeFk = rh.RiskTypeFk == null ? null : new RiskTypeDto
   //                                     {
   //                                         Id = rh.RiskTypeFk.Id,
   //                                         Title = rh.RiskTypeFk.Title
   //                                     },
   //                                     //RiskImpactFk = rh.RiskImpactFk == null ? null : new RiskImpactDto
   //                                     //{
   //                                     //    Id = rh.RiskImpactFk.Id,
   //                                     //    Title = rh.RiskImpactFk.Title
   //                                     //},
   //                                     UserFk = rh.UserFk == null ? null : new UserEditDto
   //                                     {
   //                                         Id = rh.UserFk.Id,
   //                                         FullName = rh.UserFk.FullName
   //                                     },
   //                                     RiskMitigations = rh.RiskMitigations.Select(rm => new RiskMitigationDto
   //                                     {
   //                                         Id = rm.Id,
   //                                         Description = rm.Description,
   //                                         ControlId=rm.ControlId,
   //                                         ControlLimit=rm.ControlLimit
   //                                     }).ToList(),
   //                                     RiskControls = rh.RiskControls.Select(rc => new RiskControlDto
   //                                     {
   //                                         Id = rc.Id,
   //                                         Description = rc.Description,
   //                                         ControlLimit = rc.ControlLimit
   //                                     }).ToList(),
   //                                     RiskPostMitigations = rh.RiskPostMitigations.Select(rpm => new RiskPostMitigationDto
   //                                     {
   //                                         Id = rpm.Id,
   //                                         Description = rpm.Description,
   //                                         Type= rpm.Type
   //                                     }).ToList(),
   //                                     //RiskHazardResponsibilties = rh.RiskHazardResponsibilties.Select(rhr => new RiskHazardResponsibiltyDto
   //                                     //{
   //                                     //    Id = rhr.Id,
   //                                     //    UserId = rhr.UserId,
   //                                     //    UserFk = rhr.UserFk == null ? null : new UserEditDto
   //                                     //    {
   //                                     //        Id = rhr.UserFk.Id,
   //                                     //        FullName = rhr.UserFk.FullName
   //                                     //    }
   //                                     //}).ToList(),
   //                                     Todolists = _todolistRepository.GetAll().Include(c=>c.TodoAssignees).ThenInclude(c=>c.UserFk)
   //                                         .Where(t => t.MasterRecordId == rh.Id && t.ModuleId == 9)
   //                                         .Select(t => new TodolistDto
   //                                         {
   //                                             Id = t.Id,
   //                                             Title = t.Title,
   //                                             Description=t.Description,
   //                                             Status=t.Status,
   //                                             Priority=t.Priority,
   //                                             CreationTime=t.CreationTime,
   //                                             CreatorUserId=t.CreatorUserId,
   //                                             Assignees= ObjectMapper.Map<List<UserListDto>>(t.TodoAssignees.Select(c=>c.UserFk)),
   //                                         }).ToList()
   //                                 }).ToList()
   //                             }).ToList()
   //                              let LegendKeys = _legendKeyRepository.GetAll()
   //  .Where(lk => lk.RiskMatrixId == o.RiskMatrixToolId)
   //  .Select(lk => new LegendKeyDto
   //  {
   //      Id = lk.Id,
   //      Description = lk.Description,
   //      Color=lk.Color,
   //      Name=lk.Name,
   //      Max=lk.Max,
   //      Min=lk.Min,
   //  }).ToList()
   //                              let Likelihoods = _likelihoodRepository.GetAll()
   //                                  .Where(lh => lh.RiskMatrixId == o.RiskMatrixToolId)
   //                                  .Select(lh => new LikelihoodDto
   //                                  {
   //                                      Id = lh.Id,
   //                                      Description = lh.Description,
   //                                      Name=lh.Name,

   //                                  }).ToList()
   //                              let Consequences = _consequenceRepository.GetAll()
   //                                  .Where(c => c.RiskMatrixId == o.RiskMatrixToolId)
   //                                  .Select(c => new ConsequenceDto
   //                                  {
   //                                      Id = c.Id,
   //                                      Description = c.Description,
   //                                      Name=c.Name,
   //                                  }).ToList()
   //             //                 let RiskCounts = (from rh in _riskHazardRepository.GetAll()
   //             //                                   join ra in _riskActivityRepository.GetAll() on rh.RiskActivityId equals ra.Id
   //             //                                   where ra.RiskId == o.Id
   //             //                                   group rh by new { rh.BaseMatrixScore, rh.ResidualMatrixScore } into g
   //             //                                   select new RiskCountDto
   //             //                                   {
   //             //                                       BaseRiskScore = g.Key.BaseMatrixScore,
   //             //                                       ResidualRiskScore = g.Key.ResidualMatrixScore,
   //             //                                       BaseRiskCount = g.Count(),
   //             //                                       ResidualRiskCount = g.Count()
   //             //                                   }).ToList()
   //             //                 let RiskHazards = _riskHazardRepository.GetAll()
   //             //                     .Join(_riskActivityRepository.GetAll(), rh => rh.RiskActivityId, ra => ra.Id, (rh, ra) => new { rh, ra })
   //             //                     .Where(joined => joined.ra.RiskId == o.Id)
   //             //                     .Select(joined => new
   //             //                     {
   //             //                         joined.rh.ResidualMatrixScore,
   //             //                         joined.rh.BaseMatrixScore,
   //             //                         joined.rh.BaseRiskRatingColor,
   //             //                         joined.rh.ResidualRiskRatingColor
   //             //                     }).ToList()
   //             //                 let StaticNumbers = new int[][]
   //             //                 {
   //             //new int[] { 9, 16, 20, 23, 25 },
   //             //new int[] { 7, 13, 18, 21, 24 },
   //             //new int[] { 4, 11, 15, 19, 22 },
   //             //new int[] { 2, 6, 12, 14, 17 },
   //             //new int[] { 1, 3, 5, 8, 10 }
   //             //                 }
   //             //                 let MatrixCells = (from i in Enumerable.Range(0, Likelihoods.Count)
   //             //                                    from j in Enumerable.Range(0, Consequences.Count)
   //             //                                    let number = StaticNumbers[i][j]
   //             //                                    let baseRiskColor = RiskHazards != null ? RiskHazards.FirstOrDefault(rh => rh.BaseMatrixScore == number).BaseRiskRatingColor : null
   //             //                                    let residualRiskColor = RiskHazards != null ? RiskHazards.FirstOrDefault(rh => rh.ResidualMatrixScore == number).ResidualRiskRatingColor : null
   //             //                                    let baseRiskCount = RiskCounts != null ? RiskCounts.FirstOrDefault(rc => rc.BaseRiskScore == number).BaseRiskCount : 0
   //             //                                    let residualRiskCount = RiskCounts != null ? RiskCounts.FirstOrDefault(rc => rc.ResidualRiskScore == number).ResidualRiskCount : 0
   //             //                                    select new MatrixCellDto
   //             //                                    {
   //             //                                        LikelihoodId = Likelihoods[i].Id,
   //             //                                        ConsequenceId = Consequences[j].Id,
   //             //                                        Number = number,
   //             //                                        BaseRiskColor = baseRiskColor,
   //             //                                        ResidualRiskColor = residualRiskColor,
   //             //                                        BaseRiskCount = baseRiskCount,
   //             //                                        ResidualRiskCount = residualRiskCount
   //             //                                    }).ToList()

   //                              select new RiskDto
   //                         {
   //                             Id = o.Id,
   //                                  AutoCode = o.AutoCode,
   //                                  Title = o.Title,
   //                             RiskType=o.RiskType,
   //                             Description=o.Description,
   //                             OrganizationUnitFk = s1 == null ? null : new OrganizationUnitDto
   //                             {
   //                                 Id = s1.Id,
   //                                 DisplayName = s1.DisplayName
   //                             },
   //                             UserFk = s2 == null ? null : new UserEditDto
   //                             {
   //                                 Id = s2.Id,
   //                                 FullName = s2.FullName
   //                             },
   //                             OrganizationUnitDisplayName=s1.DisplayName,
   //                             RiskActivities = Activities,
   //                             LikelihoodList = Likelihoods,
   //                             LegendKeyList = LegendKeys,
   //                            ConsequencesList = Consequences,
   //                           //  RiskCounts = RiskCounts,
   //                              }).ToList();
              
   //               return  viewModel;

   //         }
			//else
			//{
                var viewModel =  (from o in _riskRepository.GetAll()

                                 join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 join o2 in _lookup_userRepository.GetAll() on o.ApprovalId equals o2.Id into j2
                                 from s2 in j2.DefaultIfEmpty()

                                 join o3 in _riskMatrixRepository.GetAll() on o.RiskMatrixToolId equals o3.Id into j3
                                 from s3 in j3.DefaultIfEmpty()
                                 where o.Id== Id


                                  let Activities = _riskActivityRepository.GetAll()
                              .Where(e => e.RiskId == o.Id)
                              .Select(e => new RiskActivityDto
                              {
                                  Id = e.Id,
                                  Activity = e.Activity,
                                  RiskHazards = e.RiskHazards.Select(rh => new RiskHazardDto
                                  {
                                      Id = rh.Id,
                                      Description = rh.Description,
                                      BaseMatrixScore = rh.BaseMatrixScore,
                                      BaseRiskRatingColor = rh.BaseRiskRatingColor,
                                      BaseRiskRatingName = rh.BaseRiskRatingName,
                                      ContigencyPlan = rh.ContigencyPlan,
                                      ExistingControls = rh.ExistingControls,
                                      IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
                                      IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
                                      NextRiskDate = rh.NextRiskDate,
                                      Progress = rh.Progress,
                                      ResidualMatrixScore = rh.ResidualMatrixScore,
                                      ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
                                      ResidualRiskRatingName = rh.ResidualRiskRatingName,
                                      CurrentMatrixScore = rh.CurrentMatrixScore,
                                      CurrentRiskRatingColor = rh.CurrentRiskRatingColor,
                                      CurrentRiskRatingName = rh.CurrentRiskRatingName,
                                      RiskTypeFk = rh.RiskTypeFk == null ? null : new RiskTypeDto
                                      {
                                          Id = rh.RiskTypeFk.Id,
                                          Title = rh.RiskTypeFk.Title
                                      },
                                      //RiskImpactFk = rh.RiskImpactFk == null ? null : new RiskImpactDto
                                      //{
                                      //    Id = rh.RiskImpactFk.Id,
                                      //    Title = rh.RiskImpactFk.Title
                                      //},
                                      UserFk = rh.UserFk == null ? null : new UserEditDto
                                      {
                                          Id = rh.UserFk.Id,
                                          FullName = rh.UserFk.FullName
                                      },
                                      RiskMitigations = rh.RiskMitigations.Select(rm => new RiskMitigationDto
                                      {
                                          Id = rm.Id,
                                          Description = rm.Description,
                                          ControlId = rm.ControlId,
                                          ControlLimit = rm.ControlLimit
                                      }).ToList(),
                                      RiskControls = rh.RiskControls.Select(rc => new RiskControlDto
                                      {
                                          Id = rc.Id,
                                          Description = rc.Description,
                                          ControlLimit = rc.ControlLimit
                                      }).ToList(),
                                      RiskPostMitigations = rh.RiskPostMitigations.Select(rpm => new RiskPostMitigationDto
                                      {
                                          Id = rpm.Id,
                                          Description = rpm.Description,
                                          Type = rpm.Type
                                      }).ToList(),
                                      ////RiskHazardResponsibilties = rh.RiskHazardResponsibilties.Select(rhr => new RiskHazardResponsibiltyDto
                                      ////{
                                      ////    Id = rhr.Id,
                                      ////    UserId = rhr.UserId,
                                      ////    UserFk = rhr.UserFk == null ? null : new UserEditDto
                                      ////    {
                                      ////        Id = rhr.UserFk.Id,
                                      ////        FullName = rhr.UserFk.FullName
                                      ////    }
                                      ////}).ToList(),
                                      Todolists = _todolistRepository.GetAll().Include(c => c.TodoAssignees).ThenInclude(c => c.UserFk)
                                          .Where(t => t.MasterRecordId == rh.Id && t.ModuleId == 9)
                                          .Select(t => new TodolistDto
                                          {
                                              Id = t.Id,
                                              Title = t.Title,
                                              Description = t.Description,
                                              Status = t.Status,
                                              Priority = t.Priority,
                                              CreationTime = t.CreationTime,
                                              CreatorUserId = t.CreatorUserId,
                                              Assignees = ObjectMapper.Map<List<UserListDto>>(t.TodoAssignees.Select(c => c.UserFk)),
                                              AssigneeName = string.Join(", ", t.TodoAssignees.Select(c => c.UserFk.FullName))
                                          }).ToList()
                                     
                                  }).ToList()
                              }).ToList()
      //                            let LegendKeys = _legendKeyRepository.GetAll()
      //.Where(lk => lk.RiskMatrixId == o.RiskMatrixToolId)
      //.Select(lk => new LegendKeyDto
      //{
      //    Id = lk.Id,
      //    Description = lk.Description,
      //    Color = lk.Color,
      //    Name = lk.Name,
      //    Max = lk.Max,
      //    Min = lk.Min,
      //}).ToList()
                                  //let Likelihoods = _likelihoodRepository.GetAll()
                                  //    .Where(lh => lh.RiskMatrixId == o.RiskMatrixToolId)
                                  //    .Select(lh => new LikelihoodDto
                                  //    {
                                  //        Id = lh.Id,
                                  //        Description = lh.Description,
                                  //        Name = lh.Name,

                                  //    }).ToList()
                                  //let Consequences = _consequenceRepository.GetAll()
                                  //    .Where(c => c.RiskMatrixId == o.RiskMatrixToolId)
                                  //    .Select(c => new ConsequenceDto
                                  //    {
                                  //        Id = c.Id,
                                  //        Description = c.Description,
                                  //        Name = c.Name,
                                  //    }).ToList()
                                  //                 let RiskCounts = (from rh in _riskHazardRepository.GetAll()
                                  //                                   join ra in _riskActivityRepository.GetAll() on rh.RiskActivityId equals ra.Id
                                  //                                   where ra.RiskId == o.Id
                                  //                                   group rh by new { rh.BaseMatrixScore, rh.ResidualMatrixScore } into g
                                  //                                   select new RiskCountDto
                                  //                                   {
                                  //                                       BaseRiskScore = g.Key.BaseMatrixScore,
                                  //                                       ResidualRiskScore = g.Key.ResidualMatrixScore,
                                  //                                       BaseRiskCount = g.Count(),
                                  //                                       ResidualRiskCount = g.Count()
                                  //                                   }).ToList()
                                  //                 let RiskHazards = _riskHazardRepository.GetAll()
                                  //                     .Join(_riskActivityRepository.GetAll(), rh => rh.RiskActivityId, ra => ra.Id, (rh, ra) => new { rh, ra })
                                  //                     .Where(joined => joined.ra.RiskId == o.Id)
                                  //                     .Select(joined => new
                                  //                     {
                                  //                         joined.rh.ResidualMatrixScore,
                                  //                         joined.rh.BaseMatrixScore,
                                  //                         joined.rh.BaseRiskRatingColor,
                                  //                         joined.rh.ResidualRiskRatingColor
                                  //                     }).ToList()
                                  //                 let StaticNumbers = new int[][]
                                  //                 {
                                  //new int[] { 9, 16, 20, 23, 25 },
                                  //new int[] { 7, 13, 18, 21, 24 },
                                  //new int[] { 4, 11, 15, 19, 22 },
                                  //new int[] { 2, 6, 12, 14, 17 },
                                  //new int[] { 1, 3, 5, 8, 10 }
                                  //                 }
                                  //                 let MatrixCells = (from i in Enumerable.Range(0, Likelihoods.Count)
                                  //                                    from j in Enumerable.Range(0, Consequences.Count)
                                  //                                    let number = StaticNumbers[i][j]
                                  //                                    let baseRiskColor = RiskHazards != null ? RiskHazards.FirstOrDefault(rh => rh.BaseMatrixScore == number).BaseRiskRatingColor : null
                                  //                                    let residualRiskColor = RiskHazards != null ? RiskHazards.FirstOrDefault(rh => rh.ResidualMatrixScore == number).ResidualRiskRatingColor : null
                                  //                                    let baseRiskCount = RiskCounts != null ? RiskCounts.FirstOrDefault(rc => rc.BaseRiskScore == number).BaseRiskCount : 0
                                  //                                    let residualRiskCount = RiskCounts != null ? RiskCounts.FirstOrDefault(rc => rc.ResidualRiskScore == number).ResidualRiskCount : 0
                                  //                                    select new MatrixCellDto
                                  //                                    {
                                  //                                        LikelihoodId = Likelihoods[i].Id,
                                  //                                        ConsequenceId = Consequences[j].Id,
                                  //                                        Number = number,
                                  //                                        BaseRiskColor = baseRiskColor,
                                  //                                        ResidualRiskColor = residualRiskColor,
                                  //                                        BaseRiskCount = baseRiskCount,
                                  //                                        ResidualRiskCount = residualRiskCount
                                  //                                    }).ToList()

                                  select new RiskDto
                                  {
                                      Id = o.Id,
                                      AutoCode = o.AutoCode,
                                      Title = o.Title,
                                      RiskType = o.RiskType,
                                      Description = o.Description,
                                      TenantId=o.TenantId,
                                      UserId = AbpSession.UserId,
                                      OrganizationUnitFk = s1 == null ? null : new OrganizationUnitDto
                                      {
                                          Id = s1.Id,
                                          DisplayName = s1.DisplayName
                                      },
                                      UserFk = s2 == null ? null : new UserEditDto
                                      {
                                          Id = s2.Id,
                                          FullName = s2.FullName
                                      },
                                      OrganizationUnitDisplayName = s1.DisplayName,
                                      RiskActivities = Activities,
                                //      LikelihoodList = Likelihoods,
                                 //     LegendKeyList = LegendKeys,
                                 //     ConsequencesList = Consequences,
                                      //  RiskCounts = RiskCounts,
                                  }).ToList();

                return viewModel;

        //    }



        }

        public async Task <GetRiskForViewDto> RiskRegister(int[] id)
		{
		

				if (id.Count() == 0)
				{
					var filteredRiskActivities = await _riskRepository.GetAll()
							 .Include(e => e.UserFk)
							.Include(e => e.OrganizationUnitFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskImpactFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskTypeFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskMitigations).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskControls).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskHazardResponsibilties).ThenInclude(e => e.UserFk).ToListAsync();

					var output = new GetRiskForViewDto { Risks = ObjectMapper.Map<List<RiskDto>>(filteredRiskActivities) };
					return output;
				}
				else

				{
					var filteredRiskActivities = await _riskRepository.GetAll()
							.Include(e => e.OrganizationUnitFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskImpactFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskTypeFk).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskMitigations).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskControls).Include(e => e.RiskActivities)
							.ThenInclude(e => e.RiskHazards).ThenInclude(e => e.RiskHazardResponsibilties).ThenInclude(e => e.UserFk)
							.Where(e => id.Contains(e.Id)).ToListAsync();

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
        public async Task<GetReportForViewDto> GetTestTReport()
        {
            var report = await _reportRepository.FirstOrDefaultAsync(c => c.Title == "TestReport2");

            var output = new GetReportForViewDto { Report = ObjectMapper.Map<ReportDto>(report) };

            //if (output.Report.UserId != null)
            //{
            //    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Report.UserId);
            //    output.UserName = _lookupUser?.Name?.ToString();
            //}

            return output;
        }

    }
}