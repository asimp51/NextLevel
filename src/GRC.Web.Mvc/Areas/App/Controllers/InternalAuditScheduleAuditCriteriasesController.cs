using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditScheduleAuditCriteriases;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases)]
    public class InternalAuditScheduleAuditCriteriasesController : GRCControllerBase
    {
        private readonly IInternalAuditScheduleAuditCriteriasesAppService _internalAuditScheduleAuditCriteriasesAppService;

        public InternalAuditScheduleAuditCriteriasesController(IInternalAuditScheduleAuditCriteriasesAppService internalAuditScheduleAuditCriteriasesAppService)
        {
            _internalAuditScheduleAuditCriteriasesAppService = internalAuditScheduleAuditCriteriasesAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditScheduleAuditCriteriasesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Create, AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditScheduleAuditCriteriasForEditOutput getInternalAuditScheduleAuditCriteriasForEditOutput;

				if (id.HasValue){
					getInternalAuditScheduleAuditCriteriasForEditOutput = await _internalAuditScheduleAuditCriteriasesAppService.GetInternalAuditScheduleAuditCriteriasForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditScheduleAuditCriteriasForEditOutput = new GetInternalAuditScheduleAuditCriteriasForEditOutput{
						InternalAuditScheduleAuditCriterias = new CreateOrEditInternalAuditScheduleAuditCriteriasDto()
					};
				}

				var viewModel = new CreateOrEditInternalAuditScheduleAuditCriteriasViewModel()
				{
					InternalAuditScheduleAuditCriterias = getInternalAuditScheduleAuditCriteriasForEditOutput.InternalAuditScheduleAuditCriterias,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalAuditScheduleAuditCriterias(int id)
        {
			var getInternalAuditScheduleAuditCriteriasForViewDto = await _internalAuditScheduleAuditCriteriasesAppService.GetInternalAuditScheduleAuditCriteriasForView(id);

            var model = new InternalAuditScheduleAuditCriteriasViewModel()
            {
                InternalAuditScheduleAuditCriterias = getInternalAuditScheduleAuditCriteriasForViewDto.InternalAuditScheduleAuditCriterias
            };

            return View(model);
        }


    }
}