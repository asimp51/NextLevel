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
        public AddEditActivityViewComponent(IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository,IRepository<InternalAuditActivityAuditor> internalAuditActivityAuditorRepository,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository,IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,IRepository<User, long> userRepository,IInternalAuditActivitiesAppService internalAuditActivitiesAppService,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IRepository<InternalAuditActivity> internalAuditActivityRepository)
        {
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _internalAuditActivitiesAppService = internalAuditActivitiesAppService;
            _userRepository = userRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
            _internalAuditActivityAuditorRepository = internalAuditActivityAuditorRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(int? id, int? auditPlanid,bool? IsFinished, int aS)
        {
            GetInternalAuditActivityForEditOutput getInternalAuditActivityForEditOutput = null;
            List<User> Auditor = null;
            List<User> AuditTeam = null;
            List<long> MemberedAuditor = null;
            List<long> MemberedAuditTeam = null;

            if (id.HasValue)
            {
                getInternalAuditActivityForEditOutput = await _internalAuditActivitiesAppService.GetInternalAuditActivityForEdit(new EntityDto { Id = (int)id });
                Auditor = (from o in await _userRepository.GetAllListAsync()
                           join o1 in await _internalAuditPlanAuditorRepository.GetAllListAsync() on o.Id equals o1.AuditorId
                           where (o.Id == o1.AuditorId && o1.InternalAuditPlanId == getInternalAuditActivityForEditOutput.InternalAuditActivity.InternalAuditPlanId)
                           select o).ToList();
                AuditTeam = (from o in await _userRepository.GetAllListAsync()
                             join o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync() on o.Id equals o1.AuditTeamId
                             where (o.Id == o1.AuditTeamId && o1.InternalAuditPlanId == getInternalAuditActivityForEditOutput.InternalAuditActivity.InternalAuditPlanId)
                             select o).ToList();

                MemberedAuditor = (from o in await _internalAuditActivityAuditorRepository.GetAllListAsync()
                                   where o.InternalAuditActivityId == id
                                   select o.AuditorId).ToList();

                MemberedAuditTeam = (from o in await _internalAuditActivityAuditTeamRepository.GetAllListAsync()
                                     where o.InternalAuditActivityId == id
                                     select o.AuditTeamId).ToList();

            }
            else
            {
                Auditor = (from o in await _userRepository.GetAllListAsync()
                           join o1 in await _internalAuditPlanAuditorRepository.GetAllListAsync() on o.Id equals o1.AuditorId
                           where (o.Id == o1.AuditorId && o1.InternalAuditPlanId == auditPlanid)
                           select o).ToList();
                AuditTeam = (from o in await _userRepository.GetAllListAsync()
                             join o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync() on o.Id equals o1.AuditTeamId
                             where (o.Id == o1.AuditTeamId && o1.InternalAuditPlanId == auditPlanid)
                             select o).ToList();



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

            var viewModel = new CreateOrEditInternalAuditActivityViewModel()
            {
                InternalAuditActivity = getInternalAuditActivityForEditOutput.InternalAuditActivity,
                Auditor = Auditor,
                AuditTeam = AuditTeam,
                MemberedPlanAuditor = MemberedAuditor,
                MemberedPlanAuditTeam = MemberedAuditTeam,
            };



            return View(viewModel);
            

        }
    }
}
