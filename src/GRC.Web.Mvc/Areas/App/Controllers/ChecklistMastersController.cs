using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ChecklistMasters;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using GRC.LookUps;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistMasters)]
    public class ChecklistMastersController : GRCControllerBase
    {
        private readonly IChecklistMastersAppService _checklistMastersAppService;
        private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;

        public ChecklistMastersController(IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<ChecklistQuestion> checklistQuestionRepository ,IRepository<OrganizationProcess> organizationProcessRepository,IRepository<ManagementSystemType> managementSystemTypeRepository,IChecklistMastersAppService checklistMastersAppService)
        {
            _checklistMastersAppService = checklistMastersAppService;
            _managementSystemTypeRepository = managementSystemTypeRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;

        }

        public ActionResult Index()
        {
            var model = new ChecklistMastersViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistMasters_Create, AppPermissions.Pages_ChecklistMasters_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistMasterForEditOutput getChecklistMasterForEditOutput;
            ManagementSystemType ManagementSystemType = new ManagementSystemType();
            List<ManagementSystemType> ManagementSystemTypeList = new List<ManagementSystemType>();

            List<ChecklistMasterDto> ChecklistMaster = null;
            List<ChecklistQuestionDto> ChecklistQuestion = null;
            List<ChecklistQuestionOrganizationProcessDto> ChecklistQuestionOrganizationProcess = null;
            List<OrganizationProcess> OrganizationProcess = null;


            if (id.HasValue){
					getChecklistMasterForEditOutput = await _checklistMastersAppService.GetChecklistMasterForEdit(new EntityDto { Id = (int) id });
				}

				else 
            {
                OrganizationProcess = _organizationProcessRepository.GetAllList();
                ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();

                getChecklistMasterForEditOutput = new GetChecklistMasterForEditOutput{
						ChecklistMaster = new CreateOrEditChecklistMasterDto()
					};
				}

            var viewModel = new CreateOrEditChecklistMasterViewModel()
            {
                ChecklistMaster = getChecklistMasterForEditOutput.ChecklistMaster,
                ManagementSystemType = ManagementSystemTypeList,
                OrganizationProcess= OrganizationProcess
            };

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewChecklistMaster(int id)
        {
			var getChecklistMasterForViewDto = await _checklistMastersAppService.GetChecklistMasterForView(id);

            var model = new ChecklistMasterViewModel()
            {
                ChecklistMaster = getChecklistMasterForViewDto.ChecklistMaster
            };

            return View(model);
        }


    }
}