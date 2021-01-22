using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyProbableOccurrences;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences)]
    public class TblHSEEmergencyProbableOccurrencesController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyProbableOccurrencesAppService _tblHSEEmergencyProbableOccurrencesAppService;

        public TblHSEEmergencyProbableOccurrencesController(ITblHSEEmergencyProbableOccurrencesAppService tblHSEEmergencyProbableOccurrencesAppService)
        {
            _tblHSEEmergencyProbableOccurrencesAppService = tblHSEEmergencyProbableOccurrencesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyProbableOccurrencesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Create, AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyProbableOccurrenceForEditOutput getTblHSEEmergencyProbableOccurrenceForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyProbableOccurrenceForEditOutput = await _tblHSEEmergencyProbableOccurrencesAppService.GetTblHSEEmergencyProbableOccurrenceForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyProbableOccurrenceForEditOutput = new GetTblHSEEmergencyProbableOccurrenceForEditOutput{
						TblHSEEmergencyProbableOccurrence = new CreateOrEditTblHSEEmergencyProbableOccurrenceDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyProbableOccurrenceViewModel()
				{
					TblHSEEmergencyProbableOccurrence = getTblHSEEmergencyProbableOccurrenceForEditOutput.TblHSEEmergencyProbableOccurrence,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyProbableOccurrence(int id)
        {
			var getTblHSEEmergencyProbableOccurrenceForViewDto = await _tblHSEEmergencyProbableOccurrencesAppService.GetTblHSEEmergencyProbableOccurrenceForView(id);

            var model = new TblHSEEmergencyProbableOccurrenceViewModel()
            {
                TblHSEEmergencyProbableOccurrence = getTblHSEEmergencyProbableOccurrenceForViewDto.TblHSEEmergencyProbableOccurrence
            };

            return View(model);
        }


    }
}