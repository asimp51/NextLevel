using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmployeeCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmployeeCategories)]
    public class TblHSEEmployeeCategoriesController : GRCControllerBase
    {
        private readonly ITblHSEEmployeeCategoriesAppService _tblHSEEmployeeCategoriesAppService;

        public TblHSEEmployeeCategoriesController(ITblHSEEmployeeCategoriesAppService tblHSEEmployeeCategoriesAppService)
        {
            _tblHSEEmployeeCategoriesAppService = tblHSEEmployeeCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmployeeCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmployeeCategories_Create, AppPermissions.Pages_TblHSEEmployeeCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmployeeCategoryForEditOutput getTblHSEEmployeeCategoryForEditOutput;

				if (id.HasValue){
					getTblHSEEmployeeCategoryForEditOutput = await _tblHSEEmployeeCategoriesAppService.GetTblHSEEmployeeCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmployeeCategoryForEditOutput = new GetTblHSEEmployeeCategoryForEditOutput{
						TblHSEEmployeeCategory = new CreateOrEditTblHSEEmployeeCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmployeeCategoryViewModel()
				{
					TblHSEEmployeeCategory = getTblHSEEmployeeCategoryForEditOutput.TblHSEEmployeeCategory,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmployeeCategory(int id)
        {
			var getTblHSEEmployeeCategoryForViewDto = await _tblHSEEmployeeCategoriesAppService.GetTblHSEEmployeeCategoryForView(id);

            var model = new TblHSEEmployeeCategoryViewModel()
            {
                TblHSEEmployeeCategory = getTblHSEEmployeeCategoryForViewDto.TblHSEEmployeeCategory
            };

            return View(model);
        }


    }
}