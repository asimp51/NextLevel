//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.EstimatesLossValues;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.RiskManagement;
//using GRC.RiskManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_EstimatesLossValues)]
//    public class EstimatesLossValuesController : GRCControllerBase
//    {
//        private readonly IEstimatesLossValuesAppService _estimatesLossValuesAppService;

//        public EstimatesLossValuesController(IEstimatesLossValuesAppService estimatesLossValuesAppService)
//        {
//            _estimatesLossValuesAppService = estimatesLossValuesAppService;

//        }

//        public ActionResult Index()
//        {
//            var model = new EstimatesLossValuesViewModel
//            {
//                FilterText = ""
//            };

//            return View(model);
//        }

//        [AbpMvcAuthorize(AppPermissions.Pages_EstimatesLossValues_Create, AppPermissions.Pages_EstimatesLossValues_Edit)]
//        public async Task<PartialViewResult> CreateOrEditModal(int? id)
//        {
//            GetEstimatesLossValueForEditOutput getEstimatesLossValueForEditOutput;

//            if (id.HasValue)
//            {
//                getEstimatesLossValueForEditOutput = await _estimatesLossValuesAppService.GetEstimatesLossValueForEdit(new EntityDto { Id = (int)id });
//            }
//            else
//            {
//                getEstimatesLossValueForEditOutput = new GetEstimatesLossValueForEditOutput
//                {
//                    EstimatesLossValue = new CreateOrEditEstimatesLossValueDto()
//                };
//            }

//            var viewModel = new CreateOrEditEstimatesLossValueModalViewModel()
//            {
//                EstimatesLossValue = getEstimatesLossValueForEditOutput.EstimatesLossValue,

//            };

//            return PartialView("_CreateOrEditModal", viewModel);
//        }

//        public async Task<PartialViewResult> ViewEstimatesLossValueModal(int id)
//        {
//            var getEstimatesLossValueForViewDto = await _estimatesLossValuesAppService.GetEstimatesLossValueForView(id);

//            var model = new EstimatesLossValueViewModel()
//            {
//                EstimatesLossValue = getEstimatesLossValueForViewDto.EstimatesLossValue
//            };

//            return PartialView("_ViewEstimatesLossValueModal", model);
//        }

//    }
//}