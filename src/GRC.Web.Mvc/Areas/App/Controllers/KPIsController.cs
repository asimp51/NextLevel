using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Extensions;
using Abp.Runtime.Session;
using Azure;
using Azure.AI.OpenAI;
using DevExpress.CodeParser;
using DevExpress.DashboardWeb;
using DevExpress.Office.Utils;
using DevExpress.XtraRichEdit.Import.Html;
using DevExpress.XtraRichEdit.Model;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using GRC.Authorization;
using GRC.Configuration;
using GRC.DashboardCustomization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using GRC.MOC.Dtos;
using GRC.MultiTenancy;
using GRC.Web.Areas.App.Models.FormBuilders;
using GRC.Web.Areas.App.Models.KPIs;
using GRC.Web.Controllers;
using GRC.Web.DashboardCustomization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NPOI.SS.Formula.Functions;
using OpenAI.Chat;
using OpenXmlPowerTools;
using Syncfusion.EJ2.Linq;
using Syncfusion.EJ2.PivotView;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Twilio.TwiML.Voice;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_KPIs)]
    public class KPIsController : CustomizableDashboardControllerBase
    {
        private readonly IKPIsAppService _kpIsAppService;
        private readonly TenantManager _tenantManager;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IHttpContextAccessor _contextAccessor;

        public KPIsController(IAppConfigurationAccessor configurationAccessor, IHttpContextAccessor contextAccessor, TenantManager tenantManager,IKPIsAppService kpIsAppService,DashboardViewConfiguration dashboardViewConfiguration, IDashboardCustomizationAppService dashboardCustomizationAppService)
            : base(dashboardViewConfiguration, dashboardCustomizationAppService)
        {
            _kpIsAppService = kpIsAppService;
            _tenantManager = tenantManager;
            _appConfiguration = configurationAccessor.Configuration;
            _contextAccessor = contextAccessor;

        }


        public ActionResult Index()
        {
            var model = new KPIsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
		public ActionResult Setup()
		{
			var model = new KPIsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}
		[AbpMvcAuthorize(AppPermissions.Pages_Administration_KPIs_Create, AppPermissions.Pages_Administration_KPIs_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            //CalculationEngine engine = new CalculationEngine();
            //ExpressionContext context = new ExpressionContext();
            //VariableCollection variables = context.Variables;

            //// Add some variables
            //variables.Add("x", 100);
            //variables.Add("y", 200);

            //// Add an expression to the calculation engine as "a"
            //engine.Add("a", "x * 2", context);

            //// Add an expression to the engine as "b"
            //engine.Add("b", "y + 100", context);

            //// Add an expression at "c" that uses the results of "a" and "b"
            //engine.Add("c", "a + b", context);

            //// Get the value of "c"
            //int result = engine.GetResult<int>("c");

            //// Update a variable on the "a" expression            
            //variables["x"] = 200;

            //// Recalculate it
            //engine.Recalculate("a");

            //// Get the updated result
            //result = engine.GetResult<int>("c");
            GetKPIForEditOutput getKPIForEditOutput;

            if (id.HasValue)
            {
                getKPIForEditOutput = await _kpIsAppService.GetKPIForEdit(new EntityDto { Id = (int)id });
				if (getKPIForEditOutput.KPI.WorkingDays != null)
				{
					getKPIForEditOutput.KPI.WorkingDaysList = getKPIForEditOutput.KPI.WorkingDays.Split(',').Select(int.Parse).ToArray();
				}
			}
			else
			{
				getKPIForEditOutput = new GetKPIForEditOutput
				{
                    KPI = new CreateOrEditKPIDto()
                };
            }

            var viewModel = new CreateOrEditKPIModalViewModel()
            {
                KPI = getKPIForEditOutput.KPI,
                OrganizationUnitDisplayName = getKPIForEditOutput.OrganizationUnitDisplayName,
                KPIOrganizationUnitList = await _kpIsAppService.GetAllOrganizationUnitForTableDropdown(),
				KPIlistUserList = await _kpIsAppService.UserListWithDepartment(),
                KPICategoryList = await _kpIsAppService.GetAllKPICategoryForTableDropdown(),
                KPIList= await _kpIsAppService.GetAllKPITableDropdown(),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "KPI");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }
        public async Task<PartialViewResult> ViewKPIModal(int id)
        {
            var getKPIForViewDto = await _kpIsAppService.GetKPIForView(id);

            var model = new KPIViewModel()
            {
                KPI = getKPIForViewDto.KPI
                ,
                OrganizationUnitDisplayName = getKPIForViewDto.OrganizationUnitDisplayName

            };

            return PartialView("_ViewKPIModal", model);
        }

        public async Task<PartialViewResult> GenerateKPIAIModal()
        {
          

            return PartialView("_GenerateKPIAIModal");

        }

        public async Task<JsonResult> GetKPIAIModal(string Kpi)
        {
            List<string> apiresult = new List<string>();
            List<string> data = new List<string>();

            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");

            ChatCompletion completion = chatClient.CompleteChat(

    new UserChatMessage(
    $@"Generate 10 {Kpi}-related KPIs in the following HTML format :
<div id=""panel-9"" class=""panel detail-card"">
                                    <div class=""panel-hdr"">
                                        <h2>
                                           [KPI Name]
                                        </h2>
                                        <div class=""panel-toolbar"">
                                            <div class=""custom-control d-flex custom-switch"">
                                                <input id=""eventlog-switch"" type=""checkbox"" class=""custom-control-input"" name=""kpi.IsSelected""  checked=""checked"">
                                                <label class=""custom-control-label fw-500"" for=""eventlog-switch""></label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class=""panel-container show"">
                                        <div class=""panel-content"">
                                            <div class=""panel-tag"">
[Description]                                            </div>
                                        </div>
                                        <!-- panel footer with utility classes -->
                                        <div class=""panel-content d-flex py-2 rounded-bottom border-faded border-left-0 border-right-0 border-bottom-0 text-muted"">
                                            
<h5 class=""m-0"">
                                                <span class=""badge1 border border-primary text-primary"">
                                                    [Frequency]
                                                </span>
                                            </h5>                                            
                                            
                                        </div>
                                    </div>
                                </div>

Replace the placeholders [KPI Name], [Frequency], and [Description] with actual {Kpi} KPI data. Number each KPI sequentially (1, 2, 3).also use incremental eventlog-switch so that every switch have its own id.Frequencies are following Daily,Weekly,Monthly,Quarterly,Yearly"
)
            );



            var result = completion.Content[0].Text;

         //   string cleanedContent = ExtractCleanKpiCards(result);


           
            return Json(result);

        }




        // C# Method to Extract Clean HTML
        public string ExtractCleanKpiCards(string aiResponse)
        {
            try
            {
                // 1. Extract content between ```html ``` markers if they exist
                int htmlStart = aiResponse.IndexOf("```html") + "```html".Length;
                int htmlEnd = aiResponse.IndexOf("```", htmlStart);

                string htmlContent = htmlStart > 0 && htmlEnd > htmlStart
                    ? aiResponse.Substring(htmlStart, htmlEnd - htmlStart).Trim()
                    : aiResponse;

                // 2. Use regex to match all complete KPI card divs
                var pattern = @"<div class=""d-grid m-0 mb-2 w-100 p-4 gap-1 rounded bg-light text-dark""[\s\S]*?<\/div>";
                var matches = Regex.Matches(htmlContent, pattern, RegexOptions.Singleline);

                // 3. Join all matches with newlines
                return string.Join("\n", matches.Cast<System.Text.RegularExpressions.Match>().Select(m => m.Value));
            }
            catch (Exception ex)
            {
                // Return error message for debugging
                return $"Error extracting KPI cards: {ex.Message}";
            }
        }





        public async Task<PartialViewResult> GetKpi(int id)
		{
			var getKPIForViewDto = await _kpIsAppService.GetKPIForView(id);

			var model = new KPIViewModel()
			{
                KPI = getKPIForViewDto.KPI,
                OrganizationUnitDisplayName = getKPIForViewDto.OrganizationUnitDisplayName,

            };

            return PartialView("_GetKpi", model);
		}

        public async Task<PartialViewResult> GetAllKPI(int? categoryId)
        {
            var getKPIForViewDto = await _kpIsAppService.GetAllKPI(categoryId);

            //var model = new KPIViewModel()
            //{
            //    KPI = getKPIForViewDto.KPI,
            //    OrganizationUnitDisplayName = getKPIForViewDto.OrganizationUnitDisplayName,
            //    KPIEntry = getKPIForViewDto.KPIEntry

            //};

            return PartialView("_GetKPIData", getKPIForViewDto);
        }

		public async Task<JsonResult> GetAllKPIData(int? Freq,string[] entryDates)
		{
			var getKPIForViewDto = await _kpIsAppService.GetAllKPIData(Freq, entryDates);

            var model = new KPIViewModel()
            {
				KPIList = getKPIForViewDto.KPIList,
				KPICategoryList = await _kpIsAppService.GetAllKPICategoryForTableDropdown(),
                FinancialYearMonth= getKPIForViewDto.FinancialYearMonth,
                StartDayOfWeek = getKPIForViewDto.StartDayOfWeek,
            };

            return Json(model);
		}
        //public async Task<List<DateTime>> GetDatesBetween(DateTime start, DateTime end, params DayOfWeek[] weekdays)
        //{
        //    bool allDays = weekdays == null || !weekdays.Any();

        //    var dates = Enumerable.Range(0, 1 + end.Subtract(start).Days)
        //                          .Select(offset => start.AddDays(offset))
        //                          .Where(d => allDays || weekdays.Contains(d.DayOfWeek))
        //                          .ToList();
        //    return dates;
        //}

        //private static List<Tuple<DateTime, DateTime>> GetQuarterDates(DateTime startDate, DateTime endDate)
        //{
        //    List<Tuple<DateTime, DateTime>> quarterDates = new List<Tuple<DateTime, DateTime>>();

        //    quarterDates = Enumerable.Range(0, (endDate - startDate).Days)
        //        .Where(x => startDate.AddMonths(x).Date == new DateTime(startDate.AddMonths(x).Year, (((startDate.AddMonths(x).Month - 1) / 3 + 1) - 1) * 3 + 1, 1))
        //        .Select(x => new Tuple<DateTime, DateTime>(startDate.AddMonths(x), startDate.AddMonths(x + 3).AddDays(-1)))
        //        .Where(x => x.Item2 <= endDate).ToList();

        //    return quarterDates;
        //}

        public static List<DateTime> GetWeekdayInRange( DateTime from, DateTime to, DayOfWeek day)
        {
            const int daysInWeek = 7;
            var result = new List<DateTime>();
            //var daysToAdd = ((int)day - (int)from.DayOfWeek + daysInWeek) % daysInWeek;
            var daysToAdd = (daysInWeek - (int)day + (int)from.DayOfWeek) % daysInWeek;

            from = from.AddDays(-daysToAdd);
           // result.Add(from);
            do
            {
                from = from.AddDays(daysInWeek);
                result.Add(from);
               // daysToAdd = daysInWeek;
            } while (from < to);

            return result;
        }

        public static Tuple<List<DateTime>, List<object>,List<object>>  GetWeekdayInRangeWithData(DateTime from, DateTime to, DayOfWeek day,IEnumerable<KPIEntryDto> data)
        {
            const int daysInWeek = 7;
            var result = new List<DateTime>();
            var dataSum = new List<object>();
            var TargetSum = new List<object>();
            //var daysToAdd = ((int)day - (int)from.DayOfWeek + daysInWeek) % daysInWeek;
            var daysToAdd = (daysInWeek - (int)day + (int)from.DayOfWeek) % daysInWeek;
            from = from.AddDays(-daysToAdd);
            //result.Add(from);
            do
            {
                dataSum.Add(data.Where(c => c.EntryDate >= from & c.EntryDate < from.AddDays(-daysToAdd).AddDays(daysInWeek)).Select(c => c.DataValue).Sum());
                TargetSum.Add(data.Where(c => c.EntryDate >= from & c.EntryDate < from.AddDays(-daysToAdd).AddDays(daysInWeek)).Select(c => c.TargetValue).Sum());
                from = from.AddDays(daysInWeek);
                result.Add(from);
                // daysToAdd = daysInWeek;
            } while (from <= to);

            return   Tuple.Create(result, dataSum,TargetSum);
        }

        public static List<int> GetMonthsBetween(DateTime from, DateTime to)
        {
            if (from >= to) return GetMonthsBetween(to, from);
            var monthDiff = ((to.Year * 12) + to.Month) - ((from.Year * 12) + from.Month) + 1;
            //Math.Abs((to.Year * 12 + (to.Month - 1)) - (from.Year * 12 + (from.Month - 1)));

            if (from.AddMonths(monthDiff) >=to || to.Day < from.Day)
            {
                monthDiff -= 1;
            }
            List<int> results = new List<int>();
            for (int i = monthDiff; i >= 0; i--)
            {
                results.Add(to.AddMonths(-i).Month);
            }

            return results;
        }

        public static Tuple<List<DateTime>, List<object>, List<object>> GetMonthsBetweenData(DateTime from, DateTime to, IEnumerable<KPIEntryDto> data)
        {
            if (from >= to) return GetMonthsBetweenData(to, from, data);
            var monthDiff = ((to.Year * 12) + to.Month) - ((from.Year * 12) + from.Month) + 1;
            //Math.Abs((to.Year * 12 + (to.Month - 1)) - (from.Year * 12 + (from.Month - 1)));

            if (from.AddMonths(monthDiff) >= to || to.Day < from.Day)
            {
                monthDiff -= 1;
            }
            List<DateTime> results = new List<DateTime>();
            var dataSum = new List<object>();
            var TargetSum = new List<object>();
            for (int i = monthDiff; i >= 0; i--)
            {
                results.Add(to.AddMonths(-i));
                dataSum.Add(data.Where(c => c.EntryDate.Month == to.AddMonths(-i).Month).Select(c => c.DataValue).Sum());
                TargetSum.Add(data.Where(c => c.EntryDate.Month == to.AddMonths(-i).Month).Select(c => c.TargetValue).Sum());
            }

            return Tuple.Create(results, dataSum, TargetSum);
        }

        //public static List<Tuple<DateTime, DateTime>> GetQuarterDates(DateTime startDate, DateTime endDate)
        //{
        //    List<Tuple<DateTime, DateTime>> quarterDates = new List<Tuple<DateTime, DateTime>>();

        //    quarterDates = Enumerable.Range(0, (endDate - startDate).Days)
        //        .Where(x => startDate.AddMonths(x).Date == new DateTime(startDate.AddMonths(x).Year, (((4 - 1) / 3 + 1) - 1) * 3 + 1, 1))
        //        .Select(x => new Tuple<DateTime, DateTime>(startDate.AddMonths(x), startDate.AddMonths(x + 3).AddDays(-1)))
        //        .Where(x => x.Item2 <= endDate).ToList();

        //    return quarterDates;
        //}

        //public static List<DateTime> GetAllQuarters(DateTime current, DateTime past, int? Month)
        //{
        //    var curQ = (int)Math.Ceiling((decimal)Month / 3.0M);
        //    var lastQEndDate = new DateTime(current.Year, curQ * 3, 1).AddMonths(-2).AddDays(-1);
        //    var result = new List<DateTime>();

        //    do
        //    {
        //        result.Add(lastQEndDate);
        //        lastQEndDate = lastQEndDate.AddMonths(-3);
        //    } while (lastQEndDate > past);
        //    return result;

        //}


        //public IEnumerable<DateTime> GetAllQuarters(DateTime current, DateTime past)
        //{
        //    var curQ = (int)Math.Ceiling(current.Month / 3.0M);
        //    var lastQEndDate = new DateTime(current.Year, curQ * 3, 1).AddMonths(-2).AddDays(-1);

        //    do
        //    {
        //        yield return lastQEndDate;
        //        lastQEndDate = lastQEndDate.AddMonths(-3);
        //    } while (lastQEndDate > past);
        //}


        public List<DateTime> GetStartOfFinancialQtr(DateTime dtGiven, int startMonth)
        {
            DateTime dtQuarter = new DateTime(dtGiven.Year, startMonth, 1);
            List<DateTime> results = new List<DateTime>();

            // Start Q is less than the given date
            if (startMonth > dtGiven.Month)
            {
                while (dtQuarter > dtGiven)
                {
                    dtQuarter = dtQuarter.AddMonths(-3);
                    results.Add(dtQuarter);
                }
            }
            // Start Q is larger than the given date
            else
            {
                while (dtQuarter.Month + 3 <= dtGiven.Month)
                {
                    dtQuarter = dtQuarter.AddMonths(3);
                    results.Add(dtQuarter);

                }
            }

            return results;
        }

        public static Tuple<List<DateTime>, List<object>, List<object>> GetStartOfFinancialQtrData(DateTime dtGiven, int startMonth, IEnumerable<KPIEntryDto> data)
        {
            DateTime dtQuarter = new DateTime(dtGiven.Year, startMonth, 1);
            List<DateTime> results = new List<DateTime>();
            var dataSum = new List<object>();
            var TargetSum = new List<object>();
            // Start Q is less than the given date
            if (startMonth > dtGiven.Month)
            {
                while (dtQuarter > dtGiven)
                {
                    dtQuarter = dtQuarter.AddMonths(-3);
                    var end = dtQuarter.AddMonths(3).AddDays(-1); //GetEndDateOfQuarter(year, quarter);

                    results.Add(dtQuarter);
                    dataSum.Add(data.Where(c => c.EntryDate>= dtQuarter && c.EntryDate <=end).Select(c => c.DataValue).Sum());
                    TargetSum.Add(data.Where(c => c.EntryDate >= dtQuarter && c.EntryDate <= end).Select(c => c.TargetValue).Sum());
                }
            }
            
            // Start Q is larger than the given date
            else
            {
                while (dtQuarter.Month + 3 <= dtGiven.Month)
                {
                    dtQuarter = dtQuarter.AddMonths(3);
                    var end = dtQuarter.AddMonths(3).AddDays(-1); //GetEndDateOfQuarter(year, quarter);

                    results.Add(dtQuarter);
                    dataSum.Add(data.Where(c => c.EntryDate >= dtQuarter && c.EntryDate <= end).Select(c => c.DataValue).Sum());
                    TargetSum.Add(data.Where(c => c.EntryDate >= dtQuarter && c.EntryDate <= end).Select(c => c.TargetValue).Sum());
                }
            }
            
            return Tuple.Create(results, dataSum, TargetSum);
        }


        public List<DateTime> GetAllYears(DateTime current, DateTime past)
        {
            DateTime tmp = current;
            List<DateTime> results = new List<DateTime>();
            results.Add(tmp);

            while (tmp.Year < past.Year)
            {
              //  years++;
                results.Add(tmp.AddYears(1));
            }

            return results;
        }

        public Tuple<List<DateTime>, List<object>, List<object>> GetAllYearsData(DateTime current, DateTime past, IEnumerable<KPIEntryDto> data)
        {
            DateTime tmp = current;
            List<DateTime> results = new List<DateTime>();
            var dataSum = new List<object>();
            var TargetSum = new List<object>();
            results.Add(tmp);
            dataSum.Add(data.Where(c => c.EntryDate.Year == tmp.Year).Select(c => c.DataValue).Sum());
            TargetSum.Add(data.Where(c => c.EntryDate.Year == tmp.Year).Select(c => c.TargetValue).Sum());

            while (tmp.Year < past.Year)
            {
                //  years++;
                results.Add(tmp.AddYears(1));
                dataSum.Add(data.Where(c => c.EntryDate.Year == tmp.Year).Select(c => c.DataValue).Sum());
                TargetSum.Add(data.Where(c => c.EntryDate.Year == tmp.Year).Select(c => c.TargetValue).Sum());
            }

            return Tuple.Create(results, dataSum, TargetSum);
        }


        public async Task<ActionResult> GetChartData(List<int?> FKid, int? SKid, string FDate, string SDate, string ChartType, int? Frequency, string ByUsers)
        {
            GetKPIForViewDto getKPIForEditOutput;
            GetKPIForViewDto getKPIForEditOutput1;
            IEnumerable<string> dateA = null;
            IEnumerable<string> dateB = null;
            List<DateTime> date = null;
            List<DateTime> date1 = null;

            dateA = FDate.Split('-').Select(c => c.Trim());
            date = dateA.Select(date => DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture)).ToList();
            
            if(SDate!=null)
            {
                dateB = SDate.Split('-').Select(c => c.Trim());
                date1 = dateB.Select(date => DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture)).ToList();

            }
            //   var dateB = SDate.Split('-').Select(c => c.Trim());
            //   List<DateTime> date1 = dateB.Select(date => DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture)).ToList();

            List<DateTime> Wdates = null;
            List<int> Mdates = null;
            Tuple<List<DateTime>, List<object>, List<object>> WdatesData = null;
            IEnumerable<DateTime> Qdates = null;
            IEnumerable<KPIEntryDto> data = null;
            IEnumerable<KPIEntryDto> data1 = null;

            List<DateTime> Ydates = null;
            bool IsTarget = false;
            bool IsTarget1 = false;
            Tuple<List<DateTime>,List<object>,List<object>> WdatesData1 = null;
            bool IsAverage = false;
            var tenant = await _tenantManager.FindByIdAsync(AbpSession.GetTenantId());
            var series = new List<Serie1>();
            //     var Qudates = GetQuarterDates(date[0], date[1]);
            //   var quarter = decimal.ToInt16(Math.Ceiling((decimal)tenant.FinancialYearMonth / 3.0m));
            //  var lastQEndDate = new DateTime(DateTime.Now.Year, (int)tenant.FinancialYearMonth * 3, 1).AddMonths(-2).AddDays(-1);
            getKPIForEditOutput = await _kpIsAppService.GetKPIForChart(FKid[0].Value);

            // var Qdate = new DateTime(DateTime.Now.Year,(int)tenant.FinancialYearMonth, 1);
            if (ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats" || ChartType == "2" || ChartType == "Widgets_KPI_LineStats" || ChartType == "Widgets_KPI_AreaStats" || ChartType == "Widgets_KPI_BarStats")
            { 
            if (SKid != null)
            {
                getKPIForEditOutput1 = await _kpIsAppService.GetKPIForChart(SKid.Value);
                int max = Math.Max((int)Frequency, Math.Max((int)getKPIForEditOutput.KPI.Frequency, (int)getKPIForEditOutput1.KPI.Frequency));
                if (max == 1)
                {
                    var dates = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
                    .Select(i => date[0].AddDays(i))
                    .ToList();

                    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates.Contains(c.EntryDate));
                        if(SDate!=null)
                        {
                            var dates1 = Enumerable.Range(0, 1 + date1[1].Subtract(date1[0]).Days)
                   .Select(i => date1[0].AddDays(i))
                   .ToList();
                            data1 = getKPIForEditOutput1.KPI.KPIEntries.Where(c => dates1.Contains(c.EntryDate));

                        }
                        else
                        {
                            data1 = getKPIForEditOutput1.KPI.KPIEntries.Where(c => dates.Contains(c.EntryDate));

                        }

                        var serie = new Serie1();
                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    var serie2 = new Serie1();
                    serie2.Name = getKPIForEditOutput1.KPI.KPIName;
                    serie2.Data = data1.Select(c => (object)c.DataValue).ToList();
                    serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);
                    series.Add(serie2);

                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        var serie1 = new Serie1();
                        serie1.Name = "Target";
                        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                        serie1.Type = "line";
                        series.Add(serie1);
                        IsTarget = true;
                    }
                    if (getKPIForEditOutput1.KPI.TargetValue != null)
                    {
                        var serie3 = new Serie1();
                        serie3.Name = "Target";
                        serie3.Data = data1.Select(c => (object)c.TargetValue).ToList();
                        serie3.Type = "line";
                        series.Add(serie3);
                        IsTarget1 = true;
                    }


                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        IsTarget1 = IsTarget1,
                        ChartType = ChartType,
                        Categories = data.OrderBy(c => c.EntryDate).Select(c => c.EntryDate.ToString("dd MMM yyyy")).ToList()
                    };
                    return Json(model);
                }
                else if (max == 2)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    WdatesData = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);
                   if(SDate!=null)
                        {
                             WdatesData1 = GetWeekdayInRangeWithData(date1[0], date1[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput1.KPI.KPIEntries);

                        }
                        else
                        {
                             WdatesData1 = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput1.KPI.KPIEntries);

                        }
                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);

                    serie2.Name = getKPIForEditOutput1.KPI.KPIName;
                    serie2.Data = WdatesData1.Item2.ToList();
                    serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");
                    series.Add(serie2);

                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        var serie1 = new Serie1();
                        serie1.Name = "Target";
                        serie1.Data = WdatesData.Item3.ToList();
                        serie1.Type = "line";
                        series.Add(serie1);
                        IsTarget = true;
                    }
                    if (getKPIForEditOutput1.KPI.TargetValue != null)
                    {
                        var serie3 = new Serie1();
                        serie3.Name = "Target";
                        serie3.Data = WdatesData1.Item3.ToList();
                        serie3.Type = "line";
                        series.Add(serie3);
                        IsTarget1 = true;
                    }
                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        IsTarget1 = IsTarget1,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("dd MMM yyyy")).ToList()

                    };

                    return Json(model);

                }
                else if (max == 3)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();
                    WdatesData = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);
                  if(SDate!=null)
                        {
                             WdatesData1 = GetMonthsBetweenData(date1[0], date1[1], getKPIForEditOutput1.KPI.KPIEntries);

                        }
                        else
                        {
                             WdatesData1 = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput1.KPI.KPIEntries);

                        }

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);

                    serie2.Name = getKPIForEditOutput1.KPI.KPIName;
                    serie2.Data = WdatesData1.Item2.ToList();
                    serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie2);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        var serie1 = new Serie1();
                        serie1.Name = "Target";
                        serie1.Data = WdatesData.Item3.ToList();
                        serie1.Type = "line";
                        series.Add(serie1);
                        IsTarget = true;
                    }
                    if (getKPIForEditOutput1.KPI.TargetValue != null)
                    {
                        var serie3 = new Serie1();
                        serie3.Name = "Target";
                        serie3.Data = WdatesData1.Item3.ToList();
                        serie3.Type = "line";
                        series.Add(serie3);
                        IsTarget1 = true;
                    }

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        IsTarget1 = IsTarget1,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()
                    };

                    return Json(model);

                }
                else if (max == 4)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();
                    WdatesData = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);
                  if(SDate!=null)
                        {
                             WdatesData1 = GetStartOfFinancialQtrData(date1[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput1.KPI.KPIEntries);

                        }
                        else
                        {
                             WdatesData1 = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput1.KPI.KPIEntries);

                        }

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);

                    serie2.Name = getKPIForEditOutput1.KPI.KPIName;
                    serie2.Data = WdatesData1.Item2.ToList();
                    serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie2);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        var serie1 = new Serie1();
                        serie1.Name = "Target";
                        serie1.Data = WdatesData.Item3.ToList();
                        serie1.Type = "line";
                        series.Add(serie1);
                        IsTarget = true;
                    }
                    if (getKPIForEditOutput1.KPI.TargetValue != null)
                    {
                        var serie3 = new Serie1();
                        serie3.Name = "Target";
                        serie3.Data = WdatesData1.Item3.ToList();
                        serie3.Type = "line";
                        series.Add(serie3);
                        IsTarget1 = true;
                    }


                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        IsTarget1 = IsTarget1,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()

                    };

                    return Json(model);

                }
                else
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();
                    WdatesData = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);
                  if(SDate!=null)
                        {
                             WdatesData1 = GetAllYearsData(date1[0], date1[1], getKPIForEditOutput1.KPI.KPIEntries);

                        }
                        else
                        {
                             WdatesData1 = GetAllYearsData(date[0], date[1], getKPIForEditOutput1.KPI.KPIEntries);

                        }

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);

                    serie2.Name = getKPIForEditOutput1.KPI.KPIName;
                    serie2.Data = WdatesData1.Item2.ToList();
                    serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie2);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        var serie1 = new Serie1();
                        serie1.Name = "Target";
                        serie1.Data = WdatesData.Item3.ToList();
                        serie1.Type = "line";
                        series.Add(serie1);
                        IsTarget = true;
                    }

                    if (getKPIForEditOutput1.KPI.TargetValue != null)
                    {
                        var serie3 = new Serie1();
                        serie3.Name = "Target";
                        serie3.Data = WdatesData1.Item3.ToList();
                        serie3.Type = "line";
                        series.Add(serie3);
                        IsTarget1 = true;
                    }

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        IsTarget1 = IsTarget1,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("yyyy")).ToList()
                    };

                    return Json(model);
                }
            }
            else
            {

                    if (getKPIForEditOutput.KPI.Frequency == 1 && (getKPIForEditOutput.KPI.Frequency == Frequency))
                {
                    var dates = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
                     .Select(i => date[0].AddDays(i))
                     .ToList();

                    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates.Contains(c.EntryDate));

                    var serie = new Serie1();
                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }

                        if (SDate != null)
                        {
                            var dates1 = Enumerable.Range(0, 1 + date1[1].Subtract(date1[0]).Days)
                   .Select(i => date1[0].AddDays(i))
                   .ToList();
                            data1 = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates1.Contains(c.EntryDate));
                            var serie2 = new Serie1();
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = data1.Select(c => (object)c.DataValue).ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                            series.Add(serie2);
                            if (getKPIForEditOutput.KPI.TargetValue != null)
                            {
                                var serie3 = new Serie1();
                                serie3.Name = "Target";
                                serie3.Data = data1.Select(c => (object)c.TargetValue).ToList();
                                serie3.Type = "line";
                                series.Add(serie3);
                                IsTarget1 = true;
                            }

                        }


                        var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = data.OrderBy(c => c.EntryDate).Select(c => c.EntryDate.ToString("dd MMM yyyy")).ToList()
                    };
                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency <= 2 && Frequency <= 2)
                {
                    var serie = new Serie1();
                        var serie2 = new Serie1();

                        if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2)
                    {
                        WdatesData = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }

                            if (SDate != null)
                            {
                                WdatesData1 = GetWeekdayInRangeWithData(date1[0], date1[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);
                                serie2.Name = getKPIForEditOutput.KPI.KPIName;
                                serie2.Data = WdatesData1.Item2.ToList();
                                serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");
                                series.Add(serie2);
                                if (getKPIForEditOutput.KPI.TargetValue != null)
                                {
                                    var serie3 = new Serie1();
                                    serie3.Name = "Target";
                                    serie3.Data = WdatesData1.Item3.ToList();
                                    serie3.Type = "line";
                                    series.Add(serie3);
                                    IsTarget1 = true;
                                }

                            }
                        }
                         
                 


                        var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("dd MMM yyyy")).ToList()

                    };

                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency <= 3 && Frequency <= 3)
                {
                    var serie = new Serie1();
                        var serie2 = new Serie1();

                        if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3)
                    {
                        WdatesData = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                            if (SDate != null)
                            {
                                WdatesData1 = GetMonthsBetweenData(date1[0], date1[1], getKPIForEditOutput.KPI.KPIEntries);
                                serie2.Name = getKPIForEditOutput.KPI.KPIName;
                                serie2.Data = WdatesData1.Item2.ToList();
                                serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                                series.Add(serie2);
                                if (getKPIForEditOutput.KPI.TargetValue != null)
                                {
                                    var serie3 = new Serie1();
                                    serie3.Name = "Target";
                                    serie3.Data = WdatesData1.Item3.ToList();
                                    serie3.Type = "line";
                                    series.Add(serie3);
                                    IsTarget1 = true;
                                }
                            }
                          //    Mdates = GetMonthsBetween(date[0], date[1]);

                        }
                        //else
                        //{

                        //    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => Mdates.Contains(c.EntryDate.Month));

                        //    serie.Name = getKPIForEditOutput.KPI.KPIName;
                        //    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                        //    serie.Type = (ChartType == 1 ? "column" : ChartType == 2 ? "line" : ChartType == 3 ? "area" : "bar");

                        //    series.Add(serie);
                        //    if (getKPIForEditOutput.KPI.TargetValue != null)
                        //    {
                        //        var serie1 = new Serie1();
                        //        serie1.Name = "Target";
                        //        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                        //        serie1.Type = "line";
                        //        series.Add(serie1);
                        //        IsTarget = true;
                        //    }
                        //}

                        var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()
                    };

                    return Json(model);

                }
                else if (getKPIForEditOutput.KPI.Frequency <= 4 && Frequency <= 4)
                {
                    var serie = new Serie1();
                        var serie2 = new Serie1();

                        if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3 || getKPIForEditOutput.KPI.Frequency == 4)
                    {
                        WdatesData = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                            if (SDate != null)
                            {
                                WdatesData1 = GetStartOfFinancialQtrData(date1[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);
                                serie2.Name = getKPIForEditOutput.KPI.KPIName;
                                serie2.Data = WdatesData1.Item2.ToList();
                                serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                                series.Add(serie2);
                                if (getKPIForEditOutput.KPI.TargetValue != null)
                                {
                                    var serie3 = new Serie1();
                                    serie3.Name = "Target";
                                    serie3.Data = WdatesData1.Item3.ToList();
                                    serie3.Type = "line";
                                    series.Add(serie3);
                                    IsTarget1 = true;
                                }
                            }
                         
                        }
                    //else
                    //    {
                    //    Qdates = GetStartOfFinancialQtr(date[0], (int)tenant.FinancialYearMonth);
                    //    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => Qdates.Contains(c.EntryDate));

                    //    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    //    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    //    serie.Type = (ChartType == 1 ? "column" : ChartType == 2 ? "line" : ChartType == 3 ? "area" : "bar");

                    //    series.Add(serie);
                    //    if (getKPIForEditOutput.KPI.TargetValue != null)
                    //    {
                    //        var serie1 = new Serie1();
                    //        serie1.Name = "Target";
                    //        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                    //        serie1.Type = "line";
                    //        series.Add(serie1);
                    //        IsTarget = true;
                    //    }
                    //}

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()

                    };

                    return Json(model);

                }
                else if (getKPIForEditOutput.KPI.Frequency <= 5 && Frequency <= 5)
                {
                    var serie = new Serie1();
                        var serie2 = new Serie1();

                        if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3 || getKPIForEditOutput.KPI.Frequency == 4 || getKPIForEditOutput.KPI.Frequency == 5)
                    {
                        WdatesData = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                            if (SDate != null)
                            {
                                WdatesData1 = GetAllYearsData(date1[0], date1[1], getKPIForEditOutput.KPI.KPIEntries);
                                serie2.Name = getKPIForEditOutput.KPI.KPIName;
                                serie2.Data = WdatesData1.Item2.ToList();
                                serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                                series.Add(serie2);
                                if (getKPIForEditOutput.KPI.TargetValue != null)
                                {
                                    var serie3 = new Serie1();
                                    serie3.Name = "Target";
                                    serie3.Data = WdatesData1.Item3.ToList();
                                    serie3.Type = "line";
                                    series.Add(serie3);
                                    IsTarget1 = true;
                                }
                            }

                        }
                    //else
                    //{
                    //    Ydates = GetAllYears(date[0], date[1]);
                    //    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => Ydates.Contains(c.EntryDate));

                    //    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    //    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    //    serie.Type = (ChartType == 1 ? "column" : ChartType == 2 ? "line" : ChartType == 3 ? "area" : "bar");

                    //    series.Add(serie);

                    //    if (getKPIForEditOutput.KPI.TargetValue != null)
                    //    {
                    //        var serie1 = new Serie1();
                    //        serie1.Name = "Target";
                    //        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                    //        serie1.Type = "line";
                    //        series.Add(serie1);
                    //        IsTarget = true;
                    //    }
                    //}
                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("yyyy")).ToList()
                    };

                    return Json(model);

                }
                else
                {
                    return Json(null);
                }
            }
        }
            else if(ChartType == "Widgets_KPI_SingleKPIStats")
            {
                var serie = new Serie1();
                var serie1 = new Serie1();
                var serie2 = new Serie1();
                var serie3 = new Serie1();

                var model = new KPIChartViewModel();

                if (getKPIForEditOutput.KPI.Frequency==1)
                {
                    var dates = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
                   .Select(i => date[0].AddDays(i))
                   .ToList();

                    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates.Contains(c.EntryDate));
                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    serie.ActualSum = data.Select(c => (decimal)c.DataValue).Sum();
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        serie.TargetSum = data.Select(c => (decimal)c.TargetValue).Sum();
                        serie.Data1 = data.Select(c => (object)c.TargetValue).ToList();
                    }
                    series.Add(serie);
                    if (SDate != null)
                    {
                        var dates1 = Enumerable.Range(0, 1 + date1[1].Subtract(date1[0]).Days)
                  .Select(i => date1[0].AddDays(i)).ToList();

                        data1 = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates1.Contains(c.EntryDate));
                        serie2.Name = getKPIForEditOutput.KPI.KPIName;
                        serie2.Data = data1.Select(c => (object)c.DataValue).ToList();
                        serie2.ActualSum = data1.Select(c => (decimal)c.DataValue).Sum();
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            serie2.TargetSum = data.Select(c => (decimal)c.TargetValue).Sum();
                            serie2.Data1 = data1.Select(c => (object)c.TargetValue).ToList();

                        }
                        series.Add(serie2);

                    }

                    model.Name = getKPIForEditOutput.KPI.KPIName;
                    model.FirstDate = date;
                    model.SecondDate = date1;
                    model.Series = series;
                    model.IsTarget = IsTarget;
                    model.ChartType = ChartType;

                }
                else if (getKPIForEditOutput.KPI.Frequency == 2)
                {
                    WdatesData = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);


                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.ActualSum =WdatesData.Item2.Sum(c=>(decimal)c);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                        serie.Data1 = WdatesData.Item3.ToList();

                    }
                    series.Add(serie);
                    if (SDate != null)
                    {
                         WdatesData1 = GetWeekdayInRangeWithData(date1[0], date1[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);

                        serie2.Name = getKPIForEditOutput.KPI.KPIName;
                        serie2.Data = WdatesData1.Item2.ToList();
                        serie2.ActualSum = WdatesData1.Item2.Sum(c => (decimal)c);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            serie2.TargetSum = WdatesData1.Item3.Sum(c => (decimal)c);
                            serie2.Data1 = WdatesData1.Item3.ToList();

                        }
                        series.Add(serie2);

                    }

                    model.Name = getKPIForEditOutput.KPI.KPIName;
                    model.FirstDate = date;
                    model.SecondDate = date1;
                    model.Series = series;
                    model.IsTarget = IsTarget;
                    model.ChartType = ChartType;

                }
                else if (getKPIForEditOutput.KPI.Frequency == 3)
                {
                    WdatesData = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);


                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.ActualSum = WdatesData.Item2.Sum(c => (decimal)c);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                        serie.Data1 = WdatesData.Item3.ToList();

                    }
                    series.Add(serie);
                    if (SDate != null)
                    {
                        WdatesData1 = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie2.Name = getKPIForEditOutput.KPI.KPIName;
                        serie2.Data = WdatesData1.Item2.ToList();
                        serie2.ActualSum = WdatesData1.Item2.Sum(c => (decimal)c);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            serie2.TargetSum = WdatesData1.Item3.Sum(c => (decimal)c);
                            serie2.Data1 = WdatesData1.Item3.ToList();

                        }
                        series.Add(serie2);

                    }

                    model.Name = getKPIForEditOutput.KPI.KPIName;
                    model.FirstDate = date;
                    model.SecondDate = date1;
                    model.Series = series;
                    model.IsTarget = IsTarget;
                    model.ChartType = ChartType;
                }
                else if (getKPIForEditOutput.KPI.Frequency == 4)
                {
                    WdatesData = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);


                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.ActualSum = WdatesData.Item2.Sum(c => (decimal)c);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                        serie.Data1 = WdatesData.Item3.ToList();

                    }
                    series.Add(serie);
                    if (SDate != null)
                    {
                        WdatesData1 = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);

                        serie2.Name = getKPIForEditOutput.KPI.KPIName;
                        serie2.Data = WdatesData1.Item2.ToList();
                        serie2.ActualSum = WdatesData1.Item2.Sum(c => (decimal)c);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            serie2.TargetSum = WdatesData1.Item3.Sum(c => (decimal)c);
                            serie2.Data1 = WdatesData1.Item3.ToList();

                        }
                        series.Add(serie2);

                    }

                    model.Name = getKPIForEditOutput.KPI.KPIName;
                    model.FirstDate = date;
                    model.SecondDate = date1;
                    model.Series = series;
                    model.IsTarget = IsTarget;
                    model.ChartType = ChartType;
                }
                else 
                {
                    WdatesData = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);


                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = WdatesData.Item2.ToList();
                    serie.ActualSum = WdatesData.Item2.Sum(c => (decimal)c);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                        serie.Data1 = WdatesData.Item3.ToList();

                    }
                    series.Add(serie);
                    if (SDate != null)
                    {
                         WdatesData1 = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie2.Name = getKPIForEditOutput.KPI.KPIName;
                        serie2.Data = WdatesData1.Item2.ToList();
                        serie2.ActualSum = WdatesData1.Item2.Sum(c => (decimal)c);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            serie2.TargetSum = WdatesData1.Item3.Sum(c => (decimal)c);
                            serie2.Data1 = WdatesData1.Item3.ToList();

                        }
                        series.Add(serie2);

                    }

                    model.Name = getKPIForEditOutput.KPI.KPIName;
                    model.FirstDate = date;
                    model.SecondDate = date1;
                    model.Series = series;
                    model.IsTarget = IsTarget;
                    model.ChartType = ChartType;
                }


                return PartialView("~/Areas/App/Views/KPIs/_KPIDashboard.cshtml", model);

            }
            else if (ChartType == "Widgets_KPI_StackedKPIStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_MultipleKPIStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_SingleColumnKPIStats")
            {
                if (getKPIForEditOutput.KPI.Frequency == 1 && (getKPIForEditOutput.KPI.Frequency == Frequency))
                {
                    var dates = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
                     .Select(i => date[0].AddDays(i))
                     .ToList();

                    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates.Contains(c.EntryDate));

                    var serie = new Serie1();
                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    serie.Type = ((ChartType == "1" || ChartType== "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        var serie1 = new Serie1();
                        serie1.Name = "Target";
                        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                        serie1.Type = "line";
                        series.Add(serie1);
                        IsTarget = true;
                    }

                    if (SDate != null)
                    {
                        var dates1 = Enumerable.Range(0, 1 + date1[1].Subtract(date1[0]).Days)
               .Select(i => date1[0].AddDays(i))
               .ToList();
                        data1 = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates1.Contains(c.EntryDate));
                        var serie2 = new Serie1();
                        serie2.Name = getKPIForEditOutput.KPI.KPIName;
                        serie2.Data = data1.Select(c => (object)c.DataValue).ToList();
                        serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie2);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie3 = new Serie1();
                            serie3.Name = "Target";
                            serie3.Data = data1.Select(c => (object)c.TargetValue).ToList();
                            serie3.Type = "line";
                            series.Add(serie3);
                            IsTarget1 = true;
                        }

                    }


                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = data.OrderBy(c => c.EntryDate).Select(c => c.EntryDate.ToString("dd MMM yyyy")).ToList()
                    };
                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency <= 2 && Frequency <= 2)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2)
                    {
                        WdatesData = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }

                        if (SDate != null)
                        {
                            WdatesData1 = GetWeekdayInRangeWithData(date1[0], date1[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");
                            series.Add(serie2);
                            if (getKPIForEditOutput.KPI.TargetValue != null)
                            {
                                var serie3 = new Serie1();
                                serie3.Name = "Target";
                                serie3.Data = WdatesData1.Item3.ToList();
                                serie3.Type = "line";
                                series.Add(serie3);
                                IsTarget1 = true;
                            }

                        }
                    }




                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("dd MMM yyyy")).ToList()

                    };

                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency <= 3 && Frequency <= 3)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3)
                    {
                        WdatesData = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType== "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                        if (SDate != null)
                        {
                            WdatesData1 = GetMonthsBetweenData(date1[0], date1[1], getKPIForEditOutput.KPI.KPIEntries);
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                            series.Add(serie2);
                            if (getKPIForEditOutput.KPI.TargetValue != null)
                            {
                                var serie3 = new Serie1();
                                serie3.Name = "Target";
                                serie3.Data = WdatesData1.Item3.ToList();
                                serie3.Type = "line";
                                series.Add(serie3);
                                IsTarget1 = true;
                            }
                        }
                        //    Mdates = GetMonthsBetween(date[0], date[1]);

                    }
                    //else
                    //{

                    //    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => Mdates.Contains(c.EntryDate.Month));

                    //    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    //    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    //    serie.Type = (ChartType == 1 ? "column" : ChartType == 2 ? "line" : ChartType == 3 ? "area" : "bar");

                    //    series.Add(serie);
                    //    if (getKPIForEditOutput.KPI.TargetValue != null)
                    //    {
                    //        var serie1 = new Serie1();
                    //        serie1.Name = "Target";
                    //        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                    //        serie1.Type = "line";
                    //        series.Add(serie1);
                    //        IsTarget = true;
                    //    }
                    //}

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()
                    };

                    return Json(model);

                }
                else if (getKPIForEditOutput.KPI.Frequency <= 4 && Frequency <= 4)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3 || getKPIForEditOutput.KPI.Frequency == 4)
                    {
                        WdatesData = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                        if (SDate != null)
                        {
                            WdatesData1 = GetStartOfFinancialQtrData(date1[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                            series.Add(serie2);
                            if (getKPIForEditOutput.KPI.TargetValue != null)
                            {
                                var serie3 = new Serie1();
                                serie3.Name = "Target";
                                serie3.Data = WdatesData1.Item3.ToList();
                                serie3.Type = "line";
                                series.Add(serie3);
                                IsTarget1 = true;
                            }
                        }

                    }
                    //else
                    //    {
                    //    Qdates = GetStartOfFinancialQtr(date[0], (int)tenant.FinancialYearMonth);
                    //    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => Qdates.Contains(c.EntryDate));

                    //    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    //    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    //    serie.Type = (ChartType == 1 ? "column" : ChartType == 2 ? "line" : ChartType == 3 ? "area" : "bar");

                    //    series.Add(serie);
                    //    if (getKPIForEditOutput.KPI.TargetValue != null)
                    //    {
                    //        var serie1 = new Serie1();
                    //        serie1.Name = "Target";
                    //        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                    //        serie1.Type = "line";
                    //        series.Add(serie1);
                    //        IsTarget = true;
                    //    }
                    //}

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()

                    };

                    return Json(model);

                }
                else 
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3 || getKPIForEditOutput.KPI.Frequency == 4 || getKPIForEditOutput.KPI.Frequency == 5)
                    {
                        WdatesData = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                        if (SDate != null)
                        {
                            WdatesData1 = GetAllYearsData(date1[0], date1[1], getKPIForEditOutput.KPI.KPIEntries);
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                            series.Add(serie2);
                            if (getKPIForEditOutput.KPI.TargetValue != null)
                            {
                                var serie3 = new Serie1();
                                serie3.Name = "Target";
                                serie3.Data = WdatesData1.Item3.ToList();
                                serie3.Type = "line";
                                series.Add(serie3);
                                IsTarget1 = true;
                            }
                        }

                    }
                    //else
                    //{
                    //    Ydates = GetAllYears(date[0], date[1]);
                    //    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => Ydates.Contains(c.EntryDate));

                    //    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    //    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    //    serie.Type = (ChartType == 1 ? "column" : ChartType == 2 ? "line" : ChartType == 3 ? "area" : "bar");

                    //    series.Add(serie);

                    //    if (getKPIForEditOutput.KPI.TargetValue != null)
                    //    {
                    //        var serie1 = new Serie1();
                    //        serie1.Name = "Target";
                    //        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                    //        serie1.Type = "line";
                    //        series.Add(serie1);
                    //        IsTarget = true;
                    //    }
                    //}
                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("yyyy")).ToList()
                    };

                    return Json(model);

                }
            }
            else if (ChartType == "Widgets_KPI_TrendStats")
            {
                if (getKPIForEditOutput.KPI.Frequency == 1 && (getKPIForEditOutput.KPI.Frequency == Frequency))
                {
                    var dates = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
                     .Select(i => date[0].AddDays(i))
                     .ToList();

                    data = getKPIForEditOutput.KPI.KPIEntries.Where(c =>c.DataValue > c.TargetValue && dates.Contains(c.EntryDate));

                    var serie = new Serie1();
                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = data.Select(c => (object)c.DataValue).ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie);
                    if (getKPIForEditOutput.KPI.TargetValue != null)
                    {
                        var serie1 = new Serie1();
                        serie1.Name = "Target";
                        serie1.Data = data.Select(c => (object)c.TargetValue).ToList();
                        serie1.Type = "line";
                        series.Add(serie1);
                        IsTarget = true;
                    }

                  
                        var dates1 = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
               .Select(i => date[0].AddDays(i))
               .ToList();
                    data1 = getKPIForEditOutput.KPI.KPIEntries.Where(c => c.DataValue < c.TargetValue && dates.Contains(c.EntryDate));
                    var serie2 = new Serie1();
                    serie2.Name = getKPIForEditOutput.KPI.KPIName;
                    serie2.Data = data1.Select(c => (object)c.DataValue).ToList();
                    serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                    series.Add(serie2);

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = data.OrderBy(c => c.EntryDate).Select(c => c.EntryDate.ToString("dd MMM yyyy")).ToList()
                    };
                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency <= 2 && Frequency <= 2)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2)
                    {
                        WdatesData = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries.Where(c=>c.DataValue > c.TargetValue));

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                       var  WdatesData2 = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);

                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData2.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }

                            WdatesData1 = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries.Where(c=>c.DataValue < c.TargetValue));
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");
                            series.Add(serie2);

                        
                    }




                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("dd MMM yyyy")).ToList()

                    };

                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency <= 3 && Frequency <= 3)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3)
                    {
                        WdatesData = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries.Where(c=>c.DataValue > c.TargetValue));

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                       var WdatesData2 = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData2.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                       
                            WdatesData1 = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries.Where(c => c.DataValue < c.TargetValue));
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie2);
                        
                        //    Mdates = GetMonthsBetween(date[0], date[1]);

                    }
                 

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()
                    };

                    return Json(model);

                }
                else if (getKPIForEditOutput.KPI.Frequency <= 4 && Frequency <= 4)
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3 || getKPIForEditOutput.KPI.Frequency == 4)
                    {
                        WdatesData = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries.Where(c => c.DataValue > c.TargetValue));

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                        serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                       var WdatesData2 = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);

                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData2.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                      
                            WdatesData1 = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries.Where(c=>c.DataValue < c.TargetValue));
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                            serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                            series.Add(serie2);
                        

                    }
                

                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("MMM yyyy")).ToList()

                    };

                    return Json(model);

                }
                else
                {
                    var serie = new Serie1();
                    var serie2 = new Serie1();

                    if (getKPIForEditOutput.KPI.Frequency == 1 || getKPIForEditOutput.KPI.Frequency == 2 || getKPIForEditOutput.KPI.Frequency == 3 || getKPIForEditOutput.KPI.Frequency == 4 || getKPIForEditOutput.KPI.Frequency == 5)
                    {
                        WdatesData = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries.Where(c => c.DataValue > c.TargetValue));

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToList();
                    serie.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie);
                       var WdatesData2 = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        if (getKPIForEditOutput.KPI.TargetValue != null)
                        {
                            var serie1 = new Serie1();
                            serie1.Name = "Target";
                            serie1.Data = WdatesData2.Item3.ToList();
                            serie1.Type = "line";
                            series.Add(serie1);
                            IsTarget = true;
                        }
                        
                            WdatesData1 = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);
                            serie2.Name = getKPIForEditOutput.KPI.KPIName;
                            serie2.Data = WdatesData1.Item2.ToList();
                        serie2.Type = ((ChartType == "1" || ChartType == "Widgets_KPI_TrendStats" || ChartType == "Widgets_KPI_SingleColumnKPIStats" || ChartType == "Widgets_KPI_ColumnStats") ? "column" : (ChartType == "2" || ChartType == "Widgets_KPI_LineStats") ? "line" : ChartType == "Widgets_KPI_AreaStats" ? "area" : "bar");

                        series.Add(serie2);
                        

                    }
                
                    var model = new KPIChartViewModel()
                    {
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("yyyy")).ToList()
                    };

                    return Json(model);

                }
            }
            else if (ChartType == "Widgets_KPI_RAGColumnStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_PieSingleKPIStats")
            {

                if (getKPIForEditOutput.KPI.Frequency == 1)
                {
                    var dates = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
                     .Select(i => date[0].AddDays(i))
                     .ToList();

                    data = getKPIForEditOutput.KPI.KPIEntries.Where(c => dates.Contains(c.EntryDate));

                    var serie = new Serie1();
                    serie.Name = getKPIForEditOutput.KPI.KPIName;
                    serie.Data = data.Select(c => (object)c.DataValue).ToArray();
                    serie.ActualSum = data.Select(c => (decimal)c.DataValue).Sum();
                    serie.TargetSum = data.Select(c => (decimal)c.TargetValue).Sum();

                    series.Add(serie);
                    //if (getKPIForEditOutput.KPI.TargetValue != null)
                    //{
                    //    var serie1 = new Serie1();
                    //    serie1.Name = "Target";
                    //    serie1.Data = data.Select(c => (object)c.TargetValue).ToArray();
                    //    series.Add(serie1);
                    //    IsTarget = true;
                    //}

                    var model = new KPIChartViewModel()
                    {
                        Name= getKPIForEditOutput.KPI.KPIName,
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                    };
                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency ==2)
                {
                    var serie = new Serie1();
                    
                        WdatesData = GetWeekdayInRangeWithData(date[0], date[1], (tenant.StartDayOfWeek == 1 ? DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday : DayOfWeek.Sunday), getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToArray();
                    serie.ActualSum = WdatesData.Item2.Sum(c => (decimal)c);
                    serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                    series.Add(serie);
                        //if (getKPIForEditOutput.KPI.TargetValue != null)
                        //{
                        //    var serie1 = new Serie1();
                        //    serie1.Name = "Target";
                        //    serie1.Data = WdatesData.Item3.ToArray();
                        //    series.Add(serie1);
                        //    IsTarget = true;
                        //}
                    
                    var model = new KPIChartViewModel()
                    {
                        Name= getKPIForEditOutput.KPI.KPIName,
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,

                    };

                    return Json(model);
                }
                else if (getKPIForEditOutput.KPI.Frequency ==3)
                {
                    var serie = new Serie1();
                   
                        WdatesData = GetMonthsBetweenData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToArray();
                    serie.ActualSum = WdatesData.Item2.Sum(c => (decimal)c);
                    serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                    series.Add(serie);
                        //if (getKPIForEditOutput.KPI.TargetValue != null)
                        //{
                        //    var serie1 = new Serie1();
                        //    serie1.Name = "Target";
                        //    serie1.Data = WdatesData.Item3.ToArray();
                        //    series.Add(serie1);
                        //    IsTarget = true;
                        //}
                    
                    

                    var model = new KPIChartViewModel()
                    {
                        Name= getKPIForEditOutput.KPI.KPIName,
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                    };

                    return Json(model);

                }
                else if (getKPIForEditOutput.KPI.Frequency ==4)
                {
                    var serie = new Serie1();
                    
                        WdatesData = GetStartOfFinancialQtrData(date[1], (int)tenant.FinancialYearMonth, getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToArray();
                    serie.ActualSum = WdatesData.Item2.Sum(c => (decimal)c);
                    serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                    series.Add(serie);
                        //if (getKPIForEditOutput.KPI.TargetValue != null)
                        //{
                        //    var serie1 = new Serie1();
                        //    serie1.Name = "Target";
                        //    serie1.Data = WdatesData.Item3.ToArray();
                        //    series.Add(serie1);
                        //    IsTarget = true;
                        //}
                    
                    

                    var model = new KPIChartViewModel()
                    {
                        Name = getKPIForEditOutput.KPI.KPIName,
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,

                    };

                    return Json(model);

                }
                else if (getKPIForEditOutput.KPI.Frequency ==5)
                {
                    var serie = new Serie1();

                    
                        WdatesData = GetAllYearsData(date[0], date[1], getKPIForEditOutput.KPI.KPIEntries);

                        serie.Name = getKPIForEditOutput.KPI.KPIName;
                        serie.Data = WdatesData.Item2.ToArray();
                    serie.ActualSum = WdatesData.Item2.Sum(c => (decimal)c);
                    serie.TargetSum = WdatesData.Item3.Sum(c => (decimal)c);
                    series.Add(serie);
                        //if (getKPIForEditOutput.KPI.TargetValue != null)
                        //{
                        //    var serie1 = new Serie1();
                        //    serie1.Name = "Target";
                        //    serie1.Data = WdatesData.Item3.ToArray();
                        //    serie1.Type = "line";
                        //    series.Add(serie1);
                        //    IsTarget = true;
                        //}
                    
                    
                    var model = new KPIChartViewModel()
                    {
                        Name = getKPIForEditOutput.KPI.KPIName,
                        Series = series,
                        IsTarget = IsTarget,
                        ChartType = ChartType,
                        Categories = WdatesData.Item1.OrderBy(c => c).Select(c => c.ToString("yyyy")).ToList()
                    };

                    return Json(model);

                }
                else
                {
                    return Json(null);
                }
            }
            else if (ChartType == "Widgets_KPI_PieMultipleKPIStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_GaugeWithTargetStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_GaugeWithGoalStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_RAGGaugeStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_KPIPerformanceStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_MultipleKPITableStats")
            {
                return Json(null);

            }
            else if (ChartType == "Widgets_KPI_KPIPivotStats")
            {
                return Json(null);

            }
            else
            {
                return Json(null);

            }
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetKPIDataView(KPIDataViewModel obj)
        {

            return ViewComponent("KPIData", new { data = obj });


        }

        public async Task<PartialViewResult> GetDashboard(string dashboardName = null)
        {
            // Allow dynamic dashboard name via parameter, fallback to default
            var targetDashboard = !string.IsNullOrWhiteSpace(dashboardName)
                ? dashboardName
                : GRCDashboardCustomizationConsts.DashboardNames.DefaultKPIDashboard;

            return await GetPartialView(targetDashboard);
        }

        public PartialViewResult LinkedKPIRiskModel(int? RiskId)
        {
            ViewBag.RiskId = RiskId;
            //var checkIC= (from ic in _internalAuditPlanChecklistRepository.GetAll()
            //           where ic.InternalAuditPlanId == auditPlanid
            //           select ic).FirstOrDefault();
            //if (checkIC != null)
            //{
            //    return RedirectToAction("InternalAuditPlanChecklist", "InternalAuditPlans",new { auditPlanId= checkIC.InternalAuditPlanId, checklistId= checkIC.ChecklistId,isthere=true });
            //}
            //else
            //{
            return PartialView("_LinkedKPIRiskModel");
            // }
        }

        /// <summary>
        /// Manually trigger KPI recalculation background job
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> TriggerKPIRecalculation(bool forceRecalculation = false, int? specificKPIId = null)
        {
            try
            {
                var jobId = await _kpIsAppService.TriggerKPIRecalculation(forceRecalculation, specificKPIId);
                return Json(new
                {
                    success = true,
                    jobId = jobId,
                    message = "KPI recalculation job has been queued successfully"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to trigger KPI recalculation: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Schedule recurring KPI calculations
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> ScheduleRecurringKPICalculation(int intervalMinutes = 60)
        {
            try
            {
                var interval = TimeSpan.FromMinutes(intervalMinutes);
                var jobId = await _kpIsAppService.ScheduleRecurringKPICalculation(interval);
                return Json(new
                {
                    success = true,
                    jobId = jobId,
                    message = $"Recurring KPI calculation scheduled every {intervalMinutes} minutes"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Failed to schedule recurring KPI calculation: {ex.Message}"
                });
            }
        }


        // ============================================================================
        // KPI IMPORT/EXPORT CONTROLLER METHODS
        // ============================================================================
        //
        // PASTE THESE METHODS INTO: src/GRC.Web.Mvc/Areas/App/Controllers/KPIsController.cs
        // LOCATION: Inside the KPIsController class
        //
        // These controller methods handle file uploads and call the application service
        // This follows proper MVC pattern: Controller → Service
        // ============================================================================

        #region Import/Export Controller Actions

        /// <summary>
        /// Import KPI definitions from Excel file
        /// </summary>
        /// <param name="file">Excel file containing KPI definitions</param>
        /// <returns>Import results with success/error counts</returns>
        [HttpPost]
        public async Task<JsonResult> ImportKPIsFromExcel(IFormFile file)
        {
            try
            {
                // Validate file
                if (file == null || file.Length == 0)
                {
                    return Json(new
                    {
                        success = false,
                        error = L("PleaseSelectValidFile")
                    });
                }

                // Validate file extension
                var allowedExtensions = new[] { ".xlsx", ".xls" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return Json(new
                    {
                        success = false,
                        error = L("InvalidFileFormat")
                    });
                }

                // Validate file size (max 10MB)
                if (file.Length > 10 * 1024 * 1024)
                {
                    return Json(new
                    {
                        success = false,
                        error = L("FileSizeTooLarge")
                    });
                }

                // Create input and call service
                var input = new ImportKPIsFromExcelInput
                {
                    File = file
                };

                var result = await _kpIsAppService.ImportKPIsFromExcel(input);

                return Json(new
                {
                    success = true,
                    totalRows = result.TotalRows,
                    successCount = result.SuccessCount,
                    errorCount = result.ErrorCount,
                    skippedCount = result.SkippedCount,
                    errors = result.Errors,
                    messages = result.Messages
                });
            }
            catch (Exception ex)
            {
                Logger.Error("Error importing KPIs from Excel", ex);
                return Json(new
                {
                    success = false,
                    error = L("ImportError") + ": " + ex.Message
                });
            }
        }

        /// <summary>
        /// Import KPI entries/data from Excel file
        /// </summary>
        /// <param name="file">Excel file containing KPI entry data</param>
        /// <returns>Import results with success/error counts</returns>
        [HttpPost]
        public async Task<JsonResult> ImportKPIEntriesFromExcel(IFormFile file)
        {
            try
            {
                // Validate file
                if (file == null || file.Length == 0)
                {
                    return Json(new
                    {
                        success = false,
                        error = L("PleaseSelectValidFile")
                    });
                }

                // Validate file extension
                var allowedExtensions = new[] { ".xlsx", ".xls" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return Json(new
                    {
                        success = false,
                        error = L("InvalidFileFormat")
                    });
                }

                // Validate file size (max 10MB)
                if (file.Length > 10 * 1024 * 1024)
                {
                    return Json(new
                    {
                        success = false,
                        error = L("FileSizeTooLarge")
                    });
                }

                // Create input and call service
                var input = new ImportKPIEntriesFromExcelInput
                {
                    File = file
                };

                var result = await _kpIsAppService.ImportKPIEntriesFromExcel(input);

                return Json(new
                {
                    success = true,
                    totalRows = result.TotalRows,
                    successCount = result.SuccessCount,
                    errorCount = result.ErrorCount,
                    skippedCount = result.SkippedCount,
                    updatedCount = result.UpdatedCount,
                    errors = result.Errors,
                    messages = result.Messages
                });
            }
            catch (Exception ex)
            {
                Logger.Error("Error importing KPI entries from Excel", ex);
                return Json(new
                {
                    success = false,
                    error = L("ImportError") + ": " + ex.Message
                });
            }
        }

        /// <summary>
        /// Show Import KPIs modal dialog
        /// </summary>
        /// <returns>Partial view for import modal</returns>
        public async Task<PartialViewResult> ImportKPIsModal()
        {
            return PartialView("_ImportKPIsModal");
        }

        /// <summary>
        /// Show Import KPI Entries modal dialog
        /// </summary>
        /// <returns>Partial view for import entries modal</returns>
        public async Task<PartialViewResult> ImportKPIEntriesModal()
        {
            return PartialView("_ImportKPIEntriesModal");
        }

        /// <summary>
        /// Download Excel template for importing KPI definitions
        /// </summary>
        /// <returns>Excel file download</returns>
        public async Task<FileResult> DownloadKPIImportTemplate()
        {
            try
            {
                var file = await _kpIsAppService.GetKPIImportTemplate();

                // Return file for download
                return File(file.FileToken, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
            }
            catch (Exception ex)
            {
                Logger.Error("Error downloading KPI import template", ex);
                throw;
            }
        }

        /// <summary>
        /// Download Excel template for importing KPI entries/data
        /// </summary>
        /// <returns>Excel file download</returns>
        public async Task<FileResult> DownloadKPIEntriesImportTemplate()
        {
            try
            {
                var file = await _kpIsAppService.GetKPIEntriesImportTemplate();

                // Return file for download
                return File(file.FileToken, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", file.FileName);
            }
            catch (Exception ex)
            {
                Logger.Error("Error downloading KPI entries import template", ex);
                throw;
            }
        }

        #endregion

        // ============================================================================
        // USING STATEMENTS REQUIRED (add at top of file if not present):
        // ============================================================================
        //
        // using System.IO;
        // using Microsoft.AspNetCore.Http;
        // using GRC.KPIManagement.Dtos;
        //
        // ============================================================================

        // ============================================================================
        // UPDATED JAVASCRIPT AJAX CALLS:
        // ============================================================================
        //
        // Change from:
        //     url: abp.appPath + 'api/services/app/KPIs/ImportKPIEntriesFromExcel'
        //
        // To:
        //     url: abp.appPath + 'App/KPIs/ImportKPIEntriesFromExcel'
        //
        // ============================================================================



    }

}


