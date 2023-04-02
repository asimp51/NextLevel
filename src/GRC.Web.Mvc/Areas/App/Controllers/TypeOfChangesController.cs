using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TypeOfChanges;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TypeOfChanges)]
    public class TypeOfChangesController : GRCControllerBase
    {
        private readonly ITypeOfChangesAppService _typeOfChangesAppService;

        public TypeOfChangesController(ITypeOfChangesAppService typeOfChangesAppService)
        {
            _typeOfChangesAppService = typeOfChangesAppService;

        }

        public ActionResult Index()
        {
            var model = new TypeOfChangesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_TypeOfChanges_Create, AppPermissions.Pages_TypeOfChanges_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetTypeOfChangeForEditOutput getTypeOfChangeForEditOutput;

            if (id.HasValue)
            {
                getTypeOfChangeForEditOutput = await _typeOfChangesAppService.GetTypeOfChangeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTypeOfChangeForEditOutput = new GetTypeOfChangeForEditOutput
                {
                    TypeOfChange = new CreateOrEditTypeOfChangeDto()
                };
            }

            var viewModel = new CreateOrEditTypeOfChangeModalViewModel()
            {
                TypeOfChange = getTypeOfChangeForEditOutput.TypeOfChange,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewTypeOfChangeModal(int id)
        {
            var getTypeOfChangeForViewDto = await _typeOfChangesAppService.GetTypeOfChangeForView(id);

            var model = new TypeOfChangeViewModel()
            {
                TypeOfChange = getTypeOfChangeForViewDto.TypeOfChange
            };

            return PartialView("_ViewTypeOfChangeModal", model);
        }

    }
}