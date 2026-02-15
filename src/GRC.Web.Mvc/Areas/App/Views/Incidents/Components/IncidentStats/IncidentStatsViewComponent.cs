using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Organizations;
//using Antlr4.Runtime.Atn;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Dto;
using GRC.HSE;
using GRC.Inspection;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.LookUps;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;

namespace GRC.Web.Areas.App.Views.Incidents.Components.IncidentStats
{
    public class IncidentStatsViewComponent : GRCViewComponent
    {
        private readonly IRepository<HSECategory> _hseCategoryRepository;
        private readonly IRepository<HSESub> _hseSubRepository;
        private readonly IRepository<HSEMain> _hseMainRepository;
        private readonly IRepository<HSESite> _hseSiteRepository;
        private readonly IIncidentsAppService _incidentsAppService;
        private readonly IPerRequestSessionCache _sessionCache;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<Incident> _incidentRepository;
        private readonly IRepository<Todolist> _todolistRepository;


        public IncidentStatsViewComponent(IRepository<Todolist> todolistRepository,IRepository<Incident> incidentRepository,IRepository<HSESite> hseSiteRepository,IRepository<HSEMain> hseMainRepository,IRepository<HSESub> hseSubRepository,IRepository<HSECategory> hseCategoryRepository,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository, IIncidentsAppService incidentsAppService)
        {
            
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _sessionCache = sessionCache;
            _hseCategoryRepository = hseCategoryRepository;
            _hseSubRepository = hseSubRepository;
            _hseMainRepository = hseMainRepository;
            _hseSiteRepository = hseSiteRepository;
            _incidentsAppService = incidentsAppService;
            _incidentRepository = incidentRepository;
            _todolistRepository = todolistRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(DateTime? startDate,DateTime? endDate, List<int?> sites, List<int?> categories,bool IsFavorite=false)
        {
            IEnumerable<dynamic> CategoryData = await _incidentsAppService.DMCategoryByDepartmentChart();

            if (CategoryData.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in CategoryData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Department")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(CategoryData, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.CategoryData = JsonConvert.SerializeObject(series);
                ViewBag.CategoryDataField = JsonConvert.SerializeObject(CategoryData.Select(c => c.Department).ToArray());


            }



            IEnumerable<dynamic> TypeData = await _incidentsAppService.DMTypeByDepartmentChart();

            if (TypeData.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in TypeData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Department")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(TypeData, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.TypeData = JsonConvert.SerializeObject(series);
                ViewBag.TypeDataField = JsonConvert.SerializeObject(TypeData.Select(c => c.Department).ToArray());


            }
          IEnumerable<dynamic> DepartmentType = await _incidentsAppService.IncidentByDepartmentChart();

            if (DepartmentType.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in DepartmentType)
                {
                    
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "DisplayName")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(DepartmentType, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.DepartmentType = JsonConvert.SerializeObject(series);
                ViewBag.DepartmentTypeField = JsonConvert.SerializeObject(DepartmentType.Select(c => c.DisplayName).ToArray());


            }
            IEnumerable<dynamic> IncidentCategory = await _incidentsAppService.IncidentByType();

            if (IncidentCategory.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in IncidentCategory)
                {

                    foreach (var ser in itm)
                    {
                        if (ser.Key != "IncidentType")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(IncidentCategory, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.IncidentCategory = JsonConvert.SerializeObject(series);
                ViewBag.IncidentCategoryField = JsonConvert.SerializeObject(IncidentCategory.Select(c => c.IncidentType).ToArray());


            }
            // Month
            IEnumerable<dynamic> monthIncident = await _incidentsAppService.GetMonthlyIncidentCounts();

            if (monthIncident.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in monthIncident)
                {

                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Month")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(monthIncident, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.MonthIncidentCategory = JsonConvert.SerializeObject(series);
                ViewBag.MonthIncidentCategoryField = JsonConvert.SerializeObject(monthIncident.Select(c => c.Month).ToArray());
            }
            //Incident Category
            IEnumerable<dynamic> inCategory = await _incidentsAppService.GetIncidentCategoryCounts();

            if (inCategory.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in inCategory)
                {

                    foreach (var ser in itm)
                    {
                        if (ser.Key != "CategoryName")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(inCategory, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.InCategory = JsonConvert.SerializeObject(series);
                ViewBag.InCategoryField = JsonConvert.SerializeObject(inCategory.Select(c => c.CategoryName).ToArray());
            }
            // Incident by Site 
            IEnumerable<dynamic> sitCount = await _incidentsAppService.GetTotalIncidentCountsBySite();

            if (sitCount.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in sitCount)
                {

                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Site")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(sitCount, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.IncidentSite = JsonConvert.SerializeObject(series);
                ViewBag.IncidentSiteField = JsonConvert.SerializeObject(sitCount.Select(c => c.Site).ToArray());
            }
            // Incident by Shift
            IEnumerable<dynamic> shifCount = await _incidentsAppService.GetTotalIncidentCountsByShift();

            if (shifCount.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in shifCount)
                {

                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Shift")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(shifCount, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.IncidentShift = JsonConvert.SerializeObject(series);
                ViewBag.IncidentShiftField = JsonConvert.SerializeObject(shifCount.Select(c => c.Shift).ToArray());
            }
            //  Incident Classification
            IEnumerable<dynamic> calssification = await _incidentsAppService.GetTotalIncidentCountsByClassification();

            if (calssification.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in calssification)
                {

                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Name")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(calssification, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.IncidentClassification = JsonConvert.SerializeObject(series);
                ViewBag.IncidentClassificationField = JsonConvert.SerializeObject(calssification.Select(c => c.Name).ToArray());
            }
            //  Incident Classification
            IEnumerable<dynamic> task = await _incidentsAppService.GetIncidentTaskCountsByStatus();

            if (task.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in task)
                {

                    foreach (var ser in itm)
                    {
                        if (ser.Key != "StatusName")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(task, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.IncidentTask = JsonConvert.SerializeObject(series);
                ViewBag.IncidentTaskField = JsonConvert.SerializeObject(task.Select(c => c.StatusName).ToArray());
            }
            // Counts 
            var incident =  await _incidentsAppService.GetIncidentDashboard();



            // Send values to View via ViewBag
            ViewBag.Department = await _incidentsAppService.GetIncidentDepartment();
            ViewBag.IncidentTotalCount = incident.TotalIncidentCount;
            ViewBag.TaskCount = incident.TaskCount;
            ViewBag.LWD = incident.LWD;
            ViewBag.IncidentPercentage = incident.IncidentPercentage;
            ViewBag.IsArrow = incident.IsArrow;
            ViewBag.IncidentTaskPercentage = incident.IncidentTaskPercentage;
            ViewBag.IsTaskArrow = incident.IsTaskArrow;
            ViewBag.IncidentLWDPercentage = incident.IncidentLWDPercentage;
            ViewBag.IsLWDArrow = incident.IsLwdArrow;


            Chart chart = new Chart();
            Data datalist = new Data();
            Chart chart1 = new Chart();
            Data datalist1 = new Data();
            var chartData = new ChartDataStructure();

            Random r = new Random();
            
            var labels = new List<KeyValuePair<long, string>>();


            chart.Type = Enums.ChartType.HorizontalBar;
            chart1.Type = Enums.ChartType.Line;

            //var HSEData = (from acl in await _hseSubRepository.GetAllListAsync()
            //               join ind in await _hseCategoryRepository.GetAllListAsync() on acl.HSECategoryId equals ind.Id into ps4
            //               from ind in ps4.DefaultIfEmpty()
            //               group new { acl, ind } by new { Type = (ind.Type == 1 ? "Leading" : "Lagging"), Name = ind.Name } into bGroup
            //               //    where (startDate!=null && endDate!=null) ?  <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
            //               //    orderby bGroup.Key vcxz
            //               select new
            //               {
            //                   Count = bGroup.Count(),
            //                   Type = bGroup.Key.Type,
            //                   Name = bGroup.Key.Name,
            //                   IsShow=bGroup.FirstOrDefault().ind.IsShow,
            //                   Icon = bGroup.FirstOrDefault().ind.Fonticon,
            //                   Unit = bGroup.Sum(c => c.acl.Unit),
            //                   //Date = bGroup.ToList().,
            //                   //Site=bGroup.FirstOrDefault().hm.HSESiteFk.SiteName,
            //               }).AsQueryable();
            var HSEData = (from hm in await _hseMainRepository.GetAllListAsync()
                           join hs in await _hseSubRepository.GetAllListAsync() on hm.Id equals hs.HSEMainId
                           join hc in await _hseCategoryRepository.GetAllListAsync() on hs.HSECategoryId equals hc.Id into ps4
                           from hc in ps4.DefaultIfEmpty()
                           group new { hs, hc, hm } by new { Type = (hc.Type == 1 ? "Leading" : "Lagging"), Name = hc.Name,Date=hm.ReportingPeriod,Site=hm.HSESiteId } into bGroup
                           //    where (startDate!=null && endDate!=null) ?  <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                           //    orderby bGroup.Key vcxz
                           select new
                           {
                               Count = bGroup.Count(),
                               Type = bGroup.Key.Type,
                               Name = bGroup.Key.Name,
                               Unit = bGroup.Sum(c => c.hs.Unit),
                               Id  = bGroup.FirstOrDefault().hc.Id,
                               IsShow = bGroup.FirstOrDefault().hc.IsShow,
                               Fav = bGroup.FirstOrDefault().hc.Favorite,
                               Icon = bGroup.FirstOrDefault().hc.Fonticon,
                               Date = bGroup.Key.Date,
                               Site= bGroup.Key.Site,
                           }).AsQueryable();
            if (IsFavorite)
            {
                var HSEFav = HSEData.GroupBy(c => new { c.Fav,c.Name,c.Icon }).Select(c => new {Icon=c.Key.Icon, Name=c.Key.Name,Fav=c.Key.Fav, Unit = c.Sum(c => c.Unit) }).Where(c=>c.Fav==true).AsEnumerable().Select(c => c.ToExpando());// HSEData.Where(c => c.Fav==true).AsEnumerable().Select(c => c.ToExpando());
                ViewBag.Fav = HSEFav;

            }
            else
            {
                ViewBag.Fav = 0;
            }
            if (startDate != null)
            {
                HSEData = HSEData.Where(c => c.Date >= startDate).AsQueryable();
            }
            if (endDate != null)
            {
                HSEData = HSEData.Where(c => c.Date <= endDate).AsQueryable();

            }
            //if (startDate != null && endDate != null)
            //{
            //    HSEData = HSEData.Where(c => c.Date >= startDate && c.Date <= endDate);

            //}
            if (sites !=null && sites.Count() > 0)
            {
                HSEData = HSEData.Where(c => sites.Contains(c.Site)).AsQueryable();

            }
            if (categories!=null && categories.Count() > 0)
            {
                HSEData = HSEData.Where(c => categories.Contains(c.Id)).AsQueryable();

            }
            //if (startDate != null && endDate != null && sites != null)
            //{
            //    HSEData = HSEData.Where(c => c.Date >= startDate && c.Date <= endDate && c.Site.Contains(String.Join(",", sites)));

            //}
            if (HSEData.Count() != 0)
            {
                var HSEGroupByType = HSEData.GroupBy(c => new { c.Type, c.Name, c.Icon, c.IsShow}).Select(c => new { c.Key.Type, c.Key.Name, c.Key.Icon, c.Key.IsShow, Unit = c.Sum(c => c.Unit)}).ToList();//.AsEnumerable().Select(c => c.ToExpando());
                ViewBag.Data = HSEGroupByType.AsEnumerable().Select(c => c.ToExpando());
                datalist.Labels = new List<string>();
                datalist.Datasets = new List<Dataset>();
                datalist1.Datasets = new List<Dataset>();
                var HSEGroupByDate= HSEData.GroupBy(c => new { c.Type, c.Date }).Select(c => new { c.Key.Type, c.Key.Date ,Unit = c.Sum(c => c.Unit) }).ToList();
                foreach (var itm in HSEGroupByType)
                {
                    datalist.Labels.Add(itm.Name);
                }
              //  var data2 = new List<ChartLabelData>();
                var type = HSEGroupByType.GroupBy(c => c.Type).ToList();
                var name = HSEData.GroupBy(c => c.Name).ToList();
                var HSEGroupByName= HSEData.GroupBy(c => new { c.Name, c.Date }).Select(c => new { c.Key.Name, c.Key.Date, Unit = c.FirstOrDefault().Unit }).ToList();

                // chartData.labels = datalist.Labels.ToArray();
                var labelsm = new List<KeyValuePair<int, string>> {
                    new KeyValuePair<int,string>(1,"January"),
                    new KeyValuePair<int,string>(2,"February"),
                    new KeyValuePair<int,string>(3,"March"),
                    new KeyValuePair<int,string>(4,"April"),
                    new KeyValuePair<int,string>(5,"May"),
                    new KeyValuePair<int,string>(6,"June"),
                    new KeyValuePair<int,string>(7,"July"),
                    new KeyValuePair<int,string>(8,"August"),
                    new KeyValuePair<int,string>(9,"September"),
                    new KeyValuePair<int,string>(10,"October"),
                    new KeyValuePair<int,string>(11,"November"),
                    new KeyValuePair<int,string>(12,"December")
                };
                datalist1.Labels = new List<string>() { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

                foreach (var itm in type)
                {
                    var data = new List<double?>();

                    foreach (var itmr in datalist.Labels)
                    {
                        var YTD = HSEGroupByType.Where(c => c.Type == itm.Key && c.Name == itmr).Select(c => c.Unit).FirstOrDefault();
                        if (YTD != null)
                        {
                            data.Add(YTD);
                        }
                        else
                        {
                            data.Add(0);
                        }
                    }
                    if (itm.Key == "Leading")
                    {
                        BarDataset dataset = new BarDataset()
                        {

                            Type = Enums.ChartType.HorizontalBar,
                            Label = itm.Key,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                    {
                        ChartColor.FromHexString("#ffc241"),

                    },
                            //    BorderColor = new List<ChartColor>
                            //{
                            //    ChartColor.FromRgb(255,194, 65),

                            //},
                       //     BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }
                    else
                    {
                        BarDataset dataset = new BarDataset()
                        {

                            Type = Enums.ChartType.HorizontalBar,
                            Label = itm.Key,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                    {
                        ChartColor.FromHexString("#505050"),

                    },
                            //    BorderColor = new List<ChartColor>
                            //{
                            //    ChartColor.FromRgb(255,194, 65),

                            //},
                            //     BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }

                  
                    // data2.Add(dataset);
                }
                //  chartData.dataSets = data2.ToArray() ;
                //datalist.Datasets = new[] { data2 };

                foreach (var itm in name)
                {
                    var data1 = new List<double?>();

                    foreach (var itmr in labelsm)
                    {
                        var YTD = HSEGroupByName.Where(c => c.Name == itm.Key && c.Date.Value.Month == itmr.Key).Select(c => c.Unit).FirstOrDefault();
                        if (YTD != null)
                        {
                            data1.Add(YTD);
                        }
                        else
                        {
                            data1.Add(0);
                        }
                    }
                    DataLabels dataLabels = new DataLabels()
                    {
                        Color = ChartColor.FromHexString("#36A2EB"),
                        Formatter = "function(value, context) { return context.dataIndex + ': ' + Math.round(value*100) + '%' }"
                    };
                    LineDataset dataset1 = new LineDataset()
                    {

                        Type = Enums.ChartType.Line,
                        Label = itm.Key,
                        Data = new List<double?>(data1.ToArray()),
                        PluginDynamic = new Dictionary<string, object>() { { "dataLabels", new { align = "start" } } },
                        Fill = "false",

                        //    BackgroundColor = new List<ChartColor>
                        //{
                        //    ChartColor.FromHexString("#ffc241"),

                        //},
                        //    BorderColor = new List<ChartColor>
                        //{
                        //    ChartColor.FromRgb(255,194, 65),

                        //},
                        //     BorderWidth = new List<int>() { 1 }
                    };
                    datalist1.Datasets.Add(dataset1);

                    //if (itm.Key == "Leading")
                    //{
                    //    BarDataset dataset1 = new BarDataset()
                    //    {

                    //        Type = Enums.ChartType.HorizontalBar,
                    //        Label = itm.Key,
                    //        Data = new List<double?>(data1.ToArray()),
                    //        BackgroundColor = new List<ChartColor>
                    //{
                    //    ChartColor.FromHexString("#ffc241"),

                    //},
                    //        //    BorderColor = new List<ChartColor>
                    //        //{
                    //        //    ChartColor.FromRgb(255,194, 65),

                    //        //},
                    //        //     BorderWidth = new List<int>() { 1 }
                    //    };
                    //    datalist1.Datasets.Add(dataset1);

                    //}
                    //else
                    //{
                    //    BarDataset dataset1 = new BarDataset()
                    //    {

                    //        Type = Enums.ChartType.HorizontalBar,
                    //        Label = itm.Key,
                    //        Data = new List<double?>(data1.ToArray()),
                    //        BackgroundColor = new List<ChartColor>
                    //{
                    //    ChartColor.FromHexString("#505050"),

                    //},
                    //        //    BorderColor = new List<ChartColor>
                    //        //{
                    //        //    ChartColor.FromRgb(255,194, 65),

                    //        //},
                    //        //     BorderWidth = new List<int>() { 1 }
                    //    };
                    //    datalist1.Datasets.Add(dataset1);

                    //}
                    // data2.Add(dataset);
                }
            }

        //    var options = new Options
        //    {
        //        Scales = new Scales(),

        //       // PluginDynamic = new Dictionary<string, object>()
        //};
            chart1.Options.PluginDynamic = new Dictionary<string, object>();
            // plugins:[ChartDataLabels]
            chart1.PluginDynamic = new Dictionary<string, object>();
            chart1.PluginDynamic.Add("plugins", new { scheme = "brewer.YlOrRd3" });

            //chart1.Options.PluginDynamic.Add("plugins", new { scheme = "brewer.YlOrRd3" , plugins= "[ChartDataLabels]" });
           
            chart1.Options.PluginDynamic.Add("plugins", new { colorschemes = new { scheme = "brewer.Paired12" }});

            //  chart1.Options.PluginDynamic = new Dictionary<string, object>() { { "plugins",new { dataLabels=new { align= "start"} } } };
            // options.PluginDynamic.Add("plugins", new { scheme = "brewer.YlOrRd3" });
            //var scales = new Scales
            //{

            //    YAxes = new List<Scale>
            //    {
            //        new CartesianScale
            //        {
            //            Ticks = new CartesianLinearTick
            //            {
            //                BeginAtZero = true
            //            },

            //            GridLines=new GridLine
            //            {
            //                Display=false
            //            }
            //        },
                    
            //    },
            //    XAxes = new List<Scale>
            //    {

            //        //new BarScale
            //        // {
            //        //     BarPercentage = 0.5,
            //        //     BarThickness = 6,
            //        //     MaxBarThickness = 8,
            //        //     MinBarLength = 2,
            //        //     GridLines = new GridLine()
            //        //     {
            //        //         OffsetGridLines = true
            //        //     }
            //        // },
            //        new CartesianScale
            //        {
            //            Ticks = new CartesianLinearTick
            //            {
            //                BeginAtZero = true
            //            },
            //              GridLines=new GridLine
            //            {
            //                Display=true
            //            }
            //        }
                
            //    }
            //};

         //   options.Scales = scales;

          //  chart.Options = options;
            //chart1.Options = options;

            chart.Data = datalist;
            chart1.Data = datalist1;
            

            //HSEData.AsEnumerable().Select(c => c.ToExpando());

            ViewData["BarChart"] = chart;
            ViewData["BarChart1"] = chart1;

           ViewBag.Favorite = IsFavorite;
            return await Task.FromResult((IViewComponentResult)View());
        }

        public class DataLabels
        {
            [JsonConverter(typeof(PlainJsonStringConverter))]
            public string Formatter { get; set; }

            public ChartColor Color { get; set; }
        }
    }
    public static class Extensions
    {
        public static ExpandoObject ToExpando(this object anonymousObject)
        {
            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(anonymousObject);
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var item in anonymousDictionary)
                expando.Add(item);
            return (ExpandoObject)expando;
        }
    }

}


