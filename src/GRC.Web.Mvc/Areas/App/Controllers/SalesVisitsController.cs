using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Runtime.Session;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using GRC.Web.Areas.App.Models.SalesVisits;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly IRepository<SalesCompany> _salesCompanyRepository;
        private readonly UserManager _userManager;
        public SalesVisitsController(ISalesVisitsAppService salesVisitsAppService, ISalesAreasAppService salesAreasAppService, IRepository<SalesService> salesServiceRepository, IRepository<SalesCompany> salesCompanyRepository, UserManager userManager)
        {
            _salesVisitsAppService = salesVisitsAppService;
            _salesAreasAppService = salesAreasAppService;
            _salesServiceRepository = salesServiceRepository;
            _salesCompanyRepository = salesCompanyRepository;
            _userManager = userManager;
        }

        public ActionResult Index()
        {
            string userName = "";
            if (AbpSession.UserId.HasValue)
            {
                var user = _userManager.GetUserById(AbpSession.GetUserId());
                userName = $"{user.Name} {user.Surname}";
            }

            var model = new SalesVisitsViewModel
            {
                FilterText = "",
                CurrentUserId = AbpSession.UserId,
                CurrentUserName = userName
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesVisits_Create, AppPermissions.Pages_SalesVisits_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? salesCompanyId = null, string visitDate = null, int? parentId = null)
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
                if (parentId.HasValue)
                {
                    getSalesVisitForEditOutput.SalesVisit.ParentId = parentId;
                }
            }

            // Look up SalesAreaId and PipelineStatus from company
            int? selectedSalesAreaId = null;
            int? currentPipelineStatus = null;
            var companyId = getSalesVisitForEditOutput.SalesVisit.SalesCompanyId;
            if (companyId.HasValue)
            {
                var company = await _salesCompanyRepository.FirstOrDefaultAsync(companyId.Value);
                if (company != null)
                {
                    selectedSalesAreaId = company.SalesAreaId;
                    currentPipelineStatus = company.PipelineStatus;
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
                SelectedSalesAreaId = selectedSalesAreaId,
                CurrentCompanyPipelineStatus = currentPipelineStatus,
                Currencies = await _salesVisitsAppService.GetAllCurrenciesForDropdown(),
            };

            // Pass current user info for notes timeline
            if (AbpSession.UserId.HasValue)
            {
                var currentUser = _userManager.GetUserById(AbpSession.GetUserId());
                ViewBag.CurrentUserId = AbpSession.UserId;
                ViewBag.CurrentUserName = $"{currentUser.Name} {currentUser.Surname}";
            }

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

        public ActionResult DailyPerformanceModal(string date, int? planId)
        {
            ViewBag.SelectedDate = date;
            ViewBag.PlanId = planId;
            return PartialView("_DailyPerformanceModal");
        }

        public ActionResult SalesLandingPage()
        {
            return View();
        }

    }
    
}