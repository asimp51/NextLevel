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
        public async Task<PartialViewResult> GetAuditPlanActivityModel(int? id, int? auditPlanid,bool? isFinished, int? aSId )
        {
            ViewBag.ActivityId = id;
            ViewBag.PlanId = auditPlanid;
            ViewBag.isFinished = isFinished;
            ViewBag.aSId = aSId;

            return PartialView("_GetAuditPlanActivityModel");
        }

        public async Task<ViewComponentResult> GetAuditPlanActivityVC(int? id, int? auditPlanid, bool? isFinished, int? aSId)
        {
            ViewBag.ActivityId = id;
            ViewBag.PlanId = auditPlanid;
            ViewBag.isFinished = isFinished;
            ViewBag.aSId = aSId;

            return ViewComponent("AddEditActivity", new { id=id, auditPlanid= auditPlanid, isFinished= isFinished, aSId= aSId });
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