using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesCompanies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesCompanies)]
    public class SalesCompaniesController : GRCControllerBase
    {
        private readonly ISalesCompaniesAppService _salesCompaniesAppService;

        public SalesCompaniesController(ISalesCompaniesAppService salesCompaniesAppService)
        {
            _salesCompaniesAppService = salesCompaniesAppService;
        }

        public ActionResult Index()
        {
            var model = new SalesCompaniesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesCompanies_Create, AppPermissions.Pages_SalesCompanies_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesCompanyForEditOutput getSalesCompanyForEditOutput;

            if (id.HasValue)
            {
                getSalesCompanyForEditOutput = await _salesCompaniesAppService.GetSalesCompanyForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesCompanyForEditOutput = new GetSalesCompanyForEditOutput
                {
                    SalesCompany = new CreateOrEditSalesCompanyDto()
                };
                getSalesCompanyForEditOutput.SalesCompany.LastVisitDate = DateTime.Now;
            }

            var salesAreaList = await _salesCompaniesAppService.GetAllSalesAreaForTableDropdown();

            var countries = salesAreaList
                .Where(a => a.CountryId.HasValue && a.CountryName != null)
                .Select(a => new SalesCompanyCountryLookupDto { Id = a.CountryId.Value, DisplayName = a.CountryName })
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .OrderBy(c => c.DisplayName)
                .ToList();

            var viewModel = new CreateOrEditSalesCompanyModalViewModel()
            {
                SalesCompany = getSalesCompanyForEditOutput.SalesCompany,
                SalesAreaName = getSalesCompanyForEditOutput.SalesAreaName,
                SalesCompanyTypeName = getSalesCompanyForEditOutput.SalesCompanyTypeName,
                SalesCompanySalesAreaList = salesAreaList,
                SalesCompanySalesCompanyTypeList = await _salesCompaniesAppService.GetAllSalesCompanyTypeForTableDropdown(),
                CountryList = countries,
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        [HttpPost]
        [RequestSizeLimit(10485760)]
        public async Task<JsonResult> ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new ImportResultDto { ErrorCount = 1, Errors = { L("SelectFileToImport") } });
            }

            byte[] fileBytes;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                fileBytes = ms.ToArray();
            }

            var result = await _salesCompaniesAppService.ImportCompaniesFromExcel(fileBytes);
            return Json(result);
        }

        [HttpPost]
        [RequestSizeLimit(10485760)]
        public async Task<JsonResult> ParseImportFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new ParseImportResultDto { ErrorCount = 1 });
            }

            byte[] fileBytes;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                fileBytes = ms.ToArray();
            }

            var result = await _salesCompaniesAppService.ParseImportFile(fileBytes);
            return Json(result);
        }

        public PartialViewResult ImportPreviewModal()
        {
            return PartialView("_ImportPreviewModal");
        }

        public JsonResult DownloadImportTemplate()
        {
            var file = _salesCompaniesAppService.GetImportTemplate();
            return Json(file);
        }

    }
}
