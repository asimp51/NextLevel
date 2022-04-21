using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.RiskManagement;
using GRC.Web.Areas.App.Models.RiskActivities;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.RiskActivity
{
    public class RiskActivityViewComponent : GRCViewComponent
    {
        private readonly IRiskActivitiesAppService _riskActivitiesAppService;


        public RiskActivityViewComponent(IRiskActivitiesAppService riskActivitiesAppService)
        {
            _riskActivitiesAppService = riskActivitiesAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int RiskId,bool IsView=false)
        {
            var getRiskActivityForViewDto = await _riskActivitiesAppService.GetRiskActivity(RiskId);
            var model = new RiskActivityViewModel()
            {
                RiskActivities = getRiskActivityForViewDto.RiskActivities
               
            };
            ViewBag.IsView= IsView;
            return View(model);
        }
    }
}
