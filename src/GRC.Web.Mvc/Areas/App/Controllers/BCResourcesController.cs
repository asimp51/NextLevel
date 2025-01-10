using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCResources;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Inspection.Dtos;
using System.Linq;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCResources)]
    public class BCResourcesController : GRCControllerBase
    {
        private readonly IBCResourcesAppService _bcResourcesAppService;

        public BCResourcesController(IBCResourcesAppService bcResourcesAppService)
        {
            _bcResourcesAppService = bcResourcesAppService;

        }

        public ActionResult Index()
        {
            var model = new BCResourcesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [HttpPost]
        public async Task<PartialViewResult> SelectIcon()
        {

            return PartialView("_SelectIcon");
        }
        [HttpPost]
        public async Task<PartialViewResult> GetResources()
        {
            GetBCResourceForEditOutput getBCResourceForEditOutput;

           
           getBCResourceForEditOutput = await _bcResourcesAppService.GetBCAllResource();
           

            var viewModel = new CreateOrEditBCResourceModalViewModel()
            {
                BCResources = getBCResourceForEditOutput.BCResources,

            };

            return PartialView("_GetResources", viewModel);
        }
        

        [AbpMvcAuthorize(AppPermissions.Pages_BCResources_Create, AppPermissions.Pages_BCResources_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCResourceForEditOutput getBCResourceForEditOutput;

            if (id.HasValue)
            {
                getBCResourceForEditOutput = await _bcResourcesAppService.GetBCResourceForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCResourceForEditOutput = new GetBCResourceForEditOutput
                {
                    BCResource = new CreateOrEditBCResourceDto()
                };
            }

            var viewModel = new CreateOrEditBCResourceModalViewModel()
            {
                BCResource = getBCResourceForEditOutput.BCResource,
                BCSubResources = getBCResourceForEditOutput.BCResource.Subcategory != null ? getBCResourceForEditOutput.BCResource.Subcategory.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
            };
            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}