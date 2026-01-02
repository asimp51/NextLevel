using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskAppetites;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using DevExpress.XtraCharts;
using GRC.MultiTenancy;
using GRC.Web.Session;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RiskAppetitesController : GRCControllerBase
    {
        private readonly IRiskAppetitesAppService _riskAppetitesAppService;
		private readonly IRiskTypesAppService _riskTypesAppService;
        private readonly IPerRequestSessionCache _sessionCache;

        public RiskAppetitesController(IPerRequestSessionCache sessionCache,IRiskTypesAppService riskTypesAppService,IRiskAppetitesAppService riskAppetitesAppService)
        {
            _riskAppetitesAppService = riskAppetitesAppService;
			_riskTypesAppService = riskTypesAppService;
            _sessionCache = sessionCache;
        }

        public async Task<ActionResult> Index()
        {
            var model = new RiskAppetitesViewModel
            {
                OrganizationUnitList = await _riskAppetitesAppService.GetAllOrganizationUnitForTableDropdown(),
            };

            return View(model);
        }


        public async Task<PartialViewResult> RiskType(long Id)
        {
            var model = new RiskAppetitesViewModel
            {
                RiskTypeList = await _riskTypesAppService.GetAllType(Id),
            };

            return PartialView("_RiskType", model);
        }

        public async Task<PartialViewResult> ERMCapabilityAssessment()
        {

            return PartialView("_ERMCapabilityAssessment");

        }
        public async Task<PartialViewResult> EREsclationProtocol()
        {

            return PartialView("_EREsclationProtocol");

        }

        
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRiskAppetiteForEditOutput getRiskAppetiteForEditOutput;

            if (id.HasValue)
            {
                getRiskAppetiteForEditOutput = await _riskAppetitesAppService.GetRiskAppetiteForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskAppetiteForEditOutput = new GetRiskAppetiteForEditOutput
                {
                    RiskAppetite = new CreateOrEditRiskAppetiteDto()
                };
            }

            var viewModel = new CreateOrEditRiskAppetiteModalViewModel()
            {
                RiskAppetite = getRiskAppetiteForEditOutput.RiskAppetite,
                RiskTypeTitle = getRiskAppetiteForEditOutput.RiskTypeTitle,
                RiskAppetiteRiskTypeList = await _riskAppetitesAppService.GetAllRiskTypeForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRiskAppetiteModal(int Typeid,int AppetiteId)
        {
            var getRiskAppetiteForViewDto = await _riskAppetitesAppService.GetRiskAppetiteForView(Typeid, AppetiteId);

            var model = new RiskAppetiteViewModel()
            {
                RiskAppetite = getRiskAppetiteForViewDto.RiskAppetite
                ,
                RiskTypeTitle = getRiskAppetiteForViewDto.RiskTypeTitle

            };

            return PartialView("_ViewRiskAppetiteModal", model);
        }

        public async Task<PartialViewResult> GetRiskType(long OrgId)
        {
            var model = new RiskAppetitesViewModel
            {
                RiskTypeList = await _riskTypesAppService.GetAllType(OrgId),
            };


            return PartialView("_GetRiskType", model);
        }
        public async Task<PartialViewResult> GetRiskAppetite(int AppetiteId)
        {
            var getRiskAppetiteForViewDto = await _riskAppetitesAppService.GetRiskAppetite(AppetiteId);

            var model = new RiskAppetiteViewModel()
            {
                RiskAppetite = getRiskAppetiteForViewDto.RiskAppetite
                ,
                RiskTypeTitle = getRiskAppetiteForViewDto.RiskTypeTitle

            };

            return PartialView("_GetRiskAppetite", model);
        }

        public async Task<PartialViewResult> GetStrategyHub(long Id,bool IsSummary)
        {
            var model = await _riskAppetitesAppService.GetStrategyHub(Id);
            ViewBag.IsSummary = IsSummary;            
            return PartialView("_GetStrategyHub", model);
        }
        public async Task<PartialViewResult> GetSingleStrategyHub(int TypeId)
        {
            var model = await _riskAppetitesAppService.GetSingleStrategyHub(TypeId);


            return PartialView("_GetSingleStrategyHub", model);
        }

        public async Task<PartialViewResult> RiskSummery(bool IsContainer)
        {
            var model = new RiskAppetiteViewModel();
            ViewBag.IsContainer = IsContainer;
            model.LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync();

            return PartialView("_RiskSummery", model);
        }

    }
}