using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using DevExpress.Office.Utils;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;


namespace GRC.Web.Areas.App.Views.Shared.Components.RiskByRiskType
{
    public class RiskByRiskTypeViewComponent : GRCViewComponent
    {
        private readonly IRisksAppService _risksAppService;


        public RiskByRiskTypeViewComponent(IRisksAppService risksAppService)
        {
            _risksAppService = risksAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int RiskId, bool IsChart=false)
        {
            ViewBag.RiskTypeCount = null;
            ViewBag.IsChart = IsChart;

            IEnumerable<dynamic> RiskType = await _risksAppService.RiskByRiskTypeCount(RiskId);
            if (IsChart)
            {
                if (RiskType != null && RiskType.Count() != 0)
                {


                    ViewBag.ByRiskTypeCountField = JsonConvert.SerializeObject(RiskType.Select(c => c.Title).ToArray());
                    ViewBag.ByRiskTypeCount = JsonConvert.SerializeObject(RiskType.Select(c => c.Count).ToArray());

                }
            }
            else
            {
                ViewBag.RiskTypeCount = RiskType;

            }
            return await Task.FromResult((IViewComponentResult)View());

        }
    }
}
