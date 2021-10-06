using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSIssueCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.OrganizationContext;
using GRC.QMS.Master.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSIssueCategories)]
    public class TblQMSIssueCategoriesController : GRCControllerBase
    {
        private readonly ITblQMSIssueCategoriesAppService _tblQMSIssueCategoriesAppService;

        public TblQMSIssueCategoriesController(ITblQMSIssueCategoriesAppService tblQMSIssueCategoriesAppService)
        {
            _tblQMSIssueCategoriesAppService = tblQMSIssueCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSIssueCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TblQMSIssueCategories_Create, AppPermissions.Pages_TblQMSIssueCategories_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTblQMSIssueCategoryForEditOutput getTblQMSIssueCategoryForEditOutput;

				if (id.HasValue){
					getTblQMSIssueCategoryForEditOutput = await _tblQMSIssueCategoriesAppService.GetTblQMSIssueCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSIssueCategoryForEditOutput = new GetTblQMSIssueCategoryForEditOutput{
						TblQMSIssueCategory = new CreateOrEditTblQMSIssueCategoryDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSIssueCategoryModalViewModel()
				{
					TblQMSIssueCategory = getTblQMSIssueCategoryForEditOutput.TblQMSIssueCategory,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTblQMSIssueCategoryModal(int id)
        {
			var getTblQMSIssueCategoryForViewDto = await _tblQMSIssueCategoriesAppService.GetTblQMSIssueCategoryForView(id);

            var model = new TblQMSIssueCategoryViewModel()
            {
                TblQMSIssueCategory = getTblQMSIssueCategoryForViewDto.TblQMSIssueCategory
            };

            return PartialView("_ViewTblQMSIssueCategoryModal", model);
        }


    }
}