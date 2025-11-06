using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.ObjectMapping;
using Abp.Runtime.Session;
using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using Abp.Timing;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.Inspection.InitialIncidentNotification;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC.BackgroundJob
{
    public class DocumentManagement : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<Incident> _incidentRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        public DocumentManagement(IRepository<ProjectFileWorkflow> projectFileWorkflowRepository, IObjectMapper objectMapper,IBackgroundJobManager backgroundJobManager,AbpTimer timer, IRepository<Todolist> todolistRepository, IRepository<ProjectFile> projectFileRepository, IRepository<TodoAssignee> todoAssigneeRepository, IRepository<User, long> lookup_userRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<Incident> incidentRepository)
            : base(timer)
        {
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _projectFileRepository = projectFileRepository;
            _todolistRepository = todolistRepository;
            _incidentRepository = incidentRepository;           
            _todoAssigneeRepository = todoAssigneeRepository;
            BackgroundJobManager = backgroundJobManager;
            _lookup_userRepository = lookup_userRepository;
            ObjectMapper = objectMapper;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
          //  Timer.Period = 300000;
        }

        [UnitOfWork]
        protected override async void DoWork()
        {
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var today = DateTime.Now.Date;
                var tomorrow = today.AddDays(1);
                var now = DateTime.Now;
             var pendingApprovalData1 =  (from wf in _projectFileWorkflowRepository.GetAll()
                                                  join pf in _projectFileRepository.GetAll()
                                                  on wf.ProjectFileId equals pf.Id
                                                  where wf.Status == null
                                                  && wf.ActivateFlow == true && pf.FlowType != null
                                                  select new GetProjectFileWorkflowViewDto
                                                  {
                                                      Id = wf.Id,
                                                      ProjectFileId =  wf.ProjectFileId,
                                                      Status=  wf.Status,
                                                      ActivateFlow =  wf.ActivateFlow,
                                                      FlowType= pf.FlowType, // ✅ include FlowType from ProjectFile
                                                      FileName = pf.FileName, // (optional, add other fields if needed)
                                                      CreationTime =  wf.CreationTime,
                                                      UserId =  wf.UserId,
                                                      AutoCode = pf.AutoCode,
                                                      CreatorUserId = wf.CreatorUserId,
                                                      TenantId = pf.TenantId
                                                  }).ToList();

                var groupedData = pendingApprovalData1.GroupBy(x => x.ProjectFileId)
                                                      .Select(g => g.First()) // Take first record from each group
                                                      .ToList();

                foreach (var projectFile in groupedData)
                {
                    var getDays = (int)(now.Date - projectFile.CreationTime.Date).TotalDays;

                    if (projectFile.FlowType == 1)
                    {

                        var documentpendingApprovalsParral = pendingApprovalData1.Where(c => c.Status == null && c.ActivateFlow == true && c.ProjectFileId == projectFile.ProjectFileId).ToList();
                        bool shouldNotify = (getDays >= 7 && getDays % 7 == 0);   // every 7 days overdue
                        if (!shouldNotify) continue;
                        foreach (var item in documentpendingApprovalsParral)
                         {
                           BackgroundJobManager.Enqueue<WorkManagement.ProjectFileWorkFlowNotification.ProjectFileWorkFlowNotificationJob, ProjectFileWorkflowNotificationJobArgs>(
                             new ProjectFileWorkflowNotificationJobArgs
                             {
                               TenantId = null,
                               ProjectFileWorkFlow = ObjectMapper.Map<GetProjectFileWorkflowViewDto>(item),
                               UserId = item.UserId,
                               SenderId = item.CreatorUserId,
                               NotificationType = 10,
                           });
                        }

                    }
                    else if(projectFile.FlowType == 2)
                    {
                        
                        var documentpendingApprovalsSeries = pendingApprovalData1
                                                            .Where(c => c.ProjectFileId == projectFile.ProjectFileId)
                                                            .FirstOrDefault();
                        bool shouldNotify = (getDays >= 7 && getDays % 7 == 0);   // every 7 days overdue
                        if (!shouldNotify) continue;
                        
                        if (documentpendingApprovalsSeries != null) 
                        {
                            BackgroundJobManager.Enqueue<WorkManagement.ProjectFileWorkFlowNotification.ProjectFileWorkFlowNotificationJob, ProjectFileWorkflowNotificationJobArgs>(
                                  new ProjectFileWorkflowNotificationJobArgs
                                  {
                                      TenantId = null,
                                      ProjectFileWorkFlow = ObjectMapper.Map<GetProjectFileWorkflowViewDto>(documentpendingApprovalsSeries),
                                      UserId = documentpendingApprovalsSeries.UserId,
                                      SenderId = documentpendingApprovalsSeries.CreatorUserId,
                                      NotificationType = 10,
                                  });
                        }
                            
                        
                        
                    }


                }

                CurrentUnitOfWork.SaveChanges();
            }
        }
    }
}

