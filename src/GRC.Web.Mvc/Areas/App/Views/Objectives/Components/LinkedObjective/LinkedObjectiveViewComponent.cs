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

namespace GRC.Web.Areas.App.Views.Objectives.Components.LinkedObjective
{
    public class LinkedObjectiveViewComponent : GRCViewComponent
    {
        private readonly IObjectivesAppService _objectivesAppService;



        public LinkedObjectiveViewComponent(IObjectivesAppService objectivesAppService)
        {
            _objectivesAppService = objectivesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int?[] ObjectiveId,bool IsList, bool IsSelected)
        {
            ViewBag.Html = string.Empty;
            ViewBag.IsList = false;
            ViewBag.IsSelected = false;

            if (IsList)
            {
                ViewBag.IsList = IsList;
                return View();
            }
            else if(IsSelected)
            {
                ViewBag.IsSelected = IsSelected;
                var getObjectiveForViewDto = await _objectivesAppService.LinkedObjective(ObjectiveId);
                var model = new ObjectiveViewModel()
                {
                    Objectives = getObjectiveForViewDto.Objectives

                };
                return View(model);
            }

            else
            {
                var getObjectiveForViewDto = await _objectivesAppService.GetObjective(ObjectiveId[0]);
                var model = new ObjectiveViewModel()
                {
                    Objectives = getObjectiveForViewDto.Objectives

                };
                return View(model);
            }


            
        }
    }
}
