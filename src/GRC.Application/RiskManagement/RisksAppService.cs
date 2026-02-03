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
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using GRC.Storage;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Abp.AspNetZeroCore.Net;
using System.Text;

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
        private readonly ITempFileCacheManager _tempFileCacheManager;

        public RisksAppService(IRepository<Report> reportRepository,IHttpContextAccessor httpContextAccessor,IRepository<Todolist> todolistRepository,IRepository<LegendKey> legendKeyRepository,IRepository<Consequence> consequenceRepository,IRepository<Likelihood> likelihoodRepository,IRepository<RiskPostMitigation> riskPostMitigationRepository,IRepository<RiskHazardResponsibilty> riskHazardResponsibiltyRepository,IRepository<RiskControl> riskControlRepository,IRepository<RiskMitigation> riskMitigationRepository,IRepository<RiskType, int> lookup_riskTypeRepository,IRepository<RiskImpact, int> lookup_riskImpactRepository,IRepository<RiskHazard> riskHazardRepository,IUnitOfWorkManager unitOfWorkManager, IRepository<RiskMatrix> riskMatrixRepository,IRepository<User, long> lookup_userRepository,IRepository<IssueCategory, int> lookup_issueCategoryRepository,IRepository<IssueType, int> lookup_issueTypeRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<RiskActivity> riskActivityRepository,IRepository<Risk> riskRepository, IRisksExcelExporter risksExcelExporter , IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, ITempFileCacheManager tempFileCacheManager)
		  {
            _reportRepository = reportRepository;
            _httpContextAccessor = httpContextAccessor;
            _tempFileCacheManager = tempFileCacheManager;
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

        #region Risk Assessment Word Export

        /// <summary>
        /// Exports a Risk Assessment to Word document format
        /// </summary>
        public async Task<FileDto> ExportRiskAssessmentToWord(int riskId)
        {
            // 1. Get the Risk with all related data
            var risk = await _riskRepository.GetAll()
                .Include(r => r.OrganizationUnitFk)
                .FirstOrDefaultAsync(r => r.Id == riskId);

            if (risk == null)
                throw new UserFriendlyException("Risk not found");

            // 2. Get all Activities for this Risk
            var activities = await _riskActivityRepository.GetAll()
                .Where(a => a.RiskId == riskId)
                .ToListAsync();

            var activityIds = activities.Select(a => a.Id).ToList();

            // 3. Get all Hazards for these Activities
            var hazards = await _riskHazardRepository.GetAll()
                .Where(h => activityIds.Contains(h.RiskActivityId.Value))
                .ToListAsync();

            var hazardIds = hazards.Select(h => h.Id).ToList();

            // 4. Get all Controls for these Hazards
            var controls = await _riskControlRepository.GetAll()
                .Where(c => hazardIds.Contains(c.RiskHazardId.Value))
                .ToListAsync();

            // 5. Get all Mitigations for these Hazards
            var mitigations = await _riskMitigationRepository.GetAll()
                .Where(m => hazardIds.Contains(m.RiskHazardId.Value))
                .ToListAsync();

            // 6. Generate Word Document
            var fileName = $"RiskAssessment_{risk.Title?.Replace(" ", "_") ?? riskId.ToString()}_{DateTime.Now:yyyyMMdd}.docx";
            var fileDto = new FileDto(fileName, MimeTypeNames.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument);

            using (var stream = new MemoryStream())
            {
                using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document, true))
                {
                    // Add main document part
                    var mainPart = document.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    var body = new Body();

                    // Add Title
                    AddTitle(body, "RISK ASSESSMENT");

                    // Add Project Information
                    AddHeading(body, $"Project: {risk.Title ?? "N/A"}");
                    if (risk.OrganizationUnitFk != null)
                    {
                        AddParagraph(body, $"Department: {risk.OrganizationUnitFk.DisplayName}");
                    }
                    if (risk.DueDate.HasValue)
                    {
                        AddParagraph(body, $"Date: {risk.DueDate.Value:dd MMM yyyy}");
                    }
                    AddParagraph(body, "");

                    // Group hazards by activity
                    foreach (var activity in activities)
                    {
                        // Add Task Header
                        AddHeading(body, $"Task: {activity.Activity ?? "N/A"}");

                        // Get hazards for this activity
                        var activityHazards = hazards.Where(h => h.RiskActivityId == activity.Id).ToList();

                        if (activityHazards.Any())
                        {
                            // Create table for hazards (5 columns)
                            var table = CreateHazardTable();

                            foreach (var hazard in activityHazards)
                            {
                                // Get controls and mitigations for this hazard
                                var hazardControls = controls.Where(c => c.RiskHazardId == hazard.Id).ToList();
                                var hazardMitigations = mitigations.Where(m => m.RiskHazardId == hazard.Id).ToList();

                                // Combine control measures
                                var controlMeasures = new List<string>();
                                controlMeasures.AddRange(hazardControls.Select(c => c.Description ?? c.ControlName ?? ""));
                                controlMeasures.AddRange(hazardMitigations.Select(m => m.Description ?? m.ControlName ?? ""));

                                var controlText = string.Join("\n• ", controlMeasures.Where(c => !string.IsNullOrWhiteSpace(c)));
                                if (!string.IsNullOrWhiteSpace(controlText))
                                {
                                    controlText = "• " + controlText;
                                }

                                // Build Inherent Risk Level text (vertical: Likelihood, Consequences, Result)
                                var inherentRiskText = $"Likelihood: {hazard.BaseMatrixLikelihood ?? "N/A"}\nConsequences: {hazard.BaseMatrixConsequences ?? "N/A"}\nResult: {hazard.BaseRiskRatingName ?? "N/A"}";

                                // Build Residual Risk Level text (vertical: Likelihood, Consequences, Result)
                                var residualRiskText = $"Likelihood: {hazard.ResidualMatrixLikelihood ?? "N/A"}\nConsequences: {hazard.ResidualMatrixConsequences ?? "N/A"}\nResult: {hazard.ResidualRiskRatingName ?? "N/A"}";

                                // Add row to table with 5 columns
                                AddTableRow(table,
                                    hazard.Description ?? "N/A",
                                    inherentRiskText,
                                    controlText,
                                    residualRiskText,
                                    ""); // Empty for "Who is at risk"
                            }

                            body.Append(table);
                        }
                        else
                        {
                            AddParagraph(body, "No hazards identified for this task.");
                        }

                        AddParagraph(body, ""); // Spacing between tasks
                    }

                    mainPart.Document.Append(body);
                    mainPart.Document.Save();
                }

                // Save to temp file cache
                _tempFileCacheManager.SetFile(fileDto.FileToken, stream.ToArray());
            }

            return fileDto;
        }

        private void AddTitle(Body body, string text)
        {
            var para = new Paragraph();
            var run = new Run();
            var runProps = new RunProperties();
            runProps.Append(new Bold());
            runProps.Append(new FontSize { Val = "36" }); // 18pt
            run.Append(runProps);
            run.Append(new Text(text));
            para.Append(run);

            var paraProps = new ParagraphProperties();
            paraProps.Append(new Justification { Val = JustificationValues.Center });
            paraProps.Append(new SpacingBetweenLines { After = "200" });
            para.PrependChild(paraProps);

            body.Append(para);
        }

        private void AddHeading(Body body, string text)
        {
            var para = new Paragraph();
            var run = new Run();
            var runProps = new RunProperties();
            runProps.Append(new Bold());
            runProps.Append(new FontSize { Val = "24" }); // 12pt
            run.Append(runProps);
            run.Append(new Text(text));
            para.Append(run);

            var paraProps = new ParagraphProperties();
            paraProps.Append(new SpacingBetweenLines { Before = "200", After = "100" });
            para.PrependChild(paraProps);

            body.Append(para);
        }

        private void AddParagraph(Body body, string text)
        {
            var para = new Paragraph();
            var run = new Run();
            run.Append(new Text(text));
            para.Append(run);
            body.Append(para);
        }

        private Table CreateHazardTable()
        {
            var table = new Table();

            // Table properties
            var tblProps = new TableProperties();
            tblProps.Append(new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 },
                new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
            ));
            tblProps.Append(new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct });
            table.Append(tblProps);

            // Header row with 5 columns
            var headerRow = new TableRow();

            headerRow.Append(CreateTableCell("Hazard", true, "20%"));
            headerRow.Append(CreateTableCell("Inherent Risk Level", true, "18%"));
            headerRow.Append(CreateTableCell("Control Measures", true, "26%"));
            headerRow.Append(CreateTableCell("Residual Risk Level", true, "18%"));
            headerRow.Append(CreateTableCell("Who is at risk?", true, "18%"));

            table.Append(headerRow);

            return table;
        }

        private TableCell CreateTableCell(string text, bool isBold = false, string widthPercent = null)
        {
            var cell = new TableCell();

            // Cell properties
            var cellProps = new TableCellProperties();
            if (!string.IsNullOrEmpty(widthPercent))
            {
                var width = int.Parse(widthPercent.Replace("%", "")) * 50; // Convert to fifths of a percent
                cellProps.Append(new TableCellWidth { Width = width.ToString(), Type = TableWidthUnitValues.Pct });
            }
            cellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Top });

            if (isBold)
            {
                cellProps.Append(new Shading { Fill = "D9D9D9" }); // Light gray background for header
            }

            cell.Append(cellProps);

            // Paragraph with text
            var para = new Paragraph();
            var run = new Run();

            if (isBold)
            {
                var runProps = new RunProperties();
                runProps.Append(new Bold());
                run.Append(runProps);
            }

            run.Append(new Text(text));
            para.Append(run);
            cell.Append(para);

            return cell;
        }

        private void AddTableRow(Table table, string hazard, string inherentRiskLevel, string controlMeasures, string residualRiskLevel, string whoIsAtRisk)
        {
            var row = new TableRow();

            // Hazard cell
            row.Append(CreateTableCellWithMultiline(hazard));

            // Inherent Risk Level cell (vertical: Likelihood, Consequences, Result)
            row.Append(CreateTableCellWithMultiline(inherentRiskLevel));

            // Control Measures cell (may contain bullet points)
            row.Append(CreateTableCellWithMultiline(controlMeasures));

            // Residual Risk Level cell (vertical: Likelihood, Consequences, Result)
            row.Append(CreateTableCellWithMultiline(residualRiskLevel));

            // Who is at risk cell (empty as per requirement)
            row.Append(CreateTableCellWithMultiline(whoIsAtRisk));

            table.Append(row);
        }

        private TableCell CreateTableCellWithMultiline(string text)
        {
            var cell = new TableCell();

            var cellProps = new TableCellProperties();
            cellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Top });
            cell.Append(cellProps);

            if (string.IsNullOrWhiteSpace(text))
            {
                cell.Append(new Paragraph());
            }
            else
            {
                // Split by newlines and create separate paragraphs
                var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    var para = new Paragraph();
                    var run = new Run();
                    run.Append(new Text(line));
                    para.Append(run);
                    cell.Append(para);
                }
            }

            return cell;
        }

        #endregion

        #region Risk Assessment PDF Export

        /// <summary>
        /// Exports a Risk Assessment to PDF document format
        /// </summary>
        public async Task<FileDto> ExportRiskAssessmentToPdf(int riskId)
        {
            // 1. Get the Risk with all related data
            var risk = await _riskRepository.GetAll()
                .Include(r => r.OrganizationUnitFk)
                .FirstOrDefaultAsync(r => r.Id == riskId);

            if (risk == null)
                throw new UserFriendlyException("Risk not found");

            // 2. Get all Activities for this Risk
            var activities = await _riskActivityRepository.GetAll()
                .Where(a => a.RiskId == riskId)
                .ToListAsync();

            var activityIds = activities.Select(a => a.Id).ToList();

            // 3. Get all Hazards for these Activities
            var hazards = await _riskHazardRepository.GetAll()
                .Where(h => activityIds.Contains(h.RiskActivityId.Value))
                .ToListAsync();

            var hazardIds = hazards.Select(h => h.Id).ToList();

            // 4. Get all Controls for these Hazards
            var controls = await _riskControlRepository.GetAll()
                .Where(c => hazardIds.Contains(c.RiskHazardId.Value))
                .ToListAsync();

            // 5. Get all Mitigations for these Hazards
            var mitigations = await _riskMitigationRepository.GetAll()
                .Where(m => hazardIds.Contains(m.RiskHazardId.Value))
                .ToListAsync();

            // 6. Generate HTML Content
            var htmlContent = GenerateRiskAssessmentHtml(risk, activities, hazards, controls, mitigations);

            // 7. Convert HTML to PDF
            var pdfBytes = await GenerateRiskAssessmentPdfFromHtml(htmlContent);

            // 8. Create FileDto and save to temp cache
            var fileName = $"RiskAssessment_{risk.Title?.Replace(" ", "_") ?? riskId.ToString()}_{DateTime.Now:yyyyMMdd}.pdf";
            var fileDto = new FileDto(fileName, MimeTypeNames.ApplicationPdf);

            _tempFileCacheManager.SetFile(fileDto.FileToken, pdfBytes);

            return fileDto;
        }

        private string GenerateRiskAssessmentHtml(
            RiskManagement.Risk risk,
            List<RiskManagement.RiskActivity> activities,
            List<RiskManagement.RiskHazard> hazards,
            List<RiskManagement.RiskControl> controls,
            List<RiskManagement.RiskMitigation> mitigations)
        {
            var html = new StringBuilder();

            // HTML Header with styles
            html.Append(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
            font-size: 12px;
        }
        .title {
            text-align: center;
            font-size: 24px;
            font-weight: bold;
            margin-bottom: 20px;
            color: #333;
        }
        .project-info {
            margin-bottom: 20px;
            padding: 10px;
            background-color: #f5f5f5;
            border-radius: 5px;
        }
        .project-info h2 {
            margin: 0 0 10px 0;
            font-size: 16px;
            color: #444;
        }
        .project-info p {
            margin: 5px 0;
        }
        .task-header {
            background-color: #e0e0e0;
            padding: 10px;
            margin-top: 20px;
            font-weight: bold;
            font-size: 14px;
            border-radius: 3px;
        }
        table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
        }
        th, td {
            border: 1px solid #ddd;
            padding: 10px;
            text-align: left;
            vertical-align: top;
        }
        th {
            background-color: #4472C4;
            color: white;
            font-weight: bold;
        }
        tr:nth-child(even) {
            background-color: #f9f9f9;
        }
        .control-list {
            margin: 0;
            padding-left: 20px;
        }
        .control-list li {
            margin-bottom: 5px;
        }
        .no-hazards {
            color: #888;
            font-style: italic;
            padding: 10px;
        }
        .risk-level {
            line-height: 1.6;
        }
        .risk-level-label {
            font-weight: bold;
            color: #555;
        }
        .footer {
            margin-top: 30px;
            text-align: center;
            color: #888;
            font-size: 10px;
            border-top: 1px solid #ddd;
            padding-top: 10px;
        }
    </style>
