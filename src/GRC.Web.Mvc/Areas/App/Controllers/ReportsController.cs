using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Reports;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Common;
using GRC.Common.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class ReportsController : GRCControllerBase
    {
        private readonly IReportsAppService _reportsAppService;

        public ReportsController(IReportsAppService reportsAppService)
        {
            _reportsAppService = reportsAppService;

        }

        public ActionResult Index()
        {
            var model = new ReportsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetReportForEditOutput getReportForEditOutput;

            if (id.HasValue)
            {
                getReportForEditOutput = await _reportsAppService.GetReportForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getReportForEditOutput = new GetReportForEditOutput
                {
                    Report = new CreateOrEditReportDto()
                };
            }

            var viewModel = new CreateOrEditReportViewModel()
            {
                Report = getReportForEditOutput.Report,
                UserName = getReportForEditOutput.UserName,
                ReportUserList = await _reportsAppService.GetAllUserForTableDropdown(),
            };

            return View(viewModel);
        }

        public async Task<ActionResult> ViewReport(int id)
        {
            var getReportForViewDto = await _reportsAppService.GetReportForView(id);

            var model = new ReportViewModel()
            {
                Report = getReportForViewDto.Report
                ,
                UserName = getReportForViewDto.UserName

            };

            return View(model);
        }

    }
}