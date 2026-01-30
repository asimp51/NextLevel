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
using GRC.FileStorage;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.WorkManagement;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC.BackgroundJob
{
    public class RiskOverDueDate : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper ObjectMapper;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<Risk> _riskRepository;
        private readonly IBlobMethods _blobMethods;

        public RiskOverDueDate(
            IObjectMapper objectMapper,
            IBackgroundJobManager backgroundJobManager,
            AbpTimer timer,
            IRepository<Todolist> todolistRepository,
            IRepository<ProjectFile> projectFileRepository,
            IRepository<ProjectFileWorkflow> projectFileWorkflowRepository,
            IRepository<TodoAssignee> todoAssigneeRepository,
            IRepository<User, long> lookup_userRepository,
            IRepository<InternalAuditSchedule> internalAuditScheduleRepository,
            IRepository<Risk> riskRepository,
            IBlobMethods blobMethods)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            _projectFileRepository = projectFileRepository;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _todoAssigneeRepository = todoAssigneeRepository;
            BackgroundJobManager = backgroundJobManager;
            _lookup_userRepository = lookup_userRepository;
            ObjectMapper = objectMapper;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _riskRepository = riskRepository;
            _blobMethods = blobMethods;
            Timer.Period = 86400000; //5000 for 5 seconds (good for tests, but normally will be more)
         //   Timer.Period = 300000;

        }

        [UnitOfWork]
        protected override async void DoWork()
        {

            
            using (var uow = UnitOfWorkManager.Begin())
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var today = DateTime.Now.Date;
                var dueUntilTomorrow = today.AddDays(8);

                // Preload due risks
                var dueRisks =  _riskRepository.GetAll()
                    .Where(r => r.NextRiskDate <= dueUntilTomorrow)
                    .Include(r => r.RiskActivities)
                    .ToList();

                // Collect all RiskTeam user IDs
                var allRiskTeamIds = dueRisks
                    .Where(r => !string.IsNullOrEmpty(r.RiskTeam))
                    .SelectMany(r => r.RiskTeam.Split(',')
                        .Where(id => !string.IsNullOrWhiteSpace(id))
                        .Select(id => Convert.ToInt64(id)))
                    .Distinct()
                    .ToList();

                // Preload all users once
                var allRiskTeamMembers = await _lookup_userRepository.GetAll()
                    .Where(u => allRiskTeamIds.Contains(u.Id))
                    .ToListAsync();

                // Days to check (7, 3, 1)
                var reminderDays = new[] { 7, 3, 1 };

                foreach (var days in reminderDays)
                {
                    var targetDate = today.AddDays(days).Date;

                    var risks = dueRisks
                        .Where(r => r.NextRiskDate.HasValue &&
                                    r.NextRiskDate.Value.Date == targetDate)
                        .ToList();
                    
                    foreach (var risk in risks)
                    {
                        var teamIds = risk.RiskTeam.Split(',')
                            .Where(id => !string.IsNullOrWhiteSpace(id))
                            .Select(id => Convert.ToInt64(id))
                            .ToList();

                        if (!teamIds.Any())
                            continue;

                        var riskTeamMembers = allRiskTeamMembers
                            .Where(u => teamIds.Contains(u.Id))
                            .ToList();

                        foreach (var member in riskTeamMembers)
                        {
                            await BackgroundJobManager.EnqueueAsync<OverDueRiskNotificationJob, OverDueRiskNotificationJobArgs>(
                                new OverDueRiskNotificationJobArgs
                                {
                                    TenantId = null,
                                    Risk = ObjectMapper.Map<RiskDto>(risk),
                                    UserId = member.Id,
                                    SenderId = risk.CreatorUserId,
                                    NotificationType = 7,
                                    RiskType = risk.RiskType == 1 ? "Project Risk" :
                                               risk.RiskType == 2 ? "Departmental Risk" :
                                               risk.RiskType == 3 ? "Enterprise Risk" : " ",
                                    DaysBeforeDue = days
                                });
                        }
                    }
                }

                // Process documents based on retention settings
                var retentionDocs = await _projectFileRepository
                    .GetAllListAsync(p => p.RetentionDate < DateTime.Now && p.ResolutionStatus != 5);

                foreach (var doc in retentionDocs)
                {
                    try
                    {
                        // RetentionMoveTo: 1 = Move to Recycle Bin (Soft Delete), 2 = Delete Permanently
                        if (doc.RetentionMoveTo == 2)
                        {
                            // Delete Permanently - Hard delete with Azure Blob cleanup
                            await ProcessPermanentDelete(doc);
                            Logger.Info($"Document {doc.Id} permanently deleted (RetentionMoveTo=2).");
                        }
                        else if (doc.RetentionMoveTo == 1)
                        {
                            // Move to Recycle Bin - Soft delete
                            await _projectFileRepository.DeleteAsync(doc.Id);
                            Logger.Info($"Document {doc.Id} moved to recycle bin (RetentionMoveTo=1).");
                        }
                        else
                        {
                            // Default behavior - just mark as obsolete
                            doc.ResolutionStatus = 5;
                            Logger.Info($"Document {doc.Id} marked as Obsolete.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Error processing retention for document {doc.Id}: {ex.Message}", ex);
                    }
                }

                await uow.CompleteAsync();
            }
        }

        /// <summary>
        /// Permanently delete document including Azure Blob files
        /// </summary>
        private async Task ProcessPermanentDelete(ProjectFile doc)
        {
            try
            {
                // Delete associated workflow records first
                var workflows = await _projectFileWorkflowRepository
                    .GetAllListAsync(w => w.ProjectFileId == doc.Id);

                foreach (var workflow in workflows)
                {
                    // Delete workflow attachment from Azure if exists
                    if (!string.IsNullOrEmpty(workflow.FilePath))
                    {
                        try
                        {
                            var container = await _blobMethods.SetUpContainer();
                            await _blobMethods.DeleteBlob(container, workflow.FilePath);
                            Logger.Info($"Deleted workflow attachment blob: {workflow.FilePath}");
                        }
                        catch (Exception ex)
                        {
                            Logger.Warn($"Could not delete workflow attachment blob {workflow.FilePath}: {ex.Message}");
                        }
                    }

                    // Hard delete workflow record
                    await _projectFileWorkflowRepository.HardDeleteAsync(workflow);
                }

                // Delete main document file from Azure Blob if exists
                if (!string.IsNullOrEmpty(doc.FilePath))
                {
                    try
                    {
                        var container = await _blobMethods.SetUpContainer();
                        await _blobMethods.DeleteBlob(container, doc.FilePath);
                        Logger.Info($"Deleted document blob: {doc.FilePath}");
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Could not delete document blob {doc.FilePath}: {ex.Message}");
                    }
                }

                // Hard delete the document record
                await _projectFileRepository.HardDeleteAsync(doc);
            }
            catch (Exception ex)
            {
                Logger.Error($"Error in ProcessPermanentDelete for document {doc.Id}: {ex.Message}", ex);
                throw;
            }
        }

    }
}



