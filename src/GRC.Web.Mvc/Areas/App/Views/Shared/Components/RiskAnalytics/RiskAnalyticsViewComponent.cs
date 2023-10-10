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
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.RiskAnalytics
{
    public class RiskAnalyticsViewComponent : GRCViewComponent
    {
        private readonly IRisksAppService _risksAppService;


        public RiskAnalyticsViewComponent(IRisksAppService risksAppService)
        {
            _risksAppService = risksAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int RiskId,bool IsMain=false)
        {
            ViewBag.IsMain = IsMain;

            if (IsMain)
            {
                IEnumerable<dynamic> ByRiskDepartmentCount = await _risksAppService.ByRiskDepartmentCount();

                if (ByRiskDepartmentCount.Count() != 0)
                {

                    ViewBag.ByRiskDepartmentCountField = JsonConvert.SerializeObject(ByRiskDepartmentCount.Select(c => c.DisplayName).ToArray());
                    ViewBag.ByRiskDepartmentCount = JsonConvert.SerializeObject(ByRiskDepartmentCount.Select(c => c.Series).ToArray());
                }
            }

            IEnumerable<dynamic> BaseRiskChartForReport = await _risksAppService.BaseRiskChartForReport(RiskId);

            if (BaseRiskChartForReport.Count() != 0)
            {

             //   ViewBag.BaseRiskChartForReport = JsonConvert.SerializeObject(ChartData(BaseRiskChartForReport));
                var data = JsonConvert.SerializeObject(ChartData(BaseRiskChartForReport));
                data = data.Replace("\"role: style\"", "{ role: 'style'}");
                ViewBag.BaseRiskChartForReport = data;
            }

            IEnumerable<dynamic> ResidualRiskChartForReport = await _risksAppService.ResidualeRiskChartForReport(RiskId);

            if (ResidualRiskChartForReport.Count() != 0)
            {

                //   ViewBag.BaseRiskChartForReport = JsonConvert.SerializeObject(ChartData(BaseRiskChartForReport));
                var data = JsonConvert.SerializeObject(ChartData(ResidualRiskChartForReport));
                data = data.Replace("\"role: style\"", "{ role: 'style'}");
                ViewBag.ResidualRiskChartForReport = data;
            }

            IEnumerable<dynamic> RiskTypeByBaseRiskReport = await _risksAppService.RiskTypeByBaseRiskReport(RiskId);

            if (RiskTypeByBaseRiskReport.Count() != 0)
            {

                ViewBag.RiskTypeByBaseRiskReport = JsonConvert.SerializeObject(ChartData(RiskTypeByBaseRiskReport));
            }

            return await Task.FromResult((IViewComponentResult)View());
        }

        public static object[] ChartData(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];
            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {
                    if(item.Key=="")
                    {
                        array1[k] = "role: style" ;
                    }
                    else
                    {
                        array1[k] = item.Key;

                    }
                 //   array1[k] = item.Key;

                    k++;

                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Value;

                    k++;

                }
                array[j] = (array1);
                j++;

            }



            return array;
        }

    }
}
