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
using GRC.Authorization.Users;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using Abp.Runtime.Session;
using System.IO;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Linq.Expressions;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Syncfusion.EJ2.Spreadsheet;
using Syncfusion.XlsIO;
using DevExpress.DashboardWeb;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
    public class AnalyticsTwelvesController : GRCControllerBase
    {
        private readonly IAnalyticsTwelvesAppService _analyticsTwelvesAppService;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        public AnalyticsTwelvesController(IAnalyticsTwelvesAppService analyticsTwelvesAppService, TenantManager tenantManager, UserManager userManager, IHostEnvironment env)
        {
            _analyticsTwelvesAppService = analyticsTwelvesAppService;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
        }

        public ActionResult Index()
        {
            var model = new AnalyticsTwelvesViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "DataVisualization");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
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
                    ViewBag.data = JsonConvert.DeserializeObject<object>(getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period);
               // getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period = JsonConvert.SerializeObject(getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period);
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
					AnalyticsTwelveUserList = await _analyticsTwelvesAppService.UserListWithDepartment(),
					AnalyticsTwelveHSESiteList = await _analyticsTwelvesAppService.GetAllHSESiteForTableDropdown(),
                    AnalyticsTwelveOrganizationUnitList = await _analyticsTwelvesAppService.GetAllOrganizationUnitForTableDropdown(),

                    AnalyticsTwelveAnalyticReportList = await _analyticsTwelvesAppService.GetAllAnalyticReportForTableDropdown(),                
				};

            return View(viewModel);
			}

        //[HttpPost]
        //public async Task<ActionResult> AddFile(CreateOrEditAnalyticsTwelveDto obj, IFormCollection Form)
        //{


        //    var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

        //    string tenant = "Next Level";

        //    if (AbpSession.TenantId != null)
        //    {
        //        tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
        //    }

        //    string filePath = string.Empty;
        //    string DirPath = "/wwwroot/Clients/" + tenant + "/Analytics Report/" + obj.Title ;
        //    string DirPathWithFileName = string.Empty;
        //    string fileName = string.Empty;
        //    string fileNameWithExtension = string.Empty;
        //    string fileExt = string.Empty;
        //    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\Analytics Report", obj.Title);

           
        //        if (Request.Form.Files.Count > 0)
        //        {
        //            var file = Request.Form.Files.First();
        //            // var uniqueFileName = GetUniqueFileName(file.FileName);
        //            ;
        //            DirPathWithFileName = file.FileName;//Path.Combine(DirPath, uniqueFileName);
        //            if (!Directory.Exists(dir))
        //            {
        //                Directory.CreateDirectory(dir);
        //            }
        //            filePath = Path.Combine(dir, file.FileName);
        //            // fileName = Path.GetFileNameWithoutExtension(file.FileName);
        //            // fileNameWithExtension = DirPath + Path.GetFileName(uniqueFileName);
        //            obj.Period = DirPath;
        //            // if (fileExt == ".docx" || fileExt == ".doc")
        //            // {
        //            //     await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
        //            //     // obj.FilePath = DirPath + file.FileName + FormatType.Odt;

        //            ////     FileStream fileStreamPath = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        //            //     //Opens an existing document from file system through constructor of WordDocument class
        //            //     //using (Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(fileStreamPath, (fileExt == ".docx") ? FormatType.Docx : FormatType.Doc))
        //            //     //{
        //            //     //    MemoryStream stream = new MemoryStream();
        //            //     //    Request.Form.Files[0].CopyTo(stream);
        //            //     //Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(stream, FormatType.Automatic);
        //            //     //    stream.Dispose();
        //            //     //    stream = null;
        //            //     //    //Convert word document into ODT document
        //            //     //    try
        //            //     //    {
        //            //     //        #region Document SaveOption
        //            //     //        //Save as .odt format
        //            //     //        FormatType type = FormatType.Odt;
        //            //     //        #endregion Document SaveOption
        //            //     //        MemoryStream ms = new MemoryStream();
        //            //     //        document.Save(ms, type);
        //            //     //        document.Close();
        //            //     //        ms.Position = 0;
        //            //     //        //Download Word document in the browser
        //            //     //        //  return File(stream, "application/msword", "WordToODT.odt");

        //            //     //             }
        //            //     //catch (Exception ex)
        //            //     //{ }
        //            // }
        //            // else if (fileExt == ".xlsx" || fileExt == ".xls")
        //            // {
        //            //     await file.CopyToAsync(new FileStream(filePath, FileMode.Create));

        //            //     //using (ExcelEngine excelEngine = new ExcelEngine())
        //            //     //{

        //            //     //    FileStream fileStreamPath = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        //            //     //    //IWorkbook workbook = excelEngine.Excel.Workbooks.Open(fileStreamPath);

        //            //     //    ////Saving the workbook as stream
        //            //     //    //FileStream stream = new FileStream(fileName + ".ods", FileMode.Create, FileAccess.ReadWrite);
        //            //     //    //workbook.SaveAs(stream, ExcelSaveType.SaveAsODS);
        //            //     //    //workbook.Close();

        //            //     //    //stream.Dispose();
        //            //     //}
        //            // }


        //            // //   await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
        //            // //  SaveImagePathToDb(input.Description, filePath);

        //            // else
        //            // {
        //            await file.CopyToAsync(new FileStream(filePath, FileMode.Create));

        //            // }
        //        }

            
        //    await _analyticsTwelvesAppService.CreateOrEdit(obj);
        //    return Json(true);
        //}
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
		public async Task<PartialViewResult> GetReportTemplate(int Id,bool IsModal=false)
		{
            ViewBag.IsModal = IsModal;
          
            GetAnalyticsTwelveForEditOutput getAnalyticsTwelveForEditOutput;

                getAnalyticsTwelveForEditOutput = await _analyticsTwelvesAppService.GetAnalyticsTwelveForEdit(new EntityDto { Id = (int)Id });

            var viewModel = new CreateOrEditAnalyticsTwelveViewModel()
            {
                AnalyticsTwelve = getAnalyticsTwelveForEditOutput.AnalyticsTwelve,
                UserName = getAnalyticsTwelveForEditOutput.UserName,
                OrganizationUnitDisplayName = getAnalyticsTwelveForEditOutput.OrganizationUnitDisplayName,
                HSESiteSiteName = getAnalyticsTwelveForEditOutput.HSESiteSiteName,
                AnalyticReportReportName = getAnalyticsTwelveForEditOutput.AnalyticReportReportName,
                AnalyticsTwelveUserList = await _analyticsTwelvesAppService.UserListWithDepartment(),
                AnalyticsTwelveOrganizationUnitList = await _analyticsTwelvesAppService.GetAllOrganizationUnitForTableDropdown(),
                AnalyticsTwelveHSESiteList = await _analyticsTwelvesAppService.GetAllHSESiteForTableDropdown(),
                AnalyticsTwelveAnalyticReportList = await _analyticsTwelvesAppService.GetAllAnalyticReportForTableDropdown(),
            };

            //if (getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period != "")
            //{
            //    var jArrayData = JArray.Parse(getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period);
            //    for (int i = 0; i < jArrayData.Count(); i++)
            //    {
            //        var sub = new List<object>();

            //        for (int j = 0; j < jArrayData.FirstOrDefault().Children().Count(); j++)
            //        {
            //            if (i == 0 && j == 0 && jArrayData[i][j].ToString() == "")
            //            {
            //                sub.Add(jArrayData[i][j].ToString());

            //            }
            //            if (jArrayData[i][j].ToString() != "")
            //            {
            //                int numericValue;

            //                bool isNumber = int.TryParse(jArrayData[i][j].ToString(), out numericValue);
            //                if (isNumber)
            //                {
            //                    sub.Add(Convert.ToInt64(jArrayData[i][j].ToString()));
            //                }
            //                else
            //                {
            //                    sub.Add(jArrayData[i][j].ToString());
            //                }

            //            }
            //        }
            //        main2.Add(sub);

            //    }

            //    ViewBag.Combo = JArray.Parse(JsonConvert.SerializeObject(main2.Where(c => c.Count > 0)));
            //    var main = new List<List<object>>();
            //    var main1 = new List<List<object>>();

            //    for (int i = 0; i < jArrayData.FirstOrDefault().Children().Count(); i++)
            //    {
            //        var sub = new List<object>();

            //        for (int j = 0; j < jArrayData.Count(); j++)
            //        {
            //            if (i == 0 && j == 0 && jArrayData[j][i].ToString() == "")
            //            {
            //                sub.Add(jArrayData[j][i].ToString());

            //            }
            //            if (jArrayData[j][i].ToString() != "")
            //            {
            //                int numericValue;

            //                bool isNumber = int.TryParse(jArrayData[j][i].ToString(), out numericValue);
            //                if (isNumber)
            //                {
            //                    sub.Add(Convert.ToInt64(jArrayData[j][i].ToString()));
            //                }
            //                else
            //                {
            //                    sub.Add(jArrayData[j][i].ToString());
            //                }

            //            }
            //        }
            //        main.Add(sub);

            //    }

            //    ViewBag.ComboRev = JArray.Parse(JsonConvert.SerializeObject(main.Where(c => c.Count > 0)));
            //    var jArrayData1 = JArray.Parse(getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period);

            //    jArrayData1.RemoveAt(0);


            //    for (int i = 0; i < jArrayData1.Count(); i++)
            //    {
            //        var sub = new List<object>();
            //        if (i == 0)
            //        {
            //            var sub1 = new List<object>();

            //            sub1.Add("");
            //            sub1.Add("Count");
            //            main1.Add(sub1);
            //        }
            //        if (jArrayData1[i][0].ToString() != "")
            //        {
            //            sub.Add(jArrayData1[i][0].ToString());
            //            int sum = 0;

            //            for (int j = 1; j < jArrayData1.FirstOrDefault().Children().Count(); j++)
            //            {
            //                if (jArrayData[i][j].ToString() != "")
            //                {
            //                    sum += Convert.ToInt32(jArrayData1[i][j].ToString());
            //                }
            //            }

            //            //  var array = ;
            //            sub.Add(sum);


            //            main1.Add(sub);
            //        }
            //    }

            //    ViewBag.Pie = JArray.Parse(JsonConvert.SerializeObject(main1));

            //}
            return PartialView("_ReportTemplate", viewModel);
		}


        public async Task<PartialViewResult> DataVisualizationReport()
        {


            var AnalyticsTwelveAnalyticList = await _analyticsTwelvesAppService.GetAllAnalyticForTableDropdown();
            ViewData["Report"] = AnalyticsTwelveAnalyticList.Select(x => new SelectListItem()
            {
                Text = x.DisplayName,
                Value = x.Id.ToString(),
            }).ToList();

            return PartialView("DataVisualizationReport");
        }

        [IgnoreAntiforgeryToken]
        public IActionResult Open(IFormCollection openRequest)
        {
            OpenRequest open = new OpenRequest();
            open.File = openRequest.Files[0];
            return Content(Workbook.Open(open));
        }

        [IgnoreAntiforgeryToken]
        [System.Web.Mvc.ValidateInput(false)] 
       public async void Save(CreateOrEditAnalyticsTwelveDto saveSettings)
        {

            await _analyticsTwelvesAppService.CreateOrEdit(saveSettings);
        }
        public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];
                int k = -1;

                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Key;
                    }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                    k++;
                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];

                int k = -1;
                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Value;
                    }

                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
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

                    array1[k] = item.Key;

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

   public static class Pivot
    {
        public static dynamic[] ToPivotArray<T, TColumn, TRow, TData>(this IEnumerable<T> source, Func<T, TColumn> columnSelector, Expression<Func<T, TRow>> rowSelector, Func<IEnumerable<T>, TData> dataSelector)
        {

            var arr = new List<object>();
            var cols = new List<string>();
            String rowName = ((MemberExpression)rowSelector.Body).Member.Name;
            var columns = source.Select(columnSelector).Distinct();

            cols = (new[] { rowName }).Concat(columns.Select(x => x.ToString())).ToList();


            var rows = source.GroupBy(rowSelector.Compile())
                             .Select(rowGroup => new
                             {
                                 Key = rowGroup.Key,
                                 Values = columns.GroupJoin(
                                     rowGroup,
                                     c => c,
                                     r => columnSelector(r),
                                     (c, columnGroup) => dataSelector(columnGroup))
                             }).ToArray();


            foreach (var row in rows)
            {
                var items = row.Values.Cast<object>().ToList();
                items.Insert(0, row.Key);
                var obj = GetAnonymousObject(cols, items);
                arr.Add(obj);
            }
            return arr.ToArray();
        }



        public static dynamic GetAnonymousObject(IEnumerable<string> columns, IEnumerable<object> values)
        {
            IDictionary<string, object> eo = new ExpandoObject() as IDictionary<string, object>;
            int i;
            for (i = 0; i < columns.Count(); i++)
            {
                eo.Add(columns.ElementAt<string>(i), values.ElementAt<object>(i));
            }
            return eo;
        }
    }
}