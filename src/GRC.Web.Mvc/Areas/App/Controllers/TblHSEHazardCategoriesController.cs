//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEHazardCategories;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.Planning;
//using GRC.HSE.Master.Planning.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardCategories)]
//    public class TblHSEHazardCategoriesController : GRCControllerBase
//    {
//        private readonly ITblHSEHazardCategoriesAppService _tblHSEHazardCategoriesAppService;

//        public TblHSEHazardCategoriesController(ITblHSEHazardCategoriesAppService tblHSEHazardCategoriesAppService)
//        {
//            _tblHSEHazardCategoriesAppService = tblHSEHazardCategoriesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEHazardCategoriesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardCategories_Create, AppPermissions.Pages_TblHSEHazardCategories_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEHazardCategoryForEditOutput getTblHSEHazardCategoryForEditOutput;

//				if (id.HasValue){
//					getTblHSEHazardCategoryForEditOutput = await _tblHSEHazardCategoriesAppService.GetTblHSEHazardCategoryForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEHazardCategoryForEditOutput = new GetTblHSEHazardCategoryForEditOutput{
//						TblHSEHazardCategory = new CreateOrEditTblHSEHazardCategoryDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEHazardCategoryViewModel()
//				{
//					TblHSEHazardCategory = getTblHSEHazardCategoryForEditOutput.TblHSEHazardCategory,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEHazardCategory(int id)
//        {
//			var getTblHSEHazardCategoryForViewDto = await _tblHSEHazardCategoriesAppService.GetTblHSEHazardCategoryForView(id);

//            var model = new TblHSEHazardCategoryViewModel()
//            {
//                TblHSEHazardCategory = getTblHSEHazardCategoryForViewDto.TblHSEHazardCategory
//            };

//            return View(model);
//        }


//    }
//}