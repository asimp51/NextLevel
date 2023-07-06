using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RecordGroupTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RecordGroupTypes)]
    public class RecordGroupTypesController : GRCControllerBase
    {
        private readonly IRecordGroupTypesAppService _recordGroupTypesAppService;

        public RecordGroupTypesController(IRecordGroupTypesAppService recordGroupTypesAppService)
        {
            _recordGroupTypesAppService = recordGroupTypesAppService;

        }

        public ActionResult Index()
        {
            var model = new RecordGroupTypesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_RecordGroupTypes_Create, AppPermissions.Pages_RecordGroupTypes_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRecordGroupTypeForEditOutput getRecordGroupTypeForEditOutput;

            if (id.HasValue)
            {
                getRecordGroupTypeForEditOutput = await _recordGroupTypesAppService.GetRecordGroupTypeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRecordGroupTypeForEditOutput = new GetRecordGroupTypeForEditOutput
                {
                    RecordGroupType = new CreateOrEditRecordGroupTypeDto()
                };
            }

            var viewModel = new CreateOrEditRecordGroupTypeModalViewModel()
            {
                RecordGroupType = getRecordGroupTypeForEditOutput.RecordGroupType,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRecordGroupTypeModal(int id)
        {
            var getRecordGroupTypeForViewDto = await _recordGroupTypesAppService.GetRecordGroupTypeForView(id);

            var model = new RecordGroupTypeViewModel()
            {
                RecordGroupType = getRecordGroupTypeForViewDto.RecordGroupType
            };

            return PartialView("_ViewRecordGroupTypeModal", model);
        }

    }
}