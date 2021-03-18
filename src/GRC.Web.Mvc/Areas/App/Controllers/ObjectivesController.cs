using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Objectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Organizations;
using GRC.Authorization.Users;
using GRC.LookUps;
using Abp.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.MultiTenancy;
using GRC.Web.Areas.App.Models.Tenants;
using GRC.MultiTenancy.Dto;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesController : GRCControllerBase
    {
        private readonly IObjectivesAppService _objectivesAppService;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<Tenant> _tenantRepository;

        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<LTMonitoringFrequency> _ltMonitoringFrequencyRepository;
        private readonly IRepository<LTProcess> _ltProcessRepository;
        private readonly IRepository<ObjectiveLevel> _objectiveLevelRepository;
        private readonly IRepository<ActionPlan> _actionPlanRepository;
        private readonly IRepository<ActionPlanResposibility> _actionPlanResposibilityRepository;
        private readonly IRepository<FollowUp> _followUpRepository;


        public ObjectivesController(IRepository<Tenant> tenantRepository,IRepository<FollowUp> followUpRepository,IRepository<ActionPlanResposibility> actionPlanResposibilityRepository,IRepository<ActionPlan> actionPlanRepository,IRepository<ObjectiveLevel> objectiveLevelRepository,IRepository<LTProcess> ltProcessRepository,IRepository<LTMonitoringFrequency> ltMonitoringFrequencyRepository,IRepository<User, long> userRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IObjectivesAppService objectivesAppService)
        {
            _objectivesAppService = objectivesAppService;
            _organizationUnitRepository = organizationUnitRepository;
                _userRepository = userRepository;
            _ltMonitoringFrequencyRepository = ltMonitoringFrequencyRepository;
            _ltProcessRepository = ltProcessRepository;
            _objectiveLevelRepository = objectiveLevelRepository;
            _actionPlanRepository = actionPlanRepository;
            _actionPlanResposibilityRepository = actionPlanResposibilityRepository;
            _followUpRepository = followUpRepository;
            _tenantRepository = tenantRepository;
        }

        public ActionResult Index()
        {
            var model = new ObjectivesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetObjectiveForEditOutput getObjectiveForEditOutput;
            List<OrganizationUnit> OrganizationUnits = await _organizationUnitRepository.GetAllListAsync();
            List<User> Responsibility = await _userRepository.GetAllListAsync();
            List<LTMonitoringFrequency> MonitoringFrequency = await _ltMonitoringFrequencyRepository.GetAllListAsync();
            List<LTProcess> Process = await _ltProcessRepository.GetAllListAsync();
            List<ObjectiveLevel> ObjectiveLevel = await _objectiveLevelRepository.GetAllListAsync();
            List<ActionPlanDto> ActionPlan = null;
            List<FollowUpDto> FollowUp = null;
            if (id.HasValue){
					getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int) id });
                ActionPlan= ObjectMapper.Map<List<ActionPlanDto>>(from o in _actionPlanRepository.GetAll()
                                                                  where o.ObjectiveId == id
                                                                   select o).ToList();
                FollowUp = ObjectMapper.Map<List<FollowUpDto>>(from o in _followUpRepository.GetAll()
                                                                   where o.ObjectiveId == id
                                                                   select o).ToList();
                if (ActionPlan.Count!=0)
                {
                    foreach (var itm in ActionPlan)
                    {
                        itm.Responsibility = (from o in _actionPlanResposibilityRepository.GetAllList()
                                              where o.ActionPlanId == itm.Id
                                              select (long)o.UserId).ToList();
                    }
                }
            }
				else {
					getObjectiveForEditOutput = new GetObjectiveForEditOutput{
						Objective = new CreateOrEditObjectiveDto()
					};
				}

				var viewModel = new CreateOrEditObjectiveViewModel()
				{
					Objective = getObjectiveForEditOutput.Objective,     
                    Department= OrganizationUnits,
                    MonitoringFrequency= MonitoringFrequency,
                    ObjectiveLevel= ObjectiveLevel,
                    Process= Process,
                    Responsibility=Responsibility,
                    ActionPlans=ActionPlan,
                    FollowUps= FollowUp

                };

				return View(viewModel);
			}
			

   //     public async Task<ActionResult> ViewObjective(int id)
   //     {
			//var getObjectiveForViewDto = await _objectivesAppService.GetObjectiveForView(id);

   //         var model = new ObjectiveViewModel()
   //         {
   //             Objective = getObjectiveForViewDto.Objective
   //         };

   //         return View(model);
   //     }

        public async Task<ActionResult> Policy()
        {
            int? tenantId=null;
            TenantEditDto tenantEditDto = null;
            if (AbpSession.TenantId != null)
            {
                tenantId = (int?)AbpSession.TenantId;
                 tenantEditDto = ObjectMapper.Map<TenantEditDto>(await _tenantRepository.GetAsync(tenantId.Value));

            }
            else
            {
                 tenantEditDto = ObjectMapper.Map<TenantEditDto>(from tp in _tenantRepository.GetAll()
                                                                       where tp.Id==1
                                                                       select tp);

            }

            return View(tenantEditDto);
        }
    }
}