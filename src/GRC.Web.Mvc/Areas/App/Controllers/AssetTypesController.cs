//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.AssetTypes;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.CalibrationManagement;
//using GRC.CalibrationManagement.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_AssetTypes)]
//    public class AssetTypesController : GRCControllerBase
//    {
//        private readonly IAssetTypesAppService _assetTypesAppService;

//        public AssetTypesController(IAssetTypesAppService assetTypesAppService)
//        {
//            _assetTypesAppService = assetTypesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new AssetTypesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_AssetTypes_Create, AppPermissions.Pages_AssetTypes_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetAssetTypeForEditOutput getAssetTypeForEditOutput;

//				if (id.HasValue){
//					getAssetTypeForEditOutput = await _assetTypesAppService.GetAssetTypeForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getAssetTypeForEditOutput = new GetAssetTypeForEditOutput{
//						AssetType = new CreateOrEditAssetTypeDto()
//					};
//				}

//				var viewModel = new CreateOrEditAssetTypeViewModel()
//				{
//					AssetType = getAssetTypeForEditOutput.AssetType,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewAssetType(int id)
//        {
//			var getAssetTypeForViewDto = await _assetTypesAppService.GetAssetTypeForView(id);

//            var model = new AssetTypeViewModel()
//            {
//                AssetType = getAssetTypeForViewDto.AssetType
//            };

//            return View(model);
//        }


//    }
//}