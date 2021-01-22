using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEIncidentCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEIncidentCategories)]
    public class TblHSEIncidentCategoriesController : GRCControllerBase
    {
        private readonly ITblHSEIncidentCategoriesAppService _tblHSEIncidentCategoriesAppService;

        public TblHSEIncidentCategoriesController(ITblHSEIncidentCategoriesAppService tblHSEIncidentCategoriesAppService)
        {
            _tblHSEIncidentCategoriesAppService = tblHSEIncidentCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEIncidentCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEIncidentCategories_Create, AppPermissions.Pages_TblHSEIncidentCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEIncidentCategoryForEditOutput getTblHSEIncidentCategoryForEditOutput;

				if (id.HasValue){
					getTblHSEIncidentCategoryForEditOutput = await _tblHSEIncidentCategoriesAppService.GetTblHSEIncidentCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEIncidentCategoryForEditOutput = new GetTblHSEIncidentCategoryForEditOutput{
						TblHSEIncidentCategory = new CreateOrEditTblHSEIncidentCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEIncidentCategoryViewModel()
				{
					TblHSEIncidentCategory = getTblHSEIncidentCategoryForEditOutput.TblHSEIncidentCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEIncidentCategory(int id)
        {
			var getTblHSEIncidentCategoryForViewDto = await _tblHSEIncidentCategoriesAppService.GetTblHSEIncidentCategoryForView(id);

            var model = new TblHSEIncidentCategoryViewModel()
            {
                TblHSEIncidentCategory = getTblHSEIncidentCategoryForViewDto.TblHSEIncidentCategory
            };

            return View(model);
        }


    }
}