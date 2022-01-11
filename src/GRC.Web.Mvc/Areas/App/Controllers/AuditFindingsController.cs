using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AuditFindings;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using Abp.Organizations;
using GRC.LookUps;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AuditFindings)]
    public class AuditFindingsController : GRCControllerBase
    {
        private readonly IAuditFindingsAppService _auditFindingsAppService;
        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;

        public AuditFindingsController(IRepository<InternalAuditPlan> internalAuditPlanRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository,IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IAuditFindingsAppService auditFindingsAppService)
        {
            _auditFindingsAppService = auditFindingsAppService;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
        }

        public ActionResult Index()
        {
            var model = new AuditFindingsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }


        [AbpMvcAuthorize(AppPermissions.Pages_AuditFindings_Create, AppPermissions.Pages_AuditFindings_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int isReportRefresh, int? id, int qId, string SubClauseText, int? AuditScheduleId,int?  ChecklistType,int? OrganizationProcessId,bool Isview, int? planId=0)
        {
            GetAuditFindingForEditOutput getAuditFindingForEditOutput;


            List<AuditFindingOrganizationUnitLookupTableDto> Department1;
            List<AuditFindingOrganizationUnitLookupTableDto> AuditCriteria;
            if (id.HasValue)
            {
                getAuditFindingForEditOutput = await _auditFindingsAppService.GetAuditFindingForEdit(new EntityDto { Id = (int)id }, Isview= Isview);
            }
            else
            {
                getAuditFindingForEditOutput = new GetAuditFindingForEditOutput
                {
                    AuditFinding = new CreateOrEditAuditFindingDto
                    {
                        InternalAuditPlanId = planId,
                        ChecklistQuestionId = qId,
                        OrganizationProcessId= OrganizationProcessId,
                        Requirement = SubClauseText
                    }
                };
            }
            planId = planId == 0 ? getAuditFindingForEditOutput.AuditFinding.InternalAuditPlanId : planId;
            //if (planId != 0)
            //{
                var internalAuditSchedules = (from o in _internalAuditScheduleRepository.GetAll()
                                              join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId

                                              let Department = from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                               join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                                               where o.Id == o1.InternalAuditScheduleId
                                                               select o2
                                              let Criteria = from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                             join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                             where o.Id == o1.InternalAuditScheduleId
                                                             select o2
                                              where ia.Id == planId
                                              select new
                                              {
                                                  Department = Department.Select(objectiveLevel => new AuditFindingOrganizationUnitLookupTableDto
                                                  {
                                                      Id = objectiveLevel.Id,
                                                      DisplayName = objectiveLevel == null || objectiveLevel.DisplayName == null ? "" : objectiveLevel.DisplayName.ToString()
                                                  }).ToList(),
                                                  Crieria = Criteria.Select(objectiveLevel => new AuditFindingOrganizationUnitLookupTableDto
                                                  {
                                                      Id = objectiveLevel.Id,
                                                      DisplayName = objectiveLevel == null || objectiveLevel.AuditCriteriaName == null ? "" : objectiveLevel.AuditCriteriaName.ToString()
                                                  }).ToList()
                                              }).FirstOrDefault();
                Department1 = internalAuditSchedules.Department;
                AuditCriteria = internalAuditSchedules.Crieria;
            //}
            //else
            //{
            //    var internalAuditSchedules = (from o in _internalAuditScheduleRepository.GetAll()
            //                                //  join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId

            //                                  let Department = from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
            //                                                   join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
            //                                                   where o.Id == o1.InternalAuditScheduleId
            //                                                   select o2
            //                                  let Criteria = from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
            //                                                 join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
            //                                                 where o.Id == o1.InternalAuditScheduleId
            //                                                 select o2
            //                                  where o.Id ==AuditScheduleId
            //                                  select new
            //                                  {
            //                                      Department = Department.Select(objectiveLevel => new AuditFindingOrganizationUnitLookupTableDto
            //                                      {
            //                                          Id = objectiveLevel.Id,
            //                                          DisplayName = objectiveLevel == null || objectiveLevel.DisplayName == null ? "" : objectiveLevel.DisplayName.ToString()
            //                                      }).ToList(),
            //                                      Crieria = Criteria.Select(objectiveLevel => new AuditFindingOrganizationUnitLookupTableDto
            //                                      {
            //                                          Id = objectiveLevel.Id,
            //                                          DisplayName = objectiveLevel == null || objectiveLevel.AuditCriteriaName == null ? "" : objectiveLevel.AuditCriteriaName.ToString()
            //                                      }).ToList()
            //                                  }).FirstOrDefault();
            //    Department1 = internalAuditSchedules.Department;
            //    AuditCriteria = internalAuditSchedules.Crieria;
            //}
            var viewModel = new CreateOrEditAuditFindingModalViewModel()
				{
					AuditFinding = getAuditFindingForEditOutput.AuditFinding,
                    Department = Department1,
                    AuditCriteria = AuditCriteria,
                    ChecklistQuestionQuestion = getAuditFindingForEditOutput.ChecklistQuestionQuestion,
					OrganizationProcessOrganizationProcessName = getAuditFindingForEditOutput.OrganizationProcessOrganizationProcessName,
					OrganizationUnitDisplayName = getAuditFindingForEditOutput.OrganizationUnitDisplayName,
					AuditFindingChecklistQuestionList = await _auditFindingsAppService.GetAllChecklistQuestionForTableDropdown(),
					AuditFindingOrganizationProcessList = await _auditFindingsAppService.GetAllOrganizationProcessForTableDropdown(),
					AuditFindingOrganizationUnitList = await _auditFindingsAppService.GetAllOrganizationUnitForTableDropdown(),                
			        isReportRefresh= isReportRefresh,
            };

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewAuditFindingModal(int id)
        {
			var getAuditFindingForViewDto = await _auditFindingsAppService.GetAuditFindingForView(id);

            var model = new AuditFindingViewModel()
            {
                AuditFinding = getAuditFindingForViewDto.AuditFinding
                , ChecklistQuestionQuestion = getAuditFindingForViewDto.ChecklistQuestionQuestion 

                , OrganizationProcessOrganizationProcessName = getAuditFindingForViewDto.OrganizationProcessOrganizationProcessName 

                , OrganizationUnitDisplayName = getAuditFindingForViewDto.OrganizationUnitDisplayName 

            };

            return PartialView("_ViewAuditFindingModal", model);
        }


    }
}