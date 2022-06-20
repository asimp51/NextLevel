using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AnalyticReports;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Analytics;
using GRC.Analytics.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AnalyticReports)]
    public class AnalyticReportsController : GRCControllerBase
    {
		private readonly IAnalyticReportsAppService _analyticReportsAppService;

		private readonly IAnayticsCategoriesAppService _anayticsCategoriesAppService;

		public AnalyticReportsController(IAnayticsCategoriesAppService anayticsCategoriesAppService, IAnalyticReportsAppService analyticReportsAppService)
		{
			_analyticReportsAppService = analyticReportsAppService;
			_anayticsCategoriesAppService = anayticsCategoriesAppService;
		}

		public ActionResult Index()
        {
            var model = new AnalyticReportsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_AnalyticReports_Create, AppPermissions.Pages_AnalyticReports_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetAnalyticReportForEditOutput getAnalyticReportForEditOutput;

				if (id.HasValue){
					getAnalyticReportForEditOutput = await _analyticReportsAppService.GetAnalyticReportForEdit(new EntityDto { Id = (int) id });
				getAnalyticReportForEditOutput.SelectedAnayticsCategory = await _analyticReportsAppService.GetAllCategory((int)id);

			}
			else {
					getAnalyticReportForEditOutput = new GetAnalyticReportForEditOutput{
						AnalyticReport = new CreateOrEditAnalyticReportDto(),

					};
				getAnalyticReportForEditOutput.AnalyticReport.From = DateTime.Now;
				getAnalyticReportForEditOutput.AnalyticReport.To = DateTime.Now;
				}

				var viewModel = new CreateOrEditAnalyticReportModalViewModel()
				{
					AnalyticReport = getAnalyticReportForEditOutput.AnalyticReport,
					UserName = getAnalyticReportForEditOutput.UserName,
					OrganizationUnitDisplayName = getAnalyticReportForEditOutput.OrganizationUnitDisplayName,
					AnalyticReportUserList = await _analyticReportsAppService.GetAllUserForTableDropdown(),
					AnalyticReportOrganizationUnitList = await _analyticReportsAppService.GetAllOrganizationUnitForTableDropdown(),
					AnayticsCategory = await _anayticsCategoriesAppService.GetAnayticsCategories(),
					SelectedAnayticsCategory= getAnalyticReportForEditOutput.SelectedAnayticsCategory

				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewAnalyticReportModal(int id)
        {
			var getAnalyticReportForViewDto = await _analyticReportsAppService.GetAnalyticReportForView(id);

            var model = new AnalyticReportViewModel()
            {
                AnalyticReport = getAnalyticReportForViewDto.AnalyticReport
                , UserName = getAnalyticReportForViewDto.UserName 

                , OrganizationUnitDisplayName = getAnalyticReportForViewDto.OrganizationUnitDisplayName 

            };

            return PartialView("_ViewAnalyticReportModal", model);
        }


    }
}