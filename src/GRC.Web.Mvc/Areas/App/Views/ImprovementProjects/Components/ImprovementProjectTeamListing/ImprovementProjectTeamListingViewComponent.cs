using Abp.Domain.Repositories;
using GRC.ObjectiveManagement;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.LookUps;

namespace GRC.Web.Areas.App.Views.ImprovementProjects.Components.ImprovementProjectTeamListing
{
    public class ImprovementProjectTeamListingViewComponent : GRCViewComponent
    {
        private readonly ITblTeamsAppService _tblTeamsAppService;

        public ImprovementProjectTeamListingViewComponent(ITblTeamsAppService tblTeamsAppService)
		{
            _tblTeamsAppService = tblTeamsAppService;
		
		}


		public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var getTblTeamForViewDto = await _tblTeamsAppService.GetTeamPic(id);

            ViewBag.Team = getTblTeamForViewDto;
            return View();
            

        }
    }
}
