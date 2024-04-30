using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.MRM.Dtos;
using GRC.MRM;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using GRC.Web.Areas.App.Models.KeyResults;
using GRC.Auditing;
using GRC.Web.Areas.App.Models.Objectives;

namespace GRC.Web.Areas.App.Views.Objectives.Components.StrategicObjective
{
    public class StrategicObjectiveViewComponent : GRCViewComponent
    {
        private readonly IObjectivesAppService _objectivesAppService;



        public StrategicObjectiveViewComponent(IObjectivesAppService objectivesAppService)
        {
            _objectivesAppService = objectivesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? ObjectiveParentId, int? RId)
        {
            GetObjectiveForViewDto getObjectiveForViewDto;
            ViewBag.Rid = RId;
            if (ObjectiveParentId != null)
            {
                getObjectiveForViewDto = await _objectivesAppService.PerspectiveObjective(ObjectiveParentId);
                var model = new ObjectiveViewModel()
                {
                    Objectives = getObjectiveForViewDto.Objectives

                };
                return View(model);
            }
            else
            {
                var model = new ObjectiveViewModel()
                {
                    Objectives = new List<ObjectiveDto>(),

                };
                return View(model);
            }
           

            
        }
    }
}
