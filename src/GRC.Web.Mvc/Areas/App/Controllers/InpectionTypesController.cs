using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InpectionTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InpectionTypes)]
    public class InpectionTypesController : GRCControllerBase
    {
        private readonly IInpectionTypesAppService _inpectionTypesAppService;

        public InpectionTypesController(IInpectionTypesAppService inpectionTypesAppService)
        {
            _inpectionTypesAppService = inpectionTypesAppService;

        }

        public ActionResult Index()
        {
            var model = new InpectionTypesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_InpectionTypes_Create, AppPermissions.Pages_InpectionTypes_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetInpectionTypeForEditOutput getInpectionTypeForEditOutput;

            if (id.HasValue)
            {
                getInpectionTypeForEditOutput = await _inpectionTypesAppService.GetInpectionTypeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getInpectionTypeForEditOutput = new GetInpectionTypeForEditOutput
                {
                    InpectionType = new CreateOrEditInpectionTypeDto()
                };
            }

            var viewModel = new CreateOrEditInpectionTypeModalViewModel()
            {
                InpectionType = getInpectionTypeForEditOutput.InpectionType,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}