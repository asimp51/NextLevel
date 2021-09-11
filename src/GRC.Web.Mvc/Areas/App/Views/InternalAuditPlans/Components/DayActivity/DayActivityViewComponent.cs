using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;

namespace GRC.Web.Areas.App.Views.Objectives.Components.DayActivity
{
    public class DayActivityViewComponent : GRCViewComponent
    {
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;


        public DayActivityViewComponent(IRepository<InternalAuditActivity> internalAuditActivityRepository)
        {
            _internalAuditActivityRepository = internalAuditActivityRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(DateTime Startdate, DateTime Enddate,int planId=0)
        {
            var viewModel = ObjectMapper.Map<List<InternalAuditActivityDto>>((from a in await _internalAuditActivityRepository.GetAllListAsync()
                                                                              where a.InternalAuditPlanId == planId
                                                                              select a).ToList());
            int diff = (Enddate.Date - Startdate.Date).Days;

            ViewBag.TotalActivities = diff + 1; ;


            return View(viewModel.ToList());
            

        }
    }
}
