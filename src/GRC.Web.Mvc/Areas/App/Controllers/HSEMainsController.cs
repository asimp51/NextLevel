using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.HSEMains;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE;
using GRC.HSE.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Text;
using Abp.Domain.Repositories;
using System.Linq;
using System.Linq.Dynamic.Core;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_HSEMains)]
    public class HSEMainsController : GRCControllerBase
    {
        private readonly IHSEMainsAppService _hseMainsAppService;
        private readonly IRepository<HSECategory> _hseCategoryRepository;
        private readonly IRepository<HSESub> _hseSubRepository;
        private readonly IRepository<HSESite> _hseSiteRepository;
        private readonly IRepository<HSEMain> _hseMainRepository;

        public HSEMainsController(IRepository<HSEMain> hseMainRepository,IRepository<HSESite> hseSiteRepository,IRepository<HSESub> hseSubRepository,IRepository<HSECategory> hseCategoryRepository,IHSEMainsAppService hseMainsAppService)
        {
            _hseMainsAppService = hseMainsAppService;
            _hseCategoryRepository = hseCategoryRepository;
            _hseSubRepository = hseSubRepository;
            _hseSiteRepository = hseSiteRepository;
            _hseMainRepository = hseMainRepository;
        }

        public ActionResult Index()
        {
            var model = new HSEMainsViewModel
			{
				FilterText = ""
			};

        
            return View(model);
        }

        [HttpPost]
        public async Task<PartialViewResult> Filter()
        {
            ViewBag.SiteDDL = _hseSiteRepository.GetAll()
            .Select(site => new HSESubHSECategoryLookupTableDto
            {
                Id = site.Id,
                DisplayName = site == null || site.SiteName == null ? "" : site.SiteName.ToString()
            }).ToList();

            ViewBag.CategoryDDL = _hseCategoryRepository.GetAll()
                .Select(category => new HSESubHSECategoryLookupTableDto
                {
                    Id = category.Id,
                    DisplayName = category == null || category.Name == null ? "" : category.Name.ToString()
                }).ToList();
            return PartialView("_Filter");
        }
        [HttpPost]
        public async Task<PartialViewResult> SelectIcon()
        {

            return PartialView("_SelectIcon");
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC(DateTime? startDate, DateTime? endDate, List<int?> sites, List<int?> categories)
        {

            return ViewComponent("HSEStats", new { startDate = startDate, endDate = endDate, sites = sites, categories= categories });
        }
        public ActionResult Setup()
		{

			var model = new HSEMainsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}

		[AbpMvcAuthorize(AppPermissions.Pages_HSEMains_Create, AppPermissions.Pages_HSEMains_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetHSEMainForEditOutput getHSEMainForEditOutput;

				if (id.HasValue){
					getHSEMainForEditOutput = await _hseMainsAppService.GetHSEMainForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getHSEMainForEditOutput = new GetHSEMainForEditOutput{
						HSEMain = new CreateOrEditHSEMainDto()
					};
			//	getHSEMainForEditOutput.HSEMain.ReportingPeriod = DateTime.Now;
				}

				var viewModel = new CreateOrEditHSEMainViewModel()
				{
					HSEMain = getHSEMainForEditOutput.HSEMain,
					HSESiteSiteName = getHSEMainForEditOutput.HSESiteSiteName,
					HSEMainHSESiteList = await _hseMainsAppService.GetAllHSESiteForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewHSEMain(int id)
        {
			var getHSEMainForViewDto = await _hseMainsAppService.GetHSEMainForView(id);

            var model = new HSEMainViewModel()
            {
                HSEMain = getHSEMainForViewDto.HSEMain
                , HSESiteSiteName = getHSEMainForViewDto.HSESiteSiteName 

            };

            return View(model);
        }
        [HttpPost]
        public async Task<ActionResult> AddCategories(int? id,DateTime? startdate,DateTime? enddate,int? siteId)
        {
            StringBuilder sb = new StringBuilder();
            string html =string.Empty;
            string html1 = string.Empty;

            int i = 1;
            if (id == null)
            {
               
                var HSEData = (from hc in await _hseCategoryRepository.GetAllListAsync()
                               join hs in await _hseSubRepository.GetAllListAsync() on hc.Id equals hs.HSECategoryId into ps3
                               from hs in ps3.DefaultIfEmpty()
                               join hm in await _hseMainRepository.GetAllListAsync() on hs == null ? 0 : hs.HSEMainId equals hm.Id into ps4
                               from hm in ps4.DefaultIfEmpty()
                               group new { hs, hc, hm } by new { Type = (hc.Type == 1 ? "Leading" : "Lagging"), Name = hc.Name, StartDate = hm == null ? null : hm.ReportingPeriod, EndDate = hm == null ? null : hm.ReportingPeriodEnd, Site = hm == null ? null : hm.HSESiteId } into bGroup
                               //    where (startDate!=null && endDate!=null) ?  <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                               //    orderby bGroup.Key vcxz
                               select new
                               {
                                   Count = bGroup.Count(),
                                   Type = bGroup.Key.Type,
                                   Name = bGroup.Key.Name,
                                   UnitSum = bGroup.Sum(c => c.hs==null ? 0 :c.hs.Unit),
                                   Id = bGroup.FirstOrDefault().hc.Id,
                                   IsShow = bGroup.FirstOrDefault().hc.IsShow,
                                   Icon = bGroup.FirstOrDefault().hc.Fonticon,
                                   StartDate = bGroup.Key.StartDate,
                                   EndDate = bGroup.Key.EndDate,
                                   Site = bGroup.Key.Site,
                               }).AsQueryable();
                //if (startdate != null)
                //{
                //    HSEData = HSEData.Where(c => c.StartDate >= startdate).AsQueryable();
                //}
                //if (enddate != null)
                //{
                //    HSEData = HSEData.Where(c => c.EndDate <= enddate).AsQueryable();

                //}
                ////if (startDate != null && endDate != null)
                ////{
                ////    HSEData = HSEData.Where(c => c.Date >= startDate && c.Date <= endDate);

                ////}
                //if (siteId != null)
                //{
                //    HSEData = HSEData.Where(c =>c.Site==siteId).AsQueryable();

                //}
               var HSEFilterData= HSEData.GroupBy(c=>new { c.Name,c.Type}).Select(c=>new {c.Key.Name,c.Key.Type, Unit = c.Sum(c => c.UnitSum), c.FirstOrDefault().Id }).ToList();
                html += "<div class='col-md-4'><table id='checklist' class='table table-bordered table-sm'>";
                html += "<thead class='bg-primary-500'><tr><th>Leading Indicators</th><th>Data Entry</th><th>YTD</th></tr></thead>";
                html1 += "<div class='col-md-1'></div><div class='col-md-4'><table id='checklist1' class='table table-bordered table-sm'>";
                html1 += "<thead class='bg-primary-500'><tr><th>Lagging Indicators</th><th>Data Entry</th><th>YTD</th></tr></thead>";

                //   sb.Append("<div class='col-md-6'><table id='checklist1' class='table table-bordered table-sm'>");

                foreach (var itm in HSEFilterData) //Read Excel File
                      {
                    if (itm.Type == "Leading")
                    {
                        html += "<tr>";

                        html += "<td><input type='hidden' name='' id='Name" + i + "' value='" + itm.Id.ToString() + "'/>" + itm.Name.ToString() + "</td>";
                        html += "<td><input placeholder='Enter data' class='form-control form-control-sm' name='' type='number' id='Unit" + i + "' value='0'/></td>";
                        html += "<td><input readonly class='form-control form-control-sm' name='' type='number' id='UnitSum" + i + "' value='" + itm.Unit.ToString() + "'/></td>";
                        html += "</tr>";
                    }
                    else
                    {
                        html1 += "<tr>";

                        html1 += "<td><input type='hidden' name='' id='Name" + i + "' value='" + itm.Id.ToString() + "'/>" + itm.Name.ToString() + "</td>";
                        html1 += "<td><input placeholder='Enter data' class='form-control form-control-sm' name='' type='number' id='Unit" + i + "' value='0'/></td>";
                        html1 += "<td><input readonly class='form-control form-control-sm' name='' type='number' id='UnitSum" + i + "' value='" + itm.Unit.ToString() + "'/></td>";
                        html += "</tr>";
                    }
                    i++;
                }

                html += "</table></div>";
                html1 += "</table></div>";
                sb.Append(html);
                sb.Append(html1);
                return Content(sb.ToString());

            }


            else
            {
                var HSEData = (from hm in await _hseMainRepository.GetAllListAsync()
                               join hs in await _hseSubRepository.GetAllListAsync() on hm.Id equals hs.HSEMainId
                               join hc in await _hseCategoryRepository.GetAllListAsync() on hs.HSECategoryId equals hc.Id into ps4
                               from hc in ps4.DefaultIfEmpty()
                               where hs.HSEMainId == id

                               group new { hs, hc, hm } by new { Type = (hc.Type == 1 ? "Leading" : "Lagging"), Name = hc.Name, StartDate = hm.ReportingPeriod, EndDate = hm.ReportingPeriodEnd, Site = hm.HSESiteId } into bGroup
                               //    where (startDate!=null && endDate!=null) ?  <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                               //    orderby bGroup.Key vcxz
                               select new
                               {
                                   Count = bGroup.Count(),
                                   Type = bGroup.Key.Type,
                                   Name = bGroup.Key.Name,
                                   UnitSum = bGroup.Sum(c => c.hs.Unit),
                                   Unit = bGroup.FirstOrDefault().hs.Unit,
                                   Id = bGroup.FirstOrDefault().hc.Id,
                                   IsShow = bGroup.FirstOrDefault().hc.IsShow,
                                   Icon = bGroup.FirstOrDefault().hc.Fonticon,
                                   StartDate = bGroup.Key.StartDate,
                                   EndDate = bGroup.Key.EndDate,
                                   Site = bGroup.Key.Site,
                               }).AsQueryable();
                //var HSEWithoutFiler = HSEData;
                //if (startdate != null)
                //{
                //    HSEData = HSEData.Where(c => c.StartDate >= startdate).AsQueryable();
                //}
                //if (enddate != null)
                //{
                //    HSEData = HSEData.Where(c => c.EndDate <= enddate).AsQueryable();

                //}
                ////if (startDate != null && endDate != null)
                ////{
                ////    HSEData = HSEData.Where(c => c.Date >= startDate && c.Date <= endDate);

                ////}
                //if (siteId != null)
                //{
                //    HSEData = HSEData.Where(c => c.Site == siteId).AsQueryable();

                //}

                //sb.Append("<table id='checklist' class='table table-bordered table-sm'>");
                //foreach (var itm in HSEData) //Read Excel File
                //{
                //    sb.AppendLine("<tr>");

                //    sb.Append("<td><input type='hidden'  value='"+itm.Id+"' id='Id" + i + "'/><input type='hidden'  id='Name" + i + "' value='" + itm.Id + "'/>"+itm.Name+"</td>");
                //    sb.Append("<td><input placeholder='Enter data' class='form-control form-control-sm' type='number' name='' id='Unit" + i + "' value='" + itm.Unit.ToString() + "'/></td>");
                //    sb.Append("<td><input readonly class='form-control form-control-sm' name='' type='number' id='UnitSum" + i + "' value='" + itm.UnitSum.ToString() + "'/></td>");

                //    sb.AppendLine("</tr>");
                //    i++;
                //}
                var HSEFilterData = HSEData.GroupBy(c => new { c.Name, c.Type }).Select(c => new { c.Key.Name, c.Key.Type,Unit=c.FirstOrDefault().Unit, UnitSum = c.Sum(c => c.UnitSum), c.FirstOrDefault().Id }).ToList();

                html += "<div class='col-md-6'><table id='checklist' class='table table-bordered table-sm'>";
                html += "<thead class='bg-primary-500'><tr><th>Leading Indicators</th><th>Data Entry</th></tr></thead>";
                html1 += "<div class='col-md-6'><table id='checklist1' class='table table-bordered table-sm'>";
                html1 += "<thead class='bg-primary-500'><tr><th>Lagging Indicators</th><th>Data Entry</th></tr></thead>";

                //   sb.Append("<div class='col-md-6'><table id='checklist1' class='table table-bordered table-sm'>");

                foreach (var itm in HSEFilterData) //Read Excel File
                {
                    if (itm.Type == "Leading")
                    {
                        html += "<tr>";

                        html += "<td><input type='hidden' name='' id='Name" + i + "' value='" + itm.Id.ToString() + "'/>" + itm.Name.ToString() + "</td>";
                        html += "<td><input placeholder='Enter data' class='form-control form-control-sm' type='number' name='' id='Unit" + i + "' value='" + itm.Unit.ToString() + "'/></td>";
                    //    html += "<td><input readonly class='form-control form-control-sm' name='' type='number' id='UnitSum" + i + "' value='" + itm.UnitSum.ToString() + "'/></td>";
                        html += "</tr>";
                    }
                    else
                    {
                        html1 += "<tr>";

                        html1 += "<td><input type='hidden' name='' id='Name" + i + "' value='" + itm.Id.ToString() + "'/>" + itm.Name.ToString() + "</td>";
                        html1 += "<td><input placeholder='Enter data' class='form-control form-control-sm' type='number' name='' id='Unit" + i + "' value='" + itm.Unit.ToString() + "'/></td>";
                      //  html1 += "<td><input readonly class='form-control form-control-sm' name='' type='number' id='UnitSum" + i + "' value='" + itm.UnitSum.ToString() + "'/></td>";
                        html += "</tr>";
                    }
                    i++;
                }

                html += "</table></div>";
                html1 += "</table></div>";
                sb.Append(html);
                sb.Append(html1);

                return Content(sb.ToString());
            }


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