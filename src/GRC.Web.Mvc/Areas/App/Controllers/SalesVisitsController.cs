using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesVisits;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesVisits)]
    public class SalesVisitsController : GRCControllerBase
    {
        private readonly ISalesVisitsAppService _salesVisitsAppService;

        public SalesVisitsController(ISalesVisitsAppService salesVisitsAppService)
        {
            _salesVisitsAppService = salesVisitsAppService;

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
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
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
            }

            var viewModel = new CreateOrEditSalesVisitModalViewModel()
            {
                SalesVisit = getSalesVisitForEditOutput.SalesVisit,
                UserName = getSalesVisitForEditOutput.UserName,
                SalesCompanyName = getSalesVisitForEditOutput.SalesCompanyName,
                SalesVisitUserList = await _salesVisitsAppService.GetAllUserForTableDropdown(),
                SalesVisitSalesCompanyList = await _salesVisitsAppService.GetAllSalesCompanyForTableDropdown(),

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
       

    }
    
}