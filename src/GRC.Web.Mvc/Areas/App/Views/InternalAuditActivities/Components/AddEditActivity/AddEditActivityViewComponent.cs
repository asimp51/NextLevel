using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.Web.Areas.App.Models.InternalAuditActivities;
using GRC.Authorization.Users;
using Abp.Application.Services.Dto;
using Abp.Organizations;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MOC.Dtos;
using System.Data.Entity;

namespace GRC.Web.Areas.App.Views.Objectives.Components.AddEditActivity
{
    public class AddEditActivityViewComponent : GRCViewComponent
    {
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
        		private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IInternalAuditActivitiesAppService _internalAuditActivitiesAppService;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<InternalAuditActivityAuditor> _internalAuditActivityAuditorRepository;
        private readonly IRepository<InternalAuditActivityAuditTeam> _internalAuditActivityAuditTeamRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<InternalAuditActivityDepartment> _internalAuditActivityDepartmentRepository;

        public AddEditActivityViewComponent(IRepository<InternalAuditActivityDepartment> internalAuditActivityDepartmentRepository ,IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository,IRepository<InternalAuditActivityAuditor> internalAuditActivityAuditorRepository,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository,IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,IRepository<User, long> userRepository,IInternalAuditActivitiesAppService internalAuditActivitiesAppService,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IRepository<InternalAuditActivity> internalAuditActivityRepository)
        {
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _internalAuditActivitiesAppService = internalAuditActivitiesAppService;
            _userRepository = userRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
            _internalAuditActivityAuditorRepository = internalAuditActivityAuditorRepository;
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(int? id, int? auditPlanid, int? aSID)
        {
            GetInternalAuditActivityForEditOutput getInternalAuditActivityForEditOutput = null;
            User Auditor = null;
            List<User> AuditTeam = null;
            long? MemberedAuditor = null;
            List<long> MemberedAuditTeam = null;
            long?[] MemberedOrganizationUnit =null;

            IEnumerable<SelectListItem> Auditors = null;

            if (id.HasValue)
            {
                getInternalAuditActivityForEditOutput = await _internalAuditActivitiesAppService.GetInternalAuditActivityForEdit(new EntityDto { Id = (int)id });
                Auditor = (from o in await _userRepository.GetAllListAsync()
                           join o1 in await _internalAuditPlanAuditorRepository.GetAllListAsync() on o.Id equals o1.AuditorId
                           where o1.InternalAuditPlanId == getInternalAuditActivityForEditOutput.InternalAuditActivity.InternalAuditPlanId
                           select o).FirstOrDefault();
                AuditTeam = (from o in await _userRepository.GetAllListAsync()
                             join o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync() on o.Id equals o1.AuditTeamId
                             where  o1.InternalAuditPlanId == getInternalAuditActivityForEditOutput.InternalAuditActivity.InternalAuditPlanId
                             select o).ToList();
                AuditTeam.Add(Auditor);
                Auditors= AuditTeam.Select(user => new SelectListItem
                {
                    Value = user.Id.ToString(),
                    Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                });

                MemberedAuditor = (from o in await _internalAuditActivityAuditorRepository.GetAllListAsync()
                                   where o.InternalAuditActivityId == id
                                   select o.AuditorId).FirstOrDefault();

                MemberedAuditTeam = (from o in await _internalAuditActivityAuditTeamRepository.GetAllListAsync()
                                     where o.InternalAuditActivityId == id
                                     select o.AuditTeamId).ToList();
                MemberedOrganizationUnit = (from o in await _internalAuditActivityDepartmentRepository.GetAllListAsync()
                                     where o.InternalAuditActivityId == id
                                     select o.OrganizationUnitId).ToArray();
                //if (getInternalAuditActivityForEditOutput.InternalAuditActivity.Departments != null)
                //{
                //    MemberedOrganizationUnit = getInternalAuditActivityForEditOutput.InternalAuditActivity.Departments.Split(',').Select(long.Parse).ToArray();
                //}
            }
            else
            {
                Auditor = (from o in await _userRepository.GetAllListAsync()
                           join o1 in await _internalAuditPlanAuditorRepository.GetAllListAsync() on o.Id equals o1.AuditorId
                           where  o1.InternalAuditPlanId == auditPlanid
                           select o).FirstOrDefault();
                AuditTeam = (from o in await _userRepository.GetAllListAsync()
                             join o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync() on o.Id equals o1.AuditTeamId
                             where o1.InternalAuditPlanId == auditPlanid
                             select o).ToList();
                AuditTeam.Add(Auditor);
                Auditors = AuditTeam.Select(user => new SelectListItem
                {
                    Value = user.Id.ToString(),
                    Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                });

                getInternalAuditActivityForEditOutput = new GetInternalAuditActivityForEditOutput
                {
                    InternalAuditActivity = new CreateOrEditInternalAuditActivityDto
                    {
                        InternalAuditPlanId = auditPlanid.Value
                    }
                };

            }

            //  getInternalAuditPlanForEditOutput.InternalAuditPlan.EndTime = DateTime.Now;
            //getInternalAuditPlanForEditOutput.InternalAuditPlan.StartTime = DateTime.Now;

            // Get aSID value - in edit mode, get it from the activity's schedule if not provided
            int scheduleId = 0;
            if (aSID.HasValue)
            {
                scheduleId = aSID.Value;
            }
            else if (id.HasValue && getInternalAuditActivityForEditOutput?.InternalAuditActivity?.InternalAuditPlanId > 0)
            {
                // In edit mode, get the schedule ID from the audit plan
                var plan = await _internalAuditActivityRepository.GetAll()
                    .Where(a => a.Id == id.Value)
                    .Select(a => a.InternalAuditPlanFk).FirstOrDefaultAsync();
                if (plan != null)
                {
                    scheduleId = plan.InternalAuditScheduleId;
                }
            }

            var viewModel = new CreateOrEditInternalAuditActivityViewModel()
            {
                InternalAuditActivity = getInternalAuditActivityForEditOutput.InternalAuditActivity,
                Auditor = Auditor,
                AuditActivityOrganizationUnitList = scheduleId > 0
                    ? await _internalAuditActivitiesAppService.GetAllOrganizationUnitForTableDropdown(scheduleId)
                    : new List<SelectListItem>(),
                AuditTeam = Auditors,
                MemberedPlanAuditor = MemberedAuditor,
                MemberedPlanAuditTeam = MemberedAuditTeam,
                MemberedOrganizationUnit = MemberedOrganizationUnit
            };



            return View(viewModel);
            

        }
    }
}
