using DevExpress.XtraReports.UI;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.RiskManagement;
using GRC.Web.Areas.App.Models.Risks;
using GRC.Web.Controllers;
using GRC.Web.Reports;
using GRC.Web.Session;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class SampleReportController : GRCControllerBase
    {
        private readonly IRisksAppService _risksAppService;
        private readonly IPerRequestSessionCache _sessionCache;

        public SampleReportController(IPerRequestSessionCache sessionCache,IRisksAppService risksAppService)
        {
            _risksAppService = risksAppService;
            _sessionCache = sessionCache;
        }
        public async Task<ActionResult> Index()
        {
            XtraReport myReport = new XtraReport();

            var data = new SampleReport();
            var Report = await _risksAppService.GetRiskReport(1);
            var model = new RiskViewModel()
            {
                Risks = Report.Risks,
                LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync(),
                ToolName = Report.ToolName
            };
            myReport.DataSource = model;
            return View(data);
        }
    }
}
