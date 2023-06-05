using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPIEntries;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_KPIEntries)]
    public class KPIEntriesController : GRCControllerBase
    {
        private readonly IKPIEntriesAppService _kpiEntriesAppService;

        public KPIEntriesController(IKPIEntriesAppService kpiEntriesAppService)
        {
            _kpiEntriesAppService = kpiEntriesAppService;

        }

        public ActionResult Index()
        {
            var model = new KPIEntriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Administration_KPIEntries_Create, AppPermissions.Pages_Administration_KPIEntries_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetKPIEntryForEditOutput getKPIEntryForEditOutput;

            if (id.HasValue)
            {
                getKPIEntryForEditOutput = await _kpiEntriesAppService.GetKPIEntryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getKPIEntryForEditOutput = new GetKPIEntryForEditOutput
                {
                    KPIEntry = new CreateOrEditKPIEntryDto()
                };
                getKPIEntryForEditOutput.KPIEntry.EntryDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditKPIEntryModalViewModel()
            {
                KPIEntry = getKPIEntryForEditOutput.KPIEntry,
                KPIKPIName = getKPIEntryForEditOutput.KPIKPIName,
                KPIEntryKPIList = await _kpiEntriesAppService.GetAllKPIForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewKPIEntryModal(int id)
        {
            var getKPIEntryForViewDto = await _kpiEntriesAppService.GetKPIEntryForView(id);

            var model = new KPIEntryViewModel()
            {
                KPIEntry = getKPIEntryForViewDto.KPIEntry
                ,
                KPIKPIName = getKPIEntryForViewDto.KPIKPIName

            };

            return PartialView("_ViewKPIEntryModal", model);
        }

    }
}