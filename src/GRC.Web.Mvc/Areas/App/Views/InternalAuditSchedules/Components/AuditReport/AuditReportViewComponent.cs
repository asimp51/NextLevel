using Abp.Domain.Repositories;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Org.BouncyCastle.Bcpg;
using GRC.Inspection.Dtos;
using Newtonsoft.Json;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditReport
{
    public class AuditReportViewComponent : GRCViewComponent
    {
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IPerRequestSessionCache _sessionCache;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;

        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<ChecklistQuestion, int> _lookup_checklistQuestionRepository;
        private readonly IRepository<OrganizationProcess, int> _lookup_organizationProcessRepository;
        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;

        public AuditReportViewComponent(IInternalAuditSchedulesAppService internalAuditSchedulesAppService,IRepository<OrganizationProcess, int> lookup_organizationProcessRepository,IRepository<ChecklistQuestion, int> lookup_checklistQuestionRepository,IStoreProcedureRepository storeProcedureRepository, IRepository<AuditFinding> auditFindingRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository)
        {
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
            _lookup_organizationProcessRepository = lookup_organizationProcessRepository;
            _lookup_checklistQuestionRepository = lookup_checklistQuestionRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _ltAuditTypeRepository = ltAuditTypeRepository;
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _checklistMastersRepository = checklistMastersRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _userRepository = userRepository;
            _sessionCache = sessionCache;
            _auditFindingRepository = auditFindingRepository;
            _storeProcedureRepository = storeProcedureRepository;

        }

        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId, int Type, bool IsReport = false)
        {
            ViewBag.Type = Type;
            ViewBag.IsReport = IsReport;
            ViewBag.auditPlanId = auditPlanId;

            // 1. Check if checklist is JSON-based first to determine data loading strategy
            var checklistCheck = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(c => c.InternalAuditPlanId == auditPlanId && c.Type == Type);
            bool isJsonBasedChecklist = checklistCheck != null && !string.IsNullOrWhiteSpace(checklistCheck.JsonData);

            // Pass checklist ID early for use in edit handlers
            ViewBag.InternalAuditChecklistId = checklistCheck?.Id;
            ViewBag.IsJsonBased = isJsonBasedChecklist;

            // Execute all repository calls in parallel
            var allSchedulesTask = _internalAuditScheduleRepository.GetAllListAsync();
            var allPlansTask = _internalAuditPlanRepository.GetAllListAsync();
            var allChecklistQuestionsTask = _lookup_checklistQuestionRepository.GetAllListAsync();
            var allOrgProcessesTask = _lookup_organizationProcessRepository.GetAllListAsync();
            var allOrgUnitsTask = _organizationUnitRepository.GetAllListAsync();
            var allAuditCriteriaTask = _ltAuditCriteriaRepository.GetAllListAsync();
            var allAuditTypesTask = _ltAuditTypeRepository.GetAllListAsync();

            // Only load findings from database if NOT JSON-based (for backward compatibility)
            Task<List<AuditFinding>> allFindingsTask = null;
            if (!isJsonBasedChecklist)
            {
                allFindingsTask = _auditFindingRepository.GetAllListAsync();
            }

            // Wait for all tasks to complete
            var tasksToWait = new List<Task>
            {
                allSchedulesTask,
                allPlansTask,
                allChecklistQuestionsTask,
                allOrgProcessesTask,
                allOrgUnitsTask,
                allAuditCriteriaTask,
                allAuditTypesTask
            };

            if (allFindingsTask != null)
            {
                tasksToWait.Add(allFindingsTask);
            }

            await Task.WhenAll(tasksToWait);

            // Get the results from each task
            var allSchedules = allSchedulesTask.Result;
            var allPlans = allPlansTask.Result;
            var allChecklistQuestions = allChecklistQuestionsTask.Result;
            var allOrgProcesses = allOrgProcessesTask.Result;
            var allOrgUnits = allOrgUnitsTask.Result;
            var allAuditCriteria = allAuditCriteriaTask.Result;
            var allAuditTypes = allAuditTypesTask.Result;

            // For JSON-based, findings will be built from JSON later
            var allFindings = allFindingsTask?.Result ?? new List<AuditFinding>();

            // 2. Optimize the main query with filtered data
            var plan = allPlans.FirstOrDefault(p => p.Id == auditPlanId);
            if (plan == null)
                return View();

            var schedule = allSchedules.FirstOrDefault(s => s.Id == plan.InternalAuditScheduleId);

            // Get audit type name
            var auditType = schedule != null ? allAuditTypes.FirstOrDefault(at => at.Id == schedule.AuditTypeId) : null;

            var internalAuditSchedules = new GetInternalAuditScheduleForViewDto()
            {
                InternalAuditSchedule = schedule != null ? new InternalAuditScheduleDto
                {
                    AuditLocation = schedule.AuditLocation,
                    AuditPurpose = schedule.AuditPurpose,
                    CustomerId = schedule.CustomerId,
                    Date = schedule.Date,
                    OrganizationName = schedule.OrganizationName,
                    SupplierId = schedule.SupplierId,
                    Id = schedule.Id,
                    AuditTypeId = schedule.AuditTypeId,
                    AuditType = auditType?.DefaultAuditTypeName ?? "Unknown", // Fix: Add audit type name
                    Status = schedule.Status,
                    CancelReason = schedule.CancelReason,
                    Confidentiality = schedule.Confidentiality,
                    AuditSummary = schedule.AuditSummary,
                    Objective = schedule.Objective,
                    Observation = schedule.Observation,
                    Procedure = schedule.Procedure,
                    Control = schedule.Control,
                    Metrics = schedule.Metrics,
                    Improvement = schedule.Improvement,
                } : null,
                InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(plan)
            };

            // 3. Parallelize helper method calls
            var criteriaTask = GetCriteria(schedule?.Id ?? 0);
            var departmentsTask = GetDepartments(schedule?.Id ?? 0);
            var auditorsTask = GetAuditors(auditPlanId);
            var auditTeamsTask = GetAuditTeams(auditPlanId);
            var loginInfoTask = _sessionCache.GetCurrentLoginInformationsAsync();

            await Task.WhenAll(criteriaTask, departmentsTask, auditorsTask, auditTeamsTask, loginInfoTask);

            internalAuditSchedules.AuditCriteria = string.Join(", ", criteriaTask.Result);
            internalAuditSchedules.OrganizationUnit = string.Join(", ", departmentsTask.Result);
            internalAuditSchedules.Auditor = auditorsTask.Result;
            internalAuditSchedules.AuditTeam = auditTeamsTask.Result;
            internalAuditSchedules.LoginInformations = loginInfoTask.Result;

            ViewData["Detail"] = internalAuditSchedules;

            // 4. Optimize findings query with pre-filtered data and parallel file fetching
            var auditPlanFindings = allFindings
                .Where(f => f.InternalAuditPlanId == auditPlanId)
                .ToList();

            // Create lookup dictionaries for efficient joins
            var checklistQuestionDict = allChecklistQuestions.ToDictionary(x => x.Id);
            var orgProcessDict = allOrgProcesses.ToDictionary(x => x.Id);
            var orgUnitDict = allOrgUnits.ToDictionary(x => x.Id);
            var auditCriteriaDict = allAuditCriteria.ToDictionary(x => x.Id);

            // Process findings and get files in parallel batches
            var findingsTasks = auditPlanFindings
                .Select(async finding =>
                {
                    // Fixed: Use GetValueOrDefault with proper spelling and null checks
                    var checklistQuestion = finding.ChecklistQuestionId.HasValue
                        ? checklistQuestionDict.GetValueOrDefault(finding.ChecklistQuestionId.Value)
                        : null;

                    var orgProcess = finding.OrganizationProcessId.HasValue
                        ? orgProcessDict.GetValueOrDefault(finding.OrganizationProcessId.Value)
                        : null;

                    var orgUnit = finding.OrganizationUnitId.HasValue
                        ? orgUnitDict.GetValueOrDefault(finding.OrganizationUnitId.Value)
                        : null;

                    var auditCriteria = finding.Standard.HasValue
                        ? auditCriteriaDict.GetValueOrDefault(finding.Standard.Value)
                        : null;

                    // Get files for this finding
                    var filesTask = _internalAuditSchedulesAppService.GetFilesInSubfolder(
                        $"AuditPlan/{finding.InternalAuditPlanId}/{finding.ChecklistQuestionId}");

                    return new GetAuditFindingForViewDto
                    {
                        AuditFinding = new AuditFindingDto
                        {
                            Standard = finding.Standard,
                            Requirement = finding.Requirement,
                            NCStatement = finding.NCStatement,
                            Finding = finding.Finding,
                            Evidence = finding.Evidence,
                            FilePath = finding.FilePath,
                            Classification = finding.Classification,
                            InternalAuditPlanId = finding.InternalAuditPlanId,
                            ChecklistQuestionId = finding.ChecklistQuestionId,
                            OrganizationProcessId = orgProcess?.Id ?? 0,
                            OrganizationUnitId = orgUnit?.Id ?? 0,
                            Id = finding.Id
                        },
                        ChecklistQuestionQuestion = checklistQuestion?.Question ?? "",
                        OrganizationProcessOrganizationProcessName = orgProcess?.OrganizationProcessName ?? "",
                        OrganizationUnitDisplayName = orgUnit?.DisplayName ?? "",
                        AuditCriteriaName = auditCriteria?.AuditCriteriaName ?? "",
                        MyFiles = await filesTask
                    };
                })
                .ToList();

            var findings = await Task.WhenAll(findingsTasks);
            var findingsList = findings.ToList();

            // Calculate counts in a single pass
            int count1 = 0, count2 = 0, count3 = 0, count4 = 0;
            foreach (var finding in findingsList)
            {
                switch (finding.AuditFinding.Classification)
                {
                    case 1: count1++; break;
                    case 2: count2++; break;
                    case 3: count3++; break;
                    case 4: count4++; break;
                }
            }

            ViewBag.findings = findingsList;
            ViewBag.findingCount1 = count1;
            ViewBag.findingCount2 = count2;
            ViewBag.findingCount3 = count3;
            ViewBag.findingCount4 = count4;

            // 5. Optimize report data processing
            var Ar = new List<AuditReport>();

            // Initialize default values to prevent null reference errors
            ViewBag.C = 0;
            ViewBag.MainClause = new List<string>();
            ViewBag.MainClausePer = new List<double?>();

            // Check if checklist is JSON-based (reuse checklistCheck from earlier query)
            var checklist = checklistCheck;
            bool isJsonBased = isJsonBasedChecklist;

            if (isJsonBased)
            {
                // JSON-based report generation - findings come from JSON, not database
                Ar = await BuildReportFromJson(checklist, Type, auditPlanId, allChecklistQuestions, allOrgProcesses, allOrgUnits, allAuditCriteria);
            }
            else
            {
                // Old method: Use stored procedure for backward compatibility
                var parameters = new SqlParameter[] {
                    new SqlParameter("@PlanId", auditPlanId)
                };

                var storedProcedureName = Type == 1 ? "AuditReportByClause" : "AuditReportByProcess";
                var data2 = await _storeProcedureRepository.GetStoreProcedureService(storedProcedureName, parameters);

                if (data2.Any())
            {
                // Process data in memory more efficiently
                var groupedData = data2.GroupBy(c => new { c.Name, c.Id }).ToList();
                var mainClauseNames = new List<string>();
                var mainClausePercentages = new List<double?>();

                // Calculate percentages in a single pass
                foreach (var group in groupedData)
                {
                    mainClauseNames.Add(group.Key.Name);

                    int totalCount = 0;
                    int compliantCount = 0;

                    foreach (var item in group)
                    {
                        if (item.finding == 1 || item.finding == 2)
                        {
                            totalCount += item.Count;
                        }
                        if (item.finding == 1)
                        {
                            compliantCount += item.Count;
                        }
                    }

                    mainClausePercentages.Add(totalCount > 0 ? (compliantCount * 100) / (double?)totalCount : 0);
                }

                ViewBag.MainClause = mainClauseNames;
                ViewBag.MainClausePer = mainClausePercentages;

                // Calculate overall percentage
                var totalOverall = data2.Where(c => c.finding == 1 || c.finding == 2).Sum(c => c.Count);
                var f3Overall = data2.Where(c => c.finding == 1).Sum(c => c.Count);
                ViewBag.C = totalOverall > 0 ? (f3Overall * 100) / totalOverall : 0;

                // Build AuditReport objects
                foreach (var group in groupedData)
                {
                    var auditReport = new AuditReport
                    {
                        MasterTitle = group.Key.Name,
                        Id = group.Key.Id,
                        SubClasue = new List<SubClasue>()
                    };

                    var subGroups = group.GroupBy(c => new { c.SubName, c.SubId }).ToList();

                    foreach (var subGroup in subGroups)
                    {
                        int subTotalCount = 0;
                        int subCompliantCount = 0;
                        int subNonCompliantCount = 0;
                        var questions = new List<Percentage>();

                        foreach (var item in subGroup)
                        {
                            var percentage = new Percentage
                            {
                                Question = item.Question,
                                Description = item.Description,
                                QuestionId = item.QuestionId,
                                CreatorUserId = item.QCreator,
                                AuditfindingId = item.auditfindingId,
                                Compliant = item.finding ?? 0
                            };
                            questions.Add(percentage);

                            if (item.finding == 1 || item.finding == 2)
                            {
                                subTotalCount += item.Count;
                            }
                            if (item.finding == 1)
                            {
                                subCompliantCount += item.Count;
                            }
                            if (item.finding == 2)
                            {
                                subNonCompliantCount += item.Count;
                            }
                        }

                        if (subTotalCount > 0)
                        {
                            auditReport.SubClasue.Add(new SubClasue
                            {
                                Description = subGroup.Key.SubName,
                                SId = subGroup.Key.SubId,
                                Question = questions,
                                CPercentage = (subCompliantCount * 100) / subTotalCount,
                                NPercentage = (subNonCompliantCount * 100) / subTotalCount
                            });
                        }
                    }

                    Ar.Add(auditReport);
                }
                }
            } // Close else block for old method

            ViewData["Data"] = Ar;
            return View();
        }

        /// <summary>
        /// Build report data from JSON-based checklist
        /// </summary>
        private async Task<List<AuditReport>> BuildReportFromJson(
            InternalAuditPlanChecklist checklist,
            int type,
            int auditPlanId,
            List<ChecklistQuestion> allChecklistQuestions,
            List<OrganizationProcess> allOrgProcesses,
            List<OrganizationUnit> allOrgUnits,
            List<LTAuditCriteria> allAuditCriteria)
        {
            var reportList = new List<AuditReport>();
            var findingsList = new List<GetAuditFindingForViewDto>();

            // Create lookup dictionaries
            var checklistQuestionDict = allChecklistQuestions.ToDictionary(x => x.Id);
            var orgProcessDict = allOrgProcesses.ToDictionary(x => x.Id);
            var orgUnitDict = allOrgUnits.ToDictionary(x => x.Id);
            var auditCriteriaDict = allAuditCriteria.ToDictionary(x => x.Id);

            if (type == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                reportList = BuildClauseBasedReport(masters, out findingsList, auditPlanId, checklistQuestionDict, orgUnitDict, auditCriteriaDict);
                CalculateClauseBasedSummary(masters);
            }
            else // Process-based (type == 2)
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                reportList = BuildProcessBasedReport(departments, out findingsList, auditPlanId, checklistQuestionDict, orgProcessDict, orgUnitDict, auditCriteriaDict);
                CalculateProcessBasedSummary(departments);
            }

            // Set findings from JSON
            ViewBag.findings = findingsList;

            // Calculate finding counts
            ViewBag.findingCount1 = findingsList.Count(f => f.AuditFinding.Classification == 1); // Major
            ViewBag.findingCount2 = findingsList.Count(f => f.AuditFinding.Classification == 2); // Minor
            ViewBag.findingCount3 = findingsList.Count(f => f.AuditFinding.Classification == 3); // Observation
            ViewBag.findingCount4 = findingsList.Count(f => f.AuditFinding.Classification == 4); // OFI

            return reportList;
        }

        /// <summary>
        /// Build clause-based report from JSON
        /// </summary>
        private List<AuditReport> BuildClauseBasedReport(
            List<MastersDto> masters,
            out List<GetAuditFindingForViewDto> findingsList,
            int auditPlanId,
            Dictionary<int, ChecklistQuestion> checklistQuestionDict,
            Dictionary<long, OrganizationUnit> orgUnitDict,
            Dictionary<int, LTAuditCriteria> auditCriteriaDict)
        {
            var reportList = new List<AuditReport>();
            findingsList = new List<GetAuditFindingForViewDto>();

            foreach (var master in masters)
            {
                var auditReport = new AuditReport
                {
                    MasterTitle = master.MasterName,
                    Id = master.MasterId,
                    SubClasue = new List<SubClasue>()
                };

                foreach (var subClause in master.Clauses)
                {
                    var questions = new List<Percentage>();
                    int subCompliantCount = 0;
                    int subNonCompliantCount = 0;
                    int subTotalCount = 0;

                    foreach (var question in subClause.Questions)
                    {
                        // Get finding status from JSON
                        int findingStatus = question.FindingId ?? 0;

                        // Build file list for this question - collect from all sources
                        var questionFiles = new List<QuestionFileDto>();

                        // 1. Files directly attached to the question
                        if (question.Files != null && question.Files.Any())
                        {
                            questionFiles.AddRange(question.Files.Select(f => new QuestionFileDto
                            {
                                FileName = f.FileName,
                                FilePath = f.FilePath,
                                FileExtension = f.FileExtension,
                                ContentType = f.ContentType,
                                FileSize = f.FileSize ?? 0
                            }));
                        }

                        // 2. Files from findings (if any)
                        if (question.Findings != null && question.Findings.Any())
                        {
                            foreach (var finding in question.Findings.Where(f => f.Files != null && f.Files.Any()))
                            {
                                questionFiles.AddRange(finding.Files.Select(f => new QuestionFileDto
                                {
                                    FileName = f.FileName,
                                    FilePath = f.FilePath,
                                    FileExtension = f.FileExtension,
                                    ContentType = f.ContentType,
                                    FileSize = f.FileSize ?? 0
                                }));
                            }
                        }
                        // Also check legacy Finding object
                        if (question.Finding?.Files != null && question.Finding.Files.Any())
                        {
                            questionFiles.AddRange(question.Finding.Files.Select(f => new QuestionFileDto
                            {
                                FileName = f.FileName,
                                FilePath = f.FilePath,
                                FileExtension = f.FileExtension,
                                ContentType = f.ContentType,
                                FileSize = f.FileSize ?? 0
                            }));
                        }

                        // 3. Approved files from communications
                        if (question.Communications != null && question.Communications.Any())
                        {
                            foreach (var comm in question.Communications.Where(c => c.Files != null && c.Files.Any()))
                            {
                                // Include files that are approved or have no approval status (legacy data)
                                questionFiles.AddRange(comm.Files
                                    .Where(f => f.ApprovalStatus == "Approved" || string.IsNullOrEmpty(f.ApprovalStatus))
                                    .Select(f => new QuestionFileDto
                                    {
                                        FileName = f.FileName,
                                        FilePath = f.FilePath,
                                        FileExtension = f.FileExtension,
                                        ContentType = f.ContentType,
                                        FileSize = f.FileSize ?? 0
                                    }));
                            }
                        }

                        questions.Add(new Percentage
                        {
                            Question = question.Question,
                            Description = question.Description ?? "",
                            QuestionId = question.QId,
                            Compliant = findingStatus,
                            AuditfindingId = question.FindingId ?? 0, // JSON-based doesn't use database ID, handle null
                            Files = questionFiles
                        });

                        // Build finding DTO from JSON if it's a non-compliant and should be reported
                        if (findingStatus == 2 && question.ReportFinding) // Non-Compliant that should be reported as finding
                        {
                            var checklistQuestion = checklistQuestionDict.GetValueOrDefault(question.QId);

                            // Use Findings list if available (new way), otherwise use Finding object (backward compatibility)
                            var findingsToProcess = question.Findings != null && question.Findings.Any()
                                ? question.Findings
                                : (question.Finding != null ? new List<AuditFindingDataDto> { question.Finding } : new List<AuditFindingDataDto>());

                            // If no finding data exists yet but ReportFinding is true, create a placeholder entry
                            if (!findingsToProcess.Any())
                            {
                                findingsToProcess.Add(new AuditFindingDataDto
                                {
                                    Standard = null,
                                    Requirement = null,
                                    NCStatement = null,
                                    Finding = question.Description ?? "",
                                    Evidence = null,
                                    Classification = 2, // Default to Minor NC
                                    OrganizationUnitId = null,
                                    FilePath = question.FilePath ?? ""
                                });
                            }

                            foreach (var findingData in findingsToProcess)
                            {
                                var orgUnit = findingData.OrganizationUnitId.HasValue
                                    ? orgUnitDict.GetValueOrDefault(findingData.OrganizationUnitId.Value)
                                    : null;

                                // Collect files from JSON: finding files, question files, and communication files
                                var myFiles = new List<IncidentFileDto>();

                                // 1. Files from finding data
                                if (findingData.Files != null && findingData.Files.Any())
                                {
                                    myFiles.AddRange(findingData.Files.Select(f => new IncidentFileDto
                                    {
                                        FileName = f.FileName,
                                        FilePath = f.FilePath,
                                        FileExtension = f.FileExtension,
                                        ContentType = f.ContentType,
                                        FileSize = f.FileSize ?? 0,
                                        URL = f.FilePath // FilePath contains the blob URL/path
                                    }));
                                }

                                // 2. Files from question level
                                if (question.Files != null && question.Files.Any())
                                {
                                    myFiles.AddRange(question.Files.Select(f => new IncidentFileDto
                                    {
                                        FileName = f.FileName,
                                        FilePath = f.FilePath,
                                        FileExtension = f.FileExtension,
                                        ContentType = f.ContentType,
                                        FileSize = f.FileSize ?? 0,
                                        URL = f.FilePath
                                    }));
                                }

                                // 3. Files from communications (approved evidence)
                                if (question.Communications != null && question.Communications.Any())
                                {
                                    foreach (var comm in question.Communications.Where(c => c.Files != null && c.Files.Any()))
                                    {
                                        myFiles.AddRange(comm.Files.Where(f => f.ApprovalStatus == "Approved" || string.IsNullOrEmpty(f.ApprovalStatus)).Select(f => new IncidentFileDto
                                        {
                                            FileName = f.FileName,
                                            FilePath = f.FilePath,
                                            FileExtension = f.FileExtension,
                                            ContentType = f.ContentType,
                                            FileSize = f.FileSize ?? 0,
                                            URL = f.FilePath
                                        }));
                                    }
                                }

                                findingsList.Add(new GetAuditFindingForViewDto
                                {
                                    AuditFinding = new AuditFindingDto
                                    {
                                        Standard = findingData.Standard,
                                        Requirement = findingData.Requirement ?? "",
                                        NCStatement = findingData.NCStatement ?? "",
                                        Finding = findingData.Finding ?? question.Description ?? "",
                                        Evidence = findingData.Evidence ?? "",
                                        FilePath = findingData.FilePath ?? question.FilePath ?? "",
                                        Classification = findingData.Classification ?? 2, // Default to Minor if not specified
                                        InternalAuditPlanId = auditPlanId,
                                        ChecklistQuestionId = question.QId,
                                        OrganizationUnitId = findingData.OrganizationUnitId ?? 0,
                                        Id = 0 // JSON-based doesn't use database ID
                                    },
                                    ChecklistQuestionQuestion = checklistQuestion?.Question ?? question.Question,
                                    OrganizationUnitDisplayName = orgUnit?.DisplayName ?? "",
                                    AuditCriteriaName = findingData.Standard.HasValue && auditCriteriaDict.ContainsKey(findingData.Standard.Value)
                                        ? auditCriteriaDict[findingData.Standard.Value].AuditCriteriaName
                                        : "",
                                    MyFiles = myFiles // Files loaded from JSON
                                });
                            }
                        }

                        // Count compliant/non-compliant only (1 and 2)
                        if (findingStatus == 1 || findingStatus == 2)
                        {
                            subTotalCount++;
                            if (findingStatus == 1) subCompliantCount++;
                            if (findingStatus == 2) subNonCompliantCount++;
                        }
                    }

                    if (subTotalCount > 0)
                    {
                        auditReport.SubClasue.Add(new SubClasue
                        {
                            Description = subClause.ClauseName,
                            SId = subClause.ClauseId,
                            Question = questions,
                            CPercentage = (subCompliantCount * 100) / subTotalCount,
                            NPercentage = (subNonCompliantCount * 100) / subTotalCount
                        });
                    }
                }

                reportList.Add(auditReport);
            }

            return reportList;
        }

        /// <summary>
        /// Build process-based report from JSON
        /// </summary>
        private List<AuditReport> BuildProcessBasedReport(
            List<DepartmentDto> departments,
            out List<GetAuditFindingForViewDto> findingsList,
            int auditPlanId,
            Dictionary<int, ChecklistQuestion> checklistQuestionDict,
            Dictionary<int, OrganizationProcess> orgProcessDict,
            Dictionary<long, OrganizationUnit> orgUnitDict,
            Dictionary<int, LTAuditCriteria> auditCriteriaDict)
        {
            var reportList = new List<AuditReport>();
            findingsList = new List<GetAuditFindingForViewDto>();

            foreach (var department in departments)
            {
                foreach (var process in department.Processes)
                {
                    var auditReport = new AuditReport
                    {
                        MasterTitle = $"{department.DepartmentName} - {process.ProcessName}",
                        Id = process.ProcessId,
                        SubClasue = new List<SubClasue>()
                    };

                    var questions = new List<Percentage>();
                    int processCompliantCount = 0;
                    int processNonCompliantCount = 0;
                    int processTotalCount = 0;

                    foreach (var question in process.Questions)
                    {
                        int findingStatus = question.FindingId ?? 0;

                        // Build file list for this question - collect from all sources
                        var questionFiles = new List<QuestionFileDto>();

                        // 1. Files directly attached to the question
                        if (question.Files != null && question.Files.Any())
                        {
                            questionFiles.AddRange(question.Files.Select(f => new QuestionFileDto
                            {
                                FileName = f.FileName,
                                FilePath = f.FilePath,
                                FileExtension = f.FileExtension,
                                ContentType = f.ContentType,
                                FileSize = f.FileSize ?? 0
                            }));
                        }

                        // 2. Files from findings (if any)
                        if (question.Findings != null && question.Findings.Any())
                        {
                            foreach (var finding in question.Findings.Where(f => f.Files != null && f.Files.Any()))
                            {
                                questionFiles.AddRange(finding.Files.Select(f => new QuestionFileDto
                                {
                                    FileName = f.FileName,
                                    FilePath = f.FilePath,
                                    FileExtension = f.FileExtension,
                                    ContentType = f.ContentType,
                                    FileSize = f.FileSize ?? 0
                                }));
                            }
                        }
                        // Also check legacy Finding object
                        if (question.Finding?.Files != null && question.Finding.Files.Any())
                        {
                            questionFiles.AddRange(question.Finding.Files.Select(f => new QuestionFileDto
                            {
                                FileName = f.FileName,
                                FilePath = f.FilePath,
                                FileExtension = f.FileExtension,
                                ContentType = f.ContentType,
                                FileSize = f.FileSize ?? 0
                            }));
                        }

                        // 3. Approved files from communications
                        if (question.Communications != null && question.Communications.Any())
                        {
                            foreach (var comm in question.Communications.Where(c => c.Files != null && c.Files.Any()))
                            {
                                // Include files that are approved or have no approval status (legacy data)
                                questionFiles.AddRange(comm.Files
                                    .Where(f => f.ApprovalStatus == "Approved" || string.IsNullOrEmpty(f.ApprovalStatus))
                                    .Select(f => new QuestionFileDto
                                    {
                                        FileName = f.FileName,
                                        FilePath = f.FilePath,
                                        FileExtension = f.FileExtension,
                                        ContentType = f.ContentType,
                                        FileSize = f.FileSize ?? 0
                                    }));
                            }
                        }

                        questions.Add(new Percentage
                        {
                            Question = question.Question,
                            Description = question.Description ?? "",
                            QuestionId = question.QId,
                            Compliant = findingStatus,
                            AuditfindingId = 0, // JSON-based doesn't use database ID
                            Files = questionFiles
                        });

                        // Build finding DTO from JSON if it's a non-compliant and should be reported
                        if (findingStatus == 2 && question.ReportFinding) // Non-Compliant that should be reported as finding
                        {
                            var checklistQuestion = checklistQuestionDict.GetValueOrDefault(question.QId);

                            // Use Findings list if available (new way), otherwise use Finding object (backward compatibility)
                            var findingsToProcess = question.Findings != null && question.Findings.Any()
                                ? question.Findings
                                : (question.Finding != null ? new List<AuditFindingDataDto> { question.Finding } : new List<AuditFindingDataDto>());

                            // If no finding data exists yet but ReportFinding is true, create a placeholder entry
                            if (!findingsToProcess.Any())
                            {
                                findingsToProcess.Add(new AuditFindingDataDto
                                {
                                    Standard = null,
                                    Requirement = null,
                                    NCStatement = null,
                                    Finding = question.Description ?? "",
                                    Evidence = null,
                                    Classification = 2, // Default to Minor NC
                                    OrganizationUnitId = null,
                                    FilePath = null
                                });
                            }

                            foreach (var findingData in findingsToProcess)
                            {
                                // Collect files from JSON: finding files, question files, and communication files
                                var myFiles = new List<IncidentFileDto>();

                                // 1. Files from finding data
                                if (findingData.Files != null && findingData.Files.Any())
                                {
                                    myFiles.AddRange(findingData.Files.Select(f => new IncidentFileDto
                                    {
                                        FileName = f.FileName,
                                        FilePath = f.FilePath,
                                        FileExtension = f.FileExtension,
                                        ContentType = f.ContentType,
                                        FileSize = f.FileSize ?? 0,
                                        URL = f.FilePath // FilePath contains the blob URL/path
                                    }));
                                }

                                // 2. Files from question level
                                if (question.Files != null && question.Files.Any())
                                {
                                    myFiles.AddRange(question.Files.Select(f => new IncidentFileDto
                                    {
                                        FileName = f.FileName,
                                        FilePath = f.FilePath,
                                        FileExtension = f.FileExtension,
                                        ContentType = f.ContentType,
                                        FileSize = f.FileSize ?? 0,
                                        URL = f.FilePath
                                    }));
                                }

                                // 3. Files from communications (approved evidence)
                                if (question.Communications != null && question.Communications.Any())
                                {
                                    foreach (var comm in question.Communications.Where(c => c.Files != null && c.Files.Any()))
                                    {
                                        myFiles.AddRange(comm.Files.Where(f => f.ApprovalStatus == "Approved" || string.IsNullOrEmpty(f.ApprovalStatus)).Select(f => new IncidentFileDto
                                        {
                                            FileName = f.FileName,
                                            FilePath = f.FilePath,
                                            FileExtension = f.FileExtension,
                                            ContentType = f.ContentType,
                                            FileSize = f.FileSize ?? 0,
                                            URL = f.FilePath
                                        }));
                                    }
                                }

                                findingsList.Add(new GetAuditFindingForViewDto
                                {
                                    AuditFinding = new AuditFindingDto
                                    {
                                        Standard = findingData.Standard,
                                        Requirement = findingData.Requirement ?? "",
                                        NCStatement = findingData.NCStatement ?? "",
                                        Finding = findingData.Finding ?? question.Description ?? "",
                                        Evidence = findingData.Evidence ?? "",
                                        FilePath = findingData.FilePath ?? "",
                                        Classification = findingData.Classification ?? 2,
                                        InternalAuditPlanId = auditPlanId,
                                        ChecklistQuestionId = question.QId,
                                        OrganizationProcessId = process.ProcessId,
                                        OrganizationUnitId = department.DepartmentId,
                                        Id = 0
                                    },
                                    ChecklistQuestionQuestion = checklistQuestion?.Question ?? question.Question,
                                    OrganizationProcessOrganizationProcessName = process.ProcessName,
                                    OrganizationUnitDisplayName = department.DepartmentName,
                                    AuditCriteriaName = findingData.Standard.HasValue && auditCriteriaDict.ContainsKey(findingData.Standard.Value)
                                        ? auditCriteriaDict[findingData.Standard.Value].AuditCriteriaName
                                        : "",
                                    MyFiles = myFiles // Files loaded from JSON
                                });
                            }
                        }

                        if (findingStatus == 1 || findingStatus == 2)
                        {
                            processTotalCount++;
                            if (findingStatus == 1) processCompliantCount++;
                            if (findingStatus == 2) processNonCompliantCount++;
                        }
                    }

                    // Create ONE SubClasue entry for all questions in this process
                    if (processTotalCount > 0)
                    {
                        auditReport.SubClasue.Add(new SubClasue
                        {
                            Description = process.ProcessName,
                            SId = process.ProcessId,
                            Question = questions,
                            CPercentage = (processCompliantCount * 100) / processTotalCount,
                            NPercentage = (processNonCompliantCount * 100) / processTotalCount
                        });
                    }

                    if (auditReport.SubClasue.Any())
                    {
                        reportList.Add(auditReport);
                    }
                }
            }

            return reportList;
        }

        /// <summary>
        /// Calculate summary statistics for clause-based report
        /// </summary>
        private void CalculateClauseBasedSummary(List<MastersDto> masters)
        {
            var mainClauseNames = new List<string>();
            var mainClausePercentages = new List<double?>();
            int overallCompliant = 0;
            int overallTotal = 0;

            foreach (var master in masters)
            {
                mainClauseNames.Add(master.MasterName);

                int clauseCompliant = 0;
                int clauseTotal = 0;

                foreach (var subClause in master.Clauses)
                {
                    foreach (var question in subClause.Questions)
                    {
                        int findingStatus = question.FindingId ?? 0;
                        if (findingStatus == 1 || findingStatus == 2)
                        {
                            clauseTotal++;
                            overallTotal++;
                            if (findingStatus == 1)
                            {
                                clauseCompliant++;
                                overallCompliant++;
                            }
                        }
                    }
                }

                mainClausePercentages.Add(clauseTotal > 0 ? (clauseCompliant * 100.0) / clauseTotal : 0);
            }

            ViewBag.MainClause = mainClauseNames;
            ViewBag.MainClausePer = mainClausePercentages;
            ViewBag.C = overallTotal > 0 ? (overallCompliant * 100) / overallTotal : 0;
        }

        /// <summary>
        /// Calculate summary statistics for process-based report
        /// </summary>
        private void CalculateProcessBasedSummary(List<DepartmentDto> departments)
        {
            var processNames = new List<string>();
            var processPercentages = new List<double?>();
            int overallCompliant = 0;
            int overallTotal = 0;

            foreach (var department in departments)
            {
                foreach (var process in department.Processes)
                {
                    processNames.Add($"{department.DepartmentName} - {process.ProcessName}");

                    int processCompliant = 0;
                    int processTotal = 0;

                    foreach (var question in process.Questions)
                    {
                        int findingStatus = question.FindingId ?? 0;
                        if (findingStatus == 1 || findingStatus == 2)
                        {
                            processTotal++;
                            overallTotal++;
                            if (findingStatus == 1)
                            {
                                processCompliant++;
                                overallCompliant++;
                            }
                        }
                    }

                    processPercentages.Add(processTotal > 0 ? (processCompliant * 100.0) / processTotal : 0);
                }
            }

            ViewBag.MainClause = processNames;
            ViewBag.MainClausePer = processPercentages;
            ViewBag.C = overallTotal > 0 ? (overallCompliant * 100) / overallTotal : 0;
        }
        public class Percentage
        {
            public int? Compliant { get; set; }
            public string Question { get; set; }
            public int? QuestionId { get; set; }

            public string Description { get; set; }
            public long CreatorUserId { get; set; }
            public int AuditfindingId { get; set; }

            /// <summary>
            /// Files attached to this question
            /// </summary>
            public List<QuestionFileDto> Files { get; set; } = new List<QuestionFileDto>();
        }

        /// <summary>
        /// DTO for question file attachments
        /// </summary>
        public class QuestionFileDto
        {
            public string FileName { get; set; }
            public string FilePath { get; set; }
            public string FileExtension { get; set; }
            public string ContentType { get; set; }
            public long FileSize { get; set; }
            public bool IsImage => !string.IsNullOrEmpty(FileExtension) &&
                (FileExtension.ToLower() == ".jpg" ||
                 FileExtension.ToLower() == ".jpeg" ||
                 FileExtension.ToLower() == ".png" ||
                 FileExtension.ToLower() == ".gif" ||
                 FileExtension.ToLower() == ".bmp" ||
                 FileExtension.ToLower() == ".webp");
        }
        public class SubClasue
        {
            public int? SId { get; set; }

            public string Description { get; set; }
            public List<Percentage> Question { get; set; }
            public int CPercentage { get; set; }
            public int NPercentage { get; set; }

        }
        public class AuditReport
        {
            public List<SubClasue> SubClasue { get; set; }
            public string MasterTitle { get; set; }
            public int? Id { get; set; }


        }
    //    public static string AuditTypeName(int id)
    //    {
    //        var AuditTypeList = new List<LTAuditType>
    //         {
    //    new LTAuditType { Id = 1, AuditTypeName = "Internal Audit" },
    //    new LTAuditType { Id = 2, AuditTypeName = "Operational Audit" },
    //    new LTAuditType { Id = 3, AuditTypeName = "Financial Audit" },
    //    new LTAuditType { Id = 4, AuditTypeName = "Supply Chain Audit" },
    //    new LTAuditType { Id = 5, AuditTypeName = "Customer Audit" },
    //    new LTAuditType { Id = 6, AuditTypeName = "External Audit" },

    //};
    //        string AuditTypeName = AuditTypeList.Where(c => c.Id == id).Select(c => c.AuditTypeName).FirstOrDefault();
    //        return AuditTypeName;
    //    }

        public async Task<List<UserListDto>> GetAuditors(int id)
        {

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in await _internalAuditPlanAuditorRepository.GetAllListAsync()
                                                            join o2 in await _userRepository.GetAllListAsync() on o1.AuditorId equals o2.Id
                                                            where o1.InternalAuditPlanId == id
                                                            select o2).ToList());
            return User;
        }
        public async Task<List<UserListDto>> GetAuditTeams(int id)
        {

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync()
                                                            join o2 in await _userRepository.GetAllListAsync() on o1.AuditTeamId equals o2.Id
                                                            where o1.InternalAuditPlanId == id
                                                            select o2).ToList());
            return User;
        }
        public async Task<List<string>> GetDepartments(int id)
        {

            var DepartmentsName = (from o1 in await _internalAuditScheduleDepartmentsRepository.GetAllListAsync()
                                   join o2 in await _organizationUnitRepository.GetAllListAsync() on o1.OrganizationUnitId equals o2.Id
                                   where o1.InternalAuditScheduleId == id
                                   select o2.DisplayName).ToList();
            return DepartmentsName;
        }
        public async Task<List<string>> GetCriteria(int id)
        {

            var AuditCriteriaName = (from o1 in await _internalAuditScheduleAuditCriteriasRepository.GetAllListAsync()
                                     join o2 in await _ltAuditCriteriaRepository.GetAllListAsync() on o1.LTAuditCriteriaId equals o2.Id
                                     where o1.InternalAuditScheduleId == id
                                     select o2.AuditCriteriaName).ToList();
            return AuditCriteriaName;
        }

        //public string ReportFormat()
        //{
        //   var html=


        //    return html;
        //}
    }


    public static class Extensions
    {
        public static ExpandoObject ToExpando(this object anonymousObject)
        {
            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(anonymousObject);
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var item in anonymousDictionary)
                expando.Add(item);
            return (ExpandoObject)expando;
        }
    }
}
