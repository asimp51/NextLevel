using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblFSPRPCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.PRP;
using GRC.FSMS.Master.PRP.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblFSPRPCategories)]
    public class TblFSPRPCategoriesController : GRCControllerBase
    {
        private readonly ITblFSPRPCategoriesAppService _tblFSPRPCategoriesAppService;

        public TblFSPRPCategoriesController(ITblFSPRPCategoriesAppService tblFSPRPCategoriesAppService)
        {
            _tblFSPRPCategoriesAppService = tblFSPRPCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblFSPRPCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblFSPRPCategories_Create, AppPermissions.Pages_TblFSPRPCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblFSPRPCategoryForEditOutput getTblFSPRPCategoryForEditOutput;

				if (id.HasValue){
					getTblFSPRPCategoryForEditOutput = await _tblFSPRPCategoriesAppService.GetTblFSPRPCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblFSPRPCategoryForEditOutput = new GetTblFSPRPCategoryForEditOutput{
						TblFSPRPCategory = new CreateOrEditTblFSPRPCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblFSPRPCategoryViewModel()
				{
					TblFSPRPCategory = getTblFSPRPCategoryForEditOutput.TblFSPRPCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblFSPRPCategory(int id)
        {
			var getTblFSPRPCategoryForViewDto = await _tblFSPRPCategoriesAppService.GetTblFSPRPCategoryForView(id);

            var model = new TblFSPRPCategoryViewModel()
            {
                TblFSPRPCategory = getTblFSPRPCategoryForViewDto.TblFSPRPCategory
            };

            return View(model);
        }


    }
}