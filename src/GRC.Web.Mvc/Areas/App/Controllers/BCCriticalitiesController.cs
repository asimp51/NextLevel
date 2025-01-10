using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCCriticalities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCCriticalities)]
    public class BCCriticalitiesController : GRCControllerBase
    {
        private readonly IBCCriticalitiesAppService _bcCriticalitiesAppService;

        public BCCriticalitiesController(IBCCriticalitiesAppService bcCriticalitiesAppService)
        {
            _bcCriticalitiesAppService = bcCriticalitiesAppService;

        }

        public ActionResult Index()
        {
            var model = new BCCriticalitiesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCCriticalities_Create, AppPermissions.Pages_BCCriticalities_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCCriticalityForEditOutput getBCCriticalityForEditOutput;

            if (id.HasValue)
            {
                getBCCriticalityForEditOutput = await _bcCriticalitiesAppService.GetBCCriticalityForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCCriticalityForEditOutput = new GetBCCriticalityForEditOutput
                {
                    BCCriticality = new CreateOrEditBCCriticalityDto()
                };
            }

            var viewModel = new CreateOrEditBCCriticalityModalViewModel()
            {
                BCCriticality = getBCCriticalityForEditOutput.BCCriticality,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }



        public async Task<PartialViewResult> UpdateROM()
        {
            GetBCCriticalityForEditOutput getBCCriticalityForEditOutput;

           
                getBCCriticalityForEditOutput = await _bcCriticalitiesAppService.GetAllBCCriticality();
            
            var viewModel = new CreateOrEditBCCriticalityModalViewModel()
            {
                BCCriticalities = getBCCriticalityForEditOutput.BCCriticalities,

            };

            return PartialView("_UpdateROM", viewModel);
        }
    }
}