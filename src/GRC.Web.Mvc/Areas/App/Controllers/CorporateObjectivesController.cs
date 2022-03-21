using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.CorporateObjectives;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;
using System.Linq;
using System.Linq.Dynamic.Core;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_CorporateObjectives)]
    public class CorporateObjectivesController : GRCControllerBase
    {
        private readonly ICorporateObjectivesAppService _corporateObjectivesAppService;
		private readonly IRepository<CorporateObjective> _corporateObjectiveRepository;

		public CorporateObjectivesController(IRepository<CorporateObjective> corporateObjectiveRepository,ICorporateObjectivesAppService corporateObjectivesAppService)
        {
            _corporateObjectivesAppService = corporateObjectivesAppService;
			_corporateObjectiveRepository = corporateObjectiveRepository;

		}

        public ActionResult Index()
        {
            var model = new CorporateObjectivesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_CorporateObjectives_Create, AppPermissions.Pages_CorporateObjectives_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetCorporateObjectiveForEditOutput getCorporateObjectiveForEditOutput;

				if (id.HasValue){
					getCorporateObjectiveForEditOutput = await _corporateObjectivesAppService.GetCorporateObjectiveForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getCorporateObjectiveForEditOutput = new GetCorporateObjectiveForEditOutput{
						CorporateObjective = new CreateOrEditCorporateObjectiveDto()
					};
				}

				var viewModel = new CreateOrEditCorporateObjectiveViewModel()
				{
					CorporateObjective = getCorporateObjectiveForEditOutput.CorporateObjective,                
				};

				return View(viewModel);
			}

        [AbpMvcAuthorize(AppPermissions.Pages_CorporateObjectives_Create, AppPermissions.Pages_CorporateObjectives_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
			GetCorporateObjectiveForEditOutput getCorporateObjectiveForEditOutput;
			List<CorporateObjectiveDto> corporateObjective = null;

			if (id.HasValue)
			{
				getCorporateObjectiveForEditOutput = await _corporateObjectivesAppService.GetCorporateObjectiveForEdit(new EntityDto { Id = (int)id });
				corporateObjective = ObjectMapper.Map<List<CorporateObjectiveDto>>(_corporateObjectiveRepository.GetAll());
																		 
			}
			else
			{
				getCorporateObjectiveForEditOutput = new GetCorporateObjectiveForEditOutput
				{
					CorporateObjective = new CreateOrEditCorporateObjectiveDto()
				};
			}

			var viewModel = new CreateOrEditCorporateObjectiveViewModel()
			{
				CorporateObjective = getCorporateObjectiveForEditOutput.CorporateObjective,
				CorporateObjectiveList = corporateObjective,

			};


			return PartialView("_CreateOrEditModal", viewModel);
        }
        public async Task<ActionResult> ViewCorporateObjective(int id)
        {
			var getCorporateObjectiveForViewDto = await _corporateObjectivesAppService.GetCorporateObjectiveForView(id);

            var model = new CorporateObjectiveViewModel()
            {
                CorporateObjective = getCorporateObjectiveForViewDto.CorporateObjective
            };

            return View(model);
        }


    }
}