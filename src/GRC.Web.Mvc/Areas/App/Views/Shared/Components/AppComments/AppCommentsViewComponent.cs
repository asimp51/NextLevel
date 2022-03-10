using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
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


namespace GRC.Web.Areas.App.Views.Shared.Components.AppComments
{
    public class AppCommentsViewComponent : GRCViewComponent
    {
        private readonly IApplicationCommentsesAppService _applicationCommentsesAppService;


        public AppCommentsViewComponent(IApplicationCommentsesAppService applicationCommentsesAppService)
        {
          _applicationCommentsesAppService= applicationCommentsesAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId, int ModuleId,long? UserId,bool IsReviewed=false)
        {
            ViewBag.IsReviewed = false;
            if (ModuleId==6)
            {
                ViewBag.ModuleId = ModuleId;
                ViewBag.IsReviewed = IsReviewed;

            }
            var UserComment =await _applicationCommentsesAppService.GetAllComments(MasterRecordId, ModuleId);
            ViewBag.MasterRecordId = MasterRecordId;
            ViewBag.ModuleId = ModuleId;

            return View(UserComment);
        }
    }
}
