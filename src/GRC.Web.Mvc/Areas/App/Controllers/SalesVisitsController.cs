using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.Web.Controllers;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;
using GRC.Authorization.Users;
using Abp.Domain.Repositories;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class SalesVisitsController : GRCControllerBase
    {
        private readonly ISalesVisitsAppService _salesVisitsAppService;
        private readonly ISalesCompaniesAppService _salesCompaniesAppService;
        private readonly ISalesServicesAppService _salesServicesAppService;

        public SalesVisitsController(
            ISalesVisitsAppService salesVisitsAppService,
            ISalesCompaniesAppService salesCompaniesAppService,
            ISalesServicesAppService salesServicesAppService)
        {
            _salesVisitsAppService = salesVisitsAppService;
            _salesCompaniesAppService = salesCompaniesAppService;
            _salesServicesAppService = salesServicesAppService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> CreateOrEditModal(int? id)
        {
            var model = new CreateOrEditSalesVisitModalViewModel();
            
            if (id.HasValue)
            {
                model.SalesVisit = await _salesVisitsAppService.GetSalesVisit(id.Value);
            }
            else
            {
                model.SalesVisit = new SalesVisitDto
                {
                    VisitDate = System.DateTime.Now
                };
            }

       //   model.SalesCompanies = await _salesCompaniesAppService.GetSalesCompaniesLookup();
            model.SalesServices = await _salesServicesAppService.GetSalesServicesLookup();
            model.SalesUsers = await _salesVisitsAppService.GetUsersLookup();
            model.SalesCompanies = await _salesCompaniesAppService.GetSalesCompaniesLookup1();
            
            return PartialView("_CreateOrEditModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(SalesVisitDto input)
        {
            if (input.Id == 0)
            {
                await _salesVisitsAppService.CreateSalesVisit(input);
            }
            else
            {
                await _salesVisitsAppService.UpdateSalesVisit(input);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesVisitsAppService.DeleteSalesVisit(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesVisits(PagedAndSortedResultRequestDto input)
        {
            var result = await _salesVisitsAppService.GetSalesVisits(input);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentSalesVisits(int count = 10)
        {
            var result = await _salesVisitsAppService.GetRecentSalesVisits(count);
            return Json(result);
        }

        public async Task<IActionResult> ViewModal(int id)
        {
            var model = await _salesVisitsAppService.GetSalesVisit(id);
            return PartialView("_ViewModal", model);
        }

        public IActionResult Setup()
        {
            return View();
        }
    }

    public class CreateOrEditSalesVisitModalViewModel
    {
        public SalesVisitDto SalesVisit { get; set; }
        public ListResultDto<SalesCompanyDto> SalesCompanies { get; set; }
        public ListResultDto<SalesServiceDto> SalesServices { get; set; }
        public ListResultDto<NameValueDto<long>> SalesUsers { get; set; }
    }
}