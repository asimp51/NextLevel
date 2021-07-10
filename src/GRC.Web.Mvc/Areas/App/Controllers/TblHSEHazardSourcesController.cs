//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.TblHSEHazardSources;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.HSE.Master.Planning;
//using GRC.HSE.Master.Planning.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardSources)]
//    public class TblHSEHazardSourcesController : GRCControllerBase
//    {
//        private readonly ITblHSEHazardSourcesAppService _tblHSEHazardSourcesAppService;

//        public TblHSEHazardSourcesController(ITblHSEHazardSourcesAppService tblHSEHazardSourcesAppService)
//        {
//            _tblHSEHazardSourcesAppService = tblHSEHazardSourcesAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new TblHSEHazardSourcesViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_TblHSEHazardSources_Create, AppPermissions.Pages_TblHSEHazardSources_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetTblHSEHazardSourceForEditOutput getTblHSEHazardSourceForEditOutput;

//				if (id.HasValue){
//					getTblHSEHazardSourceForEditOutput = await _tblHSEHazardSourcesAppService.GetTblHSEHazardSourceForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getTblHSEHazardSourceForEditOutput = new GetTblHSEHazardSourceForEditOutput{
//						TblHSEHazardSource = new CreateOrEditTblHSEHazardSourceDto()
//					};
//				}

//				var viewModel = new CreateOrEditTblHSEHazardSourceViewModel()
//				{
//					TblHSEHazardSource = getTblHSEHazardSourceForEditOutput.TblHSEHazardSource,                
//				};

//				return View(viewModel);
//			}
			

//        public async Task<ActionResult> ViewTblHSEHazardSource(int id)
//        {
//			var getTblHSEHazardSourceForViewDto = await _tblHSEHazardSourcesAppService.GetTblHSEHazardSourceForView(id);

//            var model = new TblHSEHazardSourceViewModel()
//            {
//                TblHSEHazardSource = getTblHSEHazardSourceForViewDto.TblHSEHazardSource
//            };

//            return View(model);
//        }


//    }
//}