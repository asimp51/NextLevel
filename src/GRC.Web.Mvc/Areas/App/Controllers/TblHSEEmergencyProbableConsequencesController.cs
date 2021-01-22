using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyProbableConsequences;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableConsequences)]
    public class TblHSEEmergencyProbableConsequencesController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyProbableConsequencesAppService _tblHSEEmergencyProbableConsequencesAppService;

        public TblHSEEmergencyProbableConsequencesController(ITblHSEEmergencyProbableConsequencesAppService tblHSEEmergencyProbableConsequencesAppService)
        {
            _tblHSEEmergencyProbableConsequencesAppService = tblHSEEmergencyProbableConsequencesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyProbableConsequencesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Create, AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyProbableConsequenceForEditOutput getTblHSEEmergencyProbableConsequenceForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyProbableConsequenceForEditOutput = await _tblHSEEmergencyProbableConsequencesAppService.GetTblHSEEmergencyProbableConsequenceForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyProbableConsequenceForEditOutput = new GetTblHSEEmergencyProbableConsequenceForEditOutput{
						TblHSEEmergencyProbableConsequence = new CreateOrEditTblHSEEmergencyProbableConsequenceDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyProbableConsequenceViewModel()
				{
					TblHSEEmergencyProbableConsequence = getTblHSEEmergencyProbableConsequenceForEditOutput.TblHSEEmergencyProbableConsequence,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyProbableConsequence(int id)
        {
			var getTblHSEEmergencyProbableConsequenceForViewDto = await _tblHSEEmergencyProbableConsequencesAppService.GetTblHSEEmergencyProbableConsequenceForView(id);

            var model = new TblHSEEmergencyProbableConsequenceViewModel()
            {
                TblHSEEmergencyProbableConsequence = getTblHSEEmergencyProbableConsequenceForViewDto.TblHSEEmergencyProbableConsequence
            };

            return View(model);
        }


    }
}