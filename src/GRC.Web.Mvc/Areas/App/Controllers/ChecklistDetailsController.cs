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
using ExcelDataReader;
using System.IO;
using Microsoft.AspNetCore.Http;
using GRC.LookUps.Dtos;
using Newtonsoft.Json;
using Abp.Web.Models;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Web.Areas.App.Models.ChecklistDetails;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails)]
    public class ChecklistDetailsController : GRCControllerBase
    {
        private readonly IChecklistDetailsAppService _checklistDetailsAppService;
         private readonly IChecklistMastersAppService _checklistMastersAppService;
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;

        private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;

        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        public ChecklistDetailsController(IChecklistDetailsAppService checklistDetailsAppService,IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IChecklistMastersAppService checklistMastersAppService)
        {
            _checklistDetailsAppService = checklistDetailsAppService;
            _checklistDetailRepository = checklistDetailRepository;
            _checklistMastersAppService = checklistMastersAppService;
            _checklistMastersRepository = checklistMastersRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _managementSystemTypeRepository = managementSystemTypeRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
        }

        public ActionResult Index()
        {
            var model = new ChecklistDetailsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails_Create, AppPermissions.Pages_ChecklistDetails_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistDetailForEditOutput getChecklistDetailForEditOutput;
            ManagementSystemType ManagementSystemType = new ManagementSystemType();
            List<ManagementSystemType> ManagementSystemTypeList = new List<ManagementSystemType>();
            ChecklistDetailDto ChecklistDetail = null;

            List<ChecklistMasterDto> ChecklistMaster = null;
            List<ChecklistQuestionDto> ChecklistQuestion = null;
            ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();

            List<ChecklistSubClauseDto> ChecklistSubClause = null;
            List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess = null;
            List<int> ChecklistQuestionOrganizationProcess = null;
            List<OrganizationProcess> OrganizationProcess = null;
            if (id.HasValue){
					getChecklistDetailForEditOutput = await _checklistDetailsAppService.GetChecklistDetailForEdit(new EntityDto { Id = (int) id });
                ChecklistMaster = ObjectMapper.Map<List<ChecklistMasterDto>>((from o in _checklistMastersRepository.GetAllList()
                                                                              where o.ChecklistDetailId ==id
                                                                              select o).ToList());
                getChecklistDetailForEditOutput.ChecklistDetail.ChecklistMasterList= new List<ChecklistMasterDto>();
                getChecklistDetailForEditOutput.ChecklistDetail.ChecklistMasterList.AddRange(ChecklistMaster);
                for (int i = 0; i < ChecklistMaster.Count; i++)
                {
                    ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
                                                                                        where o.ChecklistMasterId == ChecklistMaster[i].Id
                                                                                        select o).ToList());
                    ChecklistMaster[i].ChecklistSubClause = new List<ChecklistSubClauseDto>();
                    ChecklistMaster[i].ChecklistSubClause.AddRange(ChecklistSubClause);

                    for (int j = 0; j < ChecklistSubClause.Count; j++)
                    {

                        ChecklistQuestion = ObjectMapper.Map<List<ChecklistQuestionDto>>((from o in _checklistQuestionRepository.GetAllList()
                                                                                          where o.ChecklistSubClauseId == ChecklistSubClause[j].Id
                                                                                          select o).ToList());
                        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion = new List<ChecklistQuestionDto>();
                        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion.AddRange(ChecklistQuestion);

                        for (int k = 0; k < ChecklistQuestion.Count; k++)
                        {
                            SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<List<ChecklistQuestionOrganizationProcessDto>>((from o in _checklistQuestionOrganizationProcessRepository.GetAllList()
                                                                                                                                            where o.ChecklistQuestionId == ChecklistQuestion[k].Id
                                                                                                                                            select o).ToList());
                            ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess = new List<ChecklistQuestionOrganizationProcessDto>();
                            ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess.AddRange(SelectedChecklistQuestionOrganizationProcess);



                        }

                    }
                   
                }
            }
				else {
					getChecklistDetailForEditOutput = new GetChecklistDetailForEditOutput{
						ChecklistDetail = new CreateOrEditChecklistDetailDto()
					};
				}
            OrganizationProcess = _organizationProcessRepository.GetAllList();
            ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();

            var viewModel = new CreateOrEditChecklistDetailViewModel()
				{
					ChecklistDetail = getChecklistDetailForEditOutput.ChecklistDetail,
                OrganizationProcess= OrganizationProcess
            };

				return View(viewModel);
			}

        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivities_Create, AppPermissions.Pages_InternalAuditActivities_Edit)]
        [IgnoreAntiforgeryToken]
        public async Task<PartialViewResult> GetAuditPlanChecklistModel(int? auditPlanid)
        {

            ViewBag.AuditPlanId = auditPlanid;
            return PartialView("_GetAuditPlanChecklistModel");
        }




        public async Task<ActionResult> ViewChecklistDetail(int id)
        {
			var getChecklistDetailForViewDto = await _checklistDetailsAppService.GetChecklistDetailForView(id);

            var model = new ChecklistDetailViewModel()
            {
                ChecklistDetail = getChecklistDetailForViewDto.ChecklistDetail
            };

            return View(model);
        }


    }
}