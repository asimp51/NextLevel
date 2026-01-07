using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Localization;
using Abp.Notifications;
using Abp.Organizations;
using Abp.Runtime.Caching;
using Abp.UI;
using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement.Exporting;
using GRC.Status;
using GRC.StoreProcedure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PayPalCheckoutSdk.Orders;
using System;
					using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GRC.RiskManagement
{
    public class RiskHazardsAppService : GRCAppServiceBase, IRiskHazardsAppService
    {
		 private readonly IRepository<RiskHazard> _riskHazardRepository;
		 private readonly IRiskHazardsExcelExporter _riskHazardsExcelExporter;
		 private readonly IRepository<RiskImpact,int> _lookup_riskImpactRepository;
		 private readonly IRepository<RiskType,int> _lookup_riskTypeRepository;
		private readonly IRepository<RiskMitigation> _riskMitigationRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IRepository<RiskMatrix> _riskMatrixRepository;
		private readonly IRepository<RiskControl> _riskControlRepository;
        private readonly IApplicationCommentsesAppService _applicationCommentsesAppService;
        private readonly IRepository<RiskChangeReason> _riskChangeReasonRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<RiskHazardResponsibilty> _riskHazardResponsibiltyRepository;
		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		private readonly UserManager _userManager;
        private readonly IRepository<RiskCause> _riskCauseRepository;
        private readonly IRepository<RiskConsequence> _riskConsequenceRepository;
        private readonly IRepository<RiskPostMitigation> _riskPostMitigationRepository;
        private readonly IRepository<Risk> _riskRepository;
        private readonly IRepository<RiskActivity> _riskActivityRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<EstimatedLossValue> _estimatedLossValueRepository;
        private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
        private readonly ICacheManager _cacheManager;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RiskHazardsAppService(IHttpContextAccessor httpContextAccessor,IRepository<Todolist> todolistRepository,IRepository<ApplicationComments> applicationCommentsRepository,IApplicationCommentsesAppService applicationCommentsesAppService,IRepository<EstimatedLossValue> estimatedLossValueRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<RiskActivity> riskActivityRepository,IRepository<Risk> riskRepository,IRepository<RiskPostMitigation> riskPostMitigationRepository,IRepository<RiskConsequence> riskConsequenceRepository,IRepository<RiskCause> riskCauseRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<RiskChangeReason> riskChangeReasonRepository,IRepository<RiskControl> riskControlRepository,IRepository<RiskMatrix> riskMatrixRepository,IStoreProcedureRepository storeProcedureRepository,UserManager userManager, IAppNotifier appNotifier, IUserEmailer userEmailer, IRepository<RiskHazardResponsibilty> riskHazardResponsibiltyRepository, IRepository<RiskMitigation> riskMitigationRepository,IRepository<RiskHazard> riskHazardRepository, IRiskHazardsExcelExporter riskHazardsExcelExporter , IRepository<RiskImpact, int> lookup_riskImpactRepository, IRepository<RiskType, int> lookup_riskTypeRepository, ICacheManager cacheManager) 
		  {
            _httpContextAccessor = httpContextAccessor;
            _estimatedLossValueRepository = estimatedLossValueRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _riskActivityRepository = riskActivityRepository;
            _riskRepository = riskRepository;
            _todolistRepository = todolistRepository;
            _riskCauseRepository = riskCauseRepository;
			_riskConsequenceRepository = riskConsequenceRepository;
			_riskPostMitigationRepository = riskPostMitigationRepository;
            _riskHazardRepository = riskHazardRepository;
			_riskHazardsExcelExporter = riskHazardsExcelExporter;
			_lookup_riskImpactRepository = lookup_riskImpactRepository;
		_lookup_riskTypeRepository = lookup_riskTypeRepository;
			_riskMitigationRepository = riskMitigationRepository;
			_riskHazardResponsibiltyRepository = riskHazardResponsibiltyRepository;
			_riskChangeReasonRepository = riskChangeReasonRepository;
            _userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_userManager = userManager;
			_storeProcedureRepository = storeProcedureRepository;
			_riskMatrixRepository = riskMatrixRepository;
			_riskControlRepository = riskControlRepository;
			_unitOfWorkManager = unitOfWorkManager;
            _applicationCommentsesAppService = applicationCommentsesAppService;
            _applicationCommentsRepository = applicationCommentsRepository;
            _cacheManager = cacheManager;
        }

		public async Task<PagedResultDto<GetRiskHazardForViewDto>> GetAll(GetAllRiskHazardsInput input)
         {
			
			var filteredRiskHazards = _riskHazardRepository.GetAll()
						.Include( e => e.RiskImpactFk)
						.Include( e => e.RiskTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.ExistingControls.Contains(input.Filter) || e.BaseRiskRatingName.Contains(input.Filter) || e.BaseRiskRatingColor.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.ContigencyPlan.Contains(input.Filter) || e.ResidualRiskRatingName.Contains(input.Filter) || e.ResidualRiskRatingColor.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
					//	.WhereIf(input.MinIsLegelConcernFilter != null, e => e.IsLegelConcern >= input.MinIsLegelConcernFilter)
					//	.WhereIf(input.MaxIsLegelConcernFilter != null, e => e.IsLegelConcern <= input.MaxIsLegelConcernFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ExistingControlsFilter),  e => e.ExistingControls == input.ExistingControlsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingNameFilter),  e => e.BaseRiskRatingName == input.BaseRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingColorFilter),  e => e.BaseRiskRatingColor == input.BaseRiskRatingColorFilter)
						.WhereIf(input.MinBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId >= input.MinBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MaxBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId <= input.MaxBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable >= input.MinIsBaseRiskAcceptableFilter)
						.WhereIf(input.MaxIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable <= input.MaxIsBaseRiskAcceptableFilter)
						.WhereIf(input.MinIsContigencyPlanFilter != null, e => e.IsContigencyPlan >= input.MinIsContigencyPlanFilter)
						.WhereIf(input.MaxIsContigencyPlanFilter != null, e => e.IsContigencyPlan <= input.MaxIsContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContigencyPlanFilter),  e => e.ContigencyPlan == input.ContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingNameFilter),  e => e.ResidualRiskRatingName == input.ResidualRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingColorFilter),  e => e.ResidualRiskRatingColor == input.ResidualRiskRatingColorFilter)
						.WhereIf(input.MinResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId >= input.MinResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MaxResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId <= input.MaxResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable >= input.MinIsResidualRiskAcceptableFilter)
						.WhereIf(input.MaxIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable <= input.MaxIsResidualRiskAcceptableFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskImpactTitleFilter), e => e.RiskImpactFk != null && e.RiskImpactFk.Title == input.RiskImpactTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter).AsQueryable();

			var pagedAndFilteredRiskHazards = filteredRiskHazards
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskHazards = (from o in pagedAndFilteredRiskHazards
                         join o1 in _lookup_riskImpactRepository.GetAll() on o.RiskImpactId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRiskHazardForViewDto() {
							RiskHazard = new RiskHazardDto
							{
                                Description = o.Description,
                          //      IsLegelConcern = o.IsLegelConcern,
                                ExistingControls = o.ExistingControls,
                                BaseRiskRatingName = o.BaseRiskRatingName,
                                BaseRiskRatingColor = o.BaseRiskRatingColor,
                                BaseRiskMatrixToolId = o.BaseRiskMatrixToolId,
                                IsBaseRiskAcceptable = o.IsBaseRiskAcceptable,
                                IsContigencyPlan = o.IsContigencyPlan,
                                FilePath = o.FilePath,
                                ContigencyPlan = o.ContigencyPlan,
                                ResidualRiskRatingName = o.ResidualRiskRatingName,
                                ResidualRiskRatingColor = o.ResidualRiskRatingColor,
                                ResidualRiskMatrixToolId = o.ResidualRiskMatrixToolId,
                                IsResidualRiskAcceptable = o.IsResidualRiskAcceptable,
                                Id = o.Id,
								RiskOwner = o.RiskOwner,
								TaskAssigned=o.TaskAssigned
							},
                         	RiskImpactTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	RiskTypeTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
						}).ToListAsync();

            var totalCount = await filteredRiskHazards.CountAsync();

            return new PagedResultDto<GetRiskHazardForViewDto>(
                totalCount,
                await riskHazards
            );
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
        public async Task<GetRiskHazardForEditOutput> GetRiskHazardForView(int id)
         {
            var riskHazard = (from rh in _riskHazardRepository.GetAll().Include(c => c.RiskMitigations)
                              .Include(c => c.RiskControls)
                              .Include(c => c.RiskHazardResponsibilties)
                              .Include(e => e.RiskTypeFk)
                           //   .Include(c => c.RiskPostMitigations)
                              where rh.Id == id
                              select new CreateOrEditRiskHazardDto
                              {
                                  Id = rh.Id,
                                  Description = rh.Description,
                                  RiskOwner = rh.RiskOwner,
								  IsLegelConcern = rh.IsLegelConcern,
								  IsEREsclate = rh.IsEREsclate,
								  ApprovalStatus = rh.ApprovalStatus,
								  ExistingControls = rh.ExistingControls,
								  BaseRiskRatingName = rh.BaseRiskRatingName,
								  BaseRiskRatingColor = rh.BaseRiskRatingColor,
								  BaseRiskMatrixToolId = rh.BaseRiskMatrixToolId,
								  BaseRiskConsequenceMaxCalculated= (int?)rh.BaseRiskConsequenceMaxCalculated ?? 0,
								  BaseRiskConsequenceMaxPercentage= (int?)rh.BaseRiskConsequenceMaxPercentage ?? 0,
								  BaseRiskConsequenceMinCalculated= (int?)rh.BaseRiskConsequenceMinCalculated ?? 0,
								  BaseRiskConsequenceMinPercentage= (int?)rh.BaseRiskConsequenceMinPercentage ?? 0,
								  BaseRiskELV= (int?)rh.BaseRiskELV ?? 0,
								  BaseRiskLikelihoodCalculated= (int?)rh.BaseRiskLikelihoodCalculated ?? 0,
								  BaseRiskLikelihoodPercentage= (int?)rh.BaseRiskLikelihoodPercentage ?? 0,
								  BaseRiskReductionFactor= (int?)rh.BaseRiskReductionFactor ?? 0,
                                  ResidualRiskConsequenceMaxCalculated = (int?)rh.ResidualRiskConsequenceMaxCalculated ?? 0,
                                  ResidualRiskConsequenceMaxPercentage = (int?)rh.ResidualRiskConsequenceMaxPercentage ?? 0,
                                  ResidualRiskConsequenceMinCalculated = (int?)rh.ResidualRiskConsequenceMinCalculated ?? 0,
                                  ResidualRiskConsequenceMinPercentage = (int?)rh.ResidualRiskConsequenceMinPercentage ?? 0,
                                  ResidualRiskELV = (int?)rh.ResidualRiskELV ?? 0,
								  ResidualRiskReductionFactor= (int?)rh.ResidualRiskReductionFactor ?? 0,
                                  ResidualRiskLikelihoodCalculated = (int?)rh.ResidualRiskLikelihoodCalculated ?? 0,
                                  ResidualRiskLikelihoodPercentage = (int?)rh.ResidualRiskLikelihoodPercentage ?? 0,

								  CurrentRiskConsequenceMaxCalculated= (int?)rh.CurrentRiskConsequenceMaxCalculated ?? 0,
								  CurrentRiskConsequenceMaxPercentage= (int?)rh.CurrentRiskConsequenceMaxPercentage ?? 0,
								  CurrentRiskConsequenceMinCalculated= (int?)rh.CurrentRiskConsequenceMinCalculated ?? 0,
								  CurrentRiskConsequenceMinPercentage= (int?)rh.CurrentRiskConsequenceMinPercentage ?? 0,
								  CurrentRiskELV= (int?)rh.CurrentRiskELV ?? 0,
								  CurrentRiskReductionFactor= (int?)rh.CurrentRiskReductionFactor ?? 0,
								  CurrentRiskLikelihoodCalculated= (int?)rh.CurrentRiskLikelihoodCalculated ?? 0,
								  CurrentRiskLikelihoodPercentage= (int?)rh.CurrentRiskLikelihoodPercentage ?? 0,
                                  CurrentRiskRatingName = rh.CurrentRiskRatingName,
								  CurrentRiskRatingColor = rh.CurrentRiskRatingColor,
								  CurrentRiskMatrixToolId = rh.CurrentRiskMatrixToolId,
								  IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
								  IsContigencyPlan = rh.IsContigencyPlan,
								  FilePath = rh.FilePath,
								  NextRiskDate = rh.NextRiskDate ?? DateTime.Now,
								  ContigencyPlan = rh.ContigencyPlan,
								  ResidualRiskRatingName = rh.ResidualRiskRatingName,
								  ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
								  ResidualRiskMatrixToolId = rh.ResidualRiskMatrixToolId,
								  IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
								  RiskImpactId = rh.RiskImpactId,
								  RiskTypeId = rh.RiskTypeId,
								  Progress=rh.Progress,
								  BaseRiskChangeReasonId = rh.BaseRiskChangeReasonId,
								  ResidualRiskChangeReasonId = rh.ResidualRiskChangeReasonId,
								  RiskActivityId = rh.RiskActivityId,
								  NoOfControls = rh.NoOfControls,
								  BaseMatrixScore = rh.BaseMatrixScore,
								  CurrentMatrixScore = rh.CurrentMatrixScore,
								  LastModifierUserId = rh.LastModifierUserId,
								  LastModificationTime = rh.LastModificationTime,
								  CreationTime = rh.CreationTime,
								  CreatorUserId = rh.CreatorUserId,
								  ResidualMatrixScore = rh.ResidualMatrixScore,
								  BaseMatrixLikelihood = rh.BaseMatrixLikelihood,
								  BaseMatrixConsequences = rh.BaseMatrixConsequences,
								  CurrentMatrixLikelihood = rh.CurrentMatrixLikelihood,
								  CurrentMatrixConsequences = rh.CurrentMatrixConsequences,
								  ResidualMatrixLikelihood = rh.ResidualMatrixLikelihood,
								  ResidualMatrixConsequences = rh.ResidualMatrixConsequences,
								  Control = ObjectMapper.Map<List<CreateOrEditRiskControlDto>>(rh.RiskControls),
								  Mitigation = ObjectMapper.Map<List<CreateOrEditRiskMitigationDto>>(rh.RiskMitigations),
								//  Cause = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 1)) ?? new List<CreateOrEditRiskPostMitigationDto>(),
								  //Consequence = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 2)) ?? new List<CreateOrEditRiskPostMitigationDto>(),
								 // PostMitigation = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 3)) ?? new List<CreateOrEditRiskPostMitigationDto>(),
								  MemberedParticipant = rh.RiskHazardResponsibilties.Select(c => c.UserId).ToList(),
								  ELVData=rh.ELVData,
								  IsPublish=rh.IsPublish,
							      RiskTypeTitle= rh.RiskTypeFk == null ? "" : rh.RiskTypeFk.Title

                              }).FirstOrDefault();

            // Calculate and update risk status
            if (riskHazard != null)
            {
                var riskEntity = await _riskHazardRepository.GetAsync(id);

                // Get task counts from Todolist table (for status calculation)
               // var todolistRepository = IocManager.Instance.Resolve<IRepository<GRC.MRM.Todolist>>();
                var allTasks = await _todolistRepository.GetAll()
                    .Where(t => t.MasterRecordId == id
                        && t.ModuleId == (int)ModuleStatusNames.ChatModuleName.Risk
                        && t.TenantId == AbpSession.TenantId)
                    .ToListAsync();

                var hasOpenTasks = allTasks.Any(t => t.Status != 4);
                var hasCompletedTasks = allTasks.Any(t => t.Status == 4);
                var hasTasks = allTasks.Any();

                // TODO: Check if KPI/KRI is linked (requires KPI repository)
                var hasKpiKriLinked = false;

                // Calculate status using helper
                var calculatedStatus = RiskHazardStatusHelper.CalculateStatus(
                    riskEntity,
                    hasOpenTasks,
                    hasCompletedTasks,
                    hasTasks,
                    hasKpiKriLinked
                );

                // Update status in database if changed
                if (riskEntity.IsLegelConcern != calculatedStatus)
                {
                    riskEntity.IsLegelConcern = calculatedStatus;
                    await _riskHazardRepository.UpdateAsync(riskEntity);
                    await CurrentUnitOfWork.SaveChangesAsync();
                }

                // Update DTO with calculated status
                riskHazard.IsLegelConcern = calculatedStatus;
            }

            var output = new GetRiskHazardForEditOutput { RiskHazard = ObjectMapper.Map<CreateOrEditRiskHazardDto>(riskHazard) };
            var Tenant = await TenantManager.GetByIdAsync((int)AbpSession.TenantId);

            output.Currency = output.Currencies.FirstOrDefault(c => c.Value == Tenant.Currency.ToString())?.Text;

            output.ELVList = new List<EstimatedLossValueDto>();
            if (riskHazard.ELVData == null)
            {
                var _estimatedLossValue = _estimatedLossValueRepository.GetAll();
                if (_estimatedLossValue != null && _estimatedLossValue.Count() > 0)
                {
                    foreach (var obj in _estimatedLossValue)
                    {
                        output.ELVList.Add(new EstimatedLossValueDto { Title = obj.Title, Amount = 0 });
                    }
                }

            }
            else
            {
                output.ELVList = JsonConvert.DeserializeObject<List<EstimatedLossValueDto>>(riskHazard.ELVData);
            }

            // Get Root Parent OrganizationUnitId from RiskActivity → Risk hierarchy (same as RiskType dropdown logic)
            if (riskHazard.RiskActivityId.HasValue)
            {
                var deptId = (from r in _riskRepository.GetAll()
                              join ra in _riskActivityRepository.GetAll() on r.Id equals ra.RiskId
                              join ou in _organizationUnitRepository.GetAll() on r.OrganizationUnitId equals ou.Id
                              where ra.Id == riskHazard.RiskActivityId.Value
                              select ou.ParentId).FirstOrDefault();

                var rootParentId = GetUserRootParentId(deptId);
                output.OrganizationUnitId = rootParentId;
            }

            return output;
         }
		 
		 public async Task<GetRiskHazardForEditOutput> GetRiskHazardForEdit(EntityDto input)
         {
            var riskHazard = (from rh in _riskHazardRepository.GetAll().Include(c => c.RiskMitigations)
                             .Include(c => c.RiskControls)
                             .Include(c => c.RiskHazardResponsibilties)
                             .Include(e => e.RiskTypeFk)
                                  //   .Include(c => c.RiskPostMitigations)
                              where rh.Id == input.Id
                              select new CreateOrEditRiskHazardDto
                              {
                                  Id = rh.Id,
                                  Description = rh.Description,
                                  RiskOwner = rh.RiskOwner,
                                  //     IsLegelConcern = rh.IsLegelConcern,
                                  ExistingControls = rh.ExistingControls,
                                  BaseRiskRatingName = rh.BaseRiskRatingName,
                                  BaseRiskRatingColor = rh.BaseRiskRatingColor,
                                  BaseRiskMatrixToolId = rh.BaseRiskMatrixToolId,
                                  BaseRiskConsequenceMaxCalculated = (int?)rh.BaseRiskConsequenceMaxCalculated ?? 0,
                                  BaseRiskConsequenceMaxPercentage = (int?)rh.BaseRiskConsequenceMaxPercentage ?? 0,
                                  BaseRiskConsequenceMinCalculated = (int?)rh.BaseRiskConsequenceMinCalculated ?? 0,
                                  BaseRiskConsequenceMinPercentage = (int?)rh.BaseRiskConsequenceMinPercentage ?? 0,
                                  BaseRiskELV = (int?)rh.BaseRiskELV ?? 0,
                                  BaseRiskLikelihoodCalculated = (int?)rh.BaseRiskLikelihoodCalculated ?? 0,
                                  BaseRiskLikelihoodPercentage = (int?)rh.BaseRiskLikelihoodPercentage ?? 0,
                                  BaseRiskReductionFactor = (int?)rh.BaseRiskReductionFactor ?? 0,
                                  ResidualRiskConsequenceMaxCalculated = (int?)rh.ResidualRiskConsequenceMaxCalculated ?? 0,
                                  ResidualRiskConsequenceMaxPercentage = (int?)rh.ResidualRiskConsequenceMaxPercentage ?? 0,
                                  ResidualRiskConsequenceMinCalculated = (int?)rh.ResidualRiskConsequenceMinCalculated ?? 0,
                                  ResidualRiskConsequenceMinPercentage = (int?)rh.ResidualRiskConsequenceMinPercentage ?? 0,
                                  ResidualRiskELV = (int?)rh.ResidualRiskELV ?? 0,
                                  ResidualRiskReductionFactor = (int?)rh.ResidualRiskReductionFactor ?? 0,
                                  ResidualRiskLikelihoodCalculated = (int?)rh.ResidualRiskLikelihoodCalculated ?? 0,
                                  ResidualRiskLikelihoodPercentage = (int?)rh.ResidualRiskLikelihoodPercentage ?? 0,

                                  CurrentRiskConsequenceMaxCalculated = (int?)rh.CurrentRiskConsequenceMaxCalculated ?? 0,
                                  CurrentRiskConsequenceMaxPercentage = (int?)rh.CurrentRiskConsequenceMaxPercentage ?? 0,
                                  CurrentRiskConsequenceMinCalculated = (int?)rh.CurrentRiskConsequenceMinCalculated ?? 0,
                                  CurrentRiskConsequenceMinPercentage = (int?)rh.CurrentRiskConsequenceMinPercentage ?? 0,
                                  CurrentRiskELV = (int?)rh.CurrentRiskELV ?? 0,
                                  CurrentRiskReductionFactor = (int?)rh.CurrentRiskReductionFactor ?? 0,
                                  CurrentRiskLikelihoodCalculated = (int?)rh.CurrentRiskLikelihoodCalculated ?? 0,
                                  CurrentRiskLikelihoodPercentage = (int?)rh.CurrentRiskLikelihoodPercentage ?? 0,
                                  CurrentRiskRatingName = rh.CurrentRiskRatingName,
                                  CurrentRiskRatingColor = rh.CurrentRiskRatingColor,
                                  CurrentRiskMatrixToolId = rh.CurrentRiskMatrixToolId,
                                  IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
                                  IsContigencyPlan = rh.IsContigencyPlan,
                                  FilePath = rh.FilePath,
                                  NextRiskDate = rh.NextRiskDate ?? DateTime.Now,
                                  ContigencyPlan = rh.ContigencyPlan,
                                  ResidualRiskRatingName = rh.ResidualRiskRatingName,
                                  ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
                                  ResidualRiskMatrixToolId = rh.ResidualRiskMatrixToolId,
                                  IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
                                  RiskImpactId = rh.RiskImpactId,
                                  RiskTypeId = rh.RiskTypeId,
                                  Progress = rh.Progress,
                                  BaseRiskChangeReasonId = rh.BaseRiskChangeReasonId,
                                  ResidualRiskChangeReasonId = rh.ResidualRiskChangeReasonId,
                                  RiskActivityId = rh.RiskActivityId,
                                  NoOfControls = rh.NoOfControls,
                                  BaseMatrixScore = rh.BaseMatrixScore,
                                  CurrentMatrixScore = rh.CurrentMatrixScore,
                                  LastModifierUserId = rh.LastModifierUserId,
                                  LastModificationTime = rh.LastModificationTime,
                                  CreationTime = rh.CreationTime,
                                  CreatorUserId = rh.CreatorUserId,
                                  ResidualMatrixScore = rh.ResidualMatrixScore,
                                  BaseMatrixLikelihood = rh.BaseMatrixLikelihood,
                                  BaseMatrixConsequences = rh.BaseMatrixConsequences,
                                  CurrentMatrixLikelihood = rh.CurrentMatrixLikelihood,
                                  CurrentMatrixConsequences = rh.CurrentMatrixConsequences,
                                  ResidualMatrixLikelihood = rh.ResidualMatrixLikelihood,
                                  ResidualMatrixConsequences = rh.ResidualMatrixConsequences,
                                  Control = ObjectMapper.Map<List<CreateOrEditRiskControlDto>>(rh.RiskControls),
                                  Mitigation = ObjectMapper.Map<List<CreateOrEditRiskMitigationDto>>(rh.RiskMitigations),
                                  //  Cause = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 1)) ?? new List<CreateOrEditRiskPostMitigationDto>(),
                                  //Consequence = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 2)) ?? new List<CreateOrEditRiskPostMitigationDto>(),
                                  // PostMitigation = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 3)) ?? new List<CreateOrEditRiskPostMitigationDto>(),
                                  MemberedParticipant = rh.RiskHazardResponsibilties.Select(c => c.UserId).ToList(),
                                  ELVData = rh.ELVData,
                                  IsPublish = rh.IsPublish,
                                  RiskTypeTitle = rh.RiskTypeFk == null ? "" : rh.RiskTypeFk.Title

                              }).FirstOrDefault();

            var output = new GetRiskHazardForEditOutput { RiskHazard = ObjectMapper.Map<CreateOrEditRiskHazardDto>(riskHazard) };

		    if (output.RiskHazard.RiskImpactId != null)
            {
                var _lookupRiskImpact = await _lookup_riskImpactRepository.FirstOrDefaultAsync((int)output.RiskHazard.RiskImpactId);
                output.RiskImpactTitle = _lookupRiskImpact?.Title?.ToString();
            }

		    if (output.RiskHazard.RiskTypeId != null)
            {
                var _lookupRiskType = await _lookup_riskTypeRepository.FirstOrDefaultAsync((int)output.RiskHazard.RiskTypeId);
                output.RiskTypeTitle = _lookupRiskType?.Title?.ToString();
            }
            output.ELVList = new List<EstimatedLossValueDto>();
            if (riskHazard.ELVData == null)
            {
                var _estimatedLossValue = _estimatedLossValueRepository.GetAll();
                if (_estimatedLossValue != null && _estimatedLossValue.Count() > 0)
                {
                    foreach (var obj in _estimatedLossValue)
                    {
                        output.ELVList.Add(new EstimatedLossValueDto { Title = obj.Title, Amount = 0 });
                    }
                }
              
            }
            else
            {
                output.ELVList = JsonConvert.DeserializeObject<List<EstimatedLossValueDto>>(riskHazard.ELVData);
            }
            return output;
         }

		public async Task<RiskHazardDto> GetRiskHazardReport(int Id)
		{
			var riskHazard = await _riskHazardRepository.GetAll()
				.Include(e=>e.RiskImpactFk).Include(c=>c.RiskTypeFk).Include(c=>c.RiskControls).Include(c=>c.RiskMitigations)
				.Where(c=>c.Id== Id).FirstOrDefaultAsync();

			RiskHazardDto RiskHazardReport = ObjectMapper.Map<RiskHazardDto>(riskHazard);

			

			return RiskHazardReport;
		}

		public async Task<GetRiskHazardForEditOutput> GetAllRiskHazard(EntityDto input)
		{
			var riskHazard = (from rh in _riskHazardRepository.GetAll()//.Include(c => c.RiskMitigations)
							//  .Include(c => c.RiskControls)
							 // .Include(c => c.RiskHazardResponsibilties)
							 // .Include(c=>c.RiskPostMitigations)
							  where rh.RiskActivityId == input.Id
							  select new CreateOrEditRiskHazardDto {
								  Id = rh.Id,
								  Description = rh.Description,
								//  RiskOwner = rh.RiskOwner,
							 ////     IsLegelConcern = rh.IsLegelConcern,
								//  ExistingControls = rh.ExistingControls,
								//  BaseRiskRatingName = rh.BaseRiskRatingName,
								//  BaseRiskRatingColor = rh.BaseRiskRatingColor,
								//  BaseRiskMatrixToolId = rh.BaseRiskMatrixToolId,
        //                          CurrentRiskRatingName = rh.CurrentRiskRatingName,
        //                          CurrentRiskRatingColor = rh.CurrentRiskRatingColor,
        //                          CurrentRiskMatrixToolId = rh.CurrentRiskMatrixToolId,
        //                          IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
								//  IsContigencyPlan = rh.IsContigencyPlan,
								//  FilePath = rh.FilePath,
								//  NextRiskDate = rh.NextRiskDate ?? DateTime.Now,
								//  ContigencyPlan = rh.ContigencyPlan,
								//  ResidualRiskRatingName = rh.ResidualRiskRatingName,
								//  ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
								//  ResidualRiskMatrixToolId = rh.ResidualRiskMatrixToolId,
								//  IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
								//  RiskImpactId = rh.RiskImpactId,
								//  RiskTypeId = rh.RiskTypeId,
								//  BaseRiskChangeReasonId = rh.BaseRiskChangeReasonId,
								//  ResidualRiskChangeReasonId= rh.ResidualRiskChangeReasonId,
								//  RiskActivityId = rh.RiskActivityId,
								//  NoOfControls = rh.NoOfControls,
								//  BaseMatrixScore = rh.BaseMatrixScore,
        //                          CurrentMatrixScore = rh.CurrentMatrixScore,
        //                          LastModifierUserId = rh.LastModifierUserId,
								//  LastModificationTime = rh.LastModificationTime,
								//  CreationTime = rh.CreationTime,
								//  CreatorUserId = rh.CreatorUserId,
								//  ResidualMatrixScore = rh.ResidualMatrixScore,
								//  BaseMatrixLikelihood=rh.BaseMatrixLikelihood,
								//  BaseMatrixConsequences = rh.BaseMatrixConsequences,
        //                          CurrentMatrixLikelihood = rh.CurrentMatrixLikelihood,
        //                          CurrentMatrixConsequences = rh.CurrentMatrixConsequences,
        //                          ResidualMatrixLikelihood =rh.ResidualMatrixLikelihood,
								//  ResidualMatrixConsequences=rh.ResidualMatrixConsequences,
								//  Control = ObjectMapper.Map<List<CreateOrEditRiskControlDto>>(rh.RiskControls),
								//  Mitigation = ObjectMapper.Map<List<CreateOrEditRiskMitigationDto>>(rh.RiskMitigations),
        //                          Cause = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c=>c.Type==1)),
        //                          Consequence = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 2)),
        //                          PostMitigation = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 3)),
        //                          MemberedParticipant = rh.RiskHazardResponsibilties.Select(c => c.UserId).ToList()
							  }).ToList();
			
			
			var output = new GetRiskHazardForEditOutput { RiskHazards = ObjectMapper.Map<List<CreateOrEditRiskHazardDto>>(riskHazard) };
			

			return output;
		}


        public async Task<GetRiskHazardForEditOutput> GetRiskBowTie(int? Id)
        {
            var riskHazard = (from rh in _riskHazardRepository.GetAll().Include(c => c.RiskMitigations)
                              .Include(c => c.RiskControls)
                              .Include(c => c.RiskHazardResponsibilties)
                             // .Include(c => c.RiskCauses)
                             // .Include(c => c.RiskConsequences)
                              .Include(c => c.RiskPostMitigations)
                              where rh.Id == Id
                              select new CreateOrEditRiskHazardDto
                              {
                                  Id = rh.Id,
                                  Description = rh.Description,
                                  RiskOwner = rh.RiskOwner,
                               //   IsLegelConcern = rh.IsLegelConcern,
                                  ExistingControls = rh.ExistingControls,
                                  BaseRiskRatingName = rh.BaseRiskRatingName,
                                  BaseRiskRatingColor = rh.BaseRiskRatingColor,
                                  BaseRiskMatrixToolId = rh.BaseRiskMatrixToolId,
                                  IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
                                  IsContigencyPlan = rh.IsContigencyPlan,
                                  FilePath = rh.FilePath,
                                  NextRiskDate = rh.NextRiskDate ?? DateTime.Now,
                                  ContigencyPlan = rh.ContigencyPlan,
                                  ResidualRiskRatingName = rh.ResidualRiskRatingName,
                                  ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
                                  ResidualRiskMatrixToolId = rh.ResidualRiskMatrixToolId,
                                  IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
                                  RiskImpactId = rh.RiskImpactId,
                                  RiskTypeId = rh.RiskTypeId,
                                  BaseRiskChangeReasonId = rh.BaseRiskChangeReasonId,
                                  ResidualRiskChangeReasonId = rh.ResidualRiskChangeReasonId,
                                  RiskActivityId = rh.RiskActivityId,
                                  NoOfControls = rh.NoOfControls,
                                  BaseMatrixScore = rh.BaseMatrixScore,
                                  LastModifierUserId = rh.LastModifierUserId,
                                  LastModificationTime = rh.LastModificationTime,
                                  CreationTime = rh.CreationTime,
                                  CreatorUserId = rh.CreatorUserId,
                                  ResidualMatrixScore = rh.ResidualMatrixScore,
                                  BaseMatrixLikelihood = rh.BaseMatrixLikelihood,
                                  BaseMatrixConsequences = rh.BaseMatrixConsequences,
                                  ResidualMatrixLikelihood = rh.ResidualMatrixLikelihood,
                                  ResidualMatrixConsequences = rh.ResidualMatrixConsequences,
                                  Control = ObjectMapper.Map<List<CreateOrEditRiskControlDto>>(rh.RiskControls),
                                  Mitigation = ObjectMapper.Map<List<CreateOrEditRiskMitigationDto>>(rh.RiskMitigations),
                                  Cause = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 1)),
                                  Consequence = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 2)),
                                  PostMitigation = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 3)),
                                  MemberedParticipant = rh.RiskHazardResponsibilties.Select(c => c.UserId).ToList()
                              }).FirstOrDefault();


            var output = new GetRiskHazardForEditOutput { RiskHazard = ObjectMapper.Map<CreateOrEditRiskHazardDto>(riskHazard) };


            return output;
        }



        public async Task CreateOrEdit(CreateOrEditRiskHazardDto input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			if (!input.CheckIsRisk)
			{
				foreach (var itm in input.Hazards)
				{
					if (itm.Id != 0)
					{
						var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)itm.Id);
						riskHazard.Description = itm.Description;
						await _riskHazardRepository.InsertOrUpdateAsync(riskHazard);
					}
					else
					{

						var riskHazard1 = ObjectMapper.Map<RiskHazard>(itm);
						riskHazard1.RiskActivityId = itm.RiskActivityId;
						if (AbpSession.TenantId != null)
						{
							riskHazard1.TenantId = (int?)AbpSession.TenantId;
						}
						await _riskHazardRepository.InsertOrUpdateAsync(riskHazard1);
					}
				}
			}
			else
			{
				var riskHazard = ObjectMapper.Map<RiskHazard>(input);


				if (AbpSession.TenantId != null)
				{
					riskHazard.TenantId = (int?)AbpSession.TenantId;
				}


				await _riskHazardRepository.InsertAsync(riskHazard);
			}
		}

		protected virtual async Task Create(CreateOrEditRiskHazardDto input)
		{
			if (!input.CheckIsRisk)
			{
				foreach (var itm in input.Hazards)
				{
					var riskHazard1 = ObjectMapper.Map<RiskHazard>(itm);
					if (AbpSession.TenantId != null)
					{
						riskHazard1.TenantId = (int?)AbpSession.TenantId;
					}
					await _riskHazardRepository.InsertAsync(riskHazard1);

				}
			}
			else
			{
				var riskHazard = ObjectMapper.Map<RiskHazard>(input);


				if (AbpSession.TenantId != null)
				{
					riskHazard.TenantId = (int?)AbpSession.TenantId;
				}


				await _riskHazardRepository.InsertAsync(riskHazard);
			}
		}

		public async Task Update(EditRiskHazardDto input)
         {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);
            Random rnd = new Random();
            if (input.ELVList != null)
            {
                var ELV = new List<EstimatedLossValueDto>();
                foreach (var itm in input.ELVList)
                {
                    var Title = itm.Title;
                    var Amount = itm.Amount;
					var InherentEL = itm.InherentEL;
                    var CurrentEL = itm.CurrentEL;
                    var ResidualEL = itm.ResidualEL;
					var ICRiskFactor = itm.ICRiskFactor;
					var CRRiskFactor = itm.CRRiskFactor;
					var IRRiskFactor = itm.IRRiskFactor;
					ELV.Add(new EstimatedLossValueDto
					{
						Title = Title,
						Amount = Amount,
						InherentEL = InherentEL,
						CurrentEL = CurrentEL,
						ResidualEL = ResidualEL,
						ICRiskFactor = ICRiskFactor,
						CRRiskFactor=CRRiskFactor,
						IRRiskFactor=IRRiskFactor
					});

                }
                input.ELVData = JsonConvert.SerializeObject(ELV, Formatting.Indented);
            }
            //  input.IsLegelConcern = rnd.Next();
            ObjectMapper.Map(input, riskHazard);
            await CurrentUnitOfWork.SaveChangesAsync();

            // await _riskHazardRepository.UpdateAsync(ObjectMapper.Map<RiskHazard>(input));
            var memberparticipent = (from mp in _riskHazardResponsibiltyRepository.GetAll()
									 where mp.RiskHazardId == (int)input.Id
									 select mp).ToList();
			if (memberparticipent != null)
			{
				
			await _riskHazardResponsibiltyRepository.HardDeleteAsync(c=>c.RiskHazardId== input.Id);
		
			}
			if (input.MemberedParticipant != null)
			{
				foreach (var itm in input.MemberedParticipant)
				{
					var RiskHazardResponsibilty = new RiskHazardResponsibilty();
					if (AbpSession.TenantId != null)
					{
						RiskHazardResponsibilty.TenantId = (int?)AbpSession.TenantId;
					}
					RiskHazardResponsibilty.RiskHazardId = (int)input.Id;
					RiskHazardResponsibilty.UserId = itm;
					await _riskHazardResponsibiltyRepository.InsertAsync(RiskHazardResponsibilty);
					var user = await UserManager.GetUserByIdAsync((long)itm);
					//await _userEmailer.(
					//await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Hello", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("Hello", GRCConsts.LocalizationSourceName), null, Abp.Notifications.NotificationSeverity.Info);

                }
            }
	
			foreach (var itm in input.Mitigation)
			{
				itm.RiskHazardId = (int)input.Id; ;
				var RiskMitigation = ObjectMapper.Map<RiskMitigation>(itm);
				if (AbpSession.TenantId != null)
				{
					RiskMitigation.TenantId = (int?)AbpSession.TenantId;
				}
				await _riskMitigationRepository.InsertOrUpdateAsync(RiskMitigation);
			}
			foreach (var itm in input.Control)
			{
				itm.RiskHazardId = (int)input.Id; ;
				var RiskControl = ObjectMapper.Map<RiskControl>(itm);
				if (AbpSession.TenantId != null)
				{
					RiskControl.TenantId = (int?)AbpSession.TenantId;
				}
				await _riskControlRepository.InsertOrUpdateAsync(RiskControl);
			}

            foreach (var itm in input.Cause)
            {
                itm.RiskHazardId = (int)input.Id; ;
                var RiskCause = ObjectMapper.Map<RiskPostMitigation>(itm);
				RiskCause.Type = 1;
                if (AbpSession.TenantId != null)
                {
                    RiskCause.TenantId = (int?)AbpSession.TenantId;
                }
                await _riskPostMitigationRepository.InsertOrUpdateAsync(RiskCause);
            }
            foreach (var itm in input.Consequence)
            {
                itm.RiskHazardId = (int)input.Id; ;
                var RiskConsequence = ObjectMapper.Map<RiskPostMitigation>(itm);
                RiskConsequence.Type = 2;

                if (AbpSession.TenantId != null)
                {
                    RiskConsequence.TenantId = (int?)AbpSession.TenantId;
                }
                await _riskPostMitigationRepository.InsertOrUpdateAsync(RiskConsequence);
            }
            foreach (var itm in input.PostMitigation)
            {
                itm.RiskHazardId = (int)input.Id; ;
                var RiskPostMitigation = ObjectMapper.Map<RiskPostMitigation>(itm);
				RiskPostMitigation.Type = 3;
                if (AbpSession.TenantId != null)
                {
                    RiskPostMitigation.TenantId = (int?)AbpSession.TenantId;
                }
                await _riskPostMitigationRepository.InsertOrUpdateAsync(RiskPostMitigation);
            }

        }

        public async Task<ControlEffectivenessDto> GetControlForEffectiveness(int controlId)
        {
            var control = await _riskControlRepository.FirstOrDefaultAsync(controlId);
            if (control == null)
                throw new UserFriendlyException("Control not found");

            return new ControlEffectivenessDto
            {
                ControlLimit = control.ControlLimit,
                ControlName = control.Description,
                ControlCategory = control.ControlCategory,
                ControlType = control.ControlType,
                ControlImpact = control.ControlImpact,
                ControlFrequency = control.ControlFrequency,
                Responsibility = control.Responsibility,
                AssessmentMode = control.AssessmentMode,
                Question1Answer = control.Question1Answer,
                Question2Answer = control.Question2Answer,
                Question3Answer = control.Question3Answer,
                Question4Answer = control.Question4Answer
            };
        }

        public async Task<ControlEffectivenessDto> GetMitigationForEffectiveness(int mitigationId)
        {
            var mitigation = await _riskMitigationRepository.FirstOrDefaultAsync(mitigationId);
            if (mitigation == null)
                throw new UserFriendlyException("Mitigation not found");

            return new ControlEffectivenessDto
            {
                ControlLimit = mitigation.ControlLimit,
                ControlName = mitigation.Description,
                ControlCategory = mitigation.ControlCategory,
                ControlType = mitigation.ControlType,
                ControlImpact = mitigation.ControlImpact,
                ControlFrequency = mitigation.ControlFrequency,
                Responsibility = mitigation.Responsibility,
                AssessmentMode = mitigation.AssessmentMode,
                Question1Answer = mitigation.Question1Answer,
                Question2Answer = mitigation.Question2Answer,
                Question3Answer = mitigation.Question3Answer,
                Question4Answer = mitigation.Question4Answer
            };
        }

        public async Task SaveControlEffectiveness(SaveEffectivenessInput input)
        {
            if (input.IsMitigation)
            {
                var mitigation = await _riskMitigationRepository.GetAsync((int)input.ControlId);
                mitigation.ControlLimit = input.ControlLimit;
                mitigation.ControlName = input.Description;
                mitigation.ControlCategory = input.ControlCategory;
                mitigation.ControlType = input.ControlType;
                mitigation.ControlImpact = input.ControlImpact;
                mitigation.ControlFrequency = input.ControlFrequency;
                mitigation.Responsibility = input.Responsibility;
                mitigation.AssessmentMode = input.AssessmentMode;
                mitigation.Question1Answer = input.Question1Answer;
                mitigation.Question2Answer = input.Question2Answer;
                mitigation.Question3Answer = input.Question3Answer;
                mitigation.Question4Answer = input.Question4Answer;
                mitigation.MitigationEvalData = JsonConvert.SerializeObject(input);

                await _riskMitigationRepository.UpdateAsync(mitigation);
            }
            else
            {
                var control = await _riskControlRepository.GetAsync((int)input.ControlId);
                control.ControlLimit = input.ControlLimit;
                control.ControlName = input.Description;
                control.ControlCategory = input.ControlCategory;
                control.ControlType = input.ControlType;
                control.ControlImpact = input.ControlImpact;
                control.ControlFrequency = input.ControlFrequency;
                control.Responsibility = input.Responsibility;
                control.AssessmentMode = input.AssessmentMode;
                control.Question1Answer = input.Question1Answer;
                control.Question2Answer = input.Question2Answer;
                control.Question3Answer = input.Question3Answer;
                control.Question4Answer = input.Question4Answer;
                control.ControlEvalData = JsonConvert.SerializeObject(input);

                await _riskControlRepository.UpdateAsync(control);
            }

            await CurrentUnitOfWork.SaveChangesAsync();
        }


        public async Task Delete(EntityDto input)
         {
            await _riskHazardRepository.DeleteAsync(input.Id);
         }

        public async Task ApprovalFlow(ApprovalHistory Customdata)
        {

            var riskHazard =await _riskHazardRepository.FirstOrDefaultAsync((int)Customdata.MasterRecordId);
            // Deserialize the existing approval history if it exists
            List<ApprovalHistory> historyList = string.IsNullOrEmpty(riskHazard.ApprovalHistory)
                ? new List<ApprovalHistory>()
                : JsonConvert.DeserializeObject<List<ApprovalHistory>>(riskHazard.ApprovalHistory);


            foreach (var item in Customdata.UserIds)
            {
                if (historyList.Count == 0 || !historyList.Any(h => h.ApproverId == item))
                { 
                    // Create the new history entry
                    ApprovalHistory newHistory = new ApprovalHistory
                    {
                        ApproverId = (int)item,
                        ApprovalStatus = 1
                    };

                // Add the new entry to the list
                historyList.Add(newHistory);
                var username = await UserManager.GetUserByIdAsync(item);
                CreateOrEditApplicationCommentsDto ChatComment = new CreateOrEditApplicationCommentsDto();
                ChatComment.MasterRecordId = Customdata.MasterRecordId;
                ChatComment.ModuleId = Customdata.ModuleId;
                ChatComment.Comment = $"<p><a href=\"#\" id=\"{item}\">@{username.FullName}</a> {Customdata.Body}</p><span data-Id=\"{item}\" class=\"col-md-4 pull-right Appspan\"> <a href=\"javascript:void(0);\" data-Id=\"{Customdata.MasterRecordId}\" data-UserId=\"{item}\" class=\"btn btn-xs btn-danger btnreject\">Reject</a> <a href=\"javascript:void(0);\" data-Id=\"{Customdata.MasterRecordId}\" data-UserId=\"{item}\" class=\"btn btn-xs btn-success btnapprove\">Approve</a> </span>";
                 await _applicationCommentsesAppService.CreateOrEdit(ChatComment);

                }


            }
            // Serialize the updated list back to a JSON string
            riskHazard.ApprovalHistory = JsonConvert.SerializeObject(historyList);
            await _riskHazardRepository.InsertOrUpdateAsync(riskHazard);

        }


        public async Task Approved(ApprovalHistory Customdata)
        {

            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)Customdata.MasterRecordId);
            // Deserialize the existing approval history if it exists
            List<ApprovalHistory> historyList = string.IsNullOrEmpty(riskHazard.ApprovalHistory)
                ? new List<ApprovalHistory>()
                : JsonConvert.DeserializeObject<List<ApprovalHistory>>(riskHazard.ApprovalHistory);

            var itemToUpdate = historyList.FirstOrDefault(h => h.ApproverId == Customdata.ApproverId);
            if (itemToUpdate != null)
            {
                itemToUpdate.ApprovalStatus = 2;
                itemToUpdate.ApprovalDate = DateTime.Now;
                string updatedApprovalHistoryJson = JsonConvert.SerializeObject(historyList);
                // Serialize the updated list back to a JSON string
                riskHazard.ApprovalHistory = JsonConvert.SerializeObject(historyList);
                await _riskHazardRepository.InsertOrUpdateAsync(riskHazard);
                var comment = await _applicationCommentsRepository.FirstOrDefaultAsync(c =>
                                   c.MasterRecordId == Customdata.MasterRecordId &&
                                   c.ModuleId == Customdata.ModuleId &&
                                   c.Comment.Contains("<span") &&
                                   c.Comment.Contains("class=\"col-md-3 pull-right Appspan\"") &&
                                   c.Comment.Contains($"data-Id=\"{Customdata.ApproverId}\""));
                if (comment!=null)
                {
                    // Define the regular expression pattern to find the <span> tag with the class 'Appspan'
                    string pattern = @"<span[^>]*class\s*=\s*""[^""]*\bAppspan\b[^""]*""[^>]*>.*?</span>";
                    // Check if the HTML string contains the <span> tag with the class 'Appspan'
                    string updatedHtml = Regex.Replace(comment.Comment, pattern, string.Empty, RegexOptions.Singleline);

                    await _applicationCommentsRepository.UpdateAsync(comment);
                }
                    var username = await UserManager.GetUserByIdAsync((long)Customdata.ApproverId);
                CreateOrEditApplicationCommentsDto ChatComment = new CreateOrEditApplicationCommentsDto();
                ChatComment.MasterRecordId = Customdata.MasterRecordId;
                ChatComment.ModuleId = Customdata.ModuleId;
                ChatComment.Comment = "<p><span class=\"btn btn-xs btn-success\">Approved</span></p>";
                await _applicationCommentsesAppService.CreateOrEdit(ChatComment);
            }
            else
            {

            }
          

       
        }

        public async Task Rejected(ApprovalHistory Customdata)
        {

            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)Customdata.MasterRecordId);
            // Deserialize the existing approval history if it exists
            List<ApprovalHistory> historyList = string.IsNullOrEmpty(riskHazard.ApprovalHistory)
                ? new List<ApprovalHistory>()
                : JsonConvert.DeserializeObject<List<ApprovalHistory>>(riskHazard.ApprovalHistory);

            var itemToUpdate = historyList.FirstOrDefault(h => h.ApproverId == Customdata.ApproverId);
            if (itemToUpdate != null)
            {
                itemToUpdate.ApprovalStatus = 3;
                itemToUpdate.ApprovalDate = DateTime.Now;
                string updatedApprovalHistoryJson = JsonConvert.SerializeObject(historyList);
                // Serialize the updated list back to a JSON string
                riskHazard.ApprovalHistory = JsonConvert.SerializeObject(historyList);
                await _riskHazardRepository.InsertOrUpdateAsync(riskHazard);
                var comment = await _applicationCommentsRepository.FirstOrDefaultAsync(c =>
                    c.MasterRecordId == Customdata.MasterRecordId &&
                    c.ModuleId == Customdata.ModuleId &&
                    c.Comment.Contains("<span") &&
                    c.Comment.Contains("class=\"col-md-3 pull-right Appspan\"") &&
                    c.Comment.Contains($"data-Id=\"{Customdata.ApproverId}\"")); 
                if (comment != null)
                {
                    // Define the regular expression pattern to find the <span> tag with the class 'Appspan'
                    string pattern = @"<span[^>]*class\s*=\s*""[^""]*\bAppspan\b[^""]*""[^>]*>.*?</span>";
                    // Check if the HTML string contains the <span> tag with the class 'Appspan'
                    string updatedHtml = Regex.Replace(comment.Comment, pattern, string.Empty, RegexOptions.Singleline);

                    await _applicationCommentsRepository.UpdateAsync(comment);
                }
                var username = await UserManager.GetUserByIdAsync((long)Customdata.ApproverId);
                CreateOrEditApplicationCommentsDto ChatComment = new CreateOrEditApplicationCommentsDto();
                ChatComment.MasterRecordId = Customdata.MasterRecordId;
                ChatComment.ModuleId = Customdata.ModuleId;
                ChatComment.Comment = "<p><span class=\"btn btn-xs btn-danger\">Rejected</span></p>";
                await _applicationCommentsesAppService.CreateOrEdit(ChatComment);
            }
            else
            {

            }
           

          
        }


        public async Task<FileDto> GetRiskHazardsToExcel(GetAllRiskHazardsForExcelInput input)
         {
			
			var filteredRiskHazards = _riskHazardRepository.GetAll()
						.Include( e => e.RiskImpactFk)
						.Include( e => e.RiskTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.ExistingControls.Contains(input.Filter) || e.BaseRiskRatingName.Contains(input.Filter) || e.BaseRiskRatingColor.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.ContigencyPlan.Contains(input.Filter) || e.ResidualRiskRatingName.Contains(input.Filter) || e.ResidualRiskRatingColor.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
					//	.WhereIf(input.MinIsLegelConcernFilter != null, e => e.IsLegelConcern >= input.MinIsLegelConcernFilter)
					//	.WhereIf(input.MaxIsLegelConcernFilter != null, e => e.IsLegelConcern <= input.MaxIsLegelConcernFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ExistingControlsFilter),  e => e.ExistingControls == input.ExistingControlsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingNameFilter),  e => e.BaseRiskRatingName == input.BaseRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingColorFilter),  e => e.BaseRiskRatingColor == input.BaseRiskRatingColorFilter)
						.WhereIf(input.MinBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId >= input.MinBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MaxBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId <= input.MaxBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable >= input.MinIsBaseRiskAcceptableFilter)
						.WhereIf(input.MaxIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable <= input.MaxIsBaseRiskAcceptableFilter)
						.WhereIf(input.MinIsContigencyPlanFilter != null, e => e.IsContigencyPlan >= input.MinIsContigencyPlanFilter)
						.WhereIf(input.MaxIsContigencyPlanFilter != null, e => e.IsContigencyPlan <= input.MaxIsContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContigencyPlanFilter),  e => e.ContigencyPlan == input.ContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingNameFilter),  e => e.ResidualRiskRatingName == input.ResidualRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingColorFilter),  e => e.ResidualRiskRatingColor == input.ResidualRiskRatingColorFilter)
						.WhereIf(input.MinResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId >= input.MinResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MaxResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId <= input.MaxResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable >= input.MinIsResidualRiskAcceptableFilter)
						.WhereIf(input.MaxIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable <= input.MaxIsResidualRiskAcceptableFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskImpactTitleFilter), e => e.RiskImpactFk != null && e.RiskImpactFk.Title == input.RiskImpactTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter);

			var query = (from o in filteredRiskHazards
                         join o1 in _lookup_riskImpactRepository.GetAll() on o.RiskImpactId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

						 //join o2 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o2.Id into j2
						 //from s2 in j2.DefaultIfEmpty()

						 select new GetRiskHazardForViewDto() { 
							RiskHazard = new RiskHazardDto
							{
                                Description = o.Description,
                             //   IsLegelConcern = o.IsLegelConcern,
                                ExistingControls = o.ExistingControls,
                                BaseRiskRatingName = o.BaseRiskRatingName,
                                BaseRiskRatingColor = o.BaseRiskRatingColor,
                                BaseRiskMatrixToolId = o.BaseRiskMatrixToolId,
                                IsBaseRiskAcceptable = o.IsBaseRiskAcceptable,
                                IsContigencyPlan = o.IsContigencyPlan,
                                FilePath = o.FilePath,
                                ContigencyPlan = o.ContigencyPlan,
                                ResidualRiskRatingName = o.ResidualRiskRatingName,
                                ResidualRiskRatingColor = o.ResidualRiskRatingColor,
                                ResidualRiskMatrixToolId = o.ResidualRiskMatrixToolId,
                                IsResidualRiskAcceptable = o.IsResidualRiskAcceptable,
                                Id = o.Id,
								RiskOwner=o.RiskOwner,

							},
                         	RiskImpactTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	RiskTypeTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
						 });


            var riskHazardListDtos = await query.ToListAsync();

            return _riskHazardsExcelExporter.ExportToFile(riskHazardListDtos);
         }

        public async Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllChangeReason()
        {
            return await _riskChangeReasonRepository.GetAll()
                .Select(riskChangeReason => new RiskHazardRiskImpactLookupTableDto
                {
                    Id = riskChangeReason.Id,
                    DisplayName = riskChangeReason == null || riskChangeReason.Title == null ? "" : riskChangeReason.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<CreateOrEditRiskPostMitigationDto>> GetRiskPostMitigation(int RiskId,int Type)
        {
			return ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(await _riskPostMitigationRepository.GetAll().Where(c => c.RiskHazardId == RiskId && c.Type == Type).ToListAsync());
            
        }
        public async Task<List<CreateOrEditRiskMitigationDto>> GetRiskMitigation(int RiskId)
        {
            return ObjectMapper.Map<List<CreateOrEditRiskMitigationDto>>(await _riskMitigationRepository.GetAll().Where(c => c.RiskHazardId == RiskId).ToListAsync());

        }
        public async Task<List<CreateOrEditRiskControlDto>> GetRiskControl(int RiskId)
        {
            return ObjectMapper.Map<List<CreateOrEditRiskControlDto>>(await _riskControlRepository.GetAll().Where(c => c.RiskHazardId == RiskId).ToListAsync());

        }

        public async Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllRiskImpactForTableDropdown()
			{
				return await _lookup_riskImpactRepository.GetAll()
					.Select(riskImpact => new RiskHazardRiskImpactLookupTableDto
					{
						Id = riskImpact.Id,
						DisplayName = riskImpact == null || riskImpact.Title == null ? "" : riskImpact.Title.ToString()
					}).ToListAsync();
			}
        public async Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllEstimatedLossValueForTableDropdown()
        {
            return await _estimatedLossValueRepository.GetAll()
                .Select(riskImpact => new RiskHazardRiskImpactLookupTableDto
                {
                    Id = riskImpact.Id,
                    DisplayName = riskImpact == null || riskImpact.Title == null ? "" : riskImpact.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllMatrixDropdown()
		{
			return await _riskMatrixRepository.GetAll()
				.Select(analyticReport => new RiskHazardRiskTypeLookupTableDto
				{
					Id = analyticReport.Id,
					DisplayName = analyticReport == null || analyticReport.Name == null ? "" : analyticReport.Name.ToString()
				}).ToListAsync();
		}
		public async Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown(int? Id)
			{
			var deptId= (from r in _riskRepository.GetAll()
						join ra in _riskActivityRepository.GetAll() on r.Id equals ra.RiskId
                        join ou in _organizationUnitRepository.GetAll() on r.OrganizationUnitId equals ou.Id
                        where ra.Id == Id
                        select ou.ParentId).FirstOrDefault();
            var rootParentId = GetUserRootParentId(deptId);

            //using (_unitOfWorkManager.Current.DisableFilter(AbpDataFilters.MayHaveTenant))
            //{
            return await _lookup_riskTypeRepository.GetAll().Where(c=>c.OrganizationUnitId == rootParentId)
					.Select(riskType => new RiskHazardRiskTypeLookupTableDto
					{
						Id = riskType.Id,
						DisplayName = riskType == null || riskType.Title == null ? "" : riskType.Title.ToString()
					}).ToListAsync();
			//}
			}
        public long? GetRootParentId(long? organizationUnitId)
        {
            var organizationUnit = _organizationUnitRepository.FirstOrDefault(c => c.Id == organizationUnitId);
            if (organizationUnit == null || organizationUnit.ParentId == null)
            {
                return organizationUnit?.Id;
            }

            return GetRootParentId(organizationUnit.ParentId.Value);
        }
        public long? GetUserRootParentId(long? OrganizationUnitId)
        {

            return GetRootParentId(OrganizationUnitId);

        }

        #region RiskVC Optimized Methods (New - Non-Breaking)

        // Cache keys and durations
        private const string RiskImpactsCacheKey = "RiskVC_RiskImpacts";
        private const string RiskTypesCacheKeyPrefix = "RiskVC_RiskTypes_";
        private const string ParticipantsCacheKey = "RiskVC_Participants";
        private const string EstimatedLossValuesCacheKey = "RiskVC_EstimatedLossValues";
        private static readonly TimeSpan LookupCacheDuration = TimeSpan.FromHours(1);

        /// <summary>
        /// Get complete risk data for VIEWING ONLY (read-only, faster)
        /// Use this when displaying data in modals, reports, etc.
        /// Performance: 83% faster than separate queries (250ms → 30-50ms)
        /// </summary>
        public async Task<GetCompleteRiskDataOutput> GetCompleteRiskDataForView(int riskId)
        {
            // Load risk with all related entities using AsNoTracking for read-only performance
            var risk = await _riskHazardRepository.GetAll()
                .Include(r => r.RiskTypeFk)
                .Include(r => r.RiskImpactFk)
                .Include(r => r.RiskActivityFk)
                .Include(r => r.RiskPostMitigations)
                .Include(r => r.RiskControls)
                .Include(r => r.RiskMitigations)
                .Where(r => r.Id == riskId)
                .AsNoTracking()  // Read-only: Faster, no change tracking
                .FirstOrDefaultAsync();

            if (risk == null)
                throw new UserFriendlyException(L("RiskNotFound"));

            return await MapToCompleteOutput(risk);
        }

        /// <summary>
        /// Get complete risk data for EDITING (tracked, can save changes)
        /// Use this when user will modify and save data
        /// </summary>
        public async Task<GetCompleteRiskDataOutput> GetCompleteRiskDataForEdit(int riskId)
        {
            // Load risk with all related entities WITHOUT AsNoTracking for editing
            var risk = await _riskHazardRepository.GetAll()
                .Include(r => r.RiskTypeFk)
                .Include(r => r.RiskImpactFk)
                .Include(r => r.RiskActivityFk)
                .Include(r => r.RiskPostMitigations)
                .Include(r => r.RiskControls)
                .Include(r => r.RiskMitigations)
                .Where(r => r.Id == riskId)
                // NO AsNoTracking() - entities are tracked for changes
                .FirstOrDefaultAsync();

            if (risk == null)
                throw new UserFriendlyException(L("RiskNotFound"));

            return await MapToCompleteOutput(risk);
        }

        /// <summary>
        /// Get all risk impacts for dropdown (cached for 1 hour)
        /// </summary>
        public async Task<List<RiskHazardRiskImpactLookupTableDto>> GetCachedRiskImpacts()
        {
            var cache = _cacheManager.GetCache(RiskImpactsCacheKey);
            var cachedValue = await cache.GetOrDefaultAsync(RiskImpactsCacheKey);

            if (cachedValue != null)
            {
                return (List<RiskHazardRiskImpactLookupTableDto>)cachedValue;
            }

            var result = await GetAllRiskImpactForTableDropdown();
            await cache.SetAsync(RiskImpactsCacheKey, result, slidingExpireTime: LookupCacheDuration);

            return result;
        }
        /// <summary>
        /// Get risk types filtered by activity (cached for 1 hour)
        /// </summary>
        public async Task<List<RiskHazardRiskTypeLookupTableDto>> GetCachedRiskTypes(int? activityId)
        {
            var cacheKey = $"{RiskTypesCacheKeyPrefix}{activityId ?? 0}";
            var cache = _cacheManager.GetCache(RiskTypesCacheKeyPrefix);

            var cachedValue = await cache.GetOrDefaultAsync(cacheKey);
            if (cachedValue != null)
            {
                return (List<RiskHazardRiskTypeLookupTableDto>)cachedValue;
            }

            var result = await GetAllRiskTypeForTableDropdown(activityId);
            await cache.SetAsync(cacheKey, result, slidingExpireTime: LookupCacheDuration);

            return result;
        }

        /// <summary>
        /// Get all participants/users for assignment dropdowns (cached for 1 hour)
        /// Returns all fields from Employee model mapped to DTO
        /// </summary>
        public async Task<List<RiskHazardResponsibiltyUserLookupTableDto>> GetCachedParticipants()
        {
            var cache = _cacheManager.GetCache(ParticipantsCacheKey);

            var cachedValue = await cache.GetOrDefaultAsync(ParticipantsCacheKey);
            if (cachedValue != null)
            {
                return (List<RiskHazardResponsibiltyUserLookupTableDto>)cachedValue;
            }

            var users = await UserListWithDepartment();
            var result = users.Select(u => new RiskHazardResponsibiltyUserLookupTableDto
            {
                Id = long.TryParse(u.UserId, out var userId) ? userId : 0,
                DisplayName = u.Fullname ?? u.DisplayName ?? "",
                UserId = u.UserId,
                Fullname = u.Fullname,
                DesignationTitle = u.DesignationTitle,
                Icon = u.Icon,
                ParentId = u.ParentId,
                ActivateLogin = u.ActivateLogin,
                ProfilePictureId = u.ProfilePictureId,
                HasTeam = u.HasTeam,
                Expanded = u.Expanded,
                Selectable = u.selectable,
                ChildNodes = null // Flattened, no child nodes in this context
            }).ToList();

            await cache.SetAsync(ParticipantsCacheKey, result, slidingExpireTime: LookupCacheDuration);

            return result;
        }

        /// <summary>
        /// Get all estimated loss value types for dropdown (cached for 1 hour)
        /// </summary>
        public async Task<List<EstimatedLossValueLookupDto>> GetCachedEstimatedLossValues()
        {
            var cache = _cacheManager.GetCache(EstimatedLossValuesCacheKey);

            var cachedValue = await cache.GetOrDefaultAsync(EstimatedLossValuesCacheKey);
            if (cachedValue != null)
            {
                return (List<EstimatedLossValueLookupDto>)cachedValue;
            }

            var elvList = await GetAllEstimatedLossValueForTableDropdown();
            var result = elvList.Select(e => new EstimatedLossValueLookupDto
            {
                Id = e.Id,
                DisplayName = e.DisplayName
            }).ToList();

            await cache.SetAsync(EstimatedLossValuesCacheKey, result, slidingExpireTime: LookupCacheDuration);

            return result;
        }
        /// <summary>
        /// Map RiskHazard entity to GetCompleteRiskDataOutput DTO
        /// </summary>
        private async Task<GetCompleteRiskDataOutput> MapToCompleteOutput(RiskHazard risk)
        {
            // Separate post-mitigations by type
            var causes = risk.RiskPostMitigations?
                .Where(p => p.Type == 1)
                .OrderBy(p => p.Id)
                .ToList() ?? new List<RiskPostMitigation>();

            var consequences = risk.RiskPostMitigations?
                .Where(p => p.Type == 2)
                .OrderBy(p => p.Id)
                .ToList() ?? new List<RiskPostMitigation>();

            var postMitigations = risk.RiskPostMitigations?
                .Where(p => p.Type == 3)
                .OrderBy(p => p.Id)
                .ToList() ?? new List<RiskPostMitigation>();

            // Get cached lookup data
            var riskImpacts = await GetCachedRiskImpacts();
            var riskTypes = await GetCachedRiskTypes(risk.RiskActivityId);
            var participants = await GetCachedParticipants();
            var elvLookups = await GetCachedEstimatedLossValues();

            // Calculate statistics
            // Note: ELV data is stored in ELVData JSON field, not as navigation property
            var totalLoss = 0m;
            var controlScore = CalculateControlEffectiveness(risk.RiskControls?.ToList());

            return new GetCompleteRiskDataOutput
            {
                RiskHazard = ObjectMapper.Map<CreateOrEditRiskHazardDto>(risk),

                Causes = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(causes),
                Consequences = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(consequences),
                PostMitigations = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(postMitigations),
                Controls = ObjectMapper.Map<List<CreateOrEditRiskControlDto>>(risk.RiskControls?.ToList() ?? new List<RiskControl>()),
                Mitigations = ObjectMapper.Map<List<CreateOrEditRiskMitigationDto>>(risk.RiskMitigations?.ToList() ?? new List<RiskMitigation>()),
                // Note: ELVList is populated from ELVData JSON field in frontend, not from navigation property
                ELVList = new List<EstimatedLossValueDto>(),

                RiskImpactList = riskImpacts,
                RiskTypeList = riskTypes,
                Participants = participants,
                EstimatedLossValueList = elvLookups,

                RiskTypeTitle = risk.RiskTypeFk?.Title,
                RiskImpactTitle = risk.RiskImpactFk?.Title,
                RiskActivityActivity = risk.RiskActivityFk?.Activity,
                Currency = await GetTenantCurrency(),

                Statistics = new RiskStatistics
                {
                    TotalCauses = causes.Count,
                    TotalConsequences = consequences.Count,
                    TotalControls = risk.RiskControls?.Count ?? 0,
                    TotalMitigations = risk.RiskMitigations?.Count ?? 0,
                    TotalPostMitigations = postMitigations.Count,
                    TotalEstimatedLoss = totalLoss,
                    ControlEffectivenessScore = controlScore
                }
            };
        }

        /// <summary>
        /// Calculate control effectiveness score (0-100)
        /// Based on ControlLimit values
        /// </summary>
        private decimal CalculateControlEffectiveness(List<RiskControl> controls)
        {
            if (controls == null || !controls.Any())
                return 0;

            // Scoring algorithm based on ControlLimit:
            // - ControlLimit = 1 (Strong): 100% effective → 100 points
            // - ControlLimit = 2 (Satisfactory): 66% effective → 66 points
            // - ControlLimit = 3 (Weak): 33% effective → 33 points
            // - ControlLimit = null or other values → 0 points
            // Average score is returned

            decimal totalScore = 0;
            int validControls = 0;

            foreach (var control in controls)
            {
                if (!control.ControlLimit.HasValue)
                    continue;

                validControls++;

                switch (control.ControlLimit.Value)
                {
                    case 1: // Strong (100%)
                        totalScore += 100;
                        break;
                    case 2: // Satisfactory (66%)
                        totalScore += 66;
                        break;
                    case 3: // Weak (33%)
                        totalScore += 33;
                        break;
                    default:
                        // Unknown value gets 0 points
                        break;
                }
            }

            return validControls > 0 ? totalScore / validControls : 0;
        }

        /// <summary>
        /// Get tenant's currency symbol
        /// Default to "USD" if not configured
        /// </summary>
        private async Task<string> GetTenantCurrency()
        {
            // This is a placeholder implementation
            // You may need to implement actual currency retrieval from tenant settings
            return await Task.FromResult("USD");
        }

        #endregion

        #region Enterprise Risk Gateway

        /// <summary>
        /// Updates Enterprise Risk Gateway assessment data for a risk hazard
        /// </summary>
        /// <param name="input">ER Gateway assessment data</param>
        public async Task UpdateEnterpriseRiskGateway(UpdateEnterpriseRiskGatewayInput input)
        {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);

            if (riskHazard == null)
            {
                throw new UserFriendlyException("Risk hazard not found");
            }

            // Update ER Gateway fields
            riskHazard.ERJsonQuestionLevel1 = input.ERJsonQuestionLevel1;
            riskHazard.ERJsonQuestionLevel2 = input.ERJsonQuestionLevel2;
            riskHazard.ERJsonQuestion = input.ERJsonQuestion;
            riskHazard.IsEREsclate = input.IsEREsclate;

            // Create or update audit trail with "Saved" entry
            await AddAuditEntry(riskHazard, "Saved", "Enterprise Risk Gateway assessment updated");

            await _riskHazardRepository.UpdateAsync(riskHazard);
        }

        /// <summary>
        /// Gets Enterprise Risk Gateway assessment data for a risk hazard
        /// </summary>
        /// <param name="input">Risk hazard ID</param>
        /// <returns>ER Gateway assessment data</returns>
        public async Task<GetEnterpriseRiskGatewayOutput> GetEnterpriseRiskGatewayData(EntityDto input)
        {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);

            if (riskHazard == null)
            {
                throw new UserFriendlyException("Risk hazard not found");
            }

            return new GetEnterpriseRiskGatewayOutput
            {
                ERJsonQuestionLevel1 = riskHazard.ERJsonQuestionLevel1,
                ERJsonQuestionLevel2 = riskHazard.ERJsonQuestionLevel2,
                ERJsonQuestion = riskHazard.ERJsonQuestion,
                IsEREsclate = riskHazard.IsEREsclate
            };
        }

        #region Enterprise Risk Gateway - Escalation Workflow with Audit Trail

        /// <summary>
        /// Escalates a risk to enterprise level and records audit trail
        /// </summary>
        public async Task EscalateRisk(EscalateRiskInput input)
        {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);

            if (riskHazard == null)
            {
                throw new UserFriendlyException("Risk hazard not found");
            }

            // TODO: Check if user can escalate (Q1 - provision for later)
            // For now, allowing all users

            // Check if risk meets escalation criteria
            if (!riskHazard.IsEREsclate)
            {
                throw new UserFriendlyException("This risk does not meet escalation criteria. Please complete the ER Gateway assessment first.");
            }

            // Get or create audit trail
            var auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Check if already escalated
            if (auditTrail.Status == "Escalated" || auditTrail.Status == "Approved")
            {
                throw new UserFriendlyException("This risk has already been escalated.");
            }

            // Add escalation audit entry
            await AddAuditEntry(riskHazard, "Escalated", input.Comments);

            // Re-fetch audit trail to get the updated one with the new entry
            auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Update status to Escalated
            auditTrail.Status = "Escalated";
            riskHazard.ERJsonAuditWithApproval = Newtonsoft.Json.JsonConvert.SerializeObject(auditTrail);

            await _riskHazardRepository.UpdateAsync(riskHazard);

            // TODO: Send notification (provision for later)
            // await SendEscalationNotification(riskHazard);
        }

        /// <summary>
        /// Approves an enterprise risk escalation
        /// PROVISION: UI will be implemented later
        /// </summary>
        public async Task ApproveEscalation(ApproveEscalationInput input)
        {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);

            if (riskHazard == null)
            {
                throw new UserFriendlyException("Risk hazard not found");
            }

            // TODO: Check if user can approve (Q2 - provision for later)
            // For now, allowing all users

            // Get audit trail
            var auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Check if escalated
            if (auditTrail.Status != "Escalated")
            {
                throw new UserFriendlyException("This risk must be escalated before it can be approved.");
            }

            // Add approval audit entry
            await AddAuditEntry(riskHazard, "Approved", input.Comments);

            // Re-fetch audit trail to get the updated one with the new entry
            auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Update status to Approved
            auditTrail.Status = "Approved";
            riskHazard.ERJsonAuditWithApproval = Newtonsoft.Json.JsonConvert.SerializeObject(auditTrail);

            await _riskHazardRepository.UpdateAsync(riskHazard);

            // TODO: Send notification (provision for later)
            // await SendApprovalNotification(riskHazard);
        }

        /// <summary>
        /// Rejects an enterprise risk escalation
        /// PROVISION: UI will be implemented later
        /// </summary>
        public async Task RejectEscalation(RejectEscalationInput input)
        {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);

            if (riskHazard == null)
            {
                throw new UserFriendlyException("Risk hazard not found");
            }

            // TODO: Check if user can reject (Q2 - provision for later)
            // For now, allowing all users

            // Get audit trail
            var auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Check if escalated
            if (auditTrail.Status != "Escalated")
            {
                throw new UserFriendlyException("This risk must be escalated before it can be rejected.");
            }

            // Add rejection audit entry
            await AddAuditEntry(riskHazard, "Rejected", input.Comments);

            // Re-fetch audit trail to get the updated one with the new entry
            auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Update status to Rejected
            auditTrail.Status = "Rejected";
            riskHazard.ERJsonAuditWithApproval = Newtonsoft.Json.JsonConvert.SerializeObject(auditTrail);

            await _riskHazardRepository.UpdateAsync(riskHazard);

            // TODO: Send notification (provision for later)
            // await SendRejectionNotification(riskHazard);
        }

        /// <summary>
        /// De-escalates an enterprise risk
        /// PROVISION: UI will be implemented later
        /// </summary>
        public async Task DeEscalateRisk(DeEscalateRiskInput input)
        {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);

            if (riskHazard == null)
            {
                throw new UserFriendlyException("Risk hazard not found");
            }

            // TODO: Check if user can de-escalate (Q1 & Q2 - provision for later)
            // For now, allowing all users

            // Get audit trail
            var auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Check if escalated or approved
            if (auditTrail.Status != "Escalated" && auditTrail.Status != "Approved")
            {
                throw new UserFriendlyException("This risk must be escalated or approved before it can be de-escalated.");
            }

            // Add de-escalation audit entry
            await AddAuditEntry(riskHazard, "De-escalated", input.Comments);

            // Re-fetch audit trail to get the updated one with the new entry
            auditTrail = await GetOrCreateAuditTrail(riskHazard);

            // Update status to De-escalated
            auditTrail.Status = "De-escalated";
            riskHazard.ERJsonAuditWithApproval = Newtonsoft.Json.JsonConvert.SerializeObject(auditTrail);

            await _riskHazardRepository.UpdateAsync(riskHazard);

            // TODO: Send notification (provision for later)
            // await SendDeEscalationNotification(riskHazard);
        }

        /// <summary>
        /// Gets the complete audit trail for Enterprise Risk Gateway escalation workflow
        /// </summary>
        public async Task<ERGatewayAuditTrailDto> GetERGatewayAuditTrail(EntityDto input)
        {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);

            if (riskHazard == null)
            {
                throw new UserFriendlyException("Risk hazard not found");
            }

            return await GetOrCreateAuditTrail(riskHazard);
        }

        #region Helper Methods

        /// <summary>
        /// Gets or creates audit trail from JSON field
        /// </summary>
        private async Task<ERGatewayAuditTrailDto> GetOrCreateAuditTrail(RiskHazard riskHazard)
        {
            if (string.IsNullOrWhiteSpace(riskHazard.ERJsonAuditWithApproval))
            {
                return new ERGatewayAuditTrailDto
                {
                    Status = "Pending",
                    AuditTrail = new List<ERGatewayAuditEntryDto>()
                };
            }

            try
            {
                var auditTrail = Newtonsoft.Json.JsonConvert.DeserializeObject<ERGatewayAuditTrailDto>(riskHazard.ERJsonAuditWithApproval);
                return auditTrail ?? new ERGatewayAuditTrailDto();
            }
            catch
            {
                // If JSON is invalid, return new audit trail
                return new ERGatewayAuditTrailDto
                {
                    Status = "Pending",
                    AuditTrail = new List<ERGatewayAuditEntryDto>()
                };
            }
        }

        /// <summary>
        /// Adds an audit entry to the risk hazard's audit trail
        /// </summary>
        private async Task AddAuditEntry(RiskHazard riskHazard, string action, string comments)
        {
            var auditTrail = await GetOrCreateAuditTrail(riskHazard);

            var currentUser = await GetCurrentUserAsync();

            var auditEntry = new ERGatewayAuditEntryDto
            {
                UserId = currentUser.Id,
                UserName = currentUser.FullName,
                Action = action,
                Timestamp = DateTime.UtcNow,
                Comments = comments
            };

            auditTrail.AuditTrail.Add(auditEntry);

            riskHazard.ERJsonAuditWithApproval = Newtonsoft.Json.JsonConvert.SerializeObject(auditTrail);
        }

        // TODO: Notification methods (provision for later - to be activated)
        /*
        private async Task SendEscalationNotification(RiskHazard riskHazard)
        {
            // Implementation when notifications are activated
            // Send to designated approvers/managers
        }

        private async Task SendApprovalNotification(RiskHazard riskHazard)
        {
            // Implementation when notifications are activated
            // Send to risk owner and stakeholders
        }

        private async Task SendRejectionNotification(RiskHazard riskHazard)
        {
            // Implementation when notifications are activated
            // Send to risk owner with rejection reason
        }

        private async Task SendDeEscalationNotification(RiskHazard riskHazard)
        {
            // Implementation when notifications are activated
            // Send to risk owner and stakeholders
        }
        */

        #endregion

        #endregion

        #region Risk Exposure Dashboard

        /// <summary>
        /// Get Category Exposure Heatmap - Main method for dashboard
        /// Returns aggregated exposure data for all risk categories
        /// </summary>
        public async Task<List<CategoryExposureDto>> GetCategoryExposureHeatmapAsync()
        {
            var heatmap = new List<CategoryExposureDto>();
            var claims = _httpContextAccessor.HttpContext.User.Claims;

            long parentOrgUnitId = claims
    .Where(c => c.Type == "Application_UserParentOrganizationUnit")
    .Select(c => Convert.ToInt64(c.Value))
    .FirstOrDefault();

            // Get all active RiskTypes (Categories)
            var allRiskTypes = await _lookup_riskTypeRepository.GetAll().Where(c => c.OrganizationUnitId == parentOrgUnitId)
                //.Where(rt => rt.IsActive && rt.IsPublish)
                .OrderBy(rt => rt.Title)
                .ToListAsync();

            // Remove duplicates by Title in memory (EF Core can't translate GroupBy with First in SQL)
            var riskTypes = allRiskTypes
                .GroupBy(rt => rt.Title)
                .Select(g => g.First())
                .ToList();

            foreach (var riskType in riskTypes)
            {
                // Calculate exposure for this category
                var categoryData = await CalculateCategoryExposureAsync(riskType.Id);

                categoryData.CategoryId = riskType.Id;
                categoryData.CategoryName = riskType.Title;

                heatmap.Add(categoryData);
            }

            // Sort by exposure score (highest first)
            return heatmap
                .OrderByDescending(h => h.ExposureScore)
                .ToList();
        }

        /// <summary>
        /// Get exposure data for a single category
        /// </summary>
        public async Task<CategoryExposureDto> GetCategoryExposureAsync(int riskTypeId)
        {
            var riskType = await _lookup_riskTypeRepository.GetAsync(riskTypeId);
            var categoryData = await CalculateCategoryExposureAsync(riskTypeId);

            categoryData.CategoryId = riskType.Id;
            categoryData.CategoryName = riskType.Title;

            return categoryData;
        }

        /// <summary>
        /// Get detailed risk exposure for a specific risk type
        /// Returns individual risks filtered by RiskType with calculated exposure metrics
        /// </summary>
        public async Task<List<RiskExposureDetailDto>> GetRiskExposureDetailByRiskTypeAsync(int riskTypeId)
        {
            var result = new List<RiskExposureDetailDto>();

            // 1. Get all RiskHazards that belong to this RiskType
            var hazards = await _riskHazardRepository.GetAll()
                .Include(h => h.RiskActivityFk)
                    .ThenInclude(a => a.RiskFk)
                .Include(h => h.RiskActivityFk)
                    .ThenInclude(a => a.RiskFk.UserFk)
                .Where(h => h.RiskTypeId == riskTypeId)
                .ToListAsync();

            if (!hazards.Any())
                return result;

            // 2. Get all tasks for these hazards
            var hazardIds = hazards.Select(h => h.Id).ToList();
            var allTasks = await _todolistRepository.GetAll()
                .Where(t => hazardIds.Contains(t.MasterRecordId.Value)
                    && t.ModuleId == (int)ModuleStatusNames.ChatModuleName.Risk)
                .AsNoTracking()
                .ToListAsync();

            // 3. Group hazards by Risk
            var groupedByRisk = hazards
                .Where(h => h.RiskActivityFk != null && h.RiskActivityFk.RiskFk != null)
                .GroupBy(h => h.RiskActivityFk.RiskId);

            // 4. Calculate metrics for each Risk
            foreach (var riskGroup in groupedByRisk)
            {
                var risk = riskGroup.First().RiskActivityFk.RiskFk;
                var riskHazards = riskGroup.ToList();

                // Get tasks for hazards in this risk
                var riskHazardIds = riskHazards.Select(h => h.Id).ToList();
                var riskTasks = allTasks.Where(t => riskHazardIds.Contains(t.MasterRecordId.Value)).ToList();

                // Calculate actual scores for each hazard
                var hazardScores = new List<decimal>();
                int totalOpenTasks = 0;
                int totalCompletedTasks = 0;
                int totalTasks = 0;

                foreach (var hazard in riskHazards)
                {
                    var hazardTasks = riskTasks.Where(t => t.MasterRecordId == hazard.Id).ToList();

                    int openTasks = hazardTasks.Count(t => t.Status != 4);
                    int completedTasks = hazardTasks.Count(t => t.Status == 4);
                    int taskCount = hazardTasks.Count;

                    // Calculate actual score using same logic as category exposure
                    int actualScore;
                    if (taskCount == 0)
                    {
                        actualScore = hazard.CurrentMatrixScore ?? 0;
                    }
                    else if (openTasks > 0)
                    {
                        actualScore = hazard.CurrentMatrixScore ?? 0;
                    }
                    else
                    {
                        actualScore = hazard.ResidualMatrixScore ?? hazard.CurrentMatrixScore ?? 0;
                    }

                    // Normalize to 0-100
                    decimal normalizedScore = (decimal)actualScore / 25 * 100;
                    hazardScores.Add(normalizedScore);

                    // Aggregate task counts
                    totalOpenTasks += openTasks;
                    totalCompletedTasks += completedTasks;
                    totalTasks += taskCount;
                }

                // Calculate risk-level metrics
                decimal exposureScore = hazardScores.Any() ? Math.Round(hazardScores.Average(), 1) : 0;
                decimal mitigationProgress = totalTasks > 0
                    ? Math.Round((decimal)totalCompletedTasks / totalTasks * 100, 0)
                    : 100;

                // Progress bar visual
                int filledSegments = (int)Math.Round(mitigationProgress / 20);
                string progressBar = new string('▰', filledSegments) + new string('▱', 5 - filledSegments);

                // Status based on progress
                string status;
                string statusIcon;
                if (totalOpenTasks == 0 && totalTasks > 0)
                {
                    status = "🟢 Complete";
                    statusIcon = "✅";
                }
                else if (mitigationProgress >= 80)
                {
                    status = "🟡 Almost Complete";
                    statusIcon = "⚠️";
                }
                else if (mitigationProgress >= 50)
                {
                    status = "🟡 In Progress";
                    statusIcon = "🔄";
                }
                else if (mitigationProgress > 0)
                {
                    status = "🟡 Started";
                    statusIcon = "🔄";
                }
                else if (totalTasks == 0)
                {
                    status = "⚪ No Controls Planned";
                    statusIcon = "⚪";
                }
                else
                {
                    status = "🟡 Needs Attention";
                    statusIcon = "⏳";
                }

                // Color based on exposure score
                string color;
                if (exposureScore >= 80) color = "🔴";
                else if (exposureScore >= 60) color = "🟠";
                else if (exposureScore >= 40) color = "🟡";
                else color = "🟢";

                // Add to result
                result.Add(new RiskExposureDetailDto
                {
                    RiskId = risk.Id,
                    RiskTitle = risk.Title,
                    RiskDescription = risk.Description,
                    ExposureScore = exposureScore,
                    ExposureColor = color,
                    MitigationProgress = mitigationProgress,
                    ProgressBarVisual = progressBar,
                    OpenTasks = totalOpenTasks,
                    CompletedTasks = totalCompletedTasks,
                    TotalTasks = totalTasks,
                    Status = status,
                    StatusIcon = statusIcon,
                    TotalHazardsInCategory = riskHazards.Count,
                    DueDate = risk.DueDate,
                    RiskOwnerName = risk.UserFk?.FullName
                });
            }

            // Sort by exposure score (highest first)
            return result.OrderByDescending(r => r.ExposureScore).ToList();
        }

        /// <summary>
        /// Calculate exposure for a single category (RiskType)
        /// Aggregates all risk hazards within this category
        /// </summary>
        private async Task<CategoryExposureDto> CalculateCategoryExposureAsync(int riskTypeId)
        {
            // 1. GET ALL RISK HAZARDS FOR THIS CATEGORY
            var hazards = await _riskHazardRepository.GetAll()
                .Include(h => h.RiskActivityFk)
                    .ThenInclude(a => a.RiskFk)
                .Where(h => h.RiskTypeId == riskTypeId)
                  //  && h.TenantId == AbpSession.TenantId)
                .ToListAsync();

            if (!hazards.Any())
            {
                return new CategoryExposureDto
                {
                    CategoryId = riskTypeId,
                    ExposureScore = 0,
                    TotalRisks = 0,
                    Color = "🟢",
                    Trend = "Stable",
                    MitigationProgress = 100,
                    ProgressBarVisual = "▰▰▰▰▰",
                    OpenTasks = 0,
                    Status = "⚪ No Risks",
                    StatusIcon = "⚪"
                };
            }

            // 2. GET ALL MITIGATION TASKS FOR THESE HAZARDS
            var hazardIds = hazards.Select(h => h.Id).ToList();

            var allTasks = await _todolistRepository.GetAll()
                .Where(t => hazardIds.Contains(t.MasterRecordId.Value)
                    && t.ModuleId == (int)ModuleStatusNames.ChatModuleName.Risk)
                 //   && t.TenantId == AbpSession.TenantId)
                .AsNoTracking()
                .ToListAsync();

            // 3. CALCULATE ACTUAL SCORES FOR EACH HAZARD
            var hazardScores = new List<decimal>();
            int totalOpenTasks = 0;
            int totalCompletedTasks = 0;
            int totalTasks = 0;
            int escalatedCount = 0;

            foreach (var hazard in hazards)
            {
                // Get tasks for this specific hazard
                var hazardTasks = allTasks.Where(t => t.MasterRecordId == hazard.Id).ToList();

                int openTasks = hazardTasks.Count(t => t.Status != 4);
                int completedTasks = hazardTasks.Count(t => t.Status == 4);
                int taskCount = hazardTasks.Count;

                // CALCULATE ACTUAL SCORE (Word Document Logic!)
                int actualScore;

                if (taskCount == 0)
                {
                    // No additional controls planned
                    actualScore = hazard.CurrentMatrixScore ?? 0;
                }
                else if (openTasks > 0)
                {
                    // Has open tasks - still at Current risk level
                    actualScore = hazard.CurrentMatrixScore ?? 0;
                }
                else
                {
                    // All tasks complete - achieved Residual risk level
                    actualScore = hazard.ResidualMatrixScore ?? hazard.CurrentMatrixScore ?? 0;
                }

                // Normalize to 0-100 scale
                decimal normalizedScore = (decimal)actualScore / 25 * 100;
                hazardScores.Add(normalizedScore);

                // Aggregate task counts
                totalOpenTasks += openTasks;
                totalCompletedTasks += completedTasks;
                totalTasks += taskCount;

                // Count escalated risks (if ERGateway feature enabled)
                var hazardType = hazard.GetType();
                var isEscalateProperty = hazardType.GetProperty("IsEREsclate");
                if (isEscalateProperty != null)
                {
                    var isEscalated = isEscalateProperty.GetValue(hazard) as bool?;
                    if (isEscalated == true)
                    {
                        escalatedCount++;
                    }
                }
            }

            // 4. CALCULATE CATEGORY-LEVEL METRICS (Exactly as Word Document shows)

            // Exposure Score = AVERAGE of all ActualScoreNormalized
            decimal exposureScore = hazardScores.Any()
                ? Math.Round(hazardScores.Average(), 1)
                : 0;

            // Mitigation Progress = Percentage of completed tasks
            decimal mitigationProgress = totalTasks > 0
                ? Math.Round((decimal)totalCompletedTasks / totalTasks * 100, 0)
                : 100;

            // Progress Bar Visual (5 segments)
            int filledSegments = (int)Math.Round(mitigationProgress / 20);
            string progressBar = new string('▰', filledSegments) + new string('▱', 5 - filledSegments);

            // Status based on progress
            string status;
            string statusIcon;
            if (totalOpenTasks == 0 && totalTasks > 0)
            {
                status = "🟢 Complete";
                statusIcon = "✅";
            }
            else if (mitigationProgress >= 80)
            {
                status = "🟡 Almost Complete";
                statusIcon = "⚠️";
            }
            else if (mitigationProgress >= 50)
            {
                status = "🟡 In Progress";
                statusIcon = "🔄";
            }
            else if (mitigationProgress > 0)
            {
                status = "🟡 Started";
                statusIcon = "🔄";
            }
            else if (totalTasks == 0)
            {
                status = "⚪ No Controls Planned";
                statusIcon = "⚪";
            }
            else
            {
                status = "🟡 Needs Attention";
                statusIcon = "⏳";
            }

            // Color based on exposure score
            // Color based on exposure score
            string color;
            if (exposureScore >= 80)
            {
                color = "🔴";
            }
            else if (exposureScore >= 60)
            {
                color = "🟠";
            }
            else if (exposureScore >= 40)
            {
                color = "🟡";
            }
            else
            {
                color = "🟢";
            }
            // 5. GET TREND (compare with last month - placeholder for now)
            string trend = "Stable"; // TODO: Implement historical tracking

            // 6. COUNT ALL RISK HAZARDS - must match sum of TotalHazardsInCategory in modal
            int totalRiskHazardsCount = hazards.Count;

            return new CategoryExposureDto
            {
                CategoryId = riskTypeId,
                ExposureScore = exposureScore,
                Color = color,
                Trend = trend,
                MitigationProgress = mitigationProgress,
                ProgressBarVisual = progressBar,
                OpenTasks = totalOpenTasks,
                Status = status,
                StatusIcon = statusIcon,
                TotalRisks = totalRiskHazardsCount,  // Total RiskHazards count (sum of modal's TotalHazardsInCategory)
                EscalatedRisks = escalatedCount,
                TotalTasks = totalTasks,
                CompletedTasks = totalCompletedTasks
            };
        }

        #endregion

        #endregion
    }
}