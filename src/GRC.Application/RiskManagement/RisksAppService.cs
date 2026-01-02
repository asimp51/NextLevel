using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Organizations;
using Abp.UI;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Inspection;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using GRC.Organizations.Dto;
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement.Exporting;
using GRC.Sessions.Dto;
using GRC.StoreProcedure;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
					using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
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

                // 2. Build the main query with optimized includes and filtering
                var result = _riskRepository.GetAll()
        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
        .WhereIf(input.MinRiskTypeFilter != null, e => e.RiskType >= input.MinRiskTypeFilter)
        .WhereIf(input.MaxRiskTypeFilter != null, e => e.RiskType <= input.MaxRiskTypeFilter)
        .WhereIf(input.MinRiskScopeFilter != null, e => e.RiskScope >= input.MinRiskScopeFilter)
        .WhereIf(input.MaxRiskScopeFilter != null, e => e.RiskScope <= input.MaxRiskScopeFilter)
      //  .WhereIf(input.MinDueDateFilter != null, e => e.NextRiskDate >= input.MinDueDateFilter)
       // .WhereIf(input.MaxDueDateFilter != null, e => e.NextRiskDate <= input.MaxDueDateFilter)
        .WhereIf(input.RiskAutoCodeFilter != null, e => e.Id == input.RiskAutoCodeFilter)
        .WhereIf(input.RiskAssessmentTypeFilter != null, e => e.RiskType == input.RiskAssessmentTypeFilter)
        .WhereIf(input.OrganizationUnitDisplayNameFilter1 != null, e => e.OrganizationUnitId == input.OrganizationUnitDisplayNameFilter1)
        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter),
            e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter).AsNoTracking();


                var pagedAndFilteredRisks = await result
                                               .OrderBy(input.Sorting ?? "id asc")
                                            .PageBy(input).Select(o => new
                                            {
                                                // Risk fields
                                                Risk = new
                                                {
                                                    o.Id,
                                                    o.AutoCode,
                                                    o.Title,
                                                    o.Description,
                                                    o.RiskType,
                                                    o.RiskScope,
                                                    o.DueDate,
                                                    o.NextRiskDate,
                                                    CreationTime = o.CreationTime,
                                                    o.ApprovalId,
                                                    o.RiskMatrixToolId,
                                                    OrganizationUnitId = o.OrganizationUnitFk.Id,
                                                    OrganizationUnitName = o.OrganizationUnitFk.DisplayName,
                                                    o.RiskTeam
                                                },
                                                // Activities with hazards
                                                RiskActivities = o.RiskActivities.Select(ra => new
                                                {
                                                    Activity = new
                                                    {
                                                        ra.Id,
                                                        ra.Activity
                                                    },
                                                    RiskHazards = ra.RiskHazards.Select(rh => new
                                                    {
                                                        Hazard = new
                                                        {
                                                            rh.Id,
                                                            rh.Description,
                                                            rh.BaseMatrixScore,
                                                            rh.BaseRiskRatingColor,
                                                            rh.BaseRiskRatingName,
                                                            rh.ContigencyPlan,
                                                            rh.ExistingControls,
                                                            rh.IsBaseRiskAcceptable,
                                                            rh.IsResidualRiskAcceptable,
                                                            rh.NextRiskDate,
                                                            rh.Progress,
                                                            rh.FileExtension,
                                                            rh.ResidualMatrixScore,
                                                            rh.ResidualRiskRatingColor,
                                                            rh.ResidualRiskRatingName,
                                                            rh.CurrentMatrixScore,
                                                            rh.CurrentRiskRatingColor,
                                                            rh.CurrentRiskRatingName
                                                        },
                                                        RiskMitigationCount = rh.RiskMitigations.Count,
                                                        RiskControlCount = rh.RiskControls.Count,
                                                        TodoCount = _todolistRepository.GetAll()
                                                          .Count(t => t.MasterRecordId == rh.Id && t.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Risk)
                                                    })
                                                })
                                            }).AsNoTracking()
                                            .ToListAsync();
                


                // Transform to final DTO
                var finalResult = pagedAndFilteredRisks.Select(r => new GetRiskForViewDto
                {
                    Risk = new RiskDto
                    {
                        Id = r.Risk.Id,
                        AutoCode = r.Risk.AutoCode,
                        Title = r.Risk.Title,
                        Description = r.Risk.Description,
                        RiskType = r.Risk.RiskType,
                        RiskScope = r.Risk.RiskScope,
                        DueDate = r.Risk.DueDate,
                        NextRiskDate = r.Risk.NextRiskDate,
                        CreationTime = r.Risk.CreationTime,
                        ApprovalId = r.Risk.ApprovalId,
                        RiskMatrixToolId = r.Risk.RiskMatrixToolId
                    },
                    OrganizationUnitDisplayName = r.Risk.OrganizationUnitName,
                    RiskActivities = r.RiskActivities.Select(a => new RiskActivityDto
                    {
                        Id = a.Activity.Id,
                        Activity = a.Activity.Activity,
                        RiskHazards = a.RiskHazards.Select(h => new RiskHazardDto
                        {
                            Id = h.Hazard.Id,
                            Description = h.Hazard.Description,
                            BaseMatrixScore = h.Hazard.BaseMatrixScore,
                            BaseRiskRatingColor = h.Hazard.BaseRiskRatingColor,
                            BaseRiskRatingName = h.Hazard.BaseRiskRatingName,
                            ContigencyPlan = h.Hazard.ContigencyPlan,
                            ExistingControls = h.Hazard.ExistingControls,
                            IsBaseRiskAcceptable = h.Hazard.IsBaseRiskAcceptable,
                            IsResidualRiskAcceptable = h.Hazard.IsResidualRiskAcceptable,
                            NextRiskDate = h.Hazard.NextRiskDate,
                            Progress = h.Hazard.Progress,
                            FileExtension= h.Hazard.FileExtension,
                            ResidualMatrixScore = h.Hazard.ResidualMatrixScore,
                            ResidualRiskRatingColor = h.Hazard.ResidualRiskRatingColor,
                            ResidualRiskRatingName = h.Hazard.ResidualRiskRatingName,
                            CurrentMatrixScore = h.Hazard.CurrentMatrixScore,
                            CurrentRiskRatingColor = h.Hazard.CurrentRiskRatingColor,
                            CurrentRiskRatingName = h.Hazard.CurrentRiskRatingName,
                            RiskMitigationCount = h.RiskMitigationCount,
                            RiskControlCount = h.RiskControlCount,
                            TodolistCount = _todolistRepository.GetAll()
                                .Count(t => t.MasterRecordId == h.Hazard.Id && t.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Risk)
                        }).ToList()
                    }).ToList(),
                    Team = r.Risk.RiskTeam != null
                        ? _lookup_userRepository.GetAll()
                            .Where(u => r.Risk.RiskTeam.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(long.Parse)
                                .Contains(u.Id))
                            .Select(u => new UserListDto
                            {
                                Id = u.Id,
                                Name = u.Name,
                                Surname = u.Surname
                                // Include other needed user fields
                            })
                            .ToList()
                        : new List<UserListDto>()
                }).ToList();



                var totalCount = result.Count();

                return new PagedResultDto<GetRiskForViewDto>(
                    totalCount,
                     finalResult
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
                var orgUnitIdHashSet = new HashSet<long>(organizationUnitIds);


                var result = _riskRepository.GetAll()
      .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
      .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
      .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
      .WhereIf(input.MinRiskTypeFilter != null, e => e.RiskType >= input.MinRiskTypeFilter)
      .WhereIf(input.MaxRiskTypeFilter != null, e => e.RiskType <= input.MaxRiskTypeFilter)
      .WhereIf(input.MinRiskScopeFilter != null, e => e.RiskScope >= input.MinRiskScopeFilter)
      .WhereIf(input.MaxRiskScopeFilter != null, e => e.RiskScope <= input.MaxRiskScopeFilter)
   //   .WhereIf(input.MinDueDateFilter != null, e => e.NextRiskDate >= input.MinDueDateFilter)
   //   .WhereIf(input.MaxDueDateFilter != null, e => e.NextRiskDate <= input.MaxDueDateFilter)
      .WhereIf(input.RiskAssessmentTypeFilter != null, e => e.RiskType == input.RiskAssessmentTypeFilter)
      .WhereIf(input.OrganizationUnitDisplayNameFilter1 != null, e => e.OrganizationUnitId == input.OrganizationUnitDisplayNameFilter1)
      .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter),e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter).AsNoTracking()
      .Where(c => organizationUnitIds.Contains((long)c.OrganizationUnitId)).AsNoTracking();
              
                
                var pagedAndFilteredRisks = await result
                                            .OrderBy(input.Sorting ?? "id asc")
                                         .PageBy(input).Select(o => new
                                         {
                                             // Risk fields
                                             Risk = new
                                             {
                                                 o.Id,
                                                 o.AutoCode,
                                                 o.Title,
                                                 o.Description,
                                                 o.RiskType,
                                                 o.RiskScope,
                                                 o.DueDate,
                                                 o.NextRiskDate,
                                                 o.CreationTime,
                                                 o.ApprovalId,
                                                 o.RiskMatrixToolId,
                                                 OrganizationUnitId = o.OrganizationUnitFk.Id,
                                                 OrganizationUnitName = o.OrganizationUnitFk.DisplayName,
                                                 o.RiskTeam
                                             },
                                             // Activities with hazards
                                             RiskActivities = o.RiskActivities.Select(ra => new
                                             {
                                                 Activity = new
                                                 {
                                                     ra.Id,
                                                     ra.Activity
                                                 },
                                                 RiskHazards = ra.RiskHazards.Select(rh => new
                                                 {
                                                     Hazard = new
                                                     {
                                                         rh.Id,
                                                         rh.Description,
                                                         rh.BaseMatrixScore,
                                                         rh.BaseRiskRatingColor,
                                                         rh.BaseRiskRatingName,
                                                         rh.ContigencyPlan,
                                                         rh.ExistingControls,
                                                         rh.IsBaseRiskAcceptable,
                                                         rh.IsResidualRiskAcceptable,
                                                         rh.NextRiskDate,
                                                         rh.Progress,
                                                         rh.FileExtension,
                                                         rh.ResidualMatrixScore,
                                                         rh.ResidualRiskRatingColor,
                                                         rh.ResidualRiskRatingName,
                                                         rh.CurrentMatrixScore,
                                                         rh.CurrentRiskRatingColor,
                                                         rh.CurrentRiskRatingName
                                                     },
                                                     RiskMitigationCount = rh.RiskMitigations.Count,
                                                     RiskControlCount = rh.RiskControls.Count,
                                                     TodoCount = _todolistRepository.GetAll()
                                                       .Count(t => t.MasterRecordId == rh.Id && t.ModuleId == 9)
                                                 })
                                             })
                                         }).AsNoTracking()
                                            .ToListAsync();


            // Transform to final DTO
            var finalResult = pagedAndFilteredRisks.Select(r => new GetRiskForViewDto
                {
                    Risk = new RiskDto
                    {
                        Id = r.Risk.Id,
                        AutoCode = r.Risk.AutoCode,
                        Title = r.Risk.Title,
                        Description = r.Risk.Description,
                        RiskType = r.Risk.RiskType,
                        RiskScope = r.Risk.RiskScope,
                        DueDate = r.Risk.DueDate,
                        NextRiskDate = r.Risk.NextRiskDate,
                        CreationTime = r.Risk.CreationTime,
                        ApprovalId = r.Risk.ApprovalId,
                        RiskMatrixToolId = r.Risk.RiskMatrixToolId
                    },
                    OrganizationUnitDisplayName = r.Risk.OrganizationUnitName,
                    RiskActivities = r.RiskActivities.Select(a => new RiskActivityDto
                    {
                        Id = a.Activity.Id,
                        Activity = a.Activity.Activity,
                        RiskHazards = a.RiskHazards.Select(h => new RiskHazardDto
                        {
                            Id = h.Hazard.Id,
                            Description = h.Hazard.Description,
                            BaseMatrixScore = h.Hazard.BaseMatrixScore,
                            BaseRiskRatingColor = h.Hazard.BaseRiskRatingColor,
                            BaseRiskRatingName = h.Hazard.BaseRiskRatingName,
                            ContigencyPlan = h.Hazard.ContigencyPlan,
                            ExistingControls = h.Hazard.ExistingControls,
                            IsBaseRiskAcceptable = h.Hazard.IsBaseRiskAcceptable,
                            IsResidualRiskAcceptable = h.Hazard.IsResidualRiskAcceptable,
                            NextRiskDate = h.Hazard.NextRiskDate,
                            Progress = h.Hazard.Progress,
                            FileExtension = h.Hazard.FileExtension,
                            ResidualMatrixScore = h.Hazard.ResidualMatrixScore,
                            ResidualRiskRatingColor = h.Hazard.ResidualRiskRatingColor,
                            ResidualRiskRatingName = h.Hazard.ResidualRiskRatingName,
                            CurrentMatrixScore = h.Hazard.CurrentMatrixScore,
                            CurrentRiskRatingColor = h.Hazard.CurrentRiskRatingColor,
                            CurrentRiskRatingName = h.Hazard.CurrentRiskRatingName,
                            RiskMitigationCount = h.RiskMitigationCount,
                            RiskControlCount = h.RiskControlCount,
                            TodolistCount = _todolistRepository.GetAll()
                                .Count(t => t.MasterRecordId == h.Hazard.Id && t.ModuleId == 9)
                        }).ToList()
                    }).ToList(),
                    Team = r.Risk.RiskTeam != null
                        ? _lookup_userRepository.GetAll()
                            .Where(u => r.Risk.RiskTeam.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(long.Parse)
                                .Contains(u.Id))
                            .Select(u => new UserListDto
                            {
                                Id = u.Id,
                                Name = u.Name,
                                Surname = u.Surname,
                                ProfilePictureId = u.ProfilePictureId

                                // Include other needed user fields
                            })
                            .ToList()
                        : new List<UserListDto>()
                }).ToList();




                var totalCount = result.Count();

                return new PagedResultDto<GetRiskForViewDto>(
                    totalCount,
                     finalResult
                );
            }

           // }
        }

        /// <summary>
        /// Gets all escalated enterprise risks from RiskHazards table for the Enterprise Risks tab
        /// </summary>
        public async Task<PagedResultDto<GetEnterpriseRiskForViewDto>> GetAllEnterpriseRisks(GetAllEnterpriseRisksInput input)
        {
            // Query RiskHazards with proper joins through RiskActivity → Risk → OrganizationUnit
            var query = from rh in _riskHazardRepository.GetAll()
                        join ra in _riskActivityRepository.GetAll() on rh.RiskActivityId equals ra.Id into raJoin
                        from ra in raJoin.DefaultIfEmpty()
                        join r in _riskRepository.GetAll() on ra.RiskId equals r.Id into rJoin
                        from r in rJoin.DefaultIfEmpty()
                        join ou in _lookup_organizationUnitRepository.GetAll() on r.OrganizationUnitId equals ou.Id into ouJoin
                        from ou in ouJoin.DefaultIfEmpty()
                        join rt in _lookup_riskTypeRepository.GetAll() on rh.RiskTypeId equals rt.Id into rtJoin
                        from rt in rtJoin.DefaultIfEmpty()
                        join u in _lookup_userRepository.GetAll() on rh.RiskOwner equals u.Id into uJoin
                        from u in uJoin.DefaultIfEmpty()
                        where rh.IsEREsclate == true && !string.IsNullOrWhiteSpace(rh.ERJsonAuditWithApproval)
                        select new
                        {
                            RiskHazard = rh,
                            RiskTypeName = rt.Title ?? "",
                            OwnerName = u != null ? (u.Name + " " + u.Surname) : "",
                            RiskDescription = rh.Description ?? "",
                            OrganizationUnitId = ou != null ? ou.Id : (long?)null,
                            DepartmentName = ou != null ? ou.DisplayName : "",
                            RiskId = ra != null ? ra.Id : (int?)null,
                            ActivityName = ra != null ? ra.Activity : ""
                        };

            // Apply filters
            query = query
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e =>
                    e.RiskTypeName.Contains(input.Filter) ||
                    e.OwnerName.Contains(input.Filter) ||
                    e.RiskDescription.Contains(input.Filter) ||
                    e.DepartmentName.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeFilter), e => e.RiskTypeName.Contains(input.RiskTypeFilter));

            // TODO: Add OrganizationUnit filter when activated
            // Filter by current user's department or company (traverse up to find ParentId = null)
            // .WhereIf(input.OrganizationUnitIdFilter.HasValue, e =>
            //     e.OrganizationUnitId == input.OrganizationUnitIdFilter ||
            //     // OR check if department belongs to same company as user's department
            // );

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply paging and sorting
            var pagedData = await query
                .OrderBy(input.Sorting ?? "RiskHazard.Id desc")
                .PageBy(input)
                .ToListAsync();

            // Transform to DTOs and parse JSON audit trail
            var results = new List<GetEnterpriseRiskForViewDto>();

            foreach (var item in pagedData)
            {
                DateTime? escalationDate = null;
                string escalationStatus = "Unknown";

                try
                {
                    if (!string.IsNullOrWhiteSpace(item.RiskHazard.ERJsonAuditWithApproval))
                    {
                        var auditTrail = JsonConvert.DeserializeObject<ERGatewayAuditTrailDto>(item.RiskHazard.ERJsonAuditWithApproval);

                        if (auditTrail != null)
                        {
                            escalationStatus = auditTrail.Status ?? "Unknown";

                            // Find the "Escalated" audit entry to get escalation date
                            var escalatedEntry = auditTrail.AuditTrail?
                                .FirstOrDefault(a => a.Action == "Escalated");

                            if (escalatedEntry != null)
                            {
                                escalationDate = escalatedEntry.Timestamp;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log error but continue processing
                    Logger.Error($"Error parsing ERJsonAuditWithApproval for RiskHazard {item.RiskHazard.Id}", ex);
                }

                // Apply status filter if specified
                if (!string.IsNullOrWhiteSpace(input.StatusFilter) && escalationStatus != input.StatusFilter)
                {
                    totalCount--; // Adjust count for filtered items
                    continue;
                }

                results.Add(new GetEnterpriseRiskForViewDto
                {
                    RiskHazardId = item.RiskHazard.Id,
                    RiskTypeName = item.RiskTypeName,
                    OwnerName = item.OwnerName,
                    EscalationDate = escalationDate,
                    RiskDescription = item.RiskDescription,
                    EscalationStatus = escalationStatus,
                    OrganizationUnitId = item.OrganizationUnitId.HasValue ? (int)item.OrganizationUnitId.Value : (int?)null,
                    RiskId = item.RiskId,
                    ActivityName = item.ActivityName
                });
            }

            return new PagedResultDto<GetEnterpriseRiskForViewDto>(
                totalCount,
                results
            );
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

        /// <summary>
        /// Get Risk with ALL related data for dashboard (Activities, Hazards, Controls, Mitigations, Tasks)
        /// Uses efficient single query with Include/ThenInclude pattern following GetAll architecture
        /// </summary>
        public async Task<GetRiskForViewDto> GetRiskDashboardData(int riskId)
        {
            // Single efficient query following GetAll pattern with AsNoTracking
            var riskData = await _riskRepository.GetAll()
                .Include(r => r.RiskActivities)
                    .ThenInclude(a => a.RiskHazards)
                        .ThenInclude(h => h.RiskControls)
                .Include(r => r.RiskActivities)
                    .ThenInclude(a => a.RiskHazards)
                        .ThenInclude(h => h.RiskMitigations)
                .Include(r => r.OrganizationUnitFk)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == riskId);

            if (riskData == null)
            {
                throw new UserFriendlyException("Risk not found");
            }

            // Get all hazard IDs for this risk
            var hazardIds = riskData.RiskActivities
                .SelectMany(a => a.RiskHazards)
                .Select(h => h.Id)
                .ToList();

            // Load ALL tasks for all hazards (both open and completed for progress tracking)
            var allTasks = await _todolistRepository.GetAll()
                .Where(t => hazardIds.Contains(t.MasterRecordId.Value)
                    && t.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk)
                .AsNoTracking()
                .ToListAsync();

            // Map to DTOs
            var output = new GetRiskForViewDto
            {
                Risk = ObjectMapper.Map<RiskDto>(riskData),
                OrganizationUnitDisplayName = riskData.OrganizationUnitFk?.DisplayName,
                RiskActivities = riskData.RiskActivities.Select(a => new RiskActivityDto
                {
                    Id = a.Id,
                    Activity = a.Activity,
                    RiskId = a.RiskId,
                    RiskHazards = a.RiskHazards.Select(h => new RiskHazardDto
                    {
                        Id = h.Id,
                        Description = h.Description,
                        BaseMatrixScore = h.BaseMatrixScore,
                        BaseRiskRatingColor = h.BaseRiskRatingColor,
                        BaseRiskRatingName = h.BaseRiskRatingName,
                        ContigencyPlan = h.ContigencyPlan,
                        ExistingControls = h.ExistingControls,
                        IsBaseRiskAcceptable = h.IsBaseRiskAcceptable,
                        IsResidualRiskAcceptable = h.IsResidualRiskAcceptable,
                        NextRiskDate = h.NextRiskDate,
                        Progress = h.Progress,
                        ResidualMatrixScore = h.ResidualMatrixScore,
                        ResidualRiskRatingColor = h.ResidualRiskRatingColor,
                        ResidualRiskRatingName = h.ResidualRiskRatingName,
                        CurrentMatrixScore = h.CurrentMatrixScore,
                        CurrentRiskRatingColor = h.CurrentRiskRatingColor,
                        CurrentRiskRatingName = h.CurrentRiskRatingName,
                        BaseMatrixLikelihood = h.BaseMatrixLikelihood,
                        BaseMatrixConsequences = h.BaseMatrixConsequences,
                        CurrentMatrixLikelihood = h.CurrentMatrixLikelihood,
                        CurrentMatrixConsequences = h.CurrentMatrixConsequences,
                        ResidualMatrixLikelihood = h.ResidualMatrixLikelihood,
                        ResidualMatrixConsequences = h.ResidualMatrixConsequences,
                        RiskControlCount = h.RiskControls?.Count ?? 0,
                        RiskMitigationCount = h.RiskMitigations?.Count ?? 0,
                        RiskControls = h.RiskControls?.Select(rc => new RiskControlDto
                        {
                            Id = rc.Id,
                            Description = rc.Description,
                            Color = rc.Color,
                            ControlLimit = rc.ControlLimit,
                            RiskHazardId = rc.RiskHazardId
                        }).ToList(),
                        RiskMitigations = h.RiskMitigations?.Select(rm => new RiskMitigationDto
                        {
                            Id = rm.Id,
                            Description = rm.Description,
                            ControlId = rm.ControlId,
                            ControlLimit = rm.ControlLimit,
                            RiskHazardId = rm.RiskHazardId
                        }).ToList(),
                        // Assign tasks for this hazard
                        Todolists = allTasks
                            .Where(t => t.MasterRecordId == h.Id)
                            .Select(t => new TodolistDto
                            {
                                Id = t.Id,
                                Title = t.Title,
                                Description = t.Description,
                                Status = t.Status,
                                Priority = t.Priority,
                                Progress = t.Progress ?? 0,
                                ModuleId = t.ModuleId,
                                MasterRecordId = t.MasterRecordId,
                                CreationTime = t.CreationTime,
                                CreatorUserId = t.CreatorUserId,
                                AssignedTo = t.AssignedTo,
                                DueDate = t.DueDate
                            }).ToList(),
                        TodolistCount = allTasks.Count(t => t.MasterRecordId == h.Id),
                        // Risk Exposure - Mitigation Progress Tracking
                        TotalMitigations = allTasks.Count(t => t.MasterRecordId == h.Id),
                        CompletedMitigations = allTasks.Count(t => t.MasterRecordId == h.Id && t.Status == 4),
                        OpenMitigations = allTasks.Count(t => t.MasterRecordId == h.Id && t.Status != 4)
                    }).ToList()
                }).ToList()
            };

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
            var viewModel = (from o in _riskRepository.GetAll().AsNoTracking().Where(x => x.Id == Id)
                             join o1 in _lookup_organizationUnitRepository.GetAll().AsNoTracking() on o.OrganizationUnitId equals o1.Id into j1
                             from s1 in j1.DefaultIfEmpty()

                             join o2 in _lookup_userRepository.GetAll().AsNoTracking() on o.ApprovalId equals o2.Id into j2
                             from s2 in j2.DefaultIfEmpty()

                             select new
                             {
                                 Risk = o,
                                 OrganizationUnit = s1,
                                 User = s2
                             })
                .ToList() // Switch to client-side evaluation
                .Select(x => new RiskDto
                {
                    Id = x.Risk.Id,
                    AutoCode = x.Risk.AutoCode,
                    Title = x.Risk.Title,
                    RiskType = x.Risk.RiskType,
                    Description = x.Risk.Description,
                    TenantId = x.Risk.TenantId,
                    UserId = AbpSession.UserId,
                    OrganizationUnitFk = x.OrganizationUnit == null ? null : new OrganizationUnitDto
                    {
                        Id = x.OrganizationUnit.Id,
                        DisplayName = x.OrganizationUnit.DisplayName
                    },
                    UserFk = x.User == null ? null : new UserEditDto
                    {
                        Id = x.User.Id,
                        FullName = x.User.FullName
                    },
                    OrganizationUnitDisplayName = x.OrganizationUnit?.DisplayName,
                    RiskActivities = _riskActivityRepository.GetAll().AsNoTracking()
                        .Where(e => e.RiskId == x.Risk.Id)
                        .Select(e => new RiskActivityDto
                        {
                            Id = e.Id,
                            Activity = e.Activity,
                            RiskHazards = e.RiskHazards.AsQueryable().AsNoTracking()
                                .Select(rh => new RiskHazardDto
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
                                    FileExtension = rh.FileExtension,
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
                                    UserFk = rh.UserFk == null ? null : new UserEditDto
                                    {
                                        Id = rh.UserFk.Id,
                                        FullName = rh.UserFk.FullName
                                    },
                                    RiskMitigations = rh.RiskMitigations.AsQueryable().AsNoTracking()
                                        .Select(rm => new RiskMitigationDto
                                        {
                                            Id = rm.Id,
                                            Description = rm.Description,
                                            ControlId = rm.ControlId,
                                            ControlLimit = rm.ControlLimit
                                        }).ToList(),
                                    RiskControls = rh.RiskControls.AsQueryable().AsNoTracking()
                                        .Select(rc => new RiskControlDto
                                        {
                                            Id = rc.Id,
                                            Description = rc.Description,
                                            ControlLimit = rc.ControlLimit
                                        }).ToList(),
                                    RiskPostMitigations = rh.RiskPostMitigations.AsQueryable().AsNoTracking()
                                        .Select(rpm => new RiskPostMitigationDto
                                        {
                                            Id = rpm.Id,
                                            Description = rpm.Description,
                                            Type = rpm.Type
                                        }).ToList(),
                                    Todolists = _todolistRepository.GetAll().AsNoTracking()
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
                                            TodoAssignees = t.TodoAssignees
                                                .Select(a => new UserEditDto
                                                {
                                                    Id = a.UserFk.Id,
                                                    FullName = a.UserFk.FullName
                                                }).ToList(),
                                            AssigneeName = string.Join(", ", t.TodoAssignees.Select(a => a.UserFk.FullName))
                                        }).ToList(),
                                    // Risk Exposure - Mitigation Progress Tracking
                                    TotalMitigations = _todolistRepository.GetAll().AsNoTracking()
                                        .Count(t => t.MasterRecordId == rh.Id && t.ModuleId == 9),
                                    CompletedMitigations = _todolistRepository.GetAll().AsNoTracking()
                                        .Count(t => t.MasterRecordId == rh.Id && t.ModuleId == 9 && t.Status == 4),
                                    OpenMitigations = _todolistRepository.GetAll().AsNoTracking()
                                        .Count(t => t.MasterRecordId == rh.Id && t.ModuleId == 9 && t.Status != 4)
                                }).ToList()
                        }).ToList()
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
        public async Task<List<RiskAssessmentTypeDto>> GetAllRiskTypeForTableDropdown()
        {
            var riskAssessmentType = new List<RiskAssessmentTypeDto>
            {
              new RiskAssessmentTypeDto { Id = 1,  RiskTypeName= "Project Risk" },
              new RiskAssessmentTypeDto { Id = 2, RiskTypeName = "Departmental Risk" },
              new RiskAssessmentTypeDto { Id = 3, RiskTypeName = "Project Risk" },
            };
            return  riskAssessmentType;
        }
        public async Task<List<RiskDepartmentDto>> GetAllDepartmentForTableDropdown()
        {
            var query = (from risk in _riskRepository.GetAll()
                         join org in _lookup_organizationUnitRepository.GetAll()
                             on risk.OrganizationUnitId equals org.Id
                         select new RiskDepartmentDto
                         {
                             Id = org.Id,
                             DisplayName = org.DisplayName
                         }).Distinct();

            return await query.ToListAsync();
        }
        public async Task<List<RiskAutoCodeDto>> GetAllRiskAutoCodeForTableDropdown()
        {
            return await _riskRepository.GetAll()
                .Select(x => new RiskAutoCodeDto
                {
                    Id = x.Id,
                    DisplayName = x == null || x.AutoCode == null ? "" : x.AutoCode.ToString()
                }).ToListAsync();

        }
    }
}