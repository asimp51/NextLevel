using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCMSTerms;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCMSTerms)]
    public class BCMSTermsController : GRCControllerBase
    {
        private readonly IBCMSTermsAppService _bcmsTermsAppService;

        public BCMSTermsController(IBCMSTermsAppService bcmsTermsAppService)
        {
            _bcmsTermsAppService = bcmsTermsAppService;

        }

        public ActionResult Index()
        {
            var model = new BCMSTermsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCMSTerms_Create, AppPermissions.Pages_BCMSTerms_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCMSTermForEditOutput getBCMSTermForEditOutput;

            if (id.HasValue)
            {
                getBCMSTermForEditOutput = await _bcmsTermsAppService.GetBCMSTermForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCMSTermForEditOutput = new GetBCMSTermForEditOutput
                {
                    BCMSTerm = new CreateOrEditBCMSTermDto()
                };
            }

            var viewModel = new CreateOrEditBCMSTermModalViewModel()
            {
                BCMSTerm = getBCMSTermForEditOutput.BCMSTerm,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}