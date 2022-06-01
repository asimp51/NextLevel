using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AnalyticsTwelves;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Analytics;
using GRC.Analytics.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
    public class AnalyticsTwelvesController : GRCControllerBase
    {
        private readonly IAnalyticsTwelvesAppService _analyticsTwelvesAppService;

        public AnalyticsTwelvesController(IAnalyticsTwelvesAppService analyticsTwelvesAppService)
        {
            _analyticsTwelvesAppService = analyticsTwelvesAppService;
        }

        public ActionResult Index()
        {
            var model = new AnalyticsTwelvesViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

		public ActionResult Setup()
		{
			var model = new AnalyticsTwelvesViewModel
			{
				FilterText = ""
			};

			return View(model);
		}

		[AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves_Create, AppPermissions.Pages_AnalyticsTwelves_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetAnalyticsTwelveForEditOutput getAnalyticsTwelveForEditOutput;

				if (id.HasValue){
					getAnalyticsTwelveForEditOutput = await _analyticsTwelvesAppService.GetAnalyticsTwelveForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAnalyticsTwelveForEditOutput = new GetAnalyticsTwelveForEditOutput{
						AnalyticsTwelve = new CreateOrEditAnalyticsTwelveDto()
					};
				getAnalyticsTwelveForEditOutput.AnalyticsTwelve.StartDate = DateTime.Now;
				getAnalyticsTwelveForEditOutput.AnalyticsTwelve.EndDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditAnalyticsTwelveViewModel()
				{
					AnalyticsTwelve = getAnalyticsTwelveForEditOutput.AnalyticsTwelve,
					UserName = getAnalyticsTwelveForEditOutput.UserName,
					OrganizationUnitDisplayName = getAnalyticsTwelveForEditOutput.OrganizationUnitDisplayName,
					HSESiteSiteName = getAnalyticsTwelveForEditOutput.HSESiteSiteName,
					AnalyticReportReportName = getAnalyticsTwelveForEditOutput.AnalyticReportReportName,
					AnalyticsTwelveUserList = await _analyticsTwelvesAppService.GetAllUserForTableDropdown(),
					AnalyticsTwelveOrganizationUnitList = await _analyticsTwelvesAppService.GetAllOrganizationUnitForTableDropdown(),
					AnalyticsTwelveHSESiteList = await _analyticsTwelvesAppService.GetAllHSESiteForTableDropdown(),
					AnalyticsTwelveAnalyticReportList = await _analyticsTwelvesAppService.GetAllAnalyticReportForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewAnalyticsTwelve(int id)
        {
			var getAnalyticsTwelveForViewDto = await _analyticsTwelvesAppService.GetAnalyticsTwelveForView(id);

            var model = new AnalyticsTwelveViewModel()
            {
                AnalyticsTwelve = getAnalyticsTwelveForViewDto.AnalyticsTwelve
                , UserName = getAnalyticsTwelveForViewDto.UserName 

                , OrganizationUnitDisplayName = getAnalyticsTwelveForViewDto.OrganizationUnitDisplayName 

                , HSESiteSiteName = getAnalyticsTwelveForViewDto.HSESiteSiteName 

                , AnalyticReportReportName = getAnalyticsTwelveForViewDto.AnalyticReportReportName 

            };

            return View(model);
        }
		public async Task<PartialViewResult> GetReportTemplate(int Id)
		{

            IEnumerable<dynamic> ReportData= await _analyticsTwelvesAppService.GetReportTemplate(Id);
            string html = string.Empty;
            if (ReportData != null)
            {

                var Report = JsonConvert.SerializeObject(ChartDataYTD(ReportData));
                ViewBag.Html = Report;

                //int i = 0;
                //html = "<table id='myTable' class='table m-0 table-sm table-striped  table-bordered  table-responsive-xl'>" +
                //            "<thead style='background-color: #cbc3c7f7'>" +
                //                "<tr>";
                //int j= 0;
                //foreach (var itm in Report)
                //{

                //    if (i != 0)
                //    {
                //        html += "</tr>";
                //    }
                //    if (i==0)
                //    {
                //        html += " <th>" + itm+ "</th> ";


                //    }
                //    else
                //    {
                //        html += "<tr>";
                //        html += "<td>"+ itm +"</td>";
                //    }
                //    i++;
                //}
            }

            html += "</table>";

            //}



            return PartialView("_ReportTemplate");
		}


        public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];
                int k = 0;

                foreach (var item in anonymousDictionary)
                {
                    //if (k != -1)
                    //{
                        array1[k] = item.Key;
                   // }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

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
                    //if (k != -1)
                    //{
                        array1[k] = item.Value;
                   // }

                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
        }


    }


   
}