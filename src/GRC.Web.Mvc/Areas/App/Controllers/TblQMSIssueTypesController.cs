using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSIssueTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.OrganizationContext;
using GRC.QMS.Master.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSIssueTypes)]
    public class TblQMSIssueTypesController : GRCControllerBase
    {
        private readonly ITblQMSIssueTypesAppService _tblQMSIssueTypesAppService;

        public TblQMSIssueTypesController(ITblQMSIssueTypesAppService tblQMSIssueTypesAppService)
        {
            _tblQMSIssueTypesAppService = tblQMSIssueTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSIssueTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TblQMSIssueTypes_Create, AppPermissions.Pages_TblQMSIssueTypes_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTblQMSIssueTypeForEditOutput getTblQMSIssueTypeForEditOutput;

				if (id.HasValue){
					getTblQMSIssueTypeForEditOutput = await _tblQMSIssueTypesAppService.GetTblQMSIssueTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSIssueTypeForEditOutput = new GetTblQMSIssueTypeForEditOutput{
						TblQMSIssueType = new CreateOrEditTblQMSIssueTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSIssueTypeModalViewModel()
				{
					TblQMSIssueType = getTblQMSIssueTypeForEditOutput.TblQMSIssueType,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTblQMSIssueTypeModal(int id)
        {
			var getTblQMSIssueTypeForViewDto = await _tblQMSIssueTypesAppService.GetTblQMSIssueTypeForView(id);

            var model = new TblQMSIssueTypeViewModel()
            {
                TblQMSIssueType = getTblQMSIssueTypeForViewDto.TblQMSIssueType
            };

            return PartialView("_ViewTblQMSIssueTypeModal", model);
        }


    }
}