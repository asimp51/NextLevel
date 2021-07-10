//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEHazardSubCategories;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.Planning;
//using GRC.HSE.Master.Planning.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories)]
//    public class TblHSEHazardSubCategoriesController : GRCControllerBase
//    {
//        private readonly ITblHSEHazardSubCategoriesAppService _tblHSEHazardSubCategoriesAppService;

//        public TblHSEHazardSubCategoriesController(ITblHSEHazardSubCategoriesAppService tblHSEHazardSubCategoriesAppService)
//        {
//            _tblHSEHazardSubCategoriesAppService = tblHSEHazardSubCategoriesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEHazardSubCategoriesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories_Create, AppPermissions.Pages_TblHSEHazardSubCategories_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEHazardSubCategoryForEditOutput getTblHSEHazardSubCategoryForEditOutput;

//				if (id.HasValue){
//					getTblHSEHazardSubCategoryForEditOutput = await _tblHSEHazardSubCategoriesAppService.GetTblHSEHazardSubCategoryForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEHazardSubCategoryForEditOutput = new GetTblHSEHazardSubCategoryForEditOutput{
//						TblHSEHazardSubCategory = new CreateOrEditTblHSEHazardSubCategoryDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEHazardSubCategoryViewModel()
//				{
//					TblHSEHazardSubCategory = getTblHSEHazardSubCategoryForEditOutput.TblHSEHazardSubCategory,
//					TblHSEHazardCategoryHazardCategoryName = getTblHSEHazardSubCategoryForEditOutput.TblHSEHazardCategoryHazardCategoryName,
//					TblHSEHazardSubCategoryTblHSEHazardCategoryList = await _tblHSEHazardSubCategoriesAppService.GetAllTblHSEHazardCategoryForTableDropdown(),                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEHazardSubCategory(int id)
//        {
//			var getTblHSEHazardSubCategoryForViewDto = await _tblHSEHazardSubCategoriesAppService.GetTblHSEHazardSubCategoryForView(id);

//            var model = new TblHSEHazardSubCategoryViewModel()
//            {
//                TblHSEHazardSubCategory = getTblHSEHazardSubCategoryForViewDto.TblHSEHazardSubCategory
//                , TblHSEHazardCategoryHazardCategoryName = getTblHSEHazardSubCategoryForViewDto.TblHSEHazardCategoryHazardCategoryName 

//            };

//            return View(model);
//        }


//    }
//}