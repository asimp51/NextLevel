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

        public HSEMainsController(IRepository<HSESite> hseSiteRepository,IRepository<HSESub> hseSubRepository,IRepository<HSECategory> hseCategoryRepository,IHSEMainsAppService hseMainsAppService)
        {
            _hseMainsAppService = hseMainsAppService;
            _hseCategoryRepository = hseCategoryRepository;
            _hseSubRepository = hseSubRepository;
            _hseSiteRepository = hseSiteRepository;
        }

        public ActionResult Index()
        {
            var model = new HSEMainsViewModel
			{
				FilterText = ""
			};

            ViewBag.SiteDDL=  _hseSiteRepository.GetAll()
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
            return View(model);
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
				getHSEMainForEditOutput.HSEMain.ReportingPeriod = DateTime.Now;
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
        public async Task<ActionResult> AddCategories(int? id)
        {
            StringBuilder sb = new StringBuilder();
            int i = 1;
            if (id == null)
            {
                var data = _hseCategoryRepository.GetAll();
                sb.Append("<table id='checklist' class='table table-bordered table-sm'>");
                foreach (var itm in data) //Read Excel File
                      {
                    sb.AppendLine("<tr>");

                        sb.Append("<td><input type='hidden' name='' id='Name"+ i +"' value='"+itm.Id.ToString()+ "'/>'" + itm.Name.ToString() + "'</td>");
                    sb.Append("<td><input placeholder='Enter data' class='form-control' name='' type='number' id='Unit" + i + "' value='0'/></td>");
                    sb.AppendLine("</tr>");
                    i++;
                }

                sb.Append("</table>");
                
                return Content(sb.ToString());

            }


            else
            {
                var data = (from s in _hseSubRepository.GetAll()
                            where s.HSEMainId == id
                            select s).ToList();

                sb.Append("<table id='checklist' class='table table-bordered table-sm'>");
                foreach (var itm in data) //Read Excel File
                {
                    var Name = _hseCategoryRepository.Get(itm.HSECategoryId.Value);
                    sb.AppendLine("<tr>");

                    sb.Append("<td><input type='hidden'  value='"+itm.Id+"' id='Id" + i + "'/><input type='hidden'  id='Name" + i + "' value='" + Name.Id + "'/>"+Name.Name+"</td>");
                    sb.Append("<td><input placeholder='Enter data' class='form-control' type='number' name='' id='Unit" + i + "' value='" + itm.Unit.ToString() + "'/></td>");
                    sb.AppendLine("</tr>");
                    i++;
                }
               
                return Content(sb.ToString());
            }


        }


    }
}