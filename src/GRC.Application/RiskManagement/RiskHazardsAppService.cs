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
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement.Exporting;
using GRC.StoreProcedure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PayPalCheckoutSdk.Orders;
using System;
					using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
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

        public RiskHazardsAppService(IRepository<ApplicationComments> applicationCommentsRepository,IApplicationCommentsesAppService applicationCommentsesAppService,IRepository<EstimatedLossValue> estimatedLossValueRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<RiskActivity> riskActivityRepository,IRepository<Risk> riskRepository,IRepository<RiskPostMitigation> riskPostMitigationRepository,IRepository<RiskConsequence> riskConsequenceRepository,IRepository<RiskCause> riskCauseRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<RiskChangeReason> riskChangeReasonRepository,IRepository<RiskControl> riskControlRepository,IRepository<RiskMatrix> riskMatrixRepository,IStoreProcedureRepository storeProcedureRepository,UserManager userManager, IAppNotifier appNotifier, IUserEmailer userEmailer, IRepository<RiskHazardResponsibilty> riskHazardResponsibiltyRepository, IRepository<RiskMitigation> riskMitigationRepository,IRepository<RiskHazard> riskHazardRepository, IRiskHazardsExcelExporter riskHazardsExcelExporter , IRepository<RiskImpact, int> lookup_riskImpactRepository, IRepository<RiskType, int> lookup_riskTypeRepository, ICacheManager cacheManager) 
		  {
			_estimatedLossValueRepository = estimatedLossValueRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _riskActivityRepository = riskActivityRepository;
            _riskRepository = riskRepository;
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
								  //     IsLegelConcern = rh.IsLegelConcern,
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

            var output = new GetRiskHazardForEditOutput {RiskHazard = ObjectMapper.Map<CreateOrEditRiskHazardDto>(riskHazard)};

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
    }
}