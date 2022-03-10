using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.ByAudit
{
    public class ByAuditViewComponent : GRCViewComponent
    {

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
        public ByAuditViewComponent(IInternalAuditSchedulesAppService internalAuditSchedulesAppService)
        {
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId,bool IsList,int Type)
        {
            ViewBag.IsList = IsList;
            ViewBag.C = 0;
            ViewBag.N = 0;
            ViewData["PieChart"] = null;
            ViewBag.data = null;
            if (auditPlanId != 0)
            {
                var data = await _internalAuditSchedulesAppService.GetByAudit(auditPlanId);


                if (data.Count != 0 && data.Count == 2)
                {
                    ViewBag.C = data[0].Percentage;
                    ViewBag.N = data[1].Percentage;
                    ViewBag.data = JsonConvert.SerializeObject(data);//(SP.FirstOrDefault(), Formatting.Indented);


                }
            }
          

            return View();
        }
        public class Percentage 
        {
            public string Percent { get; set; }

        }
    }
  
}
