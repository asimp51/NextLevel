using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblFSItems;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblFSItems)]
    public class TblFSItemsController : GRCControllerBase
    {
        private readonly ITblFSItemsAppService _tblFSItemsAppService;

        public TblFSItemsController(ITblFSItemsAppService tblFSItemsAppService)
        {
            _tblFSItemsAppService = tblFSItemsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblFSItemsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblFSItems_Create, AppPermissions.Pages_TblFSItems_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblFSItemForEditOutput getTblFSItemForEditOutput;

				if (id.HasValue){
					getTblFSItemForEditOutput = await _tblFSItemsAppService.GetTblFSItemForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblFSItemForEditOutput = new GetTblFSItemForEditOutput{
						TblFSItem = new CreateOrEditTblFSItemDto()
					};
				}

				var viewModel = new CreateOrEditTblFSItemViewModel()
				{
					TblFSItem = getTblFSItemForEditOutput.TblFSItem,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblFSItem(int id)
        {
			var getTblFSItemForViewDto = await _tblFSItemsAppService.GetTblFSItemForView(id);

            var model = new TblFSItemViewModel()
            {
                TblFSItem = getTblFSItemForViewDto.TblFSItem
            };

            return View(model);
        }


    }
}