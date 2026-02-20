using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using GRC.Web.Areas.App.Models.SalesVisits;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesVisits)]
    public class SalesVisitsController : GRCControllerBase
    {
        private readonly ISalesVisitsAppService _salesVisitsAppService;
        private readonly ISalesAreasAppService _salesAreasAppService;
        private readonly IRepository<SalesService> _salesServiceRepository;
        public SalesVisitsController(ISalesVisitsAppService salesVisitsAppService, ISalesAreasAppService salesAreasAppService, IRepository<SalesService> salesServiceRepository)
        {
            _salesVisitsAppService = salesVisitsAppService;
            _salesAreasAppService = salesAreasAppService;
            _salesServiceRepository = salesServiceRepository;
        }

        public ActionResult Index()
        {
            var model = new SalesVisitsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesVisits_Create, AppPermissions.Pages_SalesVisits_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? salesCompanyId = null, string visitDate = null)
        {
            GetSalesVisitForEditOutput getSalesVisitForEditOutput;

            if (id.HasValue)
            {
                getSalesVisitForEditOutput = await _salesVisitsAppService.GetSalesVisitForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesVisitForEditOutput = new GetSalesVisitForEditOutput
                {
                    SalesVisit = new CreateOrEditSalesVisitDto()
                };
                getSalesVisitForEditOutput.SalesVisit.VisitDate = DateTime.Now;

                // Pre-fill from weekly plan context
                if (salesCompanyId.HasValue)
                {
                    getSalesVisitForEditOutput.SalesVisit.SalesCompanyId = salesCompanyId;
                }
                if (!string.IsNullOrEmpty(visitDate) && DateTime.TryParse(visitDate, out var parsedDate))
                {
                    getSalesVisitForEditOutput.SalesVisit.VisitDate = parsedDate;
                }
            }

            var viewModel = new CreateOrEditSalesVisitModalViewModel()
            {
                SalesVisit = getSalesVisitForEditOutput.SalesVisit,
                UserName = getSalesVisitForEditOutput.UserName,
                SalesCompanyName = getSalesVisitForEditOutput.SalesCompanyName,
                SalesVisitUserList = await _salesVisitsAppService.GetAllUserForTableDropdown(),
                SalesVisitSalesCompanyList = await _salesVisitsAppService.GetAllSalesCompanyForTableDropdown(),
                SalesArea = await _salesVisitsAppService.GetAllSalesAreaForTableDropdown(),
                VisitType = await _salesVisitsAppService.GetAllVisitTypeForTableDropdown(),
                SalesServices = await _salesVisitsAppService.GetAllSaleServicesForTableDropdown(),
                SelectedServiceIdsJson = JsonConvert.SerializeObject(getSalesVisitForEditOutput.SalesVisit.ServiceIds ?? new List<int>()),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }
        //public async Task<IActionResult> ViewModal(int id)
        //{
        //    var model = await _salesVisitsAppService.GetSalesVisit(id);
        //    return PartialView("_ViewModal", model);
        //}
        public ActionResult Setup()
        {           
            return View();
        }
        public ActionResult SalesDashboard()
        {
            return View();
        }

        public ActionResult ManagerDashboard()
        {
            return View();
        }

    }
    
}