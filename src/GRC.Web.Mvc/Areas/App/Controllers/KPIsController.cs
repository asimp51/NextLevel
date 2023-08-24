using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPIs;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Web.Areas.App.Models.FormBuilders;
using GRC.MOC.Dtos;
using System.Linq;
using GRC.DashboardCustomization;
using GRC.Web.DashboardCustomization;
using DocumentFormat.OpenXml.Office2010.Excel;
using Syncfusion.EJ2.PivotView;
using System.Collections.Generic;
using System.Globalization;
using Abp.Runtime.Session;
using GRC.MultiTenancy;
using NPOI.SS.Formula.Functions;
using Twilio.TwiML.Voice;
using System.Web.WebPages;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_KPIs)]
    public class KPIsController : CustomizableDashboardControllerBase
    {
        private readonly IKPIsAppService _kpIsAppService;
        private readonly TenantManager _tenantManager;

        public KPIsController(TenantManager tenantManager,IKPIsAppService kpIsAppService,DashboardViewConfiguration dashboardViewConfiguration, IDashboardCustomizationAppService dashboardCustomizationAppService)
            : base(dashboardViewConfiguration, dashboardCustomizationAppService)
        {
            _kpIsAppService = kpIsAppService;
            _tenantManager = tenantManager;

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

        public static List<DateTime> GetWeekdayInRange( DateTime from, DateTime to, DayOfWeek day)
        {
            const int daysInWeek = 7;
            var result = new List<DateTime>();
            //var daysToAdd = ((int)day - (int)from.DayOfWeek + daysInWeek) % daysInWeek;
            var daysToAdd = (daysInWeek - (int)day + (int)from.DayOfWeek) % daysInWeek;

            from = from.AddDays(-daysToAdd);
            result.Add(from);
            do
            {
                from = from.AddDays(daysInWeek);
                result.Add(from);
               // daysToAdd = daysInWeek;
            } while (from < to);

            return result;
        }
        public static List<DateTime> GetMonthsBetween(DateTime from, DateTime to)
        {
            if (from >= to) return GetMonthsBetween(to, from);
            var monthDiff = ((to.Year * 12) + to.Month) - ((from.Year * 12) + from.Month) + 1;
            //Math.Abs((to.Year * 12 + (to.Month - 1)) - (from.Year * 12 + (from.Month - 1)));

            if (from.AddMonths(monthDiff) >=to || to.Day < from.Day)
            {
                monthDiff -= 1;
            }
            List<DateTime> results = new List<DateTime>();
            for (int i = monthDiff; i >= 0; i--)
            {
                results.Add(to.AddMonths(-i));
            }

            return results;
        }

        public IEnumerable<DateTime> GetAllQuarters(DateTime current, DateTime past)
        {
            var curQ = (int)Math.Ceiling(current.Month / 3.0M);
            var lastQEndDate = new DateTime(current.Year, curQ * 3, 1).AddMonths(-2).AddDays(-1);

            do
            {
                yield return lastQEndDate;
                lastQEndDate = lastQEndDate.AddMonths(-3);
            } while (lastQEndDate > past);
        }

        public IEnumerable<int> GetAllYears(DateTime current, DateTime past)
        {
            DateTime tmp = current;
            List<int> results = new List<int>();
            results.Add(tmp.Year);

            while (tmp.Year < past.Year)
            {
              //  years++;
                results.Add(tmp.AddYears(1).Year);
            }

            return results;
        }

        public async Task<JsonResult> GetChartData(int? FKid, int? SKid, string FDate, string SDate,int? ChartType, int? Frequency,string ByUsers)
        {
            GetKPIForViewDto getKPIForEditOutput;
            GetKPIForViewDto getKPIForEditOutput1;
            var dateA= FDate.Split('-').Select(c=>c.Trim());
            List<DateTime> date = dateA.Select(date => DateTime.ParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture)).ToList();

            DateTime[] dates = Enumerable.Range(0, 1 + date[1].Subtract(date[0]).Days)
          .Select(i => date[0].AddDays(i))
          .ToArray();
            var tenant = await _tenantManager.FindByIdAsync(AbpSession.GetTenantId());

            var Wdates =  GetWeekdayInRange(date[0], date[1], (tenant.StartDayOfWeek==1 ?DayOfWeek.Monday : tenant.StartDayOfWeek == 6 ? DayOfWeek.Saturday :DayOfWeek.Sunday));
            var Mdates = GetMonthsBetween(date[0], date[1]);
            var Qdates = GetAllQuarters(date[0], date[1]);
            var Ydates = GetAllYears(date[0], date[1]);

            //getKPIForEditOutput = await _kpIsAppService.GetKPIForView(FKid.Value);
            //if (SKid != null)
            //{
            //    getKPIForEditOutput1 = await _kpIsAppService.GetKPIForView(SKid.Value);
            //}
            var model = new KPIViewModel()
            {
              //  KPIList = getKPIForViewDto.KPIList,
             //   KPICategoryList = await _kpIsAppService.GetAllKPICategoryForTableDropdown(),
             //   FinancialYearMonth = getKPIForViewDto.FinancialYearMonth,
             //   StartDayOfWeek = getKPIForViewDto.StartDayOfWeek,
            };

            return Json(model);
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetKPIDataView(KPIDataViewModel obj)
        {

            return ViewComponent("KPIData", new { data = obj });


        }

        public async Task<PartialViewResult> GetDashboard()
        {
            
            return await GetPartialView(GRCDashboardCustomizationConsts.DashboardNames.DefaultKPIDashboard);

        }

    }

}