</head>
<body>");

            // Title
            html.Append("<div class='title'>RISK ASSESSMENT</div>");

            // Project Information
            html.Append("<div class='project-info'>");
            html.Append($"<h2>Project: {System.Net.WebUtility.HtmlEncode(risk.Title ?? "N/A")}</h2>");
            if (risk.OrganizationUnitFk != null)
            {
                html.Append($"<p><strong>Department:</strong> {System.Net.WebUtility.HtmlEncode(risk.OrganizationUnitFk.DisplayName)}</p>");
            }
            if (risk.DueDate.HasValue)
            {
                html.Append($"<p><strong>Date:</strong> {risk.DueDate.Value:dd MMM yyyy}</p>");
            }
            html.Append("</div>");

            // Group hazards by activity
            foreach (var activity in activities)
            {
                html.Append($"<div class='task-header'>Task: {System.Net.WebUtility.HtmlEncode(activity.Activity ?? "N/A")}</div>");

                var activityHazards = hazards.Where(h => h.RiskActivityId == activity.Id).ToList();

                if (activityHazards.Any())
                {
                    html.Append(@"
<table>
    <thead>
        <tr>
            <th style='width: 20%'>Hazard</th>
            <th style='width: 18%'>Inherent Risk Level</th>
            <th style='width: 26%'>Control Measures</th>
            <th style='width: 18%'>Residual Risk Level</th>
            <th style='width: 18%'>Who is at risk?</th>
        </tr>
    </thead>
    <tbody>");

                    foreach (var hazard in activityHazards)
                    {
                        var hazardControls = controls.Where(c => c.RiskHazardId == hazard.Id).ToList();
                        var hazardMitigations = mitigations.Where(m => m.RiskHazardId == hazard.Id).ToList();

                        var controlMeasures = new List<string>();
                        controlMeasures.AddRange(hazardControls.Select(c => c.Description ?? c.ControlName ?? "").Where(s => !string.IsNullOrWhiteSpace(s)));
                        controlMeasures.AddRange(hazardMitigations.Select(m => m.Description ?? m.ControlName ?? "").Where(s => !string.IsNullOrWhiteSpace(s)));

                        // Build Inherent Risk Level (vertical: Likelihood, Consequences, Result)
                        var inherentRiskHtml = $@"<div class='risk-level'>
                            <span class='risk-level-label'>Likelihood:</span> {System.Net.WebUtility.HtmlEncode(hazard.BaseMatrixLikelihood ?? "N/A")}<br/>
                            <span class='risk-level-label'>Consequences:</span> {System.Net.WebUtility.HtmlEncode(hazard.BaseMatrixConsequences ?? "N/A")}<br/>
                            <span class='risk-level-label'>Result:</span> {System.Net.WebUtility.HtmlEncode(hazard.BaseRiskRatingName ?? "N/A")}
                        </div>";

                        // Build Residual Risk Level (vertical: Likelihood, Consequences, Result)
                        var residualRiskHtml = $@"<div class='risk-level'>
                            <span class='risk-level-label'>Likelihood:</span> {System.Net.WebUtility.HtmlEncode(hazard.ResidualMatrixLikelihood ?? "N/A")}<br/>
                            <span class='risk-level-label'>Consequences:</span> {System.Net.WebUtility.HtmlEncode(hazard.ResidualMatrixConsequences ?? "N/A")}<br/>
                            <span class='risk-level-label'>Result:</span> {System.Net.WebUtility.HtmlEncode(hazard.ResidualRiskRatingName ?? "N/A")}
                        </div>";

                        html.Append("<tr>");
                        html.Append($"<td>{System.Net.WebUtility.HtmlEncode(hazard.Description ?? "N/A")}</td>");
                        html.Append($"<td>{inherentRiskHtml}</td>");

                        if (controlMeasures.Any())
                        {
                            html.Append("<td><ul class='control-list'>");
                            foreach (var control in controlMeasures)
                            {
                                html.Append($"<li>{System.Net.WebUtility.HtmlEncode(control)}</li>");
                            }
                            html.Append("</ul></td>");
                        }
                        else
                        {
                            html.Append("<td>-</td>");
                        }

                        html.Append($"<td>{residualRiskHtml}</td>");
                        html.Append("<td></td>"); // Who is at risk - empty as per requirement
                        html.Append("</tr>");
                    }

                    html.Append("</tbody></table>");
                }
                else
                {
                    html.Append("<p class='no-hazards'>No hazards identified for this task.</p>");
                }
            }

            // Footer
            html.Append($@"
    <div class='footer'>
        <p>Generated on {DateTime.Now:dd MMM yyyy HH:mm} | Risk Management System</p>
    </div>
</body>
</html>");

            return html.ToString();
        }

        private async Task<byte[]> GenerateRiskAssessmentPdfFromHtml(string htmlContent)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Initialize the HTML to PDF converter with Blink rendering engine
                    var htmlConverter = new Syncfusion.HtmlConverter.HtmlToPdfConverter(Syncfusion.HtmlConverter.HtmlRenderingEngine.Blink);

                    // Set converter settings
                    var blinkConverterSettings = new Syncfusion.HtmlConverter.BlinkConverterSettings
                    {
                        // Set page margins
                        Margin = new Syncfusion.Pdf.Graphics.PdfMargins
                        {
                            Top = 30,
                            Bottom = 30,
                            Left = 30,
                            Right = 30
                        },
                        // Set page size
                        PdfPageSize = Syncfusion.Pdf.PdfPageSize.A4,
                        // Enable JavaScript for proper rendering
                        EnableJavaScript = true,
                        // Set viewport size for proper rendering
                        ViewPortSize = new Syncfusion.Drawing.Size(1024, 0)
                    };

                    htmlConverter.ConverterSettings = blinkConverterSettings;

                    // Convert HTML string to PDF
                    using (var pdfDocument = htmlConverter.Convert(htmlContent, ""))
                    {
                        using (var outputStream = new MemoryStream())
                        {
                            pdfDocument.Save(outputStream);
                            return outputStream.ToArray();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"HTML to PDF conversion failed: {ex.Message}");
                    throw new UserFriendlyException("Failed to generate PDF. Please try again.");
                }
            });
        }

        #endregion
    }
}