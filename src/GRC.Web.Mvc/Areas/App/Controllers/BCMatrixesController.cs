using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCMatrixes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCMatrixes)]
    public class BCMatrixesController : GRCControllerBase
    {
        private readonly IBCMatrixesAppService _bcMatrixesAppService;

        public BCMatrixesController(IBCMatrixesAppService bcMatrixesAppService)
        {
            _bcMatrixesAppService = bcMatrixesAppService;

        }

        public ActionResult Index()
        {
            var model = new BCMatrixesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCMatrixes_Create, AppPermissions.Pages_BCMatrixes_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCMatrixForEditOutput getBCMatrixForEditOutput;

            if (id.HasValue)
            {
                getBCMatrixForEditOutput = await _bcMatrixesAppService.GetBCMatrixForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCMatrixForEditOutput = new GetBCMatrixForEditOutput
                {
                    BCMatrix = new CreateOrEditBCMatrixDto()
                };
            }
            var viewModel = new CreateOrEditBCMatrixModalViewModel()
            {
                BCMatrix = getBCMatrixForEditOutput.BCMatrix,
                MatrixData  = getBCMatrixForEditOutput.BCMatrix.JsonData==null ? null : JsonConvert.DeserializeObject<List<MatrixData>>(getBCMatrixForEditOutput.BCMatrix.JsonData)

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}