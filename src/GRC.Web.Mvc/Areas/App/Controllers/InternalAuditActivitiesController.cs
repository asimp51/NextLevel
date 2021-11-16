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
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        public InternalAuditActivitiesController(IRepository<InternalAuditPlan> internalAuditPlanRepository, IRepository<InternalAuditActivity> internalAuditActivityRepository,IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository,IRepository<InternalAuditActivityAuditor> internalAuditActivityAuditorRepository,IRepository<User, long> userRepository,IInternalAuditActivitiesAppService internalAuditActivitiesAppService, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository)
        {
            _internalAuditActivitiesAppService = internalAuditActivitiesAppService;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _userRepository = userRepository;
            _internalAuditActivityAuditorRepository = internalAuditActivityAuditorRepository;
            _internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
            _internalAuditActivityRepository = internalAuditActivityRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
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

        public async Task<JsonResult> GetSendNotified(int auditPlanid)
        {
            var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync(auditPlanid);
            int diff = (internalAuditPlan.EndDate.Date - internalAuditPlan.StartDate.Date).Days;
            diff = diff + 1;
            var activities = (from a in await _internalAuditActivityRepository.GetAllListAsync()
                              where a.InternalAuditPlanId == auditPlanid && a.IsFinished==true
                              select a).ToList();
            //var group = activities.GroupBy(c => new { c.DayDate, c.IsFinished }).Select(group => new
            //{
            //    Date = group.Key.DayDate,
            //    IsFinish = group.Any(f=>f.IsFinished==true),
            //    Count = group.Count()
            //});
            bool IsCompleted = false;
            if (diff == activities.Count)
            {
                IsCompleted = true;
                //var internalAuditSchedule1 = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.InternalAuditScheduleId);
                //internalAuditSchedule1.Status = 3;

                //await _internalAuditScheduleRepository.InsertOrUpdateAsync(internalAuditSchedule1);
                //var auditor = (from ia in _internalAuditPlanAuditorRepository.GetAll()
                //               where ia.InternalAuditPlanId == input.InternalAuditPlanId
                //               select ia.AuditorId).ToList();
                //var auditteam = (from ia in _internalAuditPlanAuditTeamRepository.GetAll()
                //                 where ia.InternalAuditPlanId == input.InternalAuditPlanId
                //                 select ia.AuditTeamId).ToList();
                //foreach (var itm1 in auditor)
                //{
                //    var user = await UserManager.GetUserByIdAsync(itm1);
                //    //await _userEmailer.(
                //    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Hello", NotificationSeverity.Info);

                //}
                //foreach (var itm2 in auditteam)
                //{
                //    var user = await UserManager.GetUserByIdAsync(itm2);
                //    //await _userEmailer.(
                //    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Hello", NotificationSeverity.Info);

                //}
            }



            return Json(IsCompleted);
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