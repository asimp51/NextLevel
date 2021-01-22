using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblITIncidentCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ISMS.Master;
using GRC.ISMS.Master.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblITIncidentCategories)]
    public class TblITIncidentCategoriesController : GRCControllerBase
    {
        private readonly ITblITIncidentCategoriesAppService _tblITIncidentCategoriesAppService;

        public TblITIncidentCategoriesController(ITblITIncidentCategoriesAppService tblITIncidentCategoriesAppService)
        {
            _tblITIncidentCategoriesAppService = tblITIncidentCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblITIncidentCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblITIncidentCategories_Create, AppPermissions.Pages_TblITIncidentCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblITIncidentCategoryForEditOutput getTblITIncidentCategoryForEditOutput;

				if (id.HasValue){
					getTblITIncidentCategoryForEditOutput = await _tblITIncidentCategoriesAppService.GetTblITIncidentCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblITIncidentCategoryForEditOutput = new GetTblITIncidentCategoryForEditOutput{
						TblITIncidentCategory = new CreateOrEditTblITIncidentCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblITIncidentCategoryViewModel()
				{
					TblITIncidentCategory = getTblITIncidentCategoryForEditOutput.TblITIncidentCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblITIncidentCategory(int id)
        {
			var getTblITIncidentCategoryForViewDto = await _tblITIncidentCategoriesAppService.GetTblITIncidentCategoryForView(id);

            var model = new TblITIncidentCategoryViewModel()
            {
                TblITIncidentCategory = getTblITIncidentCategoryForViewDto.TblITIncidentCategory
            };

            return View(model);
        }


    }
}