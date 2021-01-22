using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyContactCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyContactCategories)]
    public class TblHSEEmergencyContactCategoriesController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyContactCategoriesAppService _tblHSEEmergencyContactCategoriesAppService;

        public TblHSEEmergencyContactCategoriesController(ITblHSEEmergencyContactCategoriesAppService tblHSEEmergencyContactCategoriesAppService)
        {
            _tblHSEEmergencyContactCategoriesAppService = tblHSEEmergencyContactCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyContactCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyContactCategories_Create, AppPermissions.Pages_TblHSEEmergencyContactCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyContactCategoryForEditOutput getTblHSEEmergencyContactCategoryForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyContactCategoryForEditOutput = await _tblHSEEmergencyContactCategoriesAppService.GetTblHSEEmergencyContactCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyContactCategoryForEditOutput = new GetTblHSEEmergencyContactCategoryForEditOutput{
						TblHSEEmergencyContactCategory = new CreateOrEditTblHSEEmergencyContactCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyContactCategoryViewModel()
				{
					TblHSEEmergencyContactCategory = getTblHSEEmergencyContactCategoryForEditOutput.TblHSEEmergencyContactCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyContactCategory(int id)
        {
			var getTblHSEEmergencyContactCategoryForViewDto = await _tblHSEEmergencyContactCategoriesAppService.GetTblHSEEmergencyContactCategoryForView(id);

            var model = new TblHSEEmergencyContactCategoryViewModel()
            {
                TblHSEEmergencyContactCategory = getTblHSEEmergencyContactCategoryForViewDto.TblHSEEmergencyContactCategory
            };

            return View(model);
        }


    }
}