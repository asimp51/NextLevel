using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditScheduleDepartmentses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditScheduleDepartmentses)]
    public class InternalAuditScheduleDepartmentsesController : GRCControllerBase
    {
        private readonly IInternalAuditScheduleDepartmentsesAppService _internalAuditScheduleDepartmentsesAppService;

        public InternalAuditScheduleDepartmentsesController(IInternalAuditScheduleDepartmentsesAppService internalAuditScheduleDepartmentsesAppService)
        {
            _internalAuditScheduleDepartmentsesAppService = internalAuditScheduleDepartmentsesAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditScheduleDepartmentsesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Create, AppPermissions.Pages_InternalAuditScheduleDepartmentses_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditScheduleDepartmentsForEditOutput getInternalAuditScheduleDepartmentsForEditOutput;

				if (id.HasValue){
					getInternalAuditScheduleDepartmentsForEditOutput = await _internalAuditScheduleDepartmentsesAppService.GetInternalAuditScheduleDepartmentsForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditScheduleDepartmentsForEditOutput = new GetInternalAuditScheduleDepartmentsForEditOutput{
						InternalAuditScheduleDepartments = new CreateOrEditInternalAuditScheduleDepartmentsDto()
					};
				}

				var viewModel = new CreateOrEditInternalAuditScheduleDepartmentsViewModel()
				{
					InternalAuditScheduleDepartments = getInternalAuditScheduleDepartmentsForEditOutput.InternalAuditScheduleDepartments,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalAuditScheduleDepartments(int id)
        {
			var getInternalAuditScheduleDepartmentsForViewDto = await _internalAuditScheduleDepartmentsesAppService.GetInternalAuditScheduleDepartmentsForView(id);

            var model = new InternalAuditScheduleDepartmentsViewModel()
            {
                InternalAuditScheduleDepartments = getInternalAuditScheduleDepartmentsForViewDto.InternalAuditScheduleDepartments
            };

            return View(model);
        }


    }
}