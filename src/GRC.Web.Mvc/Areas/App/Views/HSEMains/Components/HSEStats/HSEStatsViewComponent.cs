using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;
using GRC.HSE;
using GRC.MRM.Dtos;
using Newtonsoft.Json;

namespace GRC.Web.Areas.App.Views.HSEMains.Components.HSEStats
{
    public class HSEStatsViewComponent : GRCViewComponent
    {
        private readonly IRepository<HSECategory> _hseCategoryRepository;
        private readonly IRepository<HSESub> _hseSubRepository;
        private readonly IRepository<HSEMain> _hseMainRepository;
        private readonly IRepository<HSESite> _hseSiteRepository;

        private readonly IPerRequestSessionCache _sessionCache;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;

        public HSEStatsViewComponent(IRepository<HSESite> hseSiteRepository,IRepository<HSEMain> hseMainRepository,IRepository<HSESub> hseSubRepository,IRepository<HSECategory> hseCategoryRepository,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository)
        {
            
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _sessionCache = sessionCache;
            _hseCategoryRepository = hseCategoryRepository;
            _hseSubRepository = hseSubRepository;
            _hseMainRepository = hseMainRepository;
            _hseSiteRepository = hseSiteRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(DateTime? startDate,DateTime? endDate, List<int?> sites, List<int?> categories)
        {
           
            Chart chart = new Chart();
            Data datalist = new Data();
            Chart chart1 = new Chart();
            Data datalist1 = new Data();
            var chartData = new ChartDataStructure();

            Random r = new Random();
            
            var labels = new List<KeyValuePair<long, string>>();


            chart.Type = Enums.ChartType.HorizontalBar;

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
                           join acl in await _hseSubRepository.GetAllListAsync() on hm.Id equals acl.HSEMainId
                           join ind in await _hseCategoryRepository.GetAllListAsync() on acl.HSECategoryId equals ind.Id into ps4
                           from ind in ps4.DefaultIfEmpty()
                           group new { acl, ind, hm } by new { Type = (ind.Type == 1 ? "Leading" : "Lagging"), Name = ind.Name,Date=hm.ReportingPeriod,Site=hm.HSESiteId } into bGroup
                           //    where (startDate!=null && endDate!=null) ?  <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                           //    orderby bGroup.Key vcxz
                           select new
                           {
                               Count = bGroup.Count(),
                               Type = bGroup.Key.Type,
                               Name = bGroup.Key.Name,
                               Unit = bGroup.Sum(c => c.acl.Unit),
                               Id  = bGroup.FirstOrDefault().ind.Id,
                               IsShow = bGroup.FirstOrDefault().ind.IsShow,
                               Icon = bGroup.FirstOrDefault().ind.Fonticon,
                               Date = bGroup.Key.Date,
                               Site= bGroup.Key.Site,
                           }).AsQueryable();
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
                var HSEGroupByType = HSEData.GroupBy(c => new { c.Type, c.Name, c.Icon, c.IsShow }).Select(c => new { c.Key.Type, c.Key.Name, c.Key.Icon, c.Key.IsShow, Unit = c.Sum(c => c.Unit) }).ToList();//.AsEnumerable().Select(c => c.ToExpando());
                ViewBag.Data = HSEGroupByType.AsEnumerable().Select(c => c.ToExpando());
                datalist.Labels = new List<string>();
                datalist.Datasets = new List<Dataset>();
                foreach (var itm in HSEGroupByType)
                {
                    datalist.Labels.Add(itm.Name);
                }
                var data2 = new List<ChartLabelData>();
                var type = HSEGroupByType.GroupBy(c => c.Type);
                chartData.labels = datalist.Labels.ToArray();

                int i = 0;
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
                    //var dataset = new ChartLabelData
                    //{
                    //    backgroundColor = "rgb("+Convert.ToByte(r.Next(0, 256))+","+Convert.ToByte(r.Next(0, 256))+","+Convert.ToByte(r.Next(0, 256))+")",
                    //    borderColor = "rgb(" + Convert.ToByte(r.Next(0, 256)) + "," + Convert.ToByte(r.Next(0, 256)) + "," + Convert.ToByte(r.Next(0, 256)) + ")",
                    //    pointBackgroundColor = "rgb(" + Convert.ToByte(r.Next(0, 256)) + "," + Convert.ToByte(r.Next(0, 256)) + "," + Convert.ToByte(r.Next(0, 256)) + ")",
                    //    pointBorderWidth = "1",
                    //    label = itm.Key,
                    //};
                    //dataset.data = data.ToArray();
                    BarDataset dataset = new BarDataset()
                    {
                        
                        Type = Enums.ChartType.HorizontalBar,
                        Label = itm.Key,
                        Data = new List<double?>(data.ToArray()),
                        BackgroundColor = new List<ChartColor>
                    {
                        ChartColor.FromRgba(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), 0.2),

                    },
                        BorderColor = new List<ChartColor>
                    {
                        ChartColor.FromRgb(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256))),

                    },
                        BorderWidth = new List<int>() { 1 }
                    };
                    datalist.Datasets.Add(dataset);
                   // data2.Add(dataset);
                }
              //  chartData.dataSets = data2.ToArray() ;
                //datalist.Datasets = new[] { data2 };
            }

            //var options = new Options
            //{
            //    Scales = new Scales()
            //};

            //var scales = new Scales
            //{
            //    YAxes = new List<Scale>
            //    {
            //        new CartesianScale
            //        {
            //            Ticks = new CartesianLinearTick
            //            {
            //                BeginAtZero = true
            //            }
            //        }
            //    },
            //    XAxes = new List<Scale>
            //    {
            //        new BarScale
            //        {
            //            BarPercentage = 0.5,
            //            BarThickness = 6,
            //            MaxBarThickness = 8,
            //            MinBarLength = 2,
            //            GridLines = new GridLine()
            //            {
            //                OffsetGridLines = true
            //            }
            //        }
            //    }
            //};

            //options.Scales = scales;

            //chart.Options = options;
            chart.Data = datalist;


            //HSEData.AsEnumerable().Select(c => c.ToExpando());

            ViewData["BarChart"] = chart;
            ViewBag.ChartData = chartData;
            return await Task.FromResult((IViewComponentResult)View());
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


