//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.Equipments;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.CalibrationManagement;
//using GRC.CalibrationManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_Equipments)]
//    public class EquipmentsController : GRCControllerBase
//    {
//        private readonly IEquipmentsAppService _equipmentsAppService;

//        public EquipmentsController(IEquipmentsAppService equipmentsAppService)
//        {
//            _equipmentsAppService = equipmentsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new EquipmentsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_Equipments_Create, AppPermissions.Pages_Equipments_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetEquipmentForEditOutput getEquipmentForEditOutput;

//				if (id.HasValue){
//					getEquipmentForEditOutput = await _equipmentsAppService.GetEquipmentForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getEquipmentForEditOutput = new GetEquipmentForEditOutput{
//						Equipment = new CreateOrEditEquipmentDto()
//					};
//				getEquipmentForEditOutput.Equipment.PurchaseDate = DateTime.Now;
//				}

//				var viewModel = new CreateOrEditEquipmentViewModel()
//				{
//					Equipment = getEquipmentForEditOutput.Equipment,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewEquipment(int id)
//        {
//			var getEquipmentForViewDto = await _equipmentsAppService.GetEquipmentForView(id);

//            var model = new EquipmentViewModel()
//            {
//                Equipment = getEquipmentForViewDto.Equipment
//            };

//            return View(model);
//        }


//    }
//}