//public static class DateTimeDayOfMonthExtensions
//{
//    public static DateTime FirstDayOfMonth(this DateTime value)
//    {
//        return new DateTime(value.Year, value.Month, 1);
//    }

//    public static int DaysInMonth(this DateTime value)
//    {
//        return DateTime.DaysInMonth(value.Year, value.Month);
//    }

//    public static DateTime LastDayOfMonth(this DateTime value)
//    {
//        return new DateTime(value.Year, value.Month, value.DaysInMonth());
//    }
//}




//public static class DateTimeDayOfMonthExtensions
//{
//    public static DateTime FirstDayOfMonth_AddMethod(this DateTime value)
//    {
//        return value.Date.AddDays(1 - value.Day);
//    }

//    public static DateTime FirstDayOfMonth_NewMethod(this DateTime value)
//    {
//        return new DateTime(value.Year, value.Month, 1);
//    }

//    public static DateTime LastDayOfMonth_AddMethod(this DateTime value)
//    {
//        return value.FirstDayOfMonth_AddMethod().AddMonths(1).AddDays(-1);
//    }

//    public static DateTime LastDayOfMonth_AddMethodWithDaysInMonth(this DateTime value)
//    {
//        return value.Date.AddDays(DateTime.DaysInMonth(value.Year, value.Month) - value.Day);
//    }

//    public static DateTime LastDayOfMonth_SpecialCase(this DateTime value)
//    {
//        return value.AddDays(DateTime.DaysInMonth(value.Year, value.Month) - 1);
//    }

//    public static int DaysInMonth(this DateTime value)
//    {
//        return DateTime.DaysInMonth(value.Year, value.Month);
//    }

//    public static DateTime LastDayOfMonth_NewMethod(this DateTime value)
//    {
//        return new DateTime(value.Year, value.Month, DateTime.DaysInMonth(value.Year, value.Month));
//    }

//    public static DateTime LastDayOfMonth_NewMethodWithReuseOfExtMethod(this DateTime value)
//    {
//        return new DateTime(value.Year, value.Month, value.DaysInMonth());
//    }
//}

//void Main()
//{
//    Random rnd = new Random();
//    DateTime[] sampleData = new DateTime[10000000];

//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        sampleData[i] = new DateTime(1970, 1, 1).AddDays(rnd.Next(0, 365 * 50));
//    }

//    GC.Collect();
//    System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        DateTime test = sampleData[i].FirstDayOfMonth_AddMethod();
//    }
//    string.Format("{0} ms for FirstDayOfMonth_AddMethod()", sw.ElapsedMilliseconds).Dump();

//    GC.Collect();
//    sw.Restart();
//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        DateTime test = sampleData[i].FirstDayOfMonth_NewMethod();
//    }
//    string.Format("{0} ms for FirstDayOfMonth_NewMethod()", sw.ElapsedMilliseconds).Dump();

//    GC.Collect();
//    sw.Restart();
//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        DateTime test = sampleData[i].LastDayOfMonth_AddMethod();
//    }
//    string.Format("{0} ms for LastDayOfMonth_AddMethod()", sw.ElapsedMilliseconds).Dump();

//    GC.Collect();
//    sw.Restart();
//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        DateTime test = sampleData[i].LastDayOfMonth_AddMethodWithDaysInMonth();
//    }
//    string.Format("{0} ms for LastDayOfMonth_AddMethodWithDaysInMonth()", sw.ElapsedMilliseconds).Dump();

//    GC.Collect();
//    sw.Restart();
//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        DateTime test = sampleData[i].LastDayOfMonth_NewMethod();
//    }
//    string.Format("{0} ms for LastDayOfMonth_NewMethod()", sw.ElapsedMilliseconds).Dump();

//    GC.Collect();
//    sw.Restart();
//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        DateTime test = sampleData[i].LastDayOfMonth_NewMethodWithReuseOfExtMethod();
//    }
//    string.Format("{0} ms for LastDayOfMonth_NewMethodWithReuseOfExtMethod()", sw.ElapsedMilliseconds).Dump();

//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        sampleData[i] = sampleData[i].FirstDayOfMonth_AddMethod();
//    }

//    GC.Collect();
//    sw.Restart();
//    for (int i = 0; i < sampleData.Length; i++)
//    {
//        DateTime test = sampleData[i].LastDayOfMonth_SpecialCase();
//    }
//    string.Format("{0} ms for LastDayOfMonth_SpecialCase()", sw.ElapsedMilliseconds).Dump();

//}