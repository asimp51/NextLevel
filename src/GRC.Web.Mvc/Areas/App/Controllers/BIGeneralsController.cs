//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.BIGenerals;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.BCM;
//using GRC.BCM.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_BIGenerals)]
//    public class BIGeneralsController : GRCControllerBase
//    {
//        private readonly IBIGeneralsAppService _biGeneralsAppService;

//        public BIGeneralsController(IBIGeneralsAppService biGeneralsAppService)
//        {
//            _biGeneralsAppService = biGeneralsAppService;

//        }

//        public ActionResult Index()
//        {
//            var model = new BIGeneralsViewModel
//            {
//                FilterText = ""
//            };

//            return View(model);
//        }

//        [AbpMvcAuthorize(AppPermissions.Pages_BIGenerals_Create, AppPermissions.Pages_BIGenerals_Edit)]
//        public async Task<PartialViewResult> CreateOrEditModal(int? id)
//        {
//            GetBIGeneralForEditOutput getBIGeneralForEditOutput;

//            if (id.HasValue)
//            {
//                getBIGeneralForEditOutput = await _biGeneralsAppService.GetBIGeneralForEdit((int)id);
//            }
//            else
//            {
//                getBIGeneralForEditOutput = new GetBIGeneralForEditOutput
//                {
//                    BIGeneral = new CreateOrEditBIGeneralDto()
//                };
//            }

//            var viewModel = new CreateOrEditBIGeneralModalViewModel()
//            {
//                BIGeneral = getBIGeneralForEditOutput.BIGeneral,
//                UserName = getBIGeneralForEditOutput.UserName,
//                BIProcessTitle = getBIGeneralForEditOutput.BIProcessTitle,
//                BIGeneralUserList = await _biGeneralsAppService.GetAllUserForTableDropdown(),
//                BIGeneralBIProcessList = await _biGeneralsAppService.GetAllBIProcessForTableDropdown(),

//            };

//            return PartialView("_CreateOrEditModal", viewModel);
//        }

//    }
//}