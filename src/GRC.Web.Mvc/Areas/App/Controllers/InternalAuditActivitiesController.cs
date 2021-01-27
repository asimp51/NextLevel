using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditActivities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using System.Collections.Generic;
using GRC.Authorization.Users;
using System.Linq;
using System.Linq.Dynamic.Core;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivities)]
    public class InternalAuditActivitiesController : GRCControllerBase
    {
        private readonly IInternalAuditActivitiesAppService _internalAuditActivitiesAppService;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<InternalAuditActivityAuditor> _internalAuditActivityAuditorRepository;
        private readonly IRepository<InternalAuditActivityAuditTeam> _internalAuditActivityAuditTeamRepository;

        public InternalAuditActivitiesController(IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository,IRepository<InternalAuditActivityAuditor> internalAuditActivityAuditorRepository,IRepository<User, long> userRepository,IInternalAuditActivitiesAppService internalAuditActivitiesAppService, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository)
        {
            _internalAuditActivitiesAppService = internalAuditActivitiesAppService;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _userRepository = userRepository;
            _internalAuditActivityAuditorRepository = internalAuditActivityAuditorRepository;
            _internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditActivitiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivities_Create, AppPermissions.Pages_InternalAuditActivities_Edit)]
			public async Task<IActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditActivityForEditOutput getInternalAuditActivityForEditOutput;

				if (id.HasValue){
					getInternalAuditActivityForEditOutput = await _internalAuditActivitiesAppService.GetInternalAuditActivityForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditActivityForEditOutput = new GetInternalAuditActivityForEditOutput{
						InternalAuditActivity = new CreateOrEditInternalAuditActivityDto()
					};
				//getInternalAuditActivityForEditOutput.InternalAuditActivity.StartTime = DateTime.Now;
				//getInternalAuditActivityForEditOutput.InternalAuditActivity.EndTime = DateTime.Now;
				}

				var viewModel = new CreateOrEditInternalAuditActivityViewModel()
				{
					InternalAuditActivity = getInternalAuditActivityForEditOutput.InternalAuditActivity,                
				};

            return View(viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivities_Create, AppPermissions.Pages_InternalAuditActivities_Edit)]
        [IgnoreAntiforgeryToken]
        public async Task<PartialViewResult> GetAuditPlanActivityModel(int? id, int? auditPlanid)
        {
            GetInternalAuditActivityForEditOutput getInternalAuditActivityForEditOutput=null;
            List<User> Auditor = null;
            List<User> AuditTeam = null;
            List<long> MemberedAuditor = null;
            List<long> MemberedAuditTeam = null;

            if (id.HasValue)
            {
                getInternalAuditActivityForEditOutput = await _internalAuditActivitiesAppService.GetInternalAuditActivityForEdit(new EntityDto { Id = (int)id });
                Auditor = (from o in _userRepository.GetAll()
                           join o1 in _internalAuditPlanAuditorRepository.GetAll() on o.Id equals o1.AuditorId
                           where (o.Id == o1.AuditorId && o1.InternalAuditPlanId == getInternalAuditActivityForEditOutput.InternalAuditActivity.InternalAuditPlanId)
                           select o).ToList();
                AuditTeam = (from o in _userRepository.GetAll()
                             join o1 in _internalAuditPlanAuditTeamRepository.GetAll() on o.Id equals o1.AuditTeamId
                             where (o.Id == o1.AuditTeamId && o1.InternalAuditPlanId == getInternalAuditActivityForEditOutput.InternalAuditActivity.InternalAuditPlanId)
                             select o).ToList();

                MemberedAuditor = (from o in _internalAuditActivityAuditorRepository.GetAll()
                                   where o.InternalAuditActivityId == id
                                   select o.AuditorId).ToList();

                MemberedAuditTeam = (from o in _internalAuditActivityAuditTeamRepository.GetAll()
                                     where o.InternalAuditActivityId == id
                                     select o.AuditTeamId).ToList();

            }
            else
            {
                Auditor = (from o in _userRepository.GetAll()
                           join o1 in _internalAuditPlanAuditorRepository.GetAll() on o.Id equals o1.AuditorId
                          where (o.Id == o1.AuditorId && o1.InternalAuditPlanId== auditPlanid)
                           select o).ToList();
                AuditTeam = (from o in _userRepository.GetAll()
                             join o1 in _internalAuditPlanAuditTeamRepository.GetAll() on o.Id equals o1.AuditTeamId
                             where (o.Id == o1.AuditTeamId && o1.InternalAuditPlanId == auditPlanid)
                             select o).ToList();



                getInternalAuditActivityForEditOutput = new GetInternalAuditActivityForEditOutput
                {
                    InternalAuditActivity = new CreateOrEditInternalAuditActivityDto
                        {
                        InternalAuditPlanId = auditPlanid.Value
                          }
                };
               
            }

                         //  getInternalAuditPlanForEditOutput.InternalAuditPlan.EndTime = DateTime.Now;
                //getInternalAuditPlanForEditOutput.InternalAuditPlan.StartTime = DateTime.Now;
           
            var viewModel = new CreateOrEditInternalAuditActivityViewModel()
            {
                InternalAuditActivity = getInternalAuditActivityForEditOutput.InternalAuditActivity,
                Auditor = Auditor,
                AuditTeam = AuditTeam,
                MemberedPlanAuditor = MemberedAuditor,
                MemberedPlanAuditTeam = MemberedAuditTeam,
            };
           

            return PartialView("_GetAuditPlanActivityModel", viewModel);
        }




        public async Task<ActionResult> ViewInternalAuditActivity(int id)
        {
			var getInternalAuditActivityForViewDto = await _internalAuditActivitiesAppService.GetInternalAuditActivityForView(id);

            var model = new InternalAuditActivityViewModel()
            {
                InternalAuditActivity = getInternalAuditActivityForViewDto.InternalAuditActivity
            };

            return View(model);
        }


    }
}