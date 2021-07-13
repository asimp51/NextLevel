using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Lookups;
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


namespace GRC.Web.Areas.App.Views.Shared.Components.AppTeam
{
    public class AppTeamViewComponent : GRCViewComponent
    {
        private readonly ITblTeamMembersAppService _tblTeamMembersAppService;


        public AppTeamViewComponent(ITblTeamMembersAppService tblTeamMembersAppService)
        {
            _tblTeamMembersAppService = tblTeamMembersAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int TeamId)
        {
            var UserComment =await _tblTeamMembersAppService.GetAllTeam(TeamId);
           
            return View(UserComment);
        }
    }
}
