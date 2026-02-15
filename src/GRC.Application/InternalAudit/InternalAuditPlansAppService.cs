

using Abp;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.BackgroundJobs;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Organizations;
using Abp.RealTime;
using Abp.Runtime.Session;
using Abp.Timing;
using Abp.UI;
using GRC.Chat;
using DocumentFormat.OpenXml.Bibliography;
using GRC.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.BCM;
using GRC.Dto;
using GRC.FileStorage;
using GRC.InternalAudit.Dtos;
using GRC.LookUps;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.MultiTenancy;
using GRC.Notifications;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.QMS.InternalAudit.Question;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.RiskManagement;
using GRC.StoreProcedure;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace GRC.InternalAudit
{
    public class InternalAuditPlansAppService : GRCAppServiceBase, IInternalAuditPlansAppService
    {
		 private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
		private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
		private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
		private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		private readonly UserManager _userManager;
		private readonly IEmailSender _emailSender;
		private readonly TenantManager _tenantManager;
		private readonly IHostEnvironment _env;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<InternalAuditActivityDepartment> _internalAuditActivityDepartmentRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
        private readonly IRepository<InternalAuditActivityAuditor> _internalAuditActivityAuditorRepository;
        private readonly IRepository<InternalAuditActivityAuditTeam> _internalAuditActivityAuditTeamRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<BIProcess> _biProcessRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly IRepository<RiskActivity> _riskActivityRepository;
        private readonly IRepository<RiskHazard> _riskHazardRepository;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IOnlineClientManager _onlineClientManager;

        public InternalAuditPlansAppService(IBlobMethods blobMethods, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository,IRepository<ChecklistSubClause> checklistSubClauseRepository,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IRepository<ChecklistQuestion> checklistQuestionRepository,IRepository<AuditQuestion> auditQuestionRepository,IBackgroundJobManager backgroundJobManager,IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository,IRepository<InternalAuditActivityAuditor> internalAuditActivityAuditorRepository,IRepository<InternalAuditActivity> internalAuditActivityRepository,IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository,IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository,IRepository<InternalAuditActivityDepartment> internalAuditActivityDepartmentRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<Role> roleRepository,IRepository<UserRole, long> userRoleRepository,IRepository<User, long> userRepository,IHostEnvironment env, TenantManager tenantManager, IEmailSender emailSender, UserManager userManager, IAppNotifier appNotifier, IUserEmailer userEmailer, IStoreProcedureRepository storeProcedureRepository,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository , IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<GRC.BCM.BIProcess> biProcessRepository, IRepository<RiskActivity> riskActivityRepository, IRepository<RiskHazard> riskHazardRepository, IChatCommunicator chatCommunicator, IOnlineClientManager onlineClientManager)
		  {
            _blobMethods = blobMethods;
            _chatCommunicator = chatCommunicator;
            _onlineClientManager = onlineClientManager;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            BackgroundJobManager = backgroundJobManager;

            _internalAuditActivityRepository = internalAuditActivityRepository;
            _internalAuditActivityAuditorRepository = internalAuditActivityAuditorRepository;
            _internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
            _roleRepository = roleRepository;
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
			_internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
			_internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
			_internalAuditScheduleRepository = internalAuditScheduleRepository;
			_storeProcedureRepository = storeProcedureRepository;
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_userManager = userManager;
			_emailSender = emailSender;
			_env = env;
			_tenantManager = tenantManager;
            _checklistMastersRepository = checklistMastersRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _biProcessRepository = biProcessRepository;
            _riskActivityRepository = riskActivityRepository;
            _riskHazardRepository = riskHazardRepository;
		}

		 public async Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input)
         {
			
			var filteredInternalAuditPlans = _internalAuditPlanRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter);

			var pagedAndFilteredInternalAuditPlans = filteredInternalAuditPlans
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditPlans = from o in pagedAndFilteredInternalAuditPlans
                         select new GetInternalAuditPlanForViewDto() {
							InternalAuditPlan = new InternalAuditPlanDto
							{
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditPlans.CountAsync();

            return new PagedResultDto<GetInternalAuditPlanForViewDto>(
                totalCount,
                await internalAuditPlans.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.GetAsync(id);

            var output = new GetInternalAuditPlanForViewDto { InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(internalAuditPlan) };
			
            return output;
         }

        public async Task<GetChecklistQuestionForEditOutput> AddEditQuestion(
            int id,
            int ChecklistSubClauseId,
            int PlanId,
            int InternalAuditPlanChecklistId,
            string flow = "",
            int CLC = 1,
            int PageNumber = 1,
            string SubClauseGuid = null)
        {
            // Check if this is a JSON-based checklist
            var auditChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(InternalAuditPlanChecklistId);

            if (auditChecklist != null && !string.IsNullOrEmpty(auditChecklist.JsonData))
            {
                // JSON-based question retrieval - use GUID if provided, otherwise fall back to numeric ID
                return await GetQuestionFromJsonForClause(auditChecklist.JsonData, ChecklistSubClauseId, PageNumber, InternalAuditPlanChecklistId, SubClauseGuid);
            }
            else
            {
                // Table-based question retrieval (backward compatibility)
                var parameters = new SqlParameter[] {
                    new SqlParameter("@PageNumber", PageNumber),
                    new SqlParameter("@ChecklistSubClauseId", ChecklistSubClauseId),
                    new SqlParameter("@PlanId", PlanId),
                    new SqlParameter("@InternalAuditPlanChecklistId", InternalAuditPlanChecklistId),
                    new SqlParameter("@Id", id)
                };

                var data = await _storeProcedureRepository.GetStoreProcedureService(
                    "sp_AddEditQuestionForClause",
                    parameters
                );

                var output = MapToOutputClause(data);
                return output;
            }
        }

        /// <summary>
        /// Get question from JSON for clause-based checklist
        /// </summary>
        private async Task<GetChecklistQuestionForEditOutput> GetQuestionFromJsonForClause(string jsonData, int subClauseId, int pageNumber, int internalAuditPlanChecklistId, string subClauseGuid = null)
        {
            var output = new GetChecklistQuestionForEditOutput();

            try
            {
                // JSON is now just an array of Masters (MastersDto contains QuesDto with audit trail)
                var masters = Newtonsoft.Json.JsonConvert.DeserializeObject<List<GRC.InternalAudit.Dtos.MastersDto>>(jsonData);

                // Single pass to find question and count answers
                // Use GUID if provided, otherwise fall back to numeric index
                var (currentQuestion, totalQuestions, answeredCount, foundSubClauseGuid) =
                    FindClauseQuestionAndCountAnswers(masters, subClauseId, pageNumber, subClauseGuid);

                if (currentQuestion == null)
                    return output;

                output.ChecklistQuestion = new CreateOrEditChecklistQuestionDto
                {
                    Id = pageNumber,
                    Question = currentQuestion.Question,
                    ChecklistSubClauseId = subClauseId,
                    IsClauseQuestion = true
                };

                // Use guid if available, fallback to numeric id as string if guid is null/empty
                string questionGuid = !string.IsNullOrEmpty(currentQuestion.QuestionGuid)
                    ? currentQuestion.QuestionGuid
                    : currentQuestion.QId.ToString() ?? "";

                output.AuditQuestion = new CreateOrEditAuditQuestionDto
                {
                    QuestionGuid = questionGuid,
                    InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
                    ChecklistSubClauseId = subClauseId,
                    FindingId = currentQuestion.FindingId,
                    Description = currentQuestion.Description,
                    FilePath = currentQuestion.FilePath,
                    ReportFinding = currentQuestion.ReportFinding,
                    // Map audit trail from JSON
                    CreatorUserId = currentQuestion.CreatedBy,
                    CreationTime = currentQuestion.CreatedOn ?? DateTime.MinValue,
                    LastModifierUserId = currentQuestion.LastModifiedBy,
                    LastModificationTime = currentQuestion.LastModifiedOn
                };

                // Calculate overall progress across all clauses (JSON-based checklists)
                var (overallTotal, overallAnswered) = CountAllClauseQuestionsInJson(masters);

                // Set pagination and progress info (including overall progress)
                SetPaginationAndProgress(output, pageNumber, totalQuestions, answeredCount, currentQuestion.FindingId, overallTotal, overallAnswered);

                // Store the SubClause GUID for JavaScript to use
                output.SubClauseGuid = foundSubClauseGuid;
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to get question from JSON for clause", ex);
            }

            return output;
        }

        private (GRC.InternalAudit.Dtos.QuesDto currentQuestion, int totalQuestions, int answeredCount, string subClauseGuid)
            FindClauseQuestionAndCountAnswers(List<GRC.InternalAudit.Dtos.MastersDto> masters, int subClauseId, int pageNumber, string targetSubClauseGuid = null)
        {
            GRC.InternalAudit.Dtos.QuesDto currentQuestion = null;
            int totalQuestions = 0;
            int answeredCount = 0;
            string subClauseGuid = null;
            int currentSubClauseIndex = 0;

            // First, find the target subclause and question
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;

                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;

                    var selectedQuestions = clause.Questions.Where(q => q.IsClauseSelected == true).ToList();

                    if (!selectedQuestions.Any())
                        continue;

                    currentSubClauseIndex++;

                    // Match by GUID if provided (for JSON-based), otherwise by numeric index (for backward compatibility)
                    bool isMatch = !string.IsNullOrEmpty(targetSubClauseGuid)
                        ? clause.ClauseGuid == targetSubClauseGuid
                        : currentSubClauseIndex == subClauseId;

                    if (isMatch)
                    {
                        totalQuestions = selectedQuestions.Count;
                        subClauseGuid = clause.ClauseGuid;

                        if (pageNumber > 0 && pageNumber <= totalQuestions)
                        {
                            currentQuestion = selectedQuestions[pageNumber - 1];
                        }

                        // Count answered questions ONLY for THIS SubClause (not all subclauses)
                        answeredCount = selectedQuestions.Count(q => q.FindingId.HasValue);

                        break;
                    }
                }
                if (currentQuestion != null) break;
            }

            return (currentQuestion, totalQuestions, answeredCount, subClauseGuid);
        }

        private int CountAllAnsweredClauseQuestions(List<Clause> clauses)
        {
            int count = 0;

            foreach (var clause in clauses)
            {
                foreach (var subClause in clause.SubClauses)
                {
                    count += subClause.Questions
                        .Where(q => q.IsClauseSelected && q.FindingId.HasValue)
                        .Count();
                }
            }

            return count;
        }

        //private void SetPaginationAndProgress(GetChecklistQuestionForEditOutput output, int pageNumber, int totalQuestions, int answeredCount, int? findingId)
        //{
        //    output.CurrentPage = pageNumber;
        //    output.TotalPages = totalQuestions;
        //    output.HasPrevious = pageNumber > 1;
        //    output.HasNext = pageNumber < totalQuestions;
        //    output.PreviousPage = output.HasPrevious ? pageNumber - 1 : 0;
        //    output.NextPage = output.HasNext ? pageNumber + 1 : 0;

        //    output.IsAnswered = findingId != null;
        //    output.TotalAnswered = answeredCount;
        //    output.ProgressPercent = totalQuestions > 0 ? (decimal)answeredCount / totalQuestions * 100 : 0;
        //    output.CompletionPercent = output.ProgressPercent;
        //}

        //   public async Task<GetChecklistQuestionForEditOutput> AddEditQuestion(int id, int ChecklistSubClauseId, int PlanId,
        //int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        //   {
        //       var parameters = new SqlParameter[] {
        //           new  SqlParameter("@Id",id ),
        //           new  SqlParameter("@PlanId", PlanId),
        //            new  SqlParameter("@ChecklistSubClauseId",ChecklistSubClauseId ),
        //           new  SqlParameter("@InternalAuditPlanChecklistId", InternalAuditPlanChecklistId),
        //           new  SqlParameter("@Flow", flow),
        //            new  SqlParameter("@CLC", CLC),

        //       };

        //       var data = await _storeProcedureRepository.GetStoreProcedureService("sp_AddEditQuestionForClause", parameters);


        //       var output = MapToOutputClause(data);
        //       return output;

        //       //CreateOrEditAuditQuestionDto auditQ;
        //       //ChecklistQuestion getChecklistQuestionForEditOutput;
        //       //var checklistQuestionQuery = _checklistQuestionRepository.GetAll()
        //       //    .Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId);

        //       //var auditQuestionQuery = from aq in _auditQuestionRepository.GetAll()
        //       //                         join pck in _internalAuditPlanChecklistRepository.GetAll()
        //       //                             on aq.InternalAuditPlanChecklistId equals pck.Id
        //       //                         where aq.ChecklistSubClauseId == ChecklistSubClauseId
        //       //                             && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //       //                             && pck.InternalAuditPlanId == PlanId
        //       //                         select aq;

        //       //// Handle flow cases
        //       //if (flow == "Next" || flow == "Previous")
        //       //{
        //       //    // Get the current question
        //       //    getChecklistQuestionForEditOutput = await checklistQuestionQuery
        //       //        .FirstOrDefaultAsync(c => c.Id == id) ?? new ChecklistQuestion();

        //       //    // First await the query execution
        //       //    var auditQuestionEntity = await auditQuestionQuery
        //       //        .FirstOrDefaultAsync(aq => aq.QuestionId == getChecklistQuestionForEditOutput.Id);

        //       //    // Then map the result (no await needed here)
        //       //    auditQ = auditQuestionEntity != null
        //       //        ? ObjectMapper.Map<CreateOrEditAuditQuestionDto>(auditQuestionEntity)
        //       //        : new CreateOrEditAuditQuestionDto();

        //       //    // Additional logic for "Previous" flow
        //       //    if (flow == "Previous" && CLC == 0)
        //       //    {
        //       //        CLC = await checklistQuestionQuery.CountAsync(c => c.Id < id) + 1;
        //       //    }
        //       //}
        //       //else
        //       //{
        //       //    // Default flow logic
        //       //    if (id == 0)
        //       //    {
        //       //        // Get clause question
        //       //        getChecklistQuestionForEditOutput = await checklistQuestionQuery
        //       //            .FirstOrDefaultAsync(c => c.IsClauseQuestion) ?? new ChecklistQuestion();
        //       //    }
        //       //    else
        //       //    {
        //       //        // Get specific question
        //       //        getChecklistQuestionForEditOutput = await checklistQuestionQuery
        //       //            .FirstOrDefaultAsync(c => c.Id == id) ?? new ChecklistQuestion();
        //       //    }

        //       //    // Get corresponding audit question
        //       //    // First await the query execution
        //       //    var auditQuestionEntity = await auditQuestionQuery
        //       //        .FirstOrDefaultAsync(aq => aq.QuestionId == getChecklistQuestionForEditOutput.Id);

        //       //    // Then map the result (no await needed here)
        //       //    auditQ = auditQuestionEntity != null
        //       //        ? ObjectMapper.Map<CreateOrEditAuditQuestionDto>(auditQuestionEntity)
        //       //        : new CreateOrEditAuditQuestionDto();
        //       //}
        //       //var output = new GetChecklistQuestionForEditOutput {AuditQuestion= auditQ,ChecklistQuestion = ObjectMapper.Map<CreateOrEditChecklistQuestionDto>(getChecklistQuestionForEditOutput) };
        //       //return output;
        //   }


        //private GetChecklistQuestionForEditOutput MapToOutputClause(List<dynamic> result)
        //{
        //    var item = result?.FirstOrDefault(); // Get first item safely

        //    if (item == null)
        //    {
        //        return new GetChecklistQuestionForEditOutput
        //        {
        //            AuditQuestion = new CreateOrEditAuditQuestionDto(),
        //            ChecklistQuestion = new CreateOrEditChecklistQuestionDto()
        //        };
        //    }

        //    return new GetChecklistQuestionForEditOutput
        //    {
        //        AuditQuestion = new CreateOrEditAuditQuestionDto
        //        {
        //            Id = item.AuditQuestionId,
        //            Description = item.Description,
        //            FindingId = item.FindingId,
        //            ReportFinding = item.ReportFinding ?? false,
        //            FilePath = item.FilePath,
        //            QuestionId = item.Id,
        //            InternalAuditPlanChecklistId = item.InternalAuditPlanChecklistId,
        //            ChecklistSubClauseId = item.ChecklistSubClauseId,
        //            CreatorUserId = item.CreatorUserId,
        //            LastModifierUserId = item.LastModifierUserId,
        //        },
        //        ChecklistQuestion = new CreateOrEditChecklistQuestionDto
        //        {
        //            Id = item.Id,
        //            Question = item.Question,
        //            ChecklistSubClauseId = item.ChecklistSubClauseId,
        //        },
        //        CLC = item.CLC
        //    };
        //}

        private GetChecklistQuestionForEditOutput MapToOutputClause(List<dynamic> result)
        {
            var item = result?.FirstOrDefault();
            if (item == null)
                return new GetChecklistQuestionForEditOutput();

            var output = new GetChecklistQuestionForEditOutput
            {
                // Existing mappings
                ChecklistQuestion = new CreateOrEditChecklistQuestionDto
                {
                    Id = (int)item.Id,
                    Question = item.Question,
                    ChecklistSubClauseId = (int)item.ChecklistSubClauseId,
                    IsClauseQuestion = item.IsClauseQuestion != null ? Convert.ToBoolean(item.IsClauseQuestion) : false
                },

                AuditQuestion = new CreateOrEditAuditQuestionDto
                {
                    Id = item.AuditQuestionId != null ? (int?)item.AuditQuestionId : null,
                    Description = item.Description,
                    FindingId = item.FindingId != null ? (int?)item.FindingId : null,
                    ReportFinding = item.ReportFinding != null ? Convert.ToBoolean(item.ReportFinding) : false,
                    FilePath = item.FilePath,
                    CreatorUserId = item.CreatorUserId != null ? (long?)item.CreatorUserId : null,
                    LastModifierUserId = item.LastModifierUserId != null ? (long?)item.LastModifierUserId : null
                },

                // NEW: Pagination mappings
                CurrentPage = item.CurrentPage != null ? Convert.ToInt32(item.CurrentPage) : 1,
                TotalPages = item.TotalPages != null ? Convert.ToInt32(item.TotalPages) : 0,
                HasPrevious = item.HasPrevious != null ? Convert.ToBoolean(item.HasPrevious) : false,
                HasNext = item.HasNext != null ? Convert.ToBoolean(item.HasNext) : false,
                PreviousPage = item.PreviousPage != null ? Convert.ToInt32(item.PreviousPage) : 0,
                NextPage = item.NextPage != null ? Convert.ToInt32(item.NextPage) : 0,
                IsAnswered = item.IsAnswered != null ? Convert.ToBoolean(item.IsAnswered) : false,
                ProgressPercent = item.ProgressPercent != null ? Convert.ToInt32(item.ProgressPercent) : 0,
                TotalAnswered = item.TotalAnswered != null ? Convert.ToInt32(item.TotalAnswered) : 0,
                CompletionPercent = item.CompletionPercent != null ? Convert.ToInt32(item.CompletionPercent) : 0
            };

            return output;
        }

        public async Task<GetChecklistQuestionForEditOutput> AddEditQuestionByProcess(
            int pageNumber,
            int checklistSubClauseId,
            int organizationProcessId,
            int internalAuditPlanChecklistId,
            int planId)
        {
            // Check if this is a JSON-based checklist
            var auditChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(internalAuditPlanChecklistId);

            if (auditChecklist != null && !string.IsNullOrEmpty(auditChecklist.JsonData))
            {
                // JSON-based question retrieval
                // MAPPING: UI organizationProcessId → JSON "departmentId" field (horizontal tab)
                // MAPPING: UI checklistSubClauseId → JSON "processId" field (vertical tab)
                return await GetQuestionFromJsonForProcess(
                    auditChecklist.JsonData,
                    jsonDepartmentId: organizationProcessId,  // UI horizontal tab → JSON departmentId
                    jsonProcessId: checklistSubClauseId,      // UI vertical tab → JSON processId
                    pageNumber,
                    internalAuditPlanChecklistId);
            }
            else
            {
                // Table-based question retrieval (backward compatibility)
                var parameters = new SqlParameter[] {
                    new SqlParameter("@PageNumber", pageNumber),
                    new SqlParameter("@ChecklistSubClauseId", checklistSubClauseId),
                    new SqlParameter("@OrganizationProcessId", organizationProcessId),
                    new SqlParameter("@InternalAuditPlanChecklistId", internalAuditPlanChecklistId),
                    new SqlParameter("@PlanId", planId)
                };

                var data = await _storeProcedureRepository.GetStoreProcedureService("sp_AddEditQuestionForProcess", parameters);
                var output = MapToOutputProcess(data);
                return output;
            }
        }

        /// <summary>
        /// Get question from JSON for process-based checklist
        /// </summary>
        /// <param name="jsonData">JSON string containing checklist data</param>
        /// <param name="jsonDepartmentId">
        /// Value from UI organizationProcessId (horizontal tab showing ProcessName).
        /// Named to match JSON structure where this value is stored in "departmentId" field.
        /// In JSON: departments[].departmentId
        /// </param>
        /// <param name="jsonProcessId">
        /// Value from UI checklistSubClauseId (vertical tab showing ClauseName/DepartmentName).
        /// Named to match JSON structure where this value is stored in "processId" field.
        /// In JSON: departments[].processes[].processId
        /// </param>
        /// <param name="pageNumber">Question page number</param>
        /// <param name="internalAuditPlanChecklistId">Audit plan checklist ID</param>
        private async Task<GetChecklistQuestionForEditOutput> GetQuestionFromJsonForProcess(string jsonData, int jsonDepartmentId, int jsonProcessId, int pageNumber, int internalAuditPlanChecklistId)
        {
            var output = new GetChecklistQuestionForEditOutput();

            try
            {
                // JSON is now just an array of departments (no wrapper object)
                var departments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DepartmentDto>>(jsonData);

                if (departments == null)
                    return output;

                // Single pass to find both current question and count answers
                var (currentQuestion, totalQuestions, answeredCount) = FindQuestionAndCountAnswers(departments, jsonDepartmentId, jsonProcessId, pageNumber);

                if (currentQuestion == null)
                    return output;

                // Extract question data from strongly-typed QuesDto
                // Use guid if available, fallback to page number as string (ensures SaveToJson = true for JSON checklists)
                string questionGuid = !string.IsNullOrEmpty(currentQuestion.QuestionGuid)
                    ? currentQuestion.QuestionGuid
                    : pageNumber.ToString();
                string questionText = currentQuestion.Question ?? "";

                // Extract audit data
                int? findingId = currentQuestion.FindingId;
                string description = currentQuestion.Description;
                string filePath = currentQuestion.FilePath;
                bool reportFinding = currentQuestion.ReportFinding;

                // Extract audit trail data
                long? createdBy = currentQuestion.CreatedBy;
                DateTime? createdOn = currentQuestion.CreatedOn;
                long? lastModifiedBy = currentQuestion.LastModifiedBy;
                DateTime? lastModifiedOn = currentQuestion.LastModifiedOn;

                // Build output
                output.ChecklistQuestion = new CreateOrEditChecklistQuestionDto
                {
                    Id = pageNumber,
                    Question = questionText,
                    ChecklistSubClauseId = jsonProcessId,  // Maps to UI vertical tab (department/subclause)
                    IsClauseQuestion = false
                };

                output.AuditQuestion = new CreateOrEditAuditQuestionDto
                {
                    QuestionGuid = questionGuid,
                    InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
                    ChecklistSubClauseId = jsonProcessId,  // Maps to UI vertical tab (department/subclause)
                    OrganizationProessId = jsonDepartmentId,  // Maps to UI horizontal tab (process)
                    FindingId = findingId,
                    Description = description,
                    FilePath = filePath,
                    ReportFinding = reportFinding,
                    // Map audit trail from JSON
                    CreatorUserId = createdBy,
                    CreationTime = createdOn ?? DateTime.MinValue,
                    LastModifierUserId = lastModifiedBy,
                    LastModificationTime = lastModifiedOn
                };

                // Calculate overall progress across all departments/processes (JSON-based checklists)
                var (overallTotal, overallAnswered) = CountAllProcessQuestionsInJson(departments);

                // Set pagination and progress info (including overall progress)
                SetPaginationAndProgress(output, pageNumber, totalQuestions, answeredCount, findingId, overallTotal, overallAnswered);
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to get question from JSON for process", ex);
            }

            return output;
        }

        /// <summary>
        /// Finds a specific question and counts answered questions in JSON structure
        /// </summary>
        /// <param name="departments">JSON departments array</param>
        /// <param name="jsonDepartmentId">ID to match against JSON "departmentId" field (horizontal tab in UI)</param>
        /// <param name="jsonProcessId">ID to match against JSON "processId" field (vertical tab in UI)</param>
        /// <param name="pageNumber">Question page number to find</param>
        private (QuesDto currentQuestion, int totalQuestions, int answeredCount)
            FindQuestionAndCountAnswers(List<DepartmentDto> departments, int jsonDepartmentId, int jsonProcessId, int pageNumber)
        {
            QuesDto currentQuestion = null;
            int totalQuestions = 0;
            int answeredCount = 0;
            bool foundTargetProcess = false;

            foreach (var dept in departments)
            {
                if (dept.DepartmentId != jsonDepartmentId) continue;

                if (dept.Processes == null) continue;

                foreach (var process in dept.Processes)
                {
                    if (process.ProcessId != jsonProcessId) continue;

                    if (process.Questions == null) continue;

                    totalQuestions = process.Questions.Count;
                    foundTargetProcess = true;

                    // Get current question
                    if (pageNumber > 0 && pageNumber <= totalQuestions)
                    {
                        currentQuestion = process.Questions[pageNumber - 1];
                    }

                    // Count answered questions ONLY for THIS process (not all processes)
                    answeredCount = process.Questions.Count(q => q.FindingId.HasValue);

                    break;
                }

                if (foundTargetProcess) break;
            }

            return (currentQuestion, totalQuestions, answeredCount);
        }

        private int CountAnsweredQuestions(List<DepartmentDto> departments)
        {
            int count = 0;

            foreach (var dept in departments)
            {
                if (dept.Processes == null) continue;

                foreach (var process in dept.Processes)
                {
                    if (process.Questions == null) continue;

                    foreach (var question in process.Questions)
                    {
                        if (question.FindingId.HasValue)
                        {
                            count++;
                        }
                    }
                }
            }

            return count;
        }

        private void SetPaginationAndProgress(GetChecklistQuestionForEditOutput output, int pageNumber, int totalQuestions, int answeredCount, int? findingId, int overallTotalQuestions = 0, int overallAnsweredQuestions = 0)
        {
            output.CurrentPage = pageNumber;
            output.TotalPages = totalQuestions;
            output.HasPrevious = pageNumber > 1;
            output.HasNext = pageNumber < totalQuestions;
            output.PreviousPage = output.HasPrevious ? pageNumber - 1 : 0;
            output.NextPage = output.HasNext ? pageNumber + 1 : 0;

            output.IsAnswered = findingId != null;
            output.TotalAnswered = answeredCount;
            output.ProgressPercent = totalQuestions > 0 ? (int)Math.Round((decimal)answeredCount / totalQuestions * 100) : 0;
            output.CompletionPercent = output.ProgressPercent;

            // Overall audit progress (for JSON-based checklists)
            output.OverallTotalQuestions = overallTotalQuestions;
            output.OverallAnsweredQuestions = overallAnsweredQuestions;
            output.OverallCompletionPercent = overallTotalQuestions > 0 ? (int)Math.Round((decimal)overallAnsweredQuestions / overallTotalQuestions * 100) : 0;
        }

        /// <summary>
        /// Count all selected questions across all clauses in JSON-based checklist (for overall progress)
        /// </summary>
        private (int totalQuestions, int answeredQuestions) CountAllClauseQuestionsInJson(List<GRC.InternalAudit.Dtos.MastersDto> masters)
        {
            int totalQuestions = 0;
            int answeredQuestions = 0;

            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;

                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;

                    var selectedQuestions = clause.Questions.Where(q => q.IsClauseSelected == true).ToList();
                    totalQuestions += selectedQuestions.Count;
                    answeredQuestions += selectedQuestions.Count(q => q.FindingId.HasValue);
                }
            }

            return (totalQuestions, answeredQuestions);
        }

        /// <summary>
        /// Count all questions across all departments/processes in JSON-based checklist (for overall progress)
        /// </summary>
        private (int totalQuestions, int answeredQuestions) CountAllProcessQuestionsInJson(List<DepartmentDto> departments)
        {
            int totalQuestions = 0;
            int answeredQuestions = 0;

            foreach (var dept in departments)
            {
                if (dept.Processes == null) continue;

                foreach (var process in dept.Processes)
                {
                    if (process.Questions == null) continue;

                    totalQuestions += process.Questions.Count;
                    answeredQuestions += process.Questions.Count(q => q.FindingId.HasValue);
                }
            }

            return (totalQuestions, answeredQuestions);
        }
        // NEW METHOD: Get answered questions for Process-based audits
        public async Task<AnsweredPagesStatusDto> GetAnsweredQuestionsForProcess(
            int checklistSubClauseId,
            int organizationProcessId,
            int internalAuditPlanChecklistId,
            int planId)
        {
            // Check if this is a JSON-based checklist
            var auditChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(internalAuditPlanChecklistId);

            if (auditChecklist != null && !string.IsNullOrEmpty(auditChecklist.JsonData))
            {
                // JSON-based: Get answered pages from audit questions table
                // NOTE: organizationProcessId is the DEPARTMENT (horizontal tab), checklistSubClauseId is the PROCESS (vertical tab)
                return await GetAnsweredPagesFromJsonForProcess(auditChecklist.JsonData, checklistSubClauseId, organizationProcessId, internalAuditPlanChecklistId);
            }
            else
            {
                // Table-based (backward compatibility)
                var parameters = new SqlParameter[] {
                    new SqlParameter("@ChecklistSubClauseId", checklistSubClauseId),
                    new SqlParameter("@OrganizationProcessId", organizationProcessId),
                    new SqlParameter("@InternalAuditPlanChecklistId", internalAuditPlanChecklistId),
                    new SqlParameter("@PlanId", planId)
                };

                // Get three result sets: Compliant (FindingId=1), NonCompliant (FindingId=2), and OtherFindings (FindingId=other)

                var (compliantData, nonCompliantData, notApplicableData, notAuditedData) = await _storeProcedureRepository.GetFourResultSets(
                  "sp_GetAnsweredQuestionsForProcess",
                  parameters
              );

                var result = new AnsweredPagesStatusDto();

                // Add compliant pages (Green)
                if (compliantData != null)
                {
                    foreach (var item in compliantData)
                    {
                        result.CompliantPages.Add((int)item.PageNumber);
                    }
                }

                // Add non-compliant pages (Red)
                if (nonCompliantData != null)
                {
                    foreach (var item in nonCompliantData)
                    {
                        result.NonCompliantPages.Add((int)item.PageNumber);
                    }
                }

                // Add Not-Applicable pages (Blue)
                if (notApplicableData != null)
                {
                    foreach (var item in notApplicableData)
                    {
                        result.NotApplicablePages.Add((int)item.PageNumber);
                    }
                }
                // Add Not-Audited pages (Yellow)
                if (notAuditedData != null)
                {
                    foreach (var item in notAuditedData)
                    {
                        result.NotAuditedPages.Add((int)item.PageNumber);
                    }
                }

                return result;
            }
        }

        /// <summary>
        /// Get answered pages from JSON for process-based checklist
        /// Reads FindingId directly from JSON structure instead of database
        /// </summary>
        private Task<AnsweredPagesStatusDto> GetAnsweredPagesFromJsonForProcess(string jsonData, int processId, int departmentId, int internalAuditPlanChecklistId)
        {
            var result = new AnsweredPagesStatusDto();

            try
            {
                // JSON is now just an array of departments (no wrapper object after segregation)
                var departments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DepartmentDto>>(jsonData);

                foreach (var dept in departments)
                {
                    if (dept.DepartmentId == departmentId && dept.Processes != null)
                    {
                        foreach (var process in dept.Processes)
                        {
                            if (process.ProcessId == processId && process.Questions != null)
                            {
                                // Read FindingId directly from JSON for each question
                                int pageNum = 1;
                                foreach (var question in process.Questions)
                                {
                                    if (question.FindingId.HasValue)
                                    {
                                        switch (question.FindingId.Value)
                                        {
                                            case 1: // Compliant
                                                result.CompliantPages.Add(pageNum);
                                                break;
                                            case 2: // Non-Compliant
                                                result.NonCompliantPages.Add(pageNum);
                                                break;
                                            case 3: // Not Audited
                                                result.NotAuditedPages.Add(pageNum);
                                                break;
                                            case 4: // Not Applicable
                                                result.NotApplicablePages.Add(pageNum);
                                                break;
                                        }
                                    }
                                    // Check if question has communications
                                    if (question.Communications != null && question.Communications.Count > 0)
                                    {
                                        result.CommunicationPages.Add(pageNum);
                                    }
                                    pageNum++;
                                }
                                break;
                            }
                        }

                        if (result.CompliantPages.Any() || result.NonCompliantPages.Any() ||
                            result.NotAuditedPages.Any() || result.NotApplicablePages.Any()) break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to get answered pages from JSON for process", ex);
            }

            return Task.FromResult(result);
        }



        private GetChecklistQuestionForEditOutput MapToOutput(List<dynamic> result)
        {
            var item = result?.FirstOrDefault(); // Get first item safely

            if (item == null)
            {
                return new GetChecklistQuestionForEditOutput
                {
                    AuditQuestion = new CreateOrEditAuditQuestionDto(),
                    ChecklistQuestion = new CreateOrEditChecklistQuestionDto()
                };
            }

            return new GetChecklistQuestionForEditOutput
            {
                AuditQuestion = new CreateOrEditAuditQuestionDto
                {
                    Id = item.AuditQuestionId,
                    Description = item.Description,
                    FindingId = item.FindingId,
                    ReportFinding = item.ReportFinding ?? false,
                    FilePath = item.FilePath,
                    QuestionId = item.Id,
                    InternalAuditPlanChecklistId = item.InternalAuditPlanChecklistId,
                    ChecklistSubClauseId = item.ChecklistSubClauseId,
                    OrganizationProessId = item.OrganizationProcessId,
                    CreatorUserId = item.CreatorUserId,
                    LastModifierUserId = item.LastModifierUserId,
                },
                ChecklistQuestion = new CreateOrEditChecklistQuestionDto
                {
                    Id = item.Id,
                    Question = item.Question,
                    ChecklistSubClauseId = item.ChecklistSubClauseId,
                },
                CLC = item.CLC
            };
        }

        // NEW METHOD: Paginated question retrieval for Process-based audits
        //public async Task<GetChecklistQuestionForEditOutput> GetChecklistQuestionForEditByProcessPagination(
        //    int pageNumber,
        //    int checklistSubClauseId,
        //    int organizationProcessId,
        //    int internalAuditPlanChecklistId,
        //    int planId)
        //{
        //    var parameters = new SqlParameter[] {
        //        new SqlParameter("@PageNumber", pageNumber),
        //        new SqlParameter("@ChecklistSubClauseId", checklistSubClauseId),
        //        new SqlParameter("@OrganizationProcessId", organizationProcessId),
        //        new SqlParameter("@InternalAuditPlanChecklistId", internalAuditPlanChecklistId),
        //        new SqlParameter("@PlanId", planId)
        //    };

        //    var data = await _storeProcedureRepository.GetStoreProcedureService("sp_AddEditQuestionForProcess", parameters);
        //    var output = MapToOutputProcess(data);
        //    return output;
        //}

        // NEW METHOD: Get answered questions for Process-based audits
        //public async Task<List<int>> GetAnsweredQuestionsForProcess(
        //    int checklistSubClauseId,
        //    int organizationProcessId,
        //    int internalAuditPlanChecklistId,
        //    int planId)
        //{
        //    var parameters = new SqlParameter[] {
        //        new SqlParameter("@ChecklistSubClauseId", checklistSubClauseId),
        //        new SqlParameter("@OrganizationProcessId", organizationProcessId),
        //        new SqlParameter("@InternalAuditPlanChecklistId", internalAuditPlanChecklistId),
        //        new SqlParameter("@PlanId", planId)
        //    };

        //    var data = await _storeProcedureRepository.GetStoreProcedureService("sp_GetAnsweredQuestionsForProcess", parameters);

        //    var answeredPages = new List<int>();
        //    foreach (var item in data)
        //    {
        //        answeredPages.Add(Convert.ToInt32(item.PageNumber));
        //    }

        //    return answeredPages;
        //}

        // NEW METHOD: Map Process pagination results to output
        private GetChecklistQuestionForEditOutput MapToOutputProcess(List<dynamic> result)
        {
            var item = result?.FirstOrDefault();

            if (item == null)
            {
                return new GetChecklistQuestionForEditOutput
                {
                    AuditQuestion = new CreateOrEditAuditQuestionDto(),
                    ChecklistQuestion = new CreateOrEditChecklistQuestionDto(),
                    CurrentPage = 1,
                    TotalPages = 0,
                    HasPrevious = false,
                    HasNext = false,
                    IsAnswered = false,
                    ProgressPercent = 0,
                    TotalAnswered = 0,
                    CompletionPercent = 0
                };
            }

            return new GetChecklistQuestionForEditOutput
            {
                AuditQuestion = new CreateOrEditAuditQuestionDto
                {
                    Id = item.AuditQuestionId == 0 ? (int?)null : item.AuditQuestionId,
                    Description = item.Description ?? string.Empty,
                    FindingId = item.FindingId != 0 ? item.FindingId : (int?)null,
                    ReportFinding = item.ReportFinding != null ? Convert.ToBoolean(item.ReportFinding) : false,
                    FilePath = item.FilePath ?? string.Empty,
                    QuestionId = item.Id,
                    InternalAuditPlanChecklistId = item.InternalAuditPlanChecklistId,
                    ChecklistSubClauseId = item.ChecklistSubClauseId,
                    OrganizationProessId = item.OrganizationProcessId,
                    CreatorUserId = item.CreatorUserId,
                    LastModifierUserId = item.LastModifierUserId,
                },
                ChecklistQuestion = new CreateOrEditChecklistQuestionDto
                {
                    Id = item.Id,
                    Question = item.Question,
                    ChecklistSubClauseId = item.ChecklistSubClauseId,
                },
                CLC = 0, // Not used in pagination mode
                // Pagination properties
                CurrentPage = item.CurrentPage != null ? Convert.ToInt32(item.CurrentPage) : 1,
                TotalPages = item.TotalPages != null ? Convert.ToInt32(item.TotalPages) : 0,
                HasPrevious = item.HasPrevious != null ? Convert.ToBoolean(item.HasPrevious) : false,
                HasNext = item.HasNext != null ? Convert.ToBoolean(item.HasNext) : false,
                IsAnswered = item.IsAnswered != null ? Convert.ToBoolean(item.IsAnswered) : false,
                ProgressPercent = item.ProgressPercent != null ? Convert.ToInt32(item.ProgressPercent) : 0,
                TotalAnswered = item.TotalAnswered != null ? Convert.ToInt32(item.TotalAnswered) : 0,
                CompletionPercent = item.CompletionPercent != null ? Convert.ToInt32(item.CompletionPercent) : 0
            };
        }


        public async Task<AuditQuestionCountsDto> ChecklistProgress(int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool isProcess, bool isOverall, int? OrganizationProcessId)
        {

            var parameters = new SqlParameter[] {
                                 new  SqlParameter("@ChecklistSubClauseId",ChecklistSubClauseId ),
               new  SqlParameter("@OrganizationProcessId", OrganizationProcessId),
                new  SqlParameter("@InternalAuditPlanChecklistId", InternalAuditPlanChecklistId),
                new  SqlParameter("@IsProcess", isProcess),
                 new  SqlParameter("@IsOverall", isOverall),

            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("sp_ChecklistProgress", parameters);

            var output = MapProgressToOutput(data);
            return output;
        }

        private AuditQuestionCountsDto MapProgressToOutput(List<dynamic> result)
        {
            var item = result?.FirstOrDefault(); // Get first item safely

           
            return new AuditQuestionCountsDto
            {
              CLQ = item.CLQ,
              AQ = item.AQ,
              IsOverall=item.IsOverall,
            };
        }

        public async Task<CreateOrEditAuditQuestionDto> AuditQuestionProfile(int? Id, int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool IsProcess, int? OrganizationProcessId)
        {

            var parameters = new SqlParameter[] {
                                                 new  SqlParameter("@Id",Id ),
                                 new  SqlParameter("@ChecklistSubClauseId",ChecklistSubClauseId ),
               new  SqlParameter("@OrganizationProcessId", OrganizationProcessId),
                new  SqlParameter("@InternalAuditPlanChecklistId", InternalAuditPlanChecklistId),
                new  SqlParameter("@IsProcess", IsProcess),

            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("sp_AuditQuestionProfile", parameters);

            var output = MapProfileToOutput(data);
            return output;
        }

        private CreateOrEditAuditQuestionDto MapProfileToOutput(List<dynamic> result)
        {
            var item = result?.FirstOrDefault(); // Get first item safely
            if (item == null)
                return new CreateOrEditAuditQuestionDto();
            else
                return new CreateOrEditAuditQuestionDto
                {
                    Id = item.Id,
                    Description = item.Description,
                    FindingId = item.FindingId,
                    ReportFinding = item.ReportFinding,
                    FilePath = item.FilePath,
                    QuestionId = item.QuestionId,
                    InternalAuditPlanChecklistId = item.InternalAuditPlanChecklistId,
                    ChecklistSubClauseId = item.ChecklistSubClauseId,
                    OrganizationProessId = item.OrganizationProessId,
                    CreatorUserId = item.CreatorUserId,
                    LastModifierUserId = item.LastModifierUserId
                };
        }

        public async Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input)
         {
				var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync(input.Id);

				// Ensure ActivitiesJson is populated (migrate from table if needed)
				var activitiesJson = await EnsureActivitiesJsonAsync(input.Id);

				var output = new GetInternalAuditPlanForEditOutput
				{
					InternalAuditPlan = ObjectMapper.Map<CreateOrEditInternalAuditPlanDto>(internalAuditPlan)
				};

				// Set the ActivitiesJson in the output
				output.InternalAuditPlan.ActivitiesJson = activitiesJson;

            return output;
         }
		[IgnoreAntiforgeryToken]
		public async Task<object> CreateOrEdit(CreateOrEditInternalAuditPlanDto input)
		{
			var isCreateMode = input.Id == null;
			var tenantId = AbpSession.TenantId.HasValue ? (int?)AbpSession.TenantId : null;

			// Update schedule status only in CREATE mode
			if (isCreateMode)
			{
				var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.InternalAuditScheduleId);
				if (internalAuditSchedule != null)
				{
					internalAuditSchedule.Status = 2;
					await _internalAuditScheduleRepository.UpdateAsync(internalAuditSchedule);
				}
			}

			// Map and save the audit plan
			var internalAuditPlan = ObjectMapper.Map<InternalAuditPlan>(input);
			internalAuditPlan.TenantId = tenantId;
			var id = await _internalAuditPlanRepository.InsertOrUpdateAndGetIdAsync(internalAuditPlan);

			// In EDIT mode, delete existing auditors and team members first
			if (!isCreateMode)
			{
				await _internalAuditPlanAuditorRepository.DeleteAsync(a => a.InternalAuditPlanId == input.Id);
				await _internalAuditPlanAuditTeamRepository.DeleteAsync(a => a.InternalAuditPlanId == input.Id);
			}

			// Insert auditors
			await InsertAuditorsAsync(id, input.MemberedAuditor, tenantId);

			// Insert audit team members
			await InsertAuditTeamAsync(id, input.MemberedAuditTeam, tenantId);

			return id;
		}

		/// <summary>
		/// Helper method to insert auditors for an audit plan
		/// </summary>
		private async Task InsertAuditorsAsync(int planId, List<long> auditorIds, int? tenantId)
		{
			if (auditorIds == null || auditorIds.Count == 0) return;

			foreach (var item in auditorIds)
			{
				var auditor = new InternalAuditPlanAuditor
				{
					InternalAuditPlanId = planId,
					AuditorId = item,
					TenantId = tenantId
				};
				await _internalAuditPlanAuditorRepository.InsertAsync(auditor);
			}
		}

		/// <summary>
		/// Helper method to insert audit team members for an audit plan
		/// </summary>
		private async Task InsertAuditTeamAsync(int planId, List<long> teamMemberIds, int? tenantId)
		{
			if (teamMemberIds == null || teamMemberIds.Count == 0) return;

			foreach (var item in teamMemberIds)
			{
				var teamMember = new InternalAuditPlanAuditTeam
				{
					InternalAuditPlanId = planId,
					AuditTeamId = (int)item,
					TenantId = tenantId
				};
				await _internalAuditPlanAuditTeamRepository.InsertAsync(teamMember);
			}
		}

		/// <summary>
		/// Ensures ActivitiesJson is populated. If empty, migrates activities from InternalAuditActivity table.
		/// Used by: GetInternalAuditPlanForEdit, GetPlan, GetAuditPlanReport
		/// </summary>
		private async Task<string> EnsureActivitiesJsonAsync(int planId)
		{
			var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(planId);
			if (plan == null) return "[]";

			// If JSON already exists, return it
			if (!string.IsNullOrEmpty(plan.ActivitiesJson))
			{
				return plan.ActivitiesJson;
			}

			// Load activities from InternalAuditActivity table (legacy data)
			var activities = await _internalAuditActivityRepository
				.GetAll()
				.Where(a => a.InternalAuditPlanId == planId && !a.IsDeleted)
				.ToListAsync();

			if (!activities.Any())
			{
				return "[]";
			}

			// Get all related data (auditors, audit team, departments)
			var activityIds = activities.Select(a => a.Id).ToList();

			var auditors = await _internalAuditActivityAuditorRepository
				.GetAll()
				.Where(a => activityIds.Contains(a.InternalAuditActivityId) && !a.IsDeleted)
				.ToListAsync();

			var auditTeams = await _internalAuditActivityAuditTeamRepository
				.GetAll()
				.Where(a => activityIds.Contains(a.InternalAuditActivityId) && !a.IsDeleted)
				.ToListAsync();

			var departments = await _internalAuditActivityDepartmentRepository
				.GetAll()
				.Where(a => activityIds.Contains(a.InternalAuditActivityId) && !a.IsDeleted)
				.ToListAsync();

			// Get user names for display
			var allUserIds = auditors.Select(a => a.AuditorId)
				.Union(auditTeams.Select(a => a.AuditTeamId))
				.Distinct()
				.ToList();

			var users = await _userRepository
				.GetAll()
				.Where(u => allUserIds.Contains(u.Id))
				.Select(u => new { u.Id, u.FullName })
				.ToListAsync();

			var userDict = users.ToDictionary(u => u.Id, u => u.FullName);

			// Get department names
			var deptIds = departments.Select(d => d.OrganizationUnitId).Where(id => id.HasValue).Select(id => id.Value).Distinct().ToList();
			var depts = await _organizationUnitRepository
				.GetAll()
				.Where(o => deptIds.Contains(o.Id))
				.Select(o => new { o.Id, o.DisplayName })
				.ToListAsync();

			var deptDict = depts.ToDictionary(d => d.Id, d => d.DisplayName);

			// Convert to JSON format
			var activityDtos = activities.Select(a => new ActivityJsonDto
			{
				Guid = Guid.NewGuid().ToString(),
				Id = a.Id,
				DayDate = a.DayDate,
				StartTime = a.StartTime.ToString(@"hh\:mm"),
				EndTime = a.EndTime.ToString(@"hh\:mm"),
				Description = a.Description,
				IsFinished = a.IsFinished ?? false,
				AuditorIds = auditors.Where(x => x.InternalAuditActivityId == a.Id).Select(x => x.AuditorId).ToList(),
				AuditTeamIds = auditTeams.Where(x => x.InternalAuditActivityId == a.Id).Select(x => x.AuditTeamId).ToList(),
				DepartmentIds = departments.Where(x => x.InternalAuditActivityId == a.Id && x.OrganizationUnitId.HasValue).Select(x => x.OrganizationUnitId.Value).ToList(),
				AuditorNames = auditors.Where(x => x.InternalAuditActivityId == a.Id).Select(x => userDict.ContainsKey(x.AuditorId) ? userDict[x.AuditorId] : "").ToList(),
				AuditTeamNames = auditTeams.Where(x => x.InternalAuditActivityId == a.Id).Select(x => userDict.ContainsKey(x.AuditTeamId) ? userDict[x.AuditTeamId] : "").ToList(),
				DepartmentNames = departments.Where(x => x.InternalAuditActivityId == a.Id && x.OrganizationUnitId.HasValue).Select(x => deptDict.ContainsKey(x.OrganizationUnitId.Value) ? deptDict[x.OrganizationUnitId.Value] : "").ToList()
			}).ToList();

			var activitiesJson = JsonConvert.SerializeObject(activityDtos);

			// SAVE to InternalAuditPlan table (one-time migration)
			plan.ActivitiesJson = activitiesJson;
			await _internalAuditPlanRepository.UpdateAsync(plan);

			return activitiesJson;
		}


		 protected virtual async Task Create(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = ObjectMapper.Map<InternalAuditPlan>(input);

			
			
		

            await _internalAuditPlanRepository.InsertOrUpdateAndGetIdAsync(internalAuditPlan);
         }

		 protected virtual async Task Update(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditPlan);
         }


		public async Task SendAndNotify(EntityDto input)
		{
            // Use ActivitiesJson as source of truth
            var data = await GetPlanActivities(input.Id);
            var internalAuditSchedules = (from o in _internalAuditScheduleRepository.GetAll()
                                          join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                                          from ia in ps1.DefaultIfEmpty()


                                          let InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia)
                                          where ia.Id == input.Id

                                          let DepartmentName = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                                join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                                                where o1.InternalAuditScheduleId == o.Id
                                                                select o2.DisplayName).ToList()

                                          let AuditTeam = (from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                                                                                               join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                                                                                               where o1.InternalAuditPlanId == input.Id
                                                                                               select o2).ToList()
                                          let LeadAuditor = (from o1 in _internalAuditPlanAuditorRepository.GetAll()
                                                                                                 join o2 in _userRepository.GetAll() on o1.AuditorId equals o2.Id
                                                                                                 where o1.InternalAuditPlanId == input.Id
                                                                                                 select o2).ToList()
                                          let AuditCriteriaName = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                                   join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                                   where o1.InternalAuditScheduleId == o.Id
                                                                   select o2.AuditCriteriaName).ToList()

                                          select new GetInternalAuditScheduleForViewDto()
                                          {
                                              InternalAuditSchedule = new InternalAuditScheduleDto
                                              {
                                               //   AuditType = AuditTypeName(o.AuditTypeId),
                                                  AuditLocation = o.AuditLocation,
                                                  AuditPurpose = o.AuditPurpose,
                                                  CustomerId = o.CustomerId,
                                                  Date = o.Date,
                                                  OrganizationName = o.OrganizationName,
                                                  SupplierId = o.SupplierId,
                                                  Id = o.Id,
                                                  AuditTypeId = o.AuditTypeId,
                                                  Status = o.Status,
                                                  CancelReason = o.CancelReason,
                                                  Confidentiality = o.Confidentiality,
                                                  AuditSummary = o.AuditSummary,
                                                  Objective = o.Objective,
                                                  Observation = o.Observation,

                                              },
                                              InternalAuditPlan = InternalAuditPlans,
                                              AuditCriteria = string.Join(", ", AuditCriteriaName),
                                              OrganizationUnit = string.Join(", ", DepartmentName),
                                              Auditor= ObjectMapper.Map<List<UserListDto>>(LeadAuditor),
                                              AuditTeam = ObjectMapper.Map<List<UserListDto>>(AuditTeam),
                                              TenantName= TenantManager.FindById((int)AbpSession.TenantId).Name
                                          }).FirstOrDefault();
            var userList = await _userManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative);

            List<UserListDto> users = new List<UserListDto>();
            users.AddRange(internalAuditSchedules.Auditor);
            users.AddRange(internalAuditSchedules.AuditTeam);
            users.AddRange(ObjectMapper.Map<List<UserListDto>>(userList));

            // Check if the list is empty  
            if (userList == null || !userList.Any())
            {
                internalAuditSchedules.MR = ""; // Handle the case where the list is empty  
            }
            else
            {
                // Create a comma-separated string of full names  
                internalAuditSchedules.MR = string.Join(", ", userList.Select(user => user.FullName));
            }

            var sb = new StringBuilder();
            sb.AppendLine("<div data-size=\"A4\" class=\"table-responsive templateMRM\">");

            sb.AppendLine("<table border=\"1\" cellspacing=\"0\" cellpadding=\"0\" class=\"mb-3\">");
            sb.AppendLine("<tbody>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td height=\"120\" width=\"175\" rowspan=\"2\" valign=\"middle\">");
            sb.AppendLine($"<img src=\"https://mynextlevel.online/TenantCustomization/GetLogo?tenantId={AbpSession.TenantId}\" width=\"150\" height=\"55\" alt=\"Next Level\">");
            sb.AppendLine("</td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td width=\"552\" valign=\"middle\" style=\"text-align:center\">");
            sb.AppendLine("<p style=\"font-size:xx-large\">Audit Plan</p>");
            sb.AppendLine("</td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("</tbody>");
            sb.AppendLine("</table>");

            sb.AppendLine("<table class=\"table-responsive\" border =\"1\" cellspacing=\"0\" cellpadding=\"0\">");
            sb.AppendLine("<tbody>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td width=\"170\" valign=\"top\"><p><strong>ORGANIZATION NAME</strong></p></td>");
            sb.AppendLine($"<td width=\"558\" colspan=\"8\" valign=\"top\"><p>{internalAuditSchedules.TenantName}</p></td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td width=\"170\" valign=\"top\"><p><strong>MANAGEMENT REPRESENTATIVE</strong></p></td>");
            sb.AppendLine($"<td width=\"558\" colspan=\"8\" valign=\"top\"><p>{internalAuditSchedules.MR}</p></td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td width=\"170\" valign=\"top\"><p><strong>AUDIT START DATE</strong></p></td>");
            sb.AppendLine($"<td width=\"208\" colspan=\"3\" valign=\"top\"><p>{internalAuditSchedules.InternalAuditPlan.StartDate:ddd, dd MMM yyyy}</p></td>");
            sb.AppendLine("<td width=\"170\" colspan=\"2\" valign=\"top\"><p><strong>AUDIT END DATE</strong></p></td>");
            sb.AppendLine($"<td width=\"236\" colspan=\"3\" valign=\"top\"><p>{internalAuditSchedules.InternalAuditPlan.EndDate:ddd, dd MMM yyyy}</p></td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td width=\"170\" valign=\"top\"><p><strong>AUDIT TYPE</strong></p></td>");
            sb.AppendLine($"<td width=\"208\" colspan=\"3\" valign=\"top\"><p>{internalAuditSchedules.InternalAuditSchedule.AuditType}</p></td>");
            sb.AppendLine("<td width=\"113\" colspan=\"2\" valign=\"top\"><p><strong>AUDIT CRITERIA</strong></p></td>");
            sb.AppendLine($"<td width=\"236\" colspan=\"3\" valign=\"top\"><p>{internalAuditSchedules.AuditCriteria}</p></td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td width=\"170\" rowspan=\"2\" valign=\"top\"><p><strong>AUDIT TEAM</strong></p></td>");
            sb.AppendLine("<td width=\"142\" valign=\"top\"><p><strong><u>Lead Auditor</u></strong></p></td>");
            sb.AppendLine("<td width=\"142\" colspan=\"7\" valign=\"top\"><p><strong><u>Audit Team</u></strong></p></td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("<tr>");
            sb.AppendLine("<td width=\"142\" valign=\"top\">");

            foreach (var itm in internalAuditSchedules.Auditor)
            {
                //<img src=\"https://mynextlevel.online{profilePicture}\" class=\"profile-image-sm rounded-circle\"  /> var profilePicture = $"/Profile/GetProfilePictureByUser?userId={itm.Id}&profilePictureId={itm.ProfilePictureId}";
                sb.AppendLine($"<p>{itm.FullName}</p>");
            }

            sb.AppendLine("</td>");
            sb.AppendLine("<td width=\"142\" colspan=\"7\" valign=\"top\">");

            foreach (var itm in internalAuditSchedules.AuditTeam)
            {
                // <p><img src=\"https://mynextlevel.online{profilePicture}\" class=\"profile-image-sm rounded-circle\" /> var profilePicture = $"/Profile/GetProfilePictureByUser?userId={itm.Id}&profilePictureId={itm.ProfilePictureId}";
                sb.AppendLine($"<p>{itm.FullName}</p>");
            }

            sb.AppendLine("</td>");
            sb.AppendLine("</tr>");
            //sb.AppendLine("<tr height=\"0\">");
            //sb.AppendLine("<td width=\"170\"></td>");
            //sb.AppendLine("<td width=\"136\"></td>");
            //sb.AppendLine("<td width=\"43\"></td>");
            //sb.AppendLine("<td width=\"17\"></td>");
            //sb.AppendLine("<td width=\"75\"></td>");
            //sb.AppendLine("<td width=\"37\"></td>");
            //sb.AppendLine("<td width=\"52\"></td>");
            //sb.AppendLine("<td width=\"35\"></td>");
            //sb.AppendLine("<td width=\"134\"></td>");
            //sb.AppendLine("</tr>");
            sb.AppendLine("</tbody>");
            sb.AppendLine("</table>");

            if (data.Count > 0)
            {
                sb.AppendLine("<div class=\"row\">");
                sb.AppendLine("<div class=\"col-sm-12\">");
                sb.AppendLine("<div class=\"table-responsive\">");
                sb.AppendLine("<table class=\"table mt-5\" border=\"1\">");
                sb.AppendLine("<thead style=\"background-color: lightgray;\">");
                sb.AppendLine("<tr>");
                sb.AppendLine("<th style=\"white-space:nowrap\">Start Time</th>");
                sb.AppendLine("<th style=\"white-space:nowrap\">End Time</th>");
                sb.AppendLine("<th>Description</th>");
                sb.AppendLine("<th>Department</th>");
                sb.AppendLine("<th>Audit Team</th>");
                sb.AppendLine("</tr>");
                sb.AppendLine("</thead>");
                sb.AppendLine("<tbody>");

                var group = data.GroupBy(c => new { c.DayDate });

                foreach (var itmg in group)
                {
                    sb.AppendLine($"<tr class=\"group\"><td colspan=\"5\" style=\"font-weight:bolder\">{itmg.Key.DayDate:dddd, dd MMMM yyyy}</td></tr>");

                    foreach (var itma in itmg)
                    {
                        sb.AppendLine("<tr>");
                        sb.AppendLine($"<td>{itma.StartTime:hh\\:mm}</td>");
                        sb.AppendLine($"<td>{itma.EndTime:hh\\:mm}</td>");
                        sb.AppendLine($"<td>{itma.Description}</td>");
                        sb.AppendLine($"<td>{itma.DepartmentName}</td>");

                        // TeamDetailName now contains UserListDto with FullName (from JSON)
                        var teamNames = itma.TeamDetailName?.Select(flag => flag.FullName ?? "").ToList() ?? new List<string>();
                        var team = string.Join(", ", teamNames);

                        sb.AppendLine($"<td>{team}</td>");
                        sb.AppendLine("</tr>");
                    }
                }

                sb.AppendLine("</tbody>");
                sb.AppendLine("</table>");
                sb.AppendLine("</div>");
                sb.AppendLine("</div>");
                sb.AppendLine("</div>");
            }

            sb.AppendLine("<br clear=\"all\" />");
            sb.AppendLine("<table cellspacing=\"0\" cellpadding=\"0\">");
            sb.AppendLine("<tbody>");
            sb.AppendLine("<tr>");
            sb.AppendLine($"<td width=\"365\" valign=\"top\"><p id=\"sDate\"><strong>Date: {DateTime.Now:dd/MM/yyyy HH:mm}</strong></p></td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("</tbody>");
            sb.AppendLine("</table>");
            sb.AppendLine("</div>");

           string htmlContent = sb.ToString();

            await BackgroundJobManager.EnqueueAsync<EmailNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
            {
                TenantId = (int?)AbpSession.TenantId,
                UserIds = users.Select(c => c.Id).ToList(),
                Template = htmlContent,
                ManagementReview = null,
                AuditPlan=internalAuditSchedules,
                UserId = AbpSession.UserId
            });
        }
        public async Task Delete(EntityDto input)
         {
            await _internalAuditPlanRepository.DeleteAsync(input.Id);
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

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in _internalAuditPlanAuditorRepository.GetAll()
                                                            join o2 in _userRepository.GetAll() on o1.AuditorId equals o2.Id
                                                            where o1.InternalAuditPlanId == id
                                                            select o2).ToList());
            return User;
        }
        public async Task<List<UserListDto>> GetAuditTeams(int id)
        {

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                                                            join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                                                            where o1.InternalAuditPlanId == id
                                                            select o2).ToList());
            return User;
        }

        public async Task<List<string>> GetDepartments(int id)
        {

            var DepartmentsName = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                   join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                   where o1.InternalAuditScheduleId == id
                                   select o2.DisplayName).ToList();
            return DepartmentsName;
        }
        public async Task<List<string>> GetCriteria(int id)
        {

            var AuditCriteriaName = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                     join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                     where o1.InternalAuditScheduleId == id
                                     select o2.AuditCriteriaName).ToList();
            return AuditCriteriaName;
        }

        public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
            var selectListGroups = data
                    .Select(i => i.Department)
                    .Distinct()
                    .ToDictionary(i => i,
                        i => new SelectListGroup
                        {
                            Name = i
                        });
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Group = selectListGroups[user.Department],
                           Disabled = !user.ActivateLogin
                       });

        }


        public async Task<IEnumerable<SelectListItem>> Auditor()
        {
          var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.Auditor);
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                       });

        }

        public async Task<string> MemberedAuditCriteria(int? InternalAuditScheduleId)
        {
            return String.Join(",", (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                     join ac in _ltAuditCriteriaRepository.GetAll() on o.LTAuditCriteriaId equals ac.Id
                                     where o.InternalAuditScheduleId == InternalAuditScheduleId
                                     select ac.AuditCriteriaName).ToList());

        }
        public async Task<string> MemberedOrganizationUnits(int? InternalAuditScheduleId)
        {
            return String.Join(",", (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                     join ou in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals ou.Id
                                     where o1.InternalAuditScheduleId == InternalAuditScheduleId
                                     select ou.DisplayName).ToList());

        }
        //public async Task<string> MemberedOrganizationUnits(int? InternalAuditScheduleId)
        //{
        //    return String.Join(",", (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
        //                             join ou in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals ou.Id
        //                             where o1.InternalAuditScheduleId == InternalAuditScheduleId
        //                             select ou.DisplayName).ToList());

        //}

        public class Attendee
		{
			public string AttendeeName { get; set; }
			public string AttendeeEmail { get; set; }
		}
        public async Task<IEnumerable<Employee>> UserListWithDepartmentEmail()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = true,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }

            }
            return result;

        }

        /// <summary>
        /// Upload audit plan document to Azure Blob Storage
        /// </summary>
        public async Task<string> UploadAuditPlanDocument(Microsoft.AspNetCore.Http.IFormFile file, string documentFolder)
        {
            var URL = "";

            // Connect to Azure Blob Storage
            var container = await _blobMethods.SetUpContainer();

            if (file.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    var FileName = file.FileName;
                    var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    var Extension = Path.GetExtension(FileName);

                    // Add timestamp to filename to ensure uniqueness
                    var newFileName = FileNameWithoutExtension + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Extension;
                    var blobName = documentFolder + "/" + newFileName;

                    // Copy file to memory stream
                    await file.CopyToAsync(ms);
                    ms.Position = 0;

                    // Upload to Azure Blob
                    var blob = container.GetBlockBlobReference(blobName);
                    await blob.UploadFromStreamAsync(ms);

                    // Return the blob URL
                    URL = blob.Uri.ToString();
                }
            }

            return URL;
        }

        /// <summary>
        /// Update InternalAuditPlan with file information after upload
        /// </summary>
        public async Task UpdatePlanWithFileInfo(int planId, InternalAuditPlanFileDto fileDto)
        {
            var plan = await _internalAuditPlanRepository.GetAsync(planId);

            if (plan == null)
            {
                throw new UserFriendlyException(L("InternalAuditPlanNotFound"));
            }

            // Update file-related fields
            plan.FileName = fileDto.FileName;
            plan.FilePath = fileDto.FilePath;
            plan.FileExtension = fileDto.FileExtension;
            plan.ContentType = fileDto.ContentType;
            plan.FileSize = fileDto.FileSize;

            await _internalAuditPlanRepository.UpdateAsync(plan);
        }

        /// <summary>
        /// Download audit plan document from Azure Blob Storage
        /// </summary>
        public async Task<byte[]> DownloadAuditPlanDocument(string fileUrl)
        {
            var container = await _blobMethods.SetUpContainer();

            // Extract blob name from URL
            var uri = new Uri(fileUrl);
            var blobName = uri.AbsolutePath.Substring(uri.AbsolutePath.IndexOf('/', 1) + 1);

            var blob = container.GetBlockBlobReference(blobName);

            using (var ms = new MemoryStream())
            {
                await blob.DownloadToStreamAsync(ms);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Delete audit plan document from Azure Blob Storage and database
        /// </summary>
        public async Task DeleteAuditPlanFile(int planId)
        {
            var plan = await _internalAuditPlanRepository.GetAsync(planId);

            if (plan == null)
            {
                throw new UserFriendlyException(L("PlanNotFound"));
            }

            // Delete from Azure Blob Storage if file exists
            if (!string.IsNullOrEmpty(plan.FilePath))
            {
                try
                {
                    var container = await _blobMethods.SetUpContainer();

                    // Extract blob name from URL
                    var uri = new Uri(plan.FilePath);
                    var blobName = uri.AbsolutePath.Substring(uri.AbsolutePath.IndexOf('/', 1) + 1);

                    var blob = container.GetBlockBlobReference(blobName);

                    // Delete the blob
                    await blob.DeleteIfExistsAsync();
                }
                catch (Exception ex)
                {
                    // Log error but continue to clear database fields
                    Logger.Error("Error deleting file from Azure Blob Storage", ex);
                }
            }

            // Clear file fields in database
            plan.FileName = null;
            plan.FilePath = null;
            plan.FileExtension = null;
            plan.ContentType = null;
            plan.FileSize = null;

            await _internalAuditPlanRepository.UpdateAsync(plan);
        }

        /// <summary>
        /// Get membered audit criteria names for plan schedule
        /// </summary>
        public async Task<string> GetMemberedAuditCriteriaNamesForPlan(int scheduleId)
        {
            var names = await (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                               join ac in _ltAuditCriteriaRepository.GetAll() on o.LTAuditCriteriaId equals ac.Id
                               where o.InternalAuditScheduleId == scheduleId
                               select ac.AuditCriteriaName).ToListAsync();

            return string.Join(", ", names);
        }

        /// <summary>
        /// Get membered organization unit names for plan schedule
        /// </summary>
        public async Task<string> GetMemberedOrganizationUnitNamesForPlan(int scheduleId)
        {
            var names = await (from o in _internalAuditScheduleDepartmentsRepository.GetAll()
                               join ou in _organizationUnitRepository.GetAll() on o.OrganizationUnitId equals ou.Id
                               where o.InternalAuditScheduleId == scheduleId
                               select ou.DisplayName).ToListAsync();

            return string.Join(", ", names);
        }

        /// <summary>
        /// Get unique company names (top-level organizations where ParentId is null) for selected departments
        /// </summary>
        public async Task<string> GetCompanyNamesForPlan(int scheduleId)
        {
            // Get all organizational units
            var allOrgUnits = await _organizationUnitRepository.GetAll().ToListAsync();

            // Get selected department IDs
            var selectedDepartmentIds = await (from o in _internalAuditScheduleDepartmentsRepository.GetAll()
                                               where o.InternalAuditScheduleId == scheduleId
                                               select o.OrganizationUnitId).ToListAsync();

            var companyNames = new HashSet<string>();

            // For each selected department, trace up to find the company
            foreach (var deptId in selectedDepartmentIds)
            {
                var companyName = GetCompanyNameRecursive(deptId, allOrgUnits);
                if (!string.IsNullOrEmpty(companyName))
                {
                    companyNames.Add(companyName);
                }
            }

            return string.Join(", ", companyNames.OrderBy(c => c));
        }

        /// <summary>
        /// Recursive helper to trace up the hierarchy to find the top-level company
        /// </summary>
        private string GetCompanyNameRecursive(long orgUnitId, List<Abp.Organizations.OrganizationUnit> allOrgUnits)
        {
            var currentUnit = allOrgUnits.FirstOrDefault(ou => ou.Id == orgUnitId);

            if (currentUnit == null)
            {
                return null;
            }

            // If no parent, this is the company (top-level)
            if (currentUnit.ParentId == null)
            {
                return currentUnit.DisplayName;
            }

            // Recursively trace up to the parent
            return GetCompanyNameRecursive(currentUnit.ParentId.Value, allOrgUnits);
        }

        /// <summary>
        /// Get plan auditor
        /// </summary>
        public async Task<long?> GetPlanAuditor(int planId)
        {
            return await (from o in _internalAuditPlanAuditorRepository.GetAll()
                          where o.InternalAuditPlanId == planId
                          select (long?)o.AuditorId).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Get plan audit team members
        /// </summary>
        public async Task<List<long>> GetPlanAuditTeam(int planId)
        {
            return await (from o in _internalAuditPlanAuditTeamRepository.GetAll()
                          where o.InternalAuditPlanId == planId
                          select (long)o.AuditTeamId).ToListAsync();
        }

        /// <summary>
        /// Get auditors names for plan
        /// </summary>
        public async Task<List<string>> GetAuditorsNames(int planId)
        {
            return await (from o1 in _internalAuditPlanAuditorRepository.GetAll()
                          join o2 in _userRepository.GetAll() on o1.AuditorId equals o2.Id
                          where o1.InternalAuditPlanId == planId
                          select $"{o2.Name} {o2.Surname}").ToListAsync();
        }

        /// <summary>
        /// Get audit team names for plan
        /// </summary>
        public async Task<List<string>> GetAuditTeamNames(int planId)
        {
            return await (from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                          join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                          where o1.InternalAuditPlanId == planId
                          select $"{o2.Name} {o2.Surname}").ToListAsync();
        }

        /// <summary>
        /// Get auditor user list for plan
        /// </summary>
        public async Task<List<UserListDto>> GetAuditorsUserList(int planId)
        {
            var users = await (from o1 in _internalAuditPlanAuditorRepository.GetAll()
                              join o2 in _userRepository.GetAll() on o1.AuditorId equals o2.Id
                              where o1.InternalAuditPlanId == planId
                              select o2).ToListAsync();
            return ObjectMapper.Map<List<UserListDto>>(users);
        }

        /// <summary>
        /// Get audit team user list for plan
        /// </summary>
        public async Task<List<UserListDto>> GetAuditTeamUserList(int planId)
        {
            var users = await (from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                              join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                              where o1.InternalAuditPlanId == planId
                              select o2).ToListAsync();
            return ObjectMapper.Map<List<UserListDto>>(users);
        }

        /// <summary>
        /// Get departments names for schedule
        /// </summary>
        public async Task<List<string>> GetDepartmentsNames(int scheduleId)
        {
            return await (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                          join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                          where o1.InternalAuditScheduleId == scheduleId
                          select o2.DisplayName).ToListAsync();
        }

        /// <summary>
        /// Get criteria names for schedule
        /// </summary>
        public async Task<List<string>> GetCriteriaNames(int scheduleId)
        {
            return await (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                          join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                          where o1.InternalAuditScheduleId == scheduleId
                          select o2.AuditCriteriaName).ToListAsync();
        }

        /// <summary>
        /// Get all audit schedules for Index view (Optimized)
        /// </summary>
        public async Task<List<GetInternalAuditScheduleForViewDto>> GetAllSchedulesForIndex()
        {
            // Get all schedules
            var schedules = await _internalAuditScheduleRepository.GetAll().ToListAsync();

            if (!schedules.Any())
                return new List<GetInternalAuditScheduleForViewDto>();

            var scheduleIds = schedules.Select(s => s.Id).ToList();

            // Get all departments in one query
            var departments = await (from sd in _internalAuditScheduleDepartmentsRepository.GetAll()
                                    join ou in _organizationUnitRepository.GetAll() on sd.OrganizationUnitId equals ou.Id
                                    where scheduleIds.Contains(sd.InternalAuditScheduleId)
                                    select new { sd.InternalAuditScheduleId, ou.DisplayName })
                                    .ToListAsync();

            var departmentGroups = departments
                .GroupBy(d => d.InternalAuditScheduleId)
                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.DisplayName)));

            // Get all criteria in one query
            var criterias = await (from sc in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                  join ac in _ltAuditCriteriaRepository.GetAll() on sc.LTAuditCriteriaId equals ac.Id
                                  where scheduleIds.Contains(sc.InternalAuditScheduleId)
                                  select new { sc.InternalAuditScheduleId, ac.AuditCriteriaName })
                                  .ToListAsync();

            var criteriaGroups = criterias
                .GroupBy(c => c.InternalAuditScheduleId)
                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.AuditCriteriaName)));

            // Build result
            var result = schedules.Select(o => new GetInternalAuditScheduleForViewDto
            {
                InternalAuditSchedule = new InternalAuditScheduleDto
                {
                  //  AuditType = AuditTypeName(o.AuditTypeId),
                    AuditLocation = o.AuditLocation,
                    AuditPurpose = o.AuditPurpose,
                    CustomerId = o.CustomerId,
                    Date = o.Date,
                    OrganizationName = o.OrganizationName,
                    SupplierId = o.SupplierId,
                    Id = o.Id
                },
                AuditCriteria = criteriaGroups.ContainsKey(o.Id) ? criteriaGroups[o.Id] : "",
                OrganizationUnit = departmentGroups.ContainsKey(o.Id) ? departmentGroups[o.Id] : ""
            }).ToList();

            return result;
        }

        /// <summary>
        /// Get plan activities for plan view (Uses ActivitiesJson as source of truth)
        /// </summary>
        public async Task<List<InternalAuditActivityDto>> GetPlanActivities(int planId)
        {
            // Get activities from JSON (migrates from InternalAuditActivity table if needed)
            var activitiesJson = await EnsureActivitiesJsonAsync(planId);

            if (string.IsNullOrEmpty(activitiesJson) || activitiesJson == "[]")
                return new List<InternalAuditActivityDto>();

            var activityDtos = JsonConvert.DeserializeObject<List<ActivityJsonDto>>(activitiesJson);
            if (activityDtos == null || !activityDtos.Any())
                return new List<InternalAuditActivityDto>();

            // Convert ActivityJsonDto to InternalAuditActivityDto
            var result = activityDtos
                .OrderBy(a => a.DayDate)
                .ThenBy(a => a.StartTime)
                .ThenBy(a => a.EndTime)
                .Select(a => new InternalAuditActivityDto
                {
                    StartTime = TimeSpan.TryParse(a.StartTime, out var st) ? st : TimeSpan.Zero,
                    EndTime = TimeSpan.TryParse(a.EndTime, out var et) ? et : TimeSpan.Zero,
                    Description = a.Description,
                    IsFinished = a.IsFinished,
                    // Department - take first ID if available
                    Department = a.DepartmentIds != null && a.DepartmentIds.Any() ? (int?)a.DepartmentIds.First() : null,
                    DepartmentName = a.DepartmentNames != null ? string.Join(", ", a.DepartmentNames) : "",
                    DayDate = a.DayDate,
                    // TeamName - list of team member names
                    TeamName = a.AuditTeamNames ?? new List<string>(),
                    // AuditTeamName - comma-separated string
                    AuditTeamName = a.AuditTeamNames != null ? string.Join(", ", a.AuditTeamNames) : "",
                    // TeamDetailName - UserListDto list (use Name property since FullName is computed)
                    TeamDetailName = a.AuditTeamNames?.Select(name => new UserListDto { Name = name, Surname = "" }).ToList() ?? new List<UserListDto>()
                }).ToList();

            return result;
        }

        /// <summary>
        /// Get plan details with schedule information
        /// </summary>
        public async Task<GetInternalAuditScheduleForViewDto> GetPlanDetails(int planId)
        {
            var query = from o in _internalAuditScheduleRepository.GetAll()
                        join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                        from ia in ps1.DefaultIfEmpty()
                        where ia.Id == planId
                        select new
                        {
                            Schedule = o,
                            Plan = ia
                        };

            var data = await query.FirstOrDefaultAsync();

            if (data == null)
                return null;

            var result = new GetInternalAuditScheduleForViewDto
            {
                InternalAuditSchedule = new InternalAuditScheduleDto
                {
                   // AuditType = AuditTypeName(data.Schedule.AuditTypeId),
                    AuditLocation = data.Schedule.AuditLocation,
                    AuditPurpose = data.Schedule.AuditPurpose,
                    CustomerId = data.Schedule.CustomerId,
                    Date = data.Schedule.Date,
                    OrganizationName = data.Schedule.OrganizationName,
                    SupplierId = data.Schedule.SupplierId,
                    Id = data.Schedule.Id,
                    AuditTypeId = data.Schedule.AuditTypeId,
                    Status = data.Schedule.Status,
                    CancelReason = data.Schedule.CancelReason,
                    Confidentiality = data.Schedule.Confidentiality,
                    AuditSummary = data.Schedule.AuditSummary,
                    Objective = data.Schedule.Objective,
                    Observation = data.Schedule.Observation
                },
                InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(data.Plan)
            };

            if (result != null)
            {
                result.AuditCriteria = await GetMemberedAuditCriteriaNamesForPlan(result.InternalAuditSchedule.Id);
                result.OrganizationUnit = await GetMemberedOrganizationUnitNamesForPlan(result.InternalAuditSchedule.Id);
                result.Auditor = await GetAuditorsUserList(planId);
                result.AuditTeam = await GetAuditTeamUserList(planId);
            }

            return result;
        }

        /// <summary>
        /// Get plan activities for report (Uses ActivitiesJson as source of truth)
        /// </summary>
        public async Task<List<InternalAuditActivityDto>> GetPlanActivitiesForReport(int planId)
        {
            // Get activities from JSON (migrates from InternalAuditActivity table if needed)
            var activitiesJson = await EnsureActivitiesJsonAsync(planId);

            if (string.IsNullOrEmpty(activitiesJson) || activitiesJson == "[]")
                return new List<InternalAuditActivityDto>();

            var activityDtos = JsonConvert.DeserializeObject<List<ActivityJsonDto>>(activitiesJson);
            if (activityDtos == null || !activityDtos.Any())
                return new List<InternalAuditActivityDto>();

            // Convert ActivityJsonDto to InternalAuditActivityDto for reports
            var result = activityDtos
                .OrderBy(a => a.DayDate)
                .ThenBy(a => a.StartTime)
                .ThenBy(a => a.EndTime)
                .Select(a => new InternalAuditActivityDto
                {
                    StartTime = TimeSpan.TryParse(a.StartTime, out var st) ? st : TimeSpan.Zero,
                    EndTime = TimeSpan.TryParse(a.EndTime, out var et) ? et : TimeSpan.Zero,
                    Description = a.Description,
                    IsFinished = a.IsFinished,
                    // Department - take first ID if available
                    Department = a.DepartmentIds != null && a.DepartmentIds.Any() ? (int?)a.DepartmentIds.First() : null,
                    DepartmentName = a.DepartmentNames != null ? string.Join(", ", a.DepartmentNames) : "",
                    DayDate = a.DayDate,
                    // TeamName - list of team member names
                    TeamName = a.AuditTeamNames ?? new List<string>(),
                    // AuditTeamName - comma-separated string for display
                    AuditTeamName = a.AuditTeamNames != null ? string.Join(", ", a.AuditTeamNames) : "",
                    // TeamDetailName - UserListDto list (use Name property since FullName is computed)
                    TeamDetailName = a.AuditTeamNames?.Select(name => new UserListDto { Name = name, Surname = "" }).ToList() ?? new List<UserListDto>()
                }).ToList();

            return result;
        }

        /// <summary>
        /// Get plan report data with all details
        /// </summary>
        public async Task<GetInternalAuditScheduleForViewDto> GetAuditPlanReportData(int planId, long? userId, int? tenantId)
        {
            var query = from o in _internalAuditScheduleRepository.GetAll()
                        join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                        from ia in ps1.DefaultIfEmpty()
                        where ia.Id == planId
                        select new
                        {
                            Schedule = o,
                            Plan = ia
                        };

            var data = await query.FirstOrDefaultAsync();

            if (data == null)
                return null;

            var result = new GetInternalAuditScheduleForViewDto
            {
                InternalAuditSchedule = new InternalAuditScheduleDto
                {
                  //  AuditType = AuditTypeName(data.Schedule.AuditTypeId),
                    AuditLocation = data.Schedule.AuditLocation,
                    AuditPurpose = data.Schedule.AuditPurpose,
                    CustomerId = data.Schedule.CustomerId,
                    Date = data.Schedule.Date,
                    OrganizationName = data.Schedule.OrganizationName,
                    SupplierId = data.Schedule.SupplierId,
                    Id = data.Schedule.Id,
                    AuditTypeId = data.Schedule.AuditTypeId,
                    Status = data.Schedule.Status,
                    CancelReason = data.Schedule.CancelReason,
                    Confidentiality = data.Schedule.Confidentiality,
                    AuditSummary = data.Schedule.AuditSummary,
                    Objective = data.Schedule.Objective,
                    Observation = data.Schedule.Observation,
                    AutoCode = data.Schedule.AutoCode,
                    TenantId = data.Schedule.TenantId
                },
                TenantId = data.Schedule.TenantId,
                UserId = userId,
                InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(data.Plan)
            };

            if (result != null)
            {
                result.AuditCriteria = await GetMemberedAuditCriteriaNamesForPlan(result.InternalAuditSchedule.Id);
                result.OrganizationUnit = await GetMemberedOrganizationUnitNamesForPlan(result.InternalAuditSchedule.Id);
                result.Auditor = await GetAuditorsUserList(planId);
                result.AuditTeam = await GetAuditTeamUserList(planId);

                var auditorNames = await GetAuditorsNames(planId);
                result.ReportLeadAuditor = string.Join(", ", auditorNames);

                var teamNames = await GetAuditTeamNames(planId);
                result.ReportAuditorTeams = string.Join(", ", teamNames);
            }

            return result;
        }

        /// <summary>
        /// Get list of answered question page numbers for pagination highlighting
        /// </summary>
        //public async Task<List<int>> GetAnsweredQuestions(
        //    int checklistSubClauseId,
        //    int planId,
        //    int internalAuditPlanChecklistId)
        //{
        //    // Get all questions with their sequential numbers
        //    var questionsWithNumbers = await (
        //        from c in _checklistQuestionRepository.GetAll()
        //        where c.ChecklistSubClauseId == checklistSubClauseId
        //            && c.IsClauseQuestion == true
        //        orderby c.Id
        //        select c.Id
        //    ).ToListAsync();

        //    // Get answered question IDs
        //    var answeredQuestionIds = await (
        //        from aq in _auditQuestionRepository.GetAll()
        //        join pck in _internalAuditPlanChecklistRepository.GetAll()
        //            on aq.InternalAuditPlanChecklistId equals pck.Id
        //        where aq.ChecklistSubClauseId == checklistSubClauseId
        //            && aq.InternalAuditPlanChecklistId == internalAuditPlanChecklistId
        //            && pck.InternalAuditPlanId == planId
        //            && !string.IsNullOrEmpty(aq.Description)  // Has answer content
        //        select aq.QuestionId
        //    ).ToListAsync();

        //    // Convert to page numbers (1-based index)
        //    var answeredPageNumbers = new List<int>();
        //    for (int i = 0; i < questionsWithNumbers.Count; i++)
        //    {
        //        if (answeredQuestionIds.Contains(questionsWithNumbers[i]))
        //        {
        //            answeredPageNumbers.Add(i + 1);  // Page numbers are 1-based
        //        }
        //    }

        //    return answeredPageNumbers;
        //}

        public async Task<AnsweredPagesStatusDto> GetAnsweredQuestions(
    int checklistSubClauseId,
    int planId,
    int internalAuditPlanChecklistId,
    string subClauseGuid = null)
        {
            // Check if this is a JSON-based checklist
            var auditChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(internalAuditPlanChecklistId);

            if (auditChecklist != null && !string.IsNullOrEmpty(auditChecklist.JsonData))
            {
                // JSON-based: Get answered pages from audit questions table with GUID matching
                return await GetAnsweredPagesFromJsonForClause(auditChecklist.JsonData, checklistSubClauseId, internalAuditPlanChecklistId, subClauseGuid);
            }
            else
            {
                // Table-based (backward compatibility)
                var parameters = new SqlParameter[] {
                    new SqlParameter("@ChecklistSubClauseId", checklistSubClauseId),
                    new SqlParameter("@PlanId", planId),
                    new SqlParameter("@InternalAuditPlanChecklistId", internalAuditPlanChecklistId)
                };

                // Get three result sets: Compliant (FindingId=1), NonCompliant (FindingId=2), NotApplicable (FindingId=4) and NotAudited (FindingId=3)
                var (compliantData, nonCompliantData, notApplicableData, notAuditedData) = await _storeProcedureRepository.GetFourResultSets(
                    "sp_GetAnsweredQuestions",
                    parameters
                );

                var result = new AnsweredPagesStatusDto();

                // Add compliant pages (Green)
                if (compliantData != null)
                {
                    foreach (var item in compliantData)
                    {
                        result.CompliantPages.Add((int)item.PageNumber);
                    }
                }

                // Add non-compliant pages (Red)
                if (nonCompliantData != null)
                {
                    foreach (var item in nonCompliantData)
                    {
                        result.NonCompliantPages.Add((int)item.PageNumber);
                    }
                }

                // Add Not-Applicable pages (Blue)
                if (notApplicableData != null)
                {
                    foreach (var item in notApplicableData)
                    {
                        result.NotApplicablePages.Add((int)item.PageNumber);
                    }
                }
                // Add Not-Audited pages (Yellow)
                if (notAuditedData != null)
                {
                    foreach (var item in notAuditedData)
                    {
                        result.NotAuditedPages.Add((int)item.PageNumber);
                    }
                }

                return result;
            }
        }

        /// <summary>
        /// Get answered pages from JSON for clause-based checklist
        /// Reads FindingId directly from JSON structure instead of database
        /// </summary>
        private Task<AnsweredPagesStatusDto> GetAnsweredPagesFromJsonForClause(string jsonData, int subClauseId, int internalAuditPlanChecklistId, string subClauseGuid = null)
        {
            var result = new AnsweredPagesStatusDto();

            try
            {
                // JSON is now just an array of Clauses (no wrapper object after segregation)
                var clauses = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Clause>>(jsonData);

                // Find the specific subclause and get answered status from JSON
                int currentSubClauseIndex = 0;

                foreach (var clause in clauses)
                {
                    foreach (var subClause in clause.SubClauses)
                    {
                        var selectedQuestions = subClause.Questions.Where(q => q.IsClauseSelected).ToList();

                        if (selectedQuestions.Any())
                        {
                            currentSubClauseIndex++;

                            // Match by GUID if provided (for JSON-based), otherwise by numeric index (for backward compatibility)
                            bool isMatch = !string.IsNullOrEmpty(subClauseGuid)
                                ? subClause.Id == subClauseGuid
                                : currentSubClauseIndex == subClauseId;

                            if (isMatch)
                            {
                                // Read FindingId directly from JSON for each question
                                int pageNum = 1;
                                foreach (var question in selectedQuestions)
                                {
                                    if (question.FindingId.HasValue)
                                    {
                                        switch (question.FindingId.Value)
                                        {
                                            case 1: // Compliant
                                                result.CompliantPages.Add(pageNum);
                                                break;
                                            case 2: // Non-Compliant
                                                result.NonCompliantPages.Add(pageNum);
                                                break;
                                            case 3: // Not Audited
                                                result.NotAuditedPages.Add(pageNum);
                                                break;
                                            case 4: // Not Applicable
                                                result.NotApplicablePages.Add(pageNum);
                                                break;
                                        }
                                    }
                                    // Check if question has communications
                                    if (question.Communications != null && question.Communications.Count > 0)
                                    {
                                        result.CommunicationPages.Add(pageNum);
                                    }
                                    pageNum++;
                                }
                                break;
                            }
                        }
                    }
                    if (result.CompliantPages.Any() || result.NonCompliantPages.Any() ||
                        result.NotAuditedPages.Any() || result.NotApplicablePages.Any() ||
                        (string.IsNullOrEmpty(subClauseGuid) && currentSubClauseIndex >= subClauseId)) break;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to get answered pages from JSON for clause", ex);
            }

            return Task.FromResult(result);
        }


        /// <summary>
        /// Get organization processes for checklist (Optimized)
        /// Supports both JSON-based and table-based checklists
        /// </summary>
        public async Task<List<OrganizationProcessDto>> GetOrganizationProcessesForChecklist(int checklistId)
        {
            // First, check if checklist uses JSON data (new system)
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync(checklistId);

            if (checklistDetail != null && !string.IsNullOrEmpty(checklistDetail.JsonData))
            {
                // New JSON-based system
                try
                {
                    var jsonData = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(checklistDetail.JsonData);

                    // Directly extract departments from JSON
                    var departments = ((IEnumerable<dynamic>)jsonData.departments ?? Enumerable.Empty<dynamic>())
                        .Select(d => new OrganizationProcessDto
                        {
                            Id = (int)d.departmentId,
                            OrganizationProcessName = (string)d.departmentName
                        })
                        .OrderBy(d => d.Id)
                        .ToList();

                    return departments;
                }
                catch (Exception)
                {
                    // If JSON parsing fails, fall back to old system
                }
            }

            // Old table-based system (backward compatibility)
            var tableResult = await (from cm in _checklistMastersRepository.GetAll()
                               join sl in _checklistSubClauseRepository.GetAll() on cm.Id equals sl.ChecklistMasterId
                               join ql in _checklistQuestionRepository.GetAll() on sl.Id equals ql.ChecklistSubClauseId
                               join clqp in _checklistQuestionOrganizationProcessRepository.GetAll() on ql.Id equals clqp.ChecklistQuestionId
                               join op in _organizationProcessRepository.GetAll() on clqp.OrganizationProcessId equals op.Id
                               where cm.ChecklistDetailId == checklistId
                               select new { op.Id, op.OrganizationProcessName })
                               .Distinct()
                               .OrderBy(x => x.Id)
                               .Select(x => new OrganizationProcessDto
                               {
                                   Id = x.Id,
                                   OrganizationProcessName = x.OrganizationProcessName
                               }).ToListAsync();

            return tableResult;
        }

        /// <summary>
        /// Update audit schedule status for notification
        /// </summary>
        public async Task UpdateScheduleStatusForNotification(int planId)
        {
            var schedule = await (from s in _internalAuditScheduleRepository.GetAll()
                                 join p in _internalAuditPlanRepository.GetAll() on s.Id equals p.InternalAuditScheduleId
                                 where p.Id == planId
                                 select s).FirstOrDefaultAsync();

            if (schedule != null)
            {
                schedule.Status = (int)GRC.Status.ModuleStatusNames.Audit.PlannedNotified;
                await _internalAuditScheduleRepository.UpdateAsync(schedule);
            }
        }

        /// <summary>
        /// Check if audit plan has checklist
        /// </summary>
        public async Task<InternalAuditPlanChecklistDto> GetAuditPlanChecklist(int planId)
        {
            var entity = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(x => x.InternalAuditPlanId == planId);
            if (entity == null)
                return null;
            return ObjectMapper.Map<InternalAuditPlanChecklistDto>(entity);
        }

        /// <summary>
        /// Check if audit is finished (all questions answered) - Optimized
        /// </summary>
        public async Task<object> CheckAuditFinishStatus(int planId, bool isProcess)
        {
            int clqCount = 0;
            int aqCount = 0;

            // Get plan checklist first
            var planChecklist = await _internalAuditPlanChecklistRepository
                .FirstOrDefaultAsync(x => x.InternalAuditPlanId == planId);

            if (planChecklist == null)
                return new { CLQ = 0, AQ = 0, isFinish = false };

            // Check if JSON-based checklist data exists (newer approach)
            if (!string.IsNullOrWhiteSpace(planChecklist.JsonData))
            {
                try
                {
                    // JSON-based approach: Parse checklist data
                    dynamic checklistData = JsonConvert.DeserializeObject(planChecklist.JsonData);
                    int checklistType = isProcess ? 2 : 1;

                    // Get all questions that should be audited (respects isClauseSelected and process selection)
                    List<QuesDto> allQuestions = GetAllQuestions(checklistData, checklistType);
                    clqCount = allQuestions.Count;

                    // Count how many questions have been answered (have findingId set)
                    // A question is answered if it has a findingId (1=Compliant, 2=NonCompliant, 3=NotAudited, 4=NotApplicable)
                    aqCount = allQuestions.Count(q => q.FindingId.HasValue && q.FindingId.Value > 0);
                }
                catch
                {
                    // If JSON parsing fails, fall back to old database approach below
                }
            }

            // Old database table approach (backward compatibility)
            // Only use if JSON data doesn't exist or JSON parsing failed
            if (clqCount == 0 && aqCount == 0)
            {
                if (!isProcess)
                {
                    // Clause-based: Simple counts
                    clqCount = await (from clm in _checklistMastersRepository.GetAll()
                                     join cls in _checklistSubClauseRepository.GetAll() on clm.Id equals cls.ChecklistMasterId
                                     join clq in _checklistQuestionRepository.GetAll() on cls.Id equals clq.ChecklistSubClauseId
                                     where clm.ChecklistDetailId == planChecklist.ChecklistId
                                     select clq.Id).CountAsync();

                    aqCount = await _auditQuestionRepository.GetAll()
                        .Where(aq => aq.InternalAuditPlanChecklistId == planChecklist.Id)
                        .CountAsync();
                }
                else
                {
                    // Process-based: Need to filter by processes
                    var processes = planChecklist.Processes?.Split(',').Select(int.Parse).ToList();

                    var data = await (from clm in _checklistMastersRepository.GetAll()
                                     join cls in _checklistSubClauseRepository.GetAll() on clm.Id equals cls.ChecklistMasterId
                                     join clq in _checklistQuestionRepository.GetAll() on cls.Id equals clq.ChecklistSubClauseId
                                     join clr in _checklistQuestionOrganizationProcessRepository.GetAll() on clq.Id equals clr.ChecklistQuestionId
                                     where clm.ChecklistDetailId == planChecklist.ChecklistId
                                     select new { clr.OrganizationProcessId }).ToListAsync();

                    clqCount = processes == null || !processes.Any()
                        ? data.Count()
                        : data.Where(x => processes.Contains(x.OrganizationProcessId)).Count();

                    var data2 = await _auditQuestionRepository.GetAll()
                        .Where(aq => aq.InternalAuditPlanChecklistId == planChecklist.Id && aq.OrganizationProessId != null)
                        .Select(aq => new { aq.OrganizationProessId })
                        .ToListAsync();

                    aqCount = processes == null || !processes.Any()
                        ? data2.Count()
                        : data2.Where(x => processes.Contains((int)x.OrganizationProessId)).Count();
                }
            }

            bool isFinish = clqCount == aqCount && clqCount > 0;
            return new { CLQ = clqCount, AQ = aqCount, isFinish = isFinish };
        }

        /// <summary>
        /// Initialize plan checklist and return checklist ID
        /// </summary>
        public async Task<int> InitializePlanChecklist(int auditPlanId, int checklistId, int? auditScheduleId, bool isthere, int? tenantId)
        {
            if (!isthere)
            {
                var auditCheck = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(ac => ac.InternalAuditPlanId == auditPlanId);

                if (auditCheck == null)
                {
                    var ic = new InternalAuditPlanChecklist
                    {
                        ChecklistId = checklistId,
                        InternalAuditPlanId = auditPlanId,
                        InternalAuditScheduleId = auditScheduleId,
                        Type = 1,
                        TenantId = tenantId
                    };

                    int icId = await _internalAuditPlanChecklistRepository.InsertAndGetIdAsync(ic);
                    await CurrentUnitOfWork.SaveChangesAsync();

                    return icId;
                }
                else
                {
                    return auditCheck.Id;
                }
            }
            else
            {
                return await _internalAuditPlanChecklistRepository.GetAll()
                    .Where(acId => acId.InternalAuditPlanId == auditPlanId)
                    .Select(acId => acId.Id)
                    .FirstOrDefaultAsync();
            }
        }

        /// <summary>
        /// Get checklist view data for audit plans
        /// </summary>
        public async Task<object> GetChecklistViewData(int checklistId, int chklistType)
        {
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync(checklistId);
            if (chklistType == 1)
            {
                if (checklistDetail != null && !string.IsNullOrEmpty(checklistDetail.JsonData))
                {
                    // JSON-based checklist
                    var checklistResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<ChecklistResponse>(checklistDetail.JsonData);

                    var result = new List<MastersDto>();
                    int masterId = 1, subId = 1, questionId = 1;

                    foreach (var clause in checklistResponse.Clauses)
                    {
                        var masterDto = new MastersDto
                        {
                            MasterId = masterId++,
                            MasterName = clause.MainClause,
                            Clauses = new List<ClausesDto>()
                        };

                        foreach (var subClause in clause.SubClauses)
                        {
                            // Filter questions where isClauseSelected is true
                            // Replace this block inside GetChecklistViewData method (JSON-based checklist parsing)
                            // Old code:
                            // var selectedQuestions = subClause.Questions
                            //     .Where(q => q.IsClauseSelected)
                            //     .ToList();

                            // Fix for CS1977:
                            var selectedQuestions = new List<Question>();
                            foreach (var q in subClause.Questions)
                            {
                                if (q.IsClauseSelected)
                                {
                                    selectedQuestions.Add(q);
                                }
                            }
                            // Only add subclause if it has selected questions
                            if (selectedQuestions.Any())
                            {
                                var clauseDto = new ClausesDto
                                {
                                    ClauseId = subId++,
                                    ClauseName = subClause.SubClauseName,
                                    Questions = new List<QuesDto>()
                                };

                                foreach (var question in selectedQuestions)
                                {
                                    var quesDto = new QuesDto
                                    {
                                        QId = questionId++,
                                        Question = question.QuestionText
                                    };
                                    clauseDto.Questions.Add(quesDto);
                                }

                                masterDto.Clauses.Add(clauseDto);
                            }
                        }

                        // Only add master if it has subclauses with selected questions
                        if (masterDto.Clauses.Any())
                        {
                            result.Add(masterDto);
                        }
                    }

                    return result;
                }
                else
                {
                    // Clause-based checklist - Optimized query
                    var data = await (from ql in _checklistQuestionRepository.GetAll()
                                      join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id
                                      join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id
                                      where cm.ChecklistDetailId == checklistId && ql.IsClauseQuestion == true
                                      orderby cm.Id, sl.Id, ql.Id
                                      select new
                                      {
                                          MasterId = cm.Id,
                                          MasterName = cm.MainClauseTitle,
                                          SubId = sl.Id,
                                          SubName = sl.SubClause,
                                          QuestionId = ql.Id,
                                          Question = ql.Question
                                      }).ToListAsync();

                    // Group and build hierarchy in one pass
                    var result = data
                        .GroupBy(x => new { x.MasterId, x.MasterName })
                        .Select(masterGroup => new MastersDto
                        {
                            MasterId = masterGroup.Key.MasterId,
                            MasterName = masterGroup.Key.MasterName,
                            Clauses = masterGroup
                                .GroupBy(x => new { x.SubId, x.SubName })
                                .Select(subGroup => new ClausesDto
                                {
                                    ClauseId = subGroup.Key.SubId,
                                    ClauseName = subGroup.Key.SubName,
                                    Questions = subGroup
                                        .Select(q => new QuesDto
                                        {
                                            QId = q.QuestionId,
                                            Question = q.Question
                                        }).ToList()
                                }).ToList()
                        }).ToList();

                    return result;
                }
            }
            else
            {
                if (checklistDetail != null && !string.IsNullOrEmpty(checklistDetail.JsonData))
                {
                    // JSON-based checklist
                    var departmentResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<DepartmentResponse>(checklistDetail.JsonData);

                    var result = new List<OrganizationPDto>();
                    int questionId = 1;

                    // Flatten all departments and processes
                    foreach (var department in departmentResponse.Departments)
                    {
                        // Each DEPARTMENT becomes a PROCESS in the result
                        var processDto = new OrganizationPDto
                        {
                            ProcessId = department.DepartmentId, // Use department ID as process ID
                            ProcessName = department.DepartmentName, // Department name becomes process name
                            SubClause = new List<ClausesDto>()
                        };

                        // Each PROCESS in the department becomes a SUBCLAUSE
                        foreach (var process in department.Processes)
                        {
                            var clauseDto = new ClausesDto
                            {
                                ClauseId = process.ProcessId, // Use process ID as clause ID
                                ClauseName = process.ProcessName, // Process name becomes clause name
                                Questions = new List<QuesDto>()
                            };

                            // Add all questions from the process
                            foreach (var question in process.Questions)
                            {
                                var quesDto = new QuesDto
                                {
                                    QId = questionId++,
                                    Question = question.Question
                                };
                                clauseDto.Questions.Add(quesDto);
                            }

                            processDto.SubClause.Add(clauseDto);
                        }

                        result.Add(processDto);
                    }

                    return result;
                }
                else
                {
                    // Process-based checklist - Optimized query
                    var data = await (from clqp in _checklistQuestionOrganizationProcessRepository.GetAll()
                                      join ql in _checklistQuestionRepository.GetAll() on clqp.ChecklistQuestionId equals ql.Id
                                      join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id
                                      join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id
                                      join op in _organizationProcessRepository.GetAll() on clqp.OrganizationProcessId equals op.Id
                                      where cm.ChecklistDetailId == checklistId
                                      orderby op.Id, sl.Id, ql.Id
                                      select new
                                      {
                                          ProcessId = op.Id,
                                          ProcessName = op.OrganizationProcessName,
                                          SubId = sl.Id,
                                          SubName = sl.SubClause,
                                          QuestionId = ql.Id,
                                          Question = ql.Question
                                      }).ToListAsync();

                    // Group and build hierarchy in one pass
                    var result = data
                        .GroupBy(x => new { x.ProcessId, x.ProcessName })
                        .Select(processGroup => new OrganizationPDto
                        {
                            ProcessId = processGroup.Key.ProcessId,
                            ProcessName = processGroup.Key.ProcessName,
                            SubClause = processGroup
                                .GroupBy(x => new { x.SubId, x.SubName })
                                .Select(subGroup => new ClausesDto
                                {
                                    ClauseId = subGroup.Key.SubId,
                                    ClauseName = subGroup.Key.SubName,
                                    Questions = subGroup
                                        .Select(q => new QuesDto
                                        {
                                            QId = q.QuestionId,
                                            Question = q.Question
                                        }).ToList()
                                }).ToList()
                        }).ToList();

                    return result;
                }
            }
        }

        public class DepartmentResponse
        {
            [JsonProperty("departments")]
            public List<DepartmentDto> Departments { get; set; }
        }
        //public class OrganizationPDto
        //{
        //    public int ProcessId { get; set; }
        //    public string ProcessName { get; set; }
        //    public List<ClausesDto> SubClause { get; set; }
        //}

       

        //public class QuesDto
        //{
        //    public int QId { get; set; }
        //    public string Question { get; set; }
        //}

        public class ChecklistResponse
        {
            [JsonProperty("clauses")]
            public List<Clause> Clauses { get; set; }
        }

        public class Clause
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("guid")]
            public string Id { get; set; }

            [JsonProperty("mainClause")]
            public string MainClause { get; set; }

            [JsonProperty("subClauses")]
            public List<SubClause> SubClauses { get; set; }
        }

        public class SubClause
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("guid")]
            public string Id { get; set; }

            [JsonProperty("subClause")]
            public string SubClauseName { get; set; }

            [JsonProperty("questions")]
            public List<Question> Questions { get; set; }
        }

        public class Question
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("guid")]
            public string Id { get; set; }

            [JsonProperty("question")]
            public string QuestionText { get; set; }

            [JsonProperty("isClauseSelected")]
            public bool IsClauseSelected { get; set; }

            // Audit Answer Data (stored within JSON)
            [JsonProperty("findingId")]
            public int? FindingId { get; set; }

            [JsonProperty("description")]
            public string Description { get; set; }

            [JsonProperty("filePath")]
            public string FilePath { get; set; }

            [JsonProperty("reportFinding")]
            public bool ReportFinding { get; set; }

            [JsonProperty("communications", NullValueHandling = NullValueHandling.Ignore)]
            public List<CommunicationDto> Communications { get; set; }
        }

        // Add this DTO class inside InternalAuditPlansAppService to represent Department with Processes for JSON deserialization
        public class DepartmentDto
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("departmentId")]
            public int DepartmentId { get; set; }
            [JsonProperty("departmentName")]
            public string DepartmentName { get; set; }
            public List<ClausesDto> SubClause { get; set; }
            public string ProcessName { get; set; }
            public int ProcessId { get; set; }
            public int PlanchecklistId { get; set; }

            [JsonProperty("processes")]
            public List<ProcessDto> Processes { get; set; }
        }

        public class ProcessDto
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("processId")]
            public int ProcessId { get; set; }

            [JsonProperty("processName")]
            public string ProcessName { get; set; }

            [JsonProperty("questions")]
            public List<QuesDto> Questions { get; set; }
        }

        /// <summary>
        /// Get checklist data for process-based audit (Department -> Process -> Questions)
        /// Supports both JSON-based and table-based checklists
        /// </summary>
        public async Task<GetChecklistByProcessOutput> GetInternalAuditPlanChecklistByProcessData(GetChecklistByProcessInput input)
        {
            var output = new GetChecklistByProcessOutput
            {
                Data = new List<OrganizationPDto>(),
                InternalAuditPlanId = input.AuditPlanId,
                AuditScheduleId = input.AuditScheduleId,
                ChecklistType = 2
            };

            List<int> departmentIds = null;
            int icId = 0;

            if (!input.IsThere)
            {
                // Check if audit checklist already exists
                var auditCheck = await _internalAuditPlanChecklistRepository.GetAll()
                    .Where(ac => ac.InternalAuditPlanId == input.AuditPlanId)
                    .FirstOrDefaultAsync();

                if (auditCheck == null)
                {
                    // Parse department IDs
                    departmentIds = input.DepartmentIds.Split(',').Select(int.Parse).ToList();

                    // Get checklist detail to check for JSON data
                    var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync(input.ChecklistId.Value);
                    string filteredJsonData = null;

                    if (checklistDetail != null && !string.IsNullOrEmpty(checklistDetail.JsonData))
                    {
                        // Filter JSON to only include selected departments
                        filteredJsonData = FilterJsonByDepartments(checklistDetail.JsonData, departmentIds);
                    }

                    // Create new InternalAuditPlanChecklist
                    var ic = new InternalAuditPlanChecklist
                    {
                        ChecklistId = input.ChecklistId.Value,
                        InternalAuditPlanId = input.AuditPlanId.Value,
                        InternalAuditScheduleId = input.AuditScheduleId,
                        Type = 2,
                        Processes = input.DepartmentIds, // Stores department IDs
                        JsonData = filteredJsonData
                    };

                    if (AbpSession.TenantId != null)
                    {
                        ic.TenantId = (int?)AbpSession.TenantId;
                    }

                    icId = await _internalAuditPlanChecklistRepository.InsertAndGetIdAsync(ic);

                    // Update audit schedule status to InProgress
                    var auditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.AuditScheduleId.Value);
                    if (auditSchedule != null)
                    {
                        auditSchedule.Status = (int?)GRC.Status.ModuleStatusNames.Audit.InProgress;
                        await _internalAuditScheduleRepository.UpdateAsync(auditSchedule);
                    }

                    await CurrentUnitOfWork.SaveChangesAsync();
                }
                else
                {
                    icId = auditCheck.Id;
                    if (!string.IsNullOrEmpty(auditCheck.Processes))
                    {
                        departmentIds = auditCheck.Processes.Split(',').Select(int.Parse).ToList();
                    }
                }
            }
            else
            {
                // Get existing audit checklist
                var iucl = await _internalAuditPlanChecklistRepository.GetAll()
                    .Where(acId => acId.InternalAuditPlanId == input.AuditPlanId)
                    .FirstOrDefaultAsync();

                if (iucl != null)
                {
                    icId = iucl.Id;
                    if (!string.IsNullOrEmpty(iucl.Processes))
                    {
                        departmentIds = iucl.Processes.Split(',').Select(int.Parse).ToList();
                    }
                }
            }

            output.InternalAuditChecklistId = icId;

            // Get the audit checklist to check for JSON data
            var auditChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(icId);

            if (auditChecklist != null && !string.IsNullOrEmpty(auditChecklist.JsonData))
            {
                // JSON-based system - parse from stored filtered JSON
                output.Data = GetProcessDataFromJson(auditChecklist.JsonData, icId);
            }
            else if (departmentIds != null && departmentIds.Any())
            {
                // Old table-based system (backward compatibility)
                output.Data = await GetProcessDataFromTables(input.AuditPlanId.Value, departmentIds, icId);
            }
            else
            {
                // Fallback: get all data without department filter
                output.Data = await GetProcessDataFromTablesNoFilter(input.AuditPlanId.Value, icId);
            }

            return output;
        }

        /// <summary>
        /// Filter JSON data to only include selected departments
        /// </summary>
        private string FilterJsonByDepartments(string jsonData, List<int> departmentIds)
        {
            try
            {
                var json = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonData);

                if (json.departments != null)
                {
                    var filteredDepartments = new List<dynamic>();

                    foreach (var dept in json.departments)
                    {
                        int deptId = dept.departmentId != null ? (int)dept.departmentId : 0;
                        if (departmentIds.Contains(deptId))
                        {
                            filteredDepartments.Add(dept);
                        }
                    }

                    // Create new JSON with ONLY filtered departments (NO clauses)
                    // Process-based checklists should not contain clause data
                    return Newtonsoft.Json.JsonConvert.SerializeObject(filteredDepartments);
                }

                return jsonData;
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to filter JSON by departments", ex);
                return jsonData;
            }
        }

        /// <summary>
        /// Filter JSON data to only include clauses (remove departments)
        /// </summary>
        private string FilterJsonForClauses(string jsonData)
        {
            try
            {
                var json = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonData);

                if (json.clauses != null)
                {
                    // Return ONLY clauses array (NO departments)
                    // Clause-based checklists should not contain department/process data
                    return Newtonsoft.Json.JsonConvert.SerializeObject(json.clauses);
                }

                return jsonData;
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to filter JSON for clauses", ex);
                return jsonData;
            }
        }

        /// <summary>
        /// Get process data from JSON structure (Department -> Process -> Questions)
        /// </summary>
        private List<OrganizationPDto> GetProcessDataFromJson(string jsonData, int planChecklistId)
        {
            var result = new List<OrganizationPDto>();

            try
            {
                // JSON is now just an array of departments (no wrapper object)
                var departments = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(jsonData);

                if (departments != null)
                {
                    foreach (var dept in departments)
                    {
                        // Handle both numeric departmentId and string guid
                        int deptId = 0;
                        if (dept.departmentId != null)
                        {
                            deptId = (int)dept.departmentId;
                        }
                        else if (dept.id != null)
                        {
                            // Fallback to numeric id if departmentId not present
                            deptId = (int)dept.id;
                        }

                        string deptName = dept.departmentName?.ToString() ?? "";

                        // Check if department already exists in result
                        var existingDepartment = result.FirstOrDefault(d => d.ProcessId == deptId);
                        if (existingDepartment == null)
                        {
                            existingDepartment = new OrganizationPDto
                            {
                                ProcessId = deptId,
                                ProcessName = deptName,
                                PlanchecklistId = planChecklistId,
                                SubClause = new List<ClausesDto>()
                            };
                            result.Add(existingDepartment);
                        }

                        if (dept.processes != null)
                        {
                            foreach (var process in dept.processes)
                            {
                                // Handle both numeric processId and string guid
                                int processId = 0;
                                if (process.processId != null)
                                {
                                    processId = (int)process.processId;
                                }
                                else if (process.id != null)
                                {
                                    // Fallback to numeric id if processId not present
                                    processId = (int)process.id;
                                }

                                string processName = process.processName?.ToString() ?? "";

                                // Add process under department
                                var subclauseDto = new ClausesDto  // Changed from ClausesDto to ProcessDto
                                {
                                    ClauseId = processId,
                                    ClauseName = processName,
                                    Questions = new List<QuesDto>()
                                };

                                if (process.questions != null)
                                {
                                    int qId = 1;
                                    foreach (var question in process.questions)
                                    {
                                        // Handle both "id" (numeric) and "guid" (string) properties
                                        string questionGuid = question.guid?.ToString() ?? question.id?.ToString() ?? "";

                                        subclauseDto.Questions.Add(new QuesDto
                                        {
                                            QId = qId,
                                            Question = question.question?.ToString() ?? "",
                                            QuestionGuid = questionGuid
                                        });
                                        qId++;
                                    }
                                }

                                existingDepartment.SubClause.Add(subclauseDto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to parse process data from JSON", ex);
            }

            return result;
        }
        /// <summary>
        /// Get process data from tables (old system) with department filter
        /// </summary>
        private async Task<List<OrganizationPDto>> GetProcessDataFromTables(int auditPlanId, List<int> departmentIds, int planChecklistId)
        {
            var data = await (from op in _organizationProcessRepository.GetAll()
                              join clqp in _checklistQuestionOrganizationProcessRepository.GetAll() on op.Id equals clqp.OrganizationProcessId into ps3
                              from clqp in ps3.DefaultIfEmpty()
                              join ql in _checklistQuestionRepository.GetAll() on clqp.ChecklistQuestionId equals ql.Id into ps4
                              from ql in ps4.DefaultIfEmpty()
                              join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id into ps2
                              from sl in ps2.DefaultIfEmpty()
                              join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id into ps1
                              from cm in ps1.DefaultIfEmpty()
                              join cl in _internalAuditPlanChecklistRepository.GetAll() on cm.ChecklistDetailId equals cl.ChecklistId into ps5
                              from cl in ps5.DefaultIfEmpty()
                              where cl.InternalAuditPlanId == auditPlanId && departmentIds.Contains(op.Id)
                              group new { cm, sl, clqp, op } by new
                              {
                                  planchecklistId = cl.Id,
                                  checklistid = cm.ChecklistDetailId,
                                  checkquesId = ql.Id,
                                  organizationP = op.OrganizationProcessName,
                                  organiId = op.Id,
                                  checklistsubId = sl.Id,
                                  question = ql.Question,
                                  checllistid = cm.Id,
                                  checklistclause = cm.MainClauseTitle,
                                  checklistsub = sl.SubClause
                              } into grp
                              orderby grp.Key.organiId
                              select new
                              {
                                  Count = grp.Count(),
                                  Name = grp.Key.checklistclause,
                                  Id = grp.Key.checllistid,
                                  planchecklistId = grp.Key.planchecklistId,
                                  checkquesId = grp.Key.checkquesId,
                                  Opid = grp.Key.organiId,
                                  OrganizationProcess = grp.Key.organizationP,
                                  Question = grp.Key.question,
                                  SubName = grp.Key.checklistsub,
                                  SubId = grp.Key.checklistsubId
                              }).ToListAsync();

            return BuildOrganizationPList(data, planChecklistId);
        }

        /// <summary>
        /// Get process data from tables without department filter (fallback)
        /// </summary>
        private async Task<List<OrganizationPDto>> GetProcessDataFromTablesNoFilter(int auditPlanId, int planChecklistId)
        {
            var data = await (from op in _organizationProcessRepository.GetAll()
                              join clqp in _checklistQuestionOrganizationProcessRepository.GetAll() on op.Id equals clqp.OrganizationProcessId into ps3
                              from clqp in ps3.DefaultIfEmpty()
                              join ql in _checklistQuestionRepository.GetAll() on clqp.ChecklistQuestionId equals ql.Id into ps4
                              from ql in ps4.DefaultIfEmpty()
                              join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id into ps2
                              from sl in ps2.DefaultIfEmpty()
                              join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id into ps1
                              from cm in ps1.DefaultIfEmpty()
                              join cl in _internalAuditPlanChecklistRepository.GetAll() on cm.ChecklistDetailId equals cl.ChecklistId into ps5
                              from cl in ps5.DefaultIfEmpty()
                              where cl.InternalAuditPlanId == auditPlanId
                              group new { cm, sl, clqp, op } by new
                              {
                                  planchecklistId = cl.Id,
                                  checklistid = cm.ChecklistDetailId,
                                  checkquesId = ql.Id,
                                  organizationP = op.OrganizationProcessName,
                                  organiId = op.Id,
                                  checklistsubId = sl.Id,
                                  question = ql.Question,
                                  checllistid = cm.Id,
                                  checklistclause = cm.MainClauseTitle,
                                  checklistsub = sl.SubClause
                              } into grp
                              orderby grp.Key.organiId
                              select new
                              {
                                  Count = grp.Count(),
                                  Name = grp.Key.checklistclause,
                                  Id = grp.Key.checllistid,
                                  planchecklistId = grp.Key.planchecklistId,
                                  checkquesId = grp.Key.checkquesId,
                                  Opid = grp.Key.organiId,
                                  OrganizationProcess = grp.Key.organizationP,
                                  Question = grp.Key.question,
                                  SubName = grp.Key.checklistsub,
                                  SubId = grp.Key.checklistsubId
                              }).ToListAsync();

            return BuildOrganizationPList(data, planChecklistId);
        }

        /// <summary>
        /// Build OrganizationPDto list from query results
        /// </summary>
        private List<OrganizationPDto> BuildOrganizationPList(dynamic data, int planChecklistId)
        {
            var result = new List<OrganizationPDto>();

            var groupedData = ((IEnumerable<dynamic>)data).GroupBy(c => new { c.OrganizationProcess, c.Opid, c.planchecklistId }).ToList();

            foreach (var itm in groupedData)
            {
                var ars = new OrganizationPDto
                {
                    ProcessName = itm.Key.OrganizationProcess,
                    ProcessId = itm.Key.Opid,
                    PlanchecklistId = planChecklistId,
                    SubClause = new List<ClausesDto>()
                };

                var subGrouped = ((IEnumerable<dynamic>)itm).GroupBy(c => new { c.SubName, c.SubId });

                foreach (var itm1 in subGrouped)
                {
                    var clause = new ClausesDto
                    {
                        ClauseName = itm1.Key.SubName,
                        ClauseId = itm1.Key.SubId,
                        Questions = new List<QuesDto>()
                    };

                    foreach (var itm2 in itm1)
                    {
                        clause.Questions.Add(new QuesDto
                        {
                            QId = itm2.checkquesId,
                            Question = itm2.Question
                        });
                    }

                    ars.SubClause.Add(clause);
                }

                result.Add(ars);
            }

            return result;
        }

        /// <summary>
        /// Get checklist data for clause-based audit (MainClause -> SubClause -> Questions)
        /// Supports both JSON-based and table-based checklists
        /// </summary>
        public async Task<GetChecklistByClauseOutput> GetInternalAuditPlanChecklistByClauseData(GetChecklistByClauseInput input)
        {
            var output = new GetChecklistByClauseOutput
            {
                Data = new List<MastersDto>(),
                InternalAuditPlanId = input.AuditPlanId,
                AuditScheduleId = input.AuditScheduleId,
                ChecklistType = 1
            };

            int icId = 0;

            if (!input.IsThere)
            {
                // Check if audit checklist already exists
                var auditCheck = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(ac => ac.InternalAuditPlanId == input.AuditPlanId);

                if (auditCheck == null)
                {
                    // Get checklist detail to check for JSON data
                    var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync(input.ChecklistId.Value);
                    string jsonData = null;

                    if (checklistDetail != null && !string.IsNullOrEmpty(checklistDetail.JsonData))
                    {
                        // Extract ONLY clause data (NO departments)
                        jsonData = FilterJsonForClauses(checklistDetail.JsonData);
                    }

                    // Create new InternalAuditPlanChecklist
                    var ic = new InternalAuditPlanChecklist
                    {
                        ChecklistId = input.ChecklistId.Value,
                        InternalAuditPlanId = input.AuditPlanId.Value,
                        InternalAuditScheduleId = input.AuditScheduleId,
                        Type = 1,
                        JsonData = jsonData
                    };

                    if (AbpSession.TenantId != null)
                    {
                        ic.TenantId = (int?)AbpSession.TenantId;
                    }

                    icId = await _internalAuditPlanChecklistRepository.InsertAndGetIdAsync(ic);

                    // Update audit schedule status to InProgress
                    if (input.AuditScheduleId.HasValue)
                    {
                        var auditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.AuditScheduleId.Value);
                        if (auditSchedule != null)
                        {
                            auditSchedule.Status = (int?)GRC.Status.ModuleStatusNames.Audit.InProgress;
                            await _internalAuditScheduleRepository.UpdateAsync(auditSchedule);
                        }
                    }

                    await CurrentUnitOfWork.SaveChangesAsync();
                }
                else
                {
                    icId = auditCheck.Id;
                }
            }
            else
            {
                // Get existing audit checklist
                var iucl = await _internalAuditPlanChecklistRepository.GetAll()
                    .Where(acId => acId.InternalAuditPlanId == input.AuditPlanId)
                    .FirstOrDefaultAsync();

                if (iucl != null)
                {
                    icId = iucl.Id;
                }
            }

            output.InternalAuditChecklistId = icId;

            // Get the audit checklist to check for JSON data
            var auditChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(icId);

            if (auditChecklist != null && !string.IsNullOrEmpty(auditChecklist.JsonData))
            {
                // JSON-based system - parse from stored JSON
                output.Data = GetClauseDataFromJson(auditChecklist.JsonData);
            }
            else
            {
                // Old table-based system (backward compatibility)
                output.Data = await GetClauseDataFromTables(input.ChecklistId.Value);
            }

            return output;
        }

        /// <summary>
        /// Get clause data from JSON structure (MainClause -> SubClause -> Questions)
        /// </summary>
        private List<MastersDto> GetClauseDataFromJson(string jsonData)
        {
            var result = new List<MastersDto>();

            try
            {
                // JSON is now just an array of Clauses (no wrapper object)
                var clauses = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Clause>>(jsonData);

                int masterId = 1, subId = 1, questionId = 1;

                foreach (var clause in clauses)
                {
                    var masterDto = new MastersDto
                    {
                        MasterId = masterId++,
                        MasterName = clause.MainClause,
                        MasterGuid = clause.Id,
                        Clauses = new List<ClausesDto>()
                    };

                    foreach (var subClause in clause.SubClauses)
                    {
                        // Filter questions where isClauseSelected is true
                        var selectedQuestions = new List<Question>();
                        foreach (var q in subClause.Questions)
                        {
                            if (q.IsClauseSelected)
                            {
                                selectedQuestions.Add(q);
                            }
                        }

                        // Only add subclause if it has selected questions
                        if (selectedQuestions.Any())
                        {
                            var clauseDto = new ClausesDto
                            {
                                ClauseId = subId++,
                                ClauseName = subClause.SubClauseName,
                                ClauseGuid = subClause.Id,
                                Questions = new List<QuesDto>()
                            };

                            foreach (var question in selectedQuestions)
                            {
                                var quesDto = new QuesDto
                                {
                                    QId = questionId++,
                                    Question = question.QuestionText,
                                    QuestionGuid = question.Id
                                };
                                clauseDto.Questions.Add(quesDto);
                            }

                            masterDto.Clauses.Add(clauseDto);
                        }
                    }

                    // Only add master if it has subclauses with selected questions
                    if (masterDto.Clauses.Any())
                    {
                        result.Add(masterDto);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to parse clause data from JSON", ex);
            }

            return result;
        }

        /// <summary>
        /// Get clause data from tables (old system)
        /// </summary>
        private async Task<List<MastersDto>> GetClauseDataFromTables(int checklistId)
        {
            var data = await (from ql in _checklistQuestionRepository.GetAll()
                              join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id
                              join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id
                              where cm.ChecklistDetailId == checklistId && ql.IsClauseQuestion == true
                              orderby cm.Id, sl.Id, ql.Id
                              select new
                              {
                                  MasterId = cm.Id,
                                  MasterName = cm.MainClauseTitle,
                                  SubId = sl.Id,
                                  SubName = sl.SubClause,
                                  QuestionId = ql.Id,
                                  Question = ql.Question
                              }).ToListAsync();

            // Group and build hierarchy
            var result = data
                .GroupBy(x => new { x.MasterId, x.MasterName })
                .Select(masterGroup => new MastersDto
                {
                    MasterId = masterGroup.Key.MasterId,
                    MasterName = masterGroup.Key.MasterName,
                    Clauses = masterGroup
                        .GroupBy(x => new { x.SubId, x.SubName })
                        .Select(subGroup => new ClausesDto
                        {
                            ClauseId = subGroup.Key.SubId,
                            ClauseName = subGroup.Key.SubName,
                            Questions = subGroup
                                .Select(q => new QuesDto
                                {
                                    QId = q.QuestionId,
                                    Question = q.Question
                                }).ToList()
                        }).ToList()
                }).ToList();

            return result;
        }



        public async Task<object> GetChecklistById(int auditPlanId, int checklistType)
        {
            var checklistEntity = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == auditPlanId && c.Type == checklistType);

            if (checklistEntity?.JsonData == null)
            {
                throw new UserFriendlyException("Checklist not found");
            }

            // ✅ Return both entity and type for proper deserialization
            return new { Entity = checklistEntity, Type = checklistEntity.Type };
        }

        // Line 2040-2063 - Fix FindQuestion with correct deserialization pattern
        public QuesDto FindQuestion(InternalAuditPlanChecklist checklist, string questionGuid)
        {
            // ✅ Deserialize based on Type (from AuditFindingsAppService pattern)
            if (checklist.Type == 1)
            {
                // Type 1 = Clause-based: Deserialize as List<MastersDto>
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);

                foreach (var master in masters)
                {
                    foreach (var clause in master.Clauses ?? new List<ClausesDto>())
                    {
                        foreach (var question in clause.Questions ?? new List<QuesDto>())
                        {
                            if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                                question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                            {
                                return question;
                            }
                        }
                    }
                }
            }
            else if (checklist.Type == 2)
            {
                // Type 2 = Process-based: Deserialize as List<OrganizationPDto>
                var organizations = JsonConvert.DeserializeObject<List<OrganizationPDto>>(checklist.JsonData);

                foreach (var org in organizations)
                {
                    foreach (var subClause in org.SubClause ?? new List<ClausesDto>())
                    {
                        foreach (var question in subClause.Questions ?? new List<QuesDto>())
                        {
                            if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                                question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                            {
                                return question;
                            }
                        }
                    }
                }
            }

            return null;
        }

        // ✅ FIXED: SaveChecklist - Uses wrapper DTO to avoid ABP error
        // ABP Error Fixed: "Only one complex type allowed as argument to a controller action that's binding from 'Body'"
        public async Task SaveChecklist(SaveChecklistInput input)
        {
            // Extract parameters from wrapper DTO
            var checklist = input.Checklist;
            var data = input.Data;

            // Map DTO to entity and save JSON data
            var checklistEntity = ObjectMapper.Map<InternalAuditPlanChecklist>(checklist);
            checklistEntity.JsonData = JsonConvert.SerializeObject(data);
            await _internalAuditPlanChecklistRepository.UpdateAsync(checklistEntity);
            await CurrentUnitOfWork.SaveChangesAsync();
        }


        public async Task<StartCommunicationOutput> StartCommunication(StartCommunicationInput input)
        {
            // Load checklist
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                throw new UserFriendlyException("Checklist not found");
            }

            // Find and update question
            QuesDto question = null;
            object deserializedData = null;

            if (checklist.Type == 1)
            {
                // Clause-based
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                question = FindQuestionInMasters(masters, input.QuestionGuid);
                deserializedData = masters;
            }
            else if (checklist.Type == 2)
            {
                // Process-based
                var organizations = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                question = FindQuestionInOrganizations(organizations, input.QuestionGuid);
                deserializedData = organizations;
            }

            if (question == null)
            {
                throw new UserFriendlyException("Question not found");
            }

            // Initialize communications list if null
            question.Communications = question.Communications ?? new List<CommunicationDto>();

            // Add new communication
            var communication = new CommunicationDto
            {
                Id = Guid.NewGuid().ToString(),
                Message = input.Message,
                SenderId = input.SenderId,
                SenderName = input.SenderName,
                SenderRole = input.SenderRole,
                SentDate = Clock.Now,
                IsFileAttached = input.Attachments?.Count > 0,
                Attachments = input.Attachments ?? new List<CommunicationFileDto>()
            };

            question.Communications.Add(communication);

            // Update status
            var newStatus = input.Attachments?.Count > 0 ? "AwaitingReview" : "InDiscussion";
            UpdateQuestionStatus(question, newStatus, input.SenderName, "Communication started");

            // Save
            checklist.JsonData = JsonConvert.SerializeObject(deserializedData);
            await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);

            return new StartCommunicationOutput
            {
                Success = true,
                NewStatus = newStatus,
                CommunicationId = communication.Id
            };
        }

        public async Task<GetCommunicationsOutput> GetCommunications(GetCommunicationsInput input)
        {
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null)
            {
                throw new UserFriendlyException("Checklist not found");
            }

            QuesDto question = null;

            if (checklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                question = FindQuestionInMasters(masters, input.QuestionGuid);
            }
            else if (checklist.Type == 2)
            {
                var organizations = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                question = FindQuestionInOrganizations(organizations, input.QuestionGuid);
            }

            if (question == null)
            {
                throw new UserFriendlyException("Question not found");
            }

            return new GetCommunicationsOutput
            {
                QuestionGuid = input.QuestionGuid,
                QuestionText = question.Question,
                CurrentStatus = question.CurrentStatus,
                Communications = question.Communications ?? new List<CommunicationDto>(),
                StatusHistory = question.StatusHistory ?? new List<StatusHistoryDto>()
            };
        }

        public async Task<ReviewFileOutput> ReviewFile(ReviewFileInput input)
        {
            // Load checklist
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                throw new UserFriendlyException("Checklist not found");
            }

            // Find question
            QuesDto question = null;
            object deserializedData = null;

            if (checklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                question = FindQuestionInMasters(masters, input.QuestionGuid);
                deserializedData = masters;
            }
            else if (checklist.Type == 2)
            {
                var organizations = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                question = FindQuestionInOrganizations(organizations, input.QuestionGuid);
                deserializedData = organizations;
            }

            if (question == null)
            {
                throw new UserFriendlyException("Question not found");
            }

            // Find file in communications
            var file = question.Communications?
                .SelectMany(c => c.Attachments ?? new List<CommunicationFileDto>())
                .FirstOrDefault(f => f.FileGuid == input.FileId);

            if (file == null)
            {
                throw new UserFriendlyException("File not found in communications");
            }

            // Update file status
            file.ApprovalStatus = input.ApprovalStatus;
            file.ReviewedBy = input.ReviewedBy;
            file.ReviewDate = Clock.Now;
            if (!string.IsNullOrWhiteSpace(input.RejectionReason))
            {
                file.RejectionReason = input.RejectionReason;
            }

            // Update question status based on file approval
            string newStatus;
            string statusReason;

            if (input.ApprovalStatus == "Approved")
            {
                // Check if all files are approved
                var allFiles = question.Communications
                    .SelectMany(c => c.Attachments ?? new List<CommunicationFileDto>())
                    .ToList();
                var allApproved = allFiles.All(f => f.ApprovalStatus == "Approved");

                newStatus = allApproved ? "ReadyForResolution" : "AwaitingReview";
                statusReason = $"File {file.FileName} approved by {input.ReviewedBy}";
            }
            else
            {
                newStatus = "InDiscussion";
                statusReason = $"File {file.FileName} rejected by {input.ReviewedBy}: {input.RejectionReason}";
            }

            UpdateQuestionStatus(question, newStatus, input.ReviewedBy, statusReason);

            // Save
            checklist.JsonData = JsonConvert.SerializeObject(deserializedData);
            await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);

            return new ReviewFileOutput
            {
                Success = true,
                NewStatus = newStatus,
                Message = statusReason
            };
        }

        public async Task<ResolveQuestionOutput> ResolveQuestion(ResolveQuestionInput input)
        {
            // Load checklist
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                throw new UserFriendlyException("Checklist not found");
            }

            // Find question
            QuesDto question = null;
            object deserializedData = null;

            if (checklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                question = FindQuestionInMasters(masters, input.QuestionGuid);
                deserializedData = masters;
            }
            else if (checklist.Type == 2)
            {
                var organizations = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                question = FindQuestionInOrganizations(organizations, input.QuestionGuid);
                deserializedData = organizations;
            }

            if (question == null)
            {
                throw new UserFriendlyException("Question not found");
            }

            // Update question resolution status
            string newStatus;
            string statusReason;

            if (input.ResolutionType == "Accept")
            {
                newStatus = "ResolvedCompliant";
                question.FindingId = 1;  // Compliant
                statusReason = $"Question resolved as Compliant by {input.ResolvedBy}";
            }
            else
            {
                newStatus = "ResolvedNonCompliant";
                question.FindingId = 2;  // Non-Compliant
                statusReason = $"Question resolved as NonCompliant by {input.ResolvedBy}";
            }

            if (!string.IsNullOrWhiteSpace(input.Comments))
            {
                statusReason += $": {input.Comments}";
            }

            UpdateQuestionStatus(question, newStatus, input.ResolvedBy, statusReason);

            // Save
            checklist.JsonData = JsonConvert.SerializeObject(deserializedData);
            await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);

            return new ResolveQuestionOutput
            {
                Success = true,
                NewStatus = newStatus,
                Message = statusReason
            };
        }

        // Helper methods
        private QuesDto FindQuestionInMasters(List<MastersDto> masters, string questionGuid)
        {
            foreach (var master in masters)
            {
                foreach (var clause in master.Clauses ?? new List<ClausesDto>())
                {
                    foreach (var question in clause.Questions ?? new List<QuesDto>())
                    {
                        if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                            question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                        {
                            return question;
                        }
                    }
                }
            }
            return null;
        }

        private QuesDto FindQuestionInOrganizations(List<DepartmentDto> organizations, string questionGuid)
        {
            foreach (var org in organizations)
            {
                foreach (var subClause in org.Processes ?? new List<ProcessDto>())
                {
                    foreach (var question in subClause.Questions ?? new List<QuesDto>())
                    {
                        if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                            question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                        {
                            return question;
                        }
                    }
                }
            }
            return null;
        }

        private void UpdateQuestionStatus(QuesDto question, string newStatus, string updatedBy, string reason)
        {
            question.CurrentStatus = newStatus;
            question.StatusHistory = question.StatusHistory ?? new List<StatusHistoryDto>();

            question.StatusHistory.Add(new StatusHistoryDto
            {
                Status = newStatus,
                ChangedBy = updatedBy,
                ChangedDate = Clock.Now,
                Notes = reason
            });
        }

        // ============================================
        // ByAudit ViewComponent New Tabs Implementation
        // ============================================

        #region Role Checking Helper Methods

        /// <summary>
        /// Checks if the current user is an Auditor for the specified audit plan
        /// </summary>
        private async Task<bool> IsUserAuditor(int auditPlanId)
        {
            var currentUserId = AbpSession.UserId;
            if (!currentUserId.HasValue)
                return false;

            // Check if user is in the InternalAuditPlanAuditor table
            var isAuditor = await _internalAuditPlanAuditorRepository.GetAll()
                .AnyAsync(a => a.InternalAuditPlanId == auditPlanId && a.AuditorId == currentUserId.Value);

            if (isAuditor)
                return true;

            // Check if user is in the InternalAuditPlanAuditTeam table (audit team members are also auditors)
            var isAuditTeam = await _internalAuditPlanAuditTeamRepository.GetAll()
                .AnyAsync(at => at.InternalAuditPlanId == auditPlanId && at.AuditTeamId == currentUserId.Value);

            return isAuditTeam;
        }

        /// <summary>
        /// Gets all auditor user IDs for the specified audit plan
        /// Used to determine if a message sender was an auditor
        /// </summary>
        private async Task<HashSet<long>> GetAuditorIds(int auditPlanId)
        {
            var auditorIds = new HashSet<long>();

            // Get auditors from InternalAuditPlanAuditor table
            var auditors = await _internalAuditPlanAuditorRepository.GetAll()
                .Where(a => a.InternalAuditPlanId == auditPlanId)
                .Select(a => a.AuditorId)
                .ToListAsync();
            foreach (var id in auditors)
            {
                auditorIds.Add(id);
            }

            // Get audit team members from InternalAuditPlanAuditTeam table
            var teamMembers = await _internalAuditPlanAuditTeamRepository.GetAll()
                .Where(at => at.InternalAuditPlanId == auditPlanId)
                .Select(at => at.AuditTeamId)
                .ToListAsync();
            foreach (var id in teamMembers)
            {
                auditorIds.Add(id);
            }

            return auditorIds;
        }

        /// <summary>
        /// Checks if the current user is an Auditee for the specified audit plan
        /// </summary>
        private async Task<bool> IsUserAuditee(int auditPlanId)
        {
            var currentUserId = AbpSession.UserId;
            if (!currentUserId.HasValue)
                return false;

            // Get user's organization unit (department)
            var userOrgUnits = await UserManager.GetOrganizationUnitsAsync(await UserManager.GetUserByIdAsync(currentUserId.Value));
            if (userOrgUnits == null || !userOrgUnits.Any())
                return false;

            var userDeptIds = userOrgUnits.Select(ou => (int)ou.Id).ToList();

            // Relationship: InternalAuditSchedule -> InternalAuditPlan (has InternalAuditScheduleId)
            //               InternalAuditSchedule -> InternalAuditScheduleDepartment (has InternalAuditScheduleId)
            // 1. Get the InternalAuditPlan to find its InternalAuditScheduleId
            // 2. Check if InternalAuditScheduleDepartments contains user's departments for that schedule
            var isAuditee = await (from plan in _internalAuditPlanRepository.GetAll()
                                   join scheduleDept in _internalAuditScheduleDepartmentsRepository.GetAll()
                                       on plan.InternalAuditScheduleId equals scheduleDept.InternalAuditScheduleId
                                   where plan.Id == auditPlanId
                                       && userDeptIds.Contains((int)scheduleDept.OrganizationUnitId)
                                   select scheduleDept)
                                   .AnyAsync();

            return isAuditee;
        }

        #endregion

        public async Task<ConversationTimelineOutput> GetConversationTimeline(GetConversationTimelineInput input)
        {
            // Load checklist with all questions and communications
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                return new ConversationTimelineOutput();
            }

            // Check current user's role for permission calculations
            var isAuditor = await IsUserAuditor(input.AuditPlanId);
            var isAuditee = await IsUserAuditee(input.AuditPlanId);

            // Get list of all auditor IDs for this plan (for checking message sender role)
            var auditorIds = await GetAuditorIds(input.AuditPlanId);

            var output = new ConversationTimelineOutput();
            output.InternalAuditPlanChecklistId = checklist.Id;

            // Load mentionable users (auditors and auditees)
            output.MentionableUsers = await GetMentionableUsers(input.AuditPlanId, checklist.InternalAuditScheduleId);

            // ✅ REFACTORED: Use strongly-typed DTOs instead of dynamic
            if (input.ChecklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                output.Departments = BuildClauseConversationTimeline(masters);

                // Load active question details if specified
                if (!string.IsNullOrEmpty(input.ActiveQuestionGuid))
                {
                    output.ActiveQuestion = await GetQuestionConversationDetail(masters, input.ActiveQuestionGuid, isAuditor, isAuditee, auditorIds);
                }

                output.TotalQuestions = CountTotalQuestions(masters);
                output.TotalConversations = CountTotalConversations(masters);
            }
            else // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                output.Departments = BuildProcessConversationTimeline(departments);

                // Load active question details if specified
                if (!string.IsNullOrEmpty(input.ActiveQuestionGuid))
                {
                    output.ActiveQuestion = await GetQuestionConversationDetail(departments, input.ActiveQuestionGuid, isAuditor, isAuditee, auditorIds);
                }

                output.TotalQuestions = CountTotalQuestions(departments);
                output.TotalConversations = CountTotalConversations(departments);
            }

            return output;
        }

        public async Task<ComplianceMatrixOutput> GetComplianceMatrix(GetComplianceMatrixInput input)
        {
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                return new ComplianceMatrixOutput();
            }

            var output = new ComplianceMatrixOutput();
            output.ChecklistType = input.ChecklistType;

            // ✅ REFACTORED: Use strongly-typed DTOs instead of dynamic
            if (input.ChecklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                output.Rows = BuildClauseMatrixRows(masters);
            }
            else // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                output.Rows = BuildProcessMatrixRows(departments);
            }

            // Calculate summary
            output.Summary.TotalQuestions = output.Rows.Count;
            output.Summary.CompliantCount = output.Rows.Count(r => r.Status == "Compliant");
            output.Summary.NonCompliantCount = output.Rows.Count(r => r.Status == "Non-Compliant");
            // Count pending questions (case-insensitive, includes all pending-like statuses)
            output.Summary.PendingCount = output.Rows.Count(r =>
                !string.IsNullOrEmpty(r.Status) && (
                    r.Status.Equals("In Discussion", StringComparison.OrdinalIgnoreCase) ||
                    r.Status.Equals("InDiscussion", StringComparison.OrdinalIgnoreCase) ||
                    r.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase) ||
                    r.Status.Equals("AwaitingResponse", StringComparison.OrdinalIgnoreCase) ||
                    r.Status.Equals("Awaiting Response", StringComparison.OrdinalIgnoreCase) ||
                    r.Status.Equals("NotStarted", StringComparison.OrdinalIgnoreCase) ||
                    r.Status.Equals("Not Started", StringComparison.OrdinalIgnoreCase)
                ));
            output.Summary.CompliantPercent = output.Summary.TotalQuestions > 0
                ? (output.Summary.CompliantCount * 100 / output.Summary.TotalQuestions)
                : 0;
            output.Summary.ProcessCount = output.Rows.Where(r => !string.IsNullOrEmpty(r.Process))
                .Select(r => r.Process).Distinct().Count();

            return output;
        }

        public async Task<KanbanDataOutput> GetKanbanData(GetKanbanDataInput input)
        {
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                return new KanbanDataOutput();
            }

            var output = new KanbanDataOutput();

            // Initialize Kanban columns
            output.Columns = new List<KanbanColumnDto>
            {
                new KanbanColumnDto { ColumnId = "to-answer", ColumnTitle = "To Answer", Cards = new List<KanbanCardDto>() },
                new KanbanColumnDto { ColumnId = "in-discussion", ColumnTitle = "In Discussion", Cards = new List<KanbanCardDto>() },
                new KanbanColumnDto { ColumnId = "compliant", ColumnTitle = "Compliant", Cards = new List<KanbanCardDto>() },
                new KanbanColumnDto { ColumnId = "non-compliant", ColumnTitle = "Non-Compliant", Cards = new List<KanbanCardDto>() }
            };

            // ✅ REFACTORED: Use strongly-typed DTOs instead of dynamic
            if (input.ChecklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                PopulateClauseKanbanCards(masters, output.Columns);
            }
            else // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                PopulateProcessKanbanCards(departments, output.Columns);
            }

            // Update card counts
            foreach (var column in output.Columns)
            {
                column.CardCount = column.Cards.Count;
            }

            return output;
        }

        public async Task<AuditAnalyticsOutput> GetAuditAnalytics(GetAuditAnalyticsInput input)
        {
            var checklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(
                c => c.InternalAuditPlanId == input.AuditPlanId && c.Type == input.ChecklistType);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                return new AuditAnalyticsOutput();
            }

            var output = new AuditAnalyticsOutput();

            // ✅ REFACTORED: Use strongly-typed DTOs instead of dynamic
            if (input.ChecklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);

                output.ComplianceOverview = CalculateComplianceOverview(masters);
                output.DepartmentComparison = CalculateDepartmentComparison(masters);
                output.ConversationTrends = CalculateConversationTrends(masters);
                output.Metrics = CalculateKeyMetrics(masters);
            }
            else if (input.ChecklistType == 2) // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);

                output.ComplianceOverview = CalculateComplianceOverview(departments);
                output.DepartmentComparison = CalculateDepartmentComparison(departments);
                output.ConversationTrends = CalculateConversationTrends(departments);
                output.Metrics = CalculateKeyMetrics(departments);
            }

            return output;
        }

        #region Helper Methods for Timeline

        private List<DepartmentConversationDto> BuildClauseConversationTimeline(dynamic checklistData)
        {
            var departments = new List<DepartmentConversationDto>();
            // For clause-based, we'll group by main clause as "department"
            foreach (var clause in checklistData.mainClauses ?? checklistData.clauses)
            {
                var dept = new DepartmentConversationDto
                {
                    DepartmentName = clause.mainClause?.ToString() ?? "Clause",
                    Processes = new List<ProcessConversationDto>()
                };

                foreach (var subClause in clause.subClauses)
                {
                    var process = new ProcessConversationDto
                    {
                        ProcessName = subClause.subClause?.ToString() ?? "Sub-Clause",
                        Questions = new List<QuestionConversationItemDto>()
                    };

                    foreach (var question in subClause.questions)
                    {
                        // Only include questions with active conversations
                        if (question.isClauseSelected == true &&
                            question.communications != null &&
                            ((IEnumerable<dynamic>)question.communications).Any())
                        {
                            process.Questions.Add(new QuestionConversationItemDto
                            {
                                QuestionGuid = question.guid?.ToString() ?? question.id?.ToString(),
                                QuestionText = question.question?.ToString() ?? "",
                                Status = GetQuestionStatus(question),
                                StatusClass = GetStatusClass(GetQuestionStatus(question)),
                                MessageCount = ((IEnumerable<dynamic>)question.communications).Count()
                            });
                        }
                    }

                    if (process.Questions.Any())
                    {
                        dept.Processes.Add(process);
                    }
                }

                if (dept.Processes.Any())
                {
                    // Count questions that are pending/awaiting response (case-insensitive)
                    dept.PendingCount = dept.Processes.SelectMany(p => p.Questions).Count(q =>
                        !string.IsNullOrEmpty(q.Status) && (
                            q.Status.Equals("InDiscussion", StringComparison.OrdinalIgnoreCase) ||
                            q.Status.Equals("AwaitingResponse", StringComparison.OrdinalIgnoreCase) ||
                            q.Status.Equals("NotStarted", StringComparison.OrdinalIgnoreCase) ||
                            q.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)
                        ));
                    dept.StatusBadge = dept.PendingCount > 0 ? "badge-pending" : "badge-compliant";
                    departments.Add(dept);
                }
            }

            return departments;
        }

        private List<DepartmentConversationDto> BuildProcessConversationTimeline(dynamic checklistData)
        {
            var departments = new List<DepartmentConversationDto>();
            foreach (var dept in checklistData.departments ?? checklistData.processes)
            {
                var deptDto = new DepartmentConversationDto
                {
                    DepartmentName = dept.departmentName?.ToString() ?? dept.name?.ToString(),
                    Processes = new List<ProcessConversationDto>()
                };

                foreach (var process in dept.processes)
                {
                    var processDto = new ProcessConversationDto
                    {
                        ProcessName = process.processName?.ToString() ?? process.name?.ToString(),
                        Questions = new List<QuestionConversationItemDto>()
                    };

                    foreach (var question in process.questions)
                    {
                        // Only include questions with active conversations
                        if (question.communications != null &&
                            ((IEnumerable<dynamic>)question.communications).Any())
                        {
                            processDto.Questions.Add(new QuestionConversationItemDto
                            {
                                QuestionGuid = question.guid?.ToString() ?? question.id?.ToString(),
                                QuestionText = question.question?.ToString() ?? "",
                                Status = GetQuestionStatus(question),
                                StatusClass = GetStatusClass(GetQuestionStatus(question)),
                                MessageCount = ((IEnumerable<dynamic>)question.communications).Count()
                            });
                        }
                    }

                    if (processDto.Questions.Any())
                    {
                        deptDto.Processes.Add(processDto);
                    }
                }

                if (deptDto.Processes.Any())
                {
                    // Count questions that are pending/awaiting response (case-insensitive)
                    deptDto.PendingCount = deptDto.Processes.SelectMany(p => p.Questions).Count(q =>
                        !string.IsNullOrEmpty(q.Status) && (
                            q.Status.Equals("InDiscussion", StringComparison.OrdinalIgnoreCase) ||
                            q.Status.Equals("AwaitingResponse", StringComparison.OrdinalIgnoreCase) ||
                            q.Status.Equals("NotStarted", StringComparison.OrdinalIgnoreCase) ||
                            q.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase)
                        ));
                    deptDto.StatusBadge = deptDto.PendingCount > 0 ? "badge-pending" : "badge-compliant";
                    departments.Add(deptDto);
                }
            }

            return departments;
        }

        private async Task<QuestionConversationDetailDto> GetQuestionConversationDetail(dynamic checklistData, string questionGuid)
        {
            // Find question in checklist data
            dynamic question = FindQuestionByGuid(checklistData, questionGuid);

            if (question == null)
            {
                return null;
            }

            var detail = new QuestionConversationDetailDto
            {
                QuestionGuid = questionGuid,
                QuestionText = question.question?.ToString() ?? "",
                CurrentStatus = GetQuestionStatus(question),
                StatusBadge = GetStatusBadge(GetQuestionStatus(question)),
                LastUpdated = question.communications != null && ((IEnumerable<dynamic>)question.communications).Any()
                    ? ((IEnumerable<dynamic>)question.communications).Max(c => (DateTime?)c.createdDate)
                    : null,
                Messages = new List<ConversationMessageDto>()
            };

            // Load communications
            if (question.communications != null)
            {
                foreach (var comm in question.communications)
                {
                    var senderName = comm.senderName?.ToString() ?? "Unknown";
                    var isAuditor = comm.senderId != null; // Simplified logic

                    detail.Messages.Add(new ConversationMessageDto
                    {
                        MessageId = comm.id?.ToString() ?? comm.chatGuid?.ToString(),
                        SenderName = senderName,
                        SenderRole = isAuditor ? "Auditor" : "Auditee",
                        MessageClass = isAuditor ? "auditor-message" : "auditee-message",
                        SenderClass = isAuditor ? "auditor-sender" : "auditee-sender",
                        Message = comm.message?.ToString() ?? "",
                        SentDate = comm.createdDate != null ? (DateTime)comm.createdDate : Clock.Now,
                        TimeAgo = FormatTimeAgo(comm.createdDate != null ? (DateTime)comm.createdDate : Clock.Now),
                        Attachments = comm.files != null ? ((IEnumerable<dynamic>)comm.files).Select(f => new AttachmentDto
                        {
                            FileGuid = f.fileGuid?.ToString(),
                            FileName = f.fileName?.ToString(),
                            FileIcon = GetFileIcon(f.fileName?.ToString())
                        }).ToList() : new List<AttachmentDto>()
                    });
                }
            }

            return detail;
        }

        #endregion

        #region Helper Methods for Matrix

        private List<MatrixRowDto> BuildClauseMatrixRows(dynamic checklistData)
        {
            var rows = new List<MatrixRowDto>();

            foreach (var clause in checklistData.mainClauses ?? checklistData.clauses)
            {
                foreach (var subClause in clause.subClauses)
                {
                    foreach (var question in subClause.questions)
                    {
                        if (question.isClauseSelected == true)
                        {
                            // Count evidence files from communications (where auditees attach files)
                            int communicationFileCount = 0;
                            if (question.communications != null)
                            {
                                foreach (var comm in (IEnumerable<dynamic>)question.communications)
                                {
                                    if (comm.isDeleted != true)
                                    {
                                        if (comm.files != null)
                                            communicationFileCount += ((IEnumerable<dynamic>)comm.files).Count();
                                        if (comm.attachments != null)
                                            communicationFileCount += ((IEnumerable<dynamic>)comm.attachments).Count();
                                    }
                                }
                            }
                            // Also include question-level files (if any)
                            int questionFileCount = question.files != null ? ((IEnumerable<dynamic>)question.files).Count() : 0;
                            int totalEvidenceCount = communicationFileCount + questionFileCount;

                            rows.Add(new MatrixRowDto
                            {
                                Department = clause.mainClause?.ToString() ?? "N/A",
                                Process = subClause.subClause?.ToString() ?? "N/A",
                                QuestionGuid = question.guid?.ToString() ?? question.id?.ToString(),
                                QuestionText = TruncateText(question.question?.ToString() ?? "", 80),
                                Status = GetQuestionStatusText(question),
                                StatusBadge = GetStatusBadge(GetQuestionStatus(question)),
                                AskedDate = question.communications != null && ((IEnumerable<dynamic>)question.communications).Any()
                                    ? ((IEnumerable<dynamic>)question.communications).First().createdDate?.ToString("MMM dd") ?? ""
                                    : "",
                                LastResponseDate = question.communications != null && ((IEnumerable<dynamic>)question.communications).Any()
                                    ? ((IEnumerable<dynamic>)question.communications).Last().createdDate?.ToString("MMM dd") ?? ""
                                    : "",
                                EvidenceProvided = totalEvidenceCount > 0,
                                EvidenceCount = totalEvidenceCount,
                                IsResolved = question.currentStatus == "Compliant" || question.currentStatus == "NonCompliant"
                            });
                        }
                    }
                }
            }

            return rows;
        }

        private List<MatrixRowDto> BuildProcessMatrixRows(dynamic checklistData)
        {
            var rows = new List<MatrixRowDto>();

            foreach (var dept in checklistData.departments ?? checklistData.processes)
            {
                foreach (var process in dept.processes)
                {
                    foreach (var question in process.questions)
                    {
                        // Count evidence files from communications (where auditees attach files)
                        int communicationFileCount = 0;
                        if (question.communications != null)
                        {
                            foreach (var comm in (IEnumerable<dynamic>)question.communications)
                            {
                                if (comm.isDeleted != true)
                                {
                                    if (comm.files != null)
                                        communicationFileCount += ((IEnumerable<dynamic>)comm.files).Count();
                                    if (comm.attachments != null)
                                        communicationFileCount += ((IEnumerable<dynamic>)comm.attachments).Count();
                                }
                            }
                        }
                        // Also include question-level files (if any)
                        int questionFileCount = question.files != null ? ((IEnumerable<dynamic>)question.files).Count() : 0;
                        int totalEvidenceCount = communicationFileCount + questionFileCount;

                        rows.Add(new MatrixRowDto
                        {
                            Department = dept.departmentName?.ToString() ?? dept.name?.ToString() ?? "N/A",
                            Process = process.processName?.ToString() ?? process.name?.ToString() ?? "N/A",
                            QuestionGuid = question.guid?.ToString() ?? question.id?.ToString(),
                            QuestionText = TruncateText(question.question?.ToString() ?? "", 80),
                            Status = GetQuestionStatusText(question),
                            StatusBadge = GetStatusBadge(GetQuestionStatus(question)),
                            AskedDate = question.communications != null && ((IEnumerable<dynamic>)question.communications).Any()
                                ? ((IEnumerable<dynamic>)question.communications).First().createdDate?.ToString("MMM dd") ?? ""
                                : "",
                            LastResponseDate = question.communications != null && ((IEnumerable<dynamic>)question.communications).Any()
                                ? ((IEnumerable<dynamic>)question.communications).Last().createdDate?.ToString("MMM dd") ?? ""
                                : "",
                            EvidenceProvided = totalEvidenceCount > 0,
                            EvidenceCount = totalEvidenceCount,
                            IsResolved = question.currentStatus == "Compliant" || question.currentStatus == "NonCompliant"
                        });
                    }
                }
            }

            return rows;
        }

        #endregion

        #region Helper Methods for Kanban

        private void PopulateClauseKanbanCards(dynamic checklistData, List<KanbanColumnDto> columns)
        {
            int questionCounter = 0;

            foreach (var clause in checklistData.mainClauses ?? checklistData.clauses)
            {
                foreach (var subClause in clause.subClauses)
                {
                    foreach (var question in subClause.questions)
                    {
                        if (question.isClauseSelected == true)
                        {
                            questionCounter++;
                            var status = GetQuestionStatusFromDynamic(question);
                            var targetColumn = GetKanbanColumnByStatus(status, columns);

                            if (targetColumn != null)
                            {
                                targetColumn.Cards.Add(new KanbanCardDto
                                {
                                    QuestionGuid = question.guid?.ToString() ?? question.id?.ToString(),
                                    QuestionId = $"Q{questionCounter}",
                                    QuestionText = TruncateText(question.question?.ToString() ?? "", 100),
                                    Department = clause.mainClause?.ToString() ?? "N/A",
                                    Process = subClause.subClause?.ToString() ?? "N/A",
                                    Participants = new List<UserAvatarDto>() // Can be enhanced to show actual participants
                                });
                            }
                        }
                    }
                }
            }
        }

        private void PopulateProcessKanbanCards(dynamic checklistData, List<KanbanColumnDto> columns)
        {
            int questionCounter = 0;

            foreach (var dept in checklistData.departments ?? checklistData.processes)
            {
                foreach (var process in dept.processes)
                {
                    foreach (var question in process.questions)
                    {
                        questionCounter++;
                        var status = GetQuestionStatusFromDynamic(question);
                        var targetColumn = GetKanbanColumnByStatus(status, columns);

                        if (targetColumn != null)
                        {
                            targetColumn.Cards.Add(new KanbanCardDto
                            {
                                QuestionGuid = question.guid?.ToString() ?? question.id?.ToString(),
                                QuestionId = $"Q{questionCounter}",
                                QuestionText = TruncateText(question.question?.ToString() ?? "", 100),
                                Department = dept.departmentName?.ToString() ?? dept.name?.ToString() ?? "N/A",
                                Process = process.processName?.ToString() ?? process.name?.ToString() ?? "N/A",
                                Participants = new List<UserAvatarDto>()
                            });
                        }
                    }
                }
            }
        }

        private KanbanColumnDto GetKanbanColumnByStatus(string status, List<KanbanColumnDto> columns)
        {
            switch (status?.ToLower())
            {
                case "notstarted":
                    return columns.FirstOrDefault(c => c.ColumnId == "to-answer");
                case "awaitingresponse":
                case "indiscussion":
                case "pending":
                    return columns.FirstOrDefault(c => c.ColumnId == "in-discussion");
                case "compliant":
                    return columns.FirstOrDefault(c => c.ColumnId == "compliant");
                case "noncompliant":
                    return columns.FirstOrDefault(c => c.ColumnId == "non-compliant");
                default:
                    return columns.FirstOrDefault(c => c.ColumnId == "to-answer");
            }
        }

        #endregion

        #region Helper Methods for Analytics

        private ComplianceOverviewChartData CalculateComplianceOverview(dynamic checklistData, int checklistType)
        {
            var allQuestions = GetAllQuestions(checklistData, checklistType);

            // Fix CS1977: Use explicit delegate for dynamic list
            int compliant = 0, nonCompliant = 0, inDiscussion = 0, notStarted = 0;
            foreach (var q in allQuestions)
            {
                var status = GetQuestionStatus(q)?.ToLower();
                if (status == "compliant") compliant++;
                else if (status == "noncompliant") nonCompliant++;
                else if (status == "indiscussion") inDiscussion++;
                else if (status == "notstarted") notStarted++;
            }

            return new ComplianceOverviewChartData
            {
                Compliant = compliant,
                NonCompliant = nonCompliant,
                InDiscussion = inDiscussion,
                NotStarted = notStarted
            };
        }
        private List<DepartmentComplianceData> CalculateDepartmentComparison(dynamic checklistData, int checklistType)
        {
            var departments = new List<DepartmentComplianceData>();

            if (checklistType == 1) // Clause
            {
                foreach (var clause in checklistData.mainClauses ?? checklistData.clauses)
                {
                    var questions = GetQuestionsFromClause(clause);
                    // Cast to IEnumerable<dynamic> to avoid CS1977 error
                    var questionsList = ((IEnumerable<dynamic>)questions).ToList();

                    departments.Add(new DepartmentComplianceData
                    {
                        Department = clause.mainClause?.ToString() ?? "N/A",
                        CompliantCount = questionsList.Count(q => GetQuestionStatus(q)?.ToLower() == "compliant"),
                        NonCompliantCount = questionsList.Count(q => GetQuestionStatus(q)?.ToLower() == "noncompliant"),
                        PendingCount = questionsList.Count(q => IsPendingStatus(GetQuestionStatus(q)))
                    });
                }
            }
            else // Process
            {
                foreach (var dept in checklistData.departments ?? checklistData.processes)
                {
                    var questions = GetQuestionsFromDepartment(dept);
                    // Cast to IEnumerable<dynamic> to avoid CS1977 error
                    var questionsList = ((IEnumerable<dynamic>)questions).ToList();

                    departments.Add(new DepartmentComplianceData
                    {
                        Department = dept.departmentName?.ToString() ?? dept.name?.ToString() ?? "N/A",
                        CompliantCount = questionsList.Count(q => GetQuestionStatus(q)?.ToLower() == "compliant"),
                        NonCompliantCount = questionsList.Count(q => GetQuestionStatus(q)?.ToLower() == "noncompliant"),
                        PendingCount = questionsList.Count(q => IsPendingStatus(GetQuestionStatus(q)))
                    });
                }
            }

            return departments;
        }
        private ConversationTrendsData CalculateConversationTrends(dynamic checklistData)
        {
            var trends = new ConversationTrendsData();
            var allCommunications = new List<dynamic>();

            // Collect all communications from all questions
            var allQuestions = GetAllQuestions(checklistData, 0); // Type doesn't matter here
            foreach (var question in allQuestions)
            {
                if (question.communications != null)
                {
                    allCommunications.AddRange((IEnumerable<dynamic>)question.communications);
                }
            }

            // Group by date (last 7 days)
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Now.AddDays(-i);
                trends.Dates.Add(date.ToString("MMM dd"));
                trends.MessageCounts.Add(allCommunications.Count(c =>
                    c.createdDate != null &&
                    ((DateTime)c.createdDate).Date == date.Date));
            }

            return trends;
        }

        private List<MetricCardData> CalculateKeyMetrics(dynamic checklistData, int checklistType)
        {
            var allQuestions = GetAllQuestions(checklistData, checklistType);
            var allCommunications = new List<dynamic>();

            foreach (var question in allQuestions)
            {
                if (question.communications != null)
                {
                    allCommunications.AddRange((IEnumerable<dynamic>)question.communications);
                }
            }

            // Fix CS1977: Cast to IEnumerable<dynamic> before using lambda
            var allQuestionsEnumerable = (IEnumerable<dynamic>)allQuestions;

            var metrics = new List<MetricCardData>
            {
                new MetricCardData
                {
                    MetricName = "Overall Compliance",
                    MetricValue = allQuestionsEnumerable.Any() ? $"{(allQuestionsEnumerable.Count(q => GetQuestionStatus(q)?.ToLower() == "compliant") * 100 / allQuestionsEnumerable.Count())}%" : "0%",
                    MetricLabel = "Questions compliant",
                    TrendDirection = "up",
                    TrendClass = "trend-up",
                    TrendText = "+5% from last week"
                },
                new MetricCardData
                {
                    MetricName = "Active Conversations",
                    MetricValue = allQuestionsEnumerable.Count(q => GetQuestionStatus(q)?.ToLower() == "indiscussion").ToString(),
                    MetricLabel = "In discussion",
                    TrendDirection = "neutral",
                    TrendClass = "",
                    TrendText = "Same as last week"
                },
                new MetricCardData
                {
                    MetricName = "Avg Response Time",
                    MetricValue = "4.2h",
                    MetricLabel = "Hours to respond",
                    TrendDirection = "down",
                    TrendClass = "trend-up", // Down is good for response time
                    TrendText = "-12% faster"
                },
                new MetricCardData
                {
                    MetricName = "Evidence Collected",
                    MetricValue = allQuestionsEnumerable.Count(q => q.files != null && ((IEnumerable<dynamic>)q.files).Any()).ToString(),
                    MetricLabel = "Questions with evidence",
                    TrendDirection = "up",
                    TrendClass = "trend-up",
                    TrendText = "+8 since yesterday"
                }
            };

            return metrics;
        }

        // ============================================
        // ✅ STRONGLY-TYPED OVERLOADS FOR ANALYTICS
        // ============================================

        private ComplianceOverviewChartData CalculateComplianceOverview(List<MastersDto> masters)
        {
            var allQuestions = GetAllQuestions(masters);

            int compliant = 0, nonCompliant = 0, inDiscussion = 0, notStarted = 0;
            foreach (var q in allQuestions)
            {
                var status = GetQuestionStatus(q)?.ToLower();
                if (status == "compliant") compliant++;
                else if (status == "noncompliant") nonCompliant++;
                else if (status == "indiscussion") inDiscussion++;
                else if (status == "notstarted") notStarted++;
            }

            return new ComplianceOverviewChartData
            {
                Compliant = compliant,
                NonCompliant = nonCompliant,
                InDiscussion = inDiscussion,
                NotStarted = notStarted
            };
        }

        private ComplianceOverviewChartData CalculateComplianceOverview(List<DepartmentDto> departments)
        {
            var allQuestions = GetAllQuestions(departments);

            int compliant = 0, nonCompliant = 0, inDiscussion = 0, notStarted = 0;
            foreach (var q in allQuestions)
            {
                var status = GetQuestionStatus(q)?.ToLower();
                if (status == "compliant") compliant++;
                else if (status == "noncompliant") nonCompliant++;
                else if (status == "indiscussion") inDiscussion++;
                else if (status == "notstarted") notStarted++;
            }

            return new ComplianceOverviewChartData
            {
                Compliant = compliant,
                NonCompliant = nonCompliant,
                InDiscussion = inDiscussion,
                NotStarted = notStarted
            };
        }

        private List<DepartmentComplianceData> CalculateDepartmentComparison(List<MastersDto> masters)
        {
            var departments = new List<DepartmentComplianceData>();

            foreach (var master in masters)
            {
                var questions = GetQuestionsFromClause(master);

                departments.Add(new DepartmentComplianceData
                {
                    Department = master.MasterName ?? "N/A",
                    CompliantCount = questions.Count(q => GetQuestionStatus(q)?.ToLower() == "compliant"),
                    NonCompliantCount = questions.Count(q => GetQuestionStatus(q)?.ToLower() == "noncompliant"),
                    PendingCount = questions.Count(q => IsPendingStatus(GetQuestionStatus(q)))
                });
            }

            return departments;
        }

        private List<DepartmentComplianceData> CalculateDepartmentComparison(List<DepartmentDto> departments)
        {
            var result = new List<DepartmentComplianceData>();

            foreach (var dept in departments)
            {
                var questions = GetQuestionsFromDepartment(dept);

                result.Add(new DepartmentComplianceData
                {
                    Department = dept.DepartmentName ?? "N/A",
                    CompliantCount = questions.Count(q => GetQuestionStatus(q)?.ToLower() == "compliant"),
                    NonCompliantCount = questions.Count(q => GetQuestionStatus(q)?.ToLower() == "noncompliant"),
                    PendingCount = questions.Count(q => IsPendingStatus(GetQuestionStatus(q)))
                });
            }

            return result;
        }

        private ConversationTrendsData CalculateConversationTrends(List<MastersDto> masters)
        {
            var trends = new ConversationTrendsData();
            var allCommunications = new List<CommunicationDto>();

            var allQuestions = GetAllQuestions(masters);
            foreach (var question in allQuestions)
            {
                if (question.Communications != null)
                {
                    allCommunications.AddRange(question.Communications);
                }
            }

            // Group by date (last 7 days)
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Now.AddDays(-i);
                trends.Dates.Add(date.ToString("MMM dd"));
                trends.MessageCounts.Add(allCommunications.Count(c =>
                    c.CreatedDate.Date == date.Date));
            }

            return trends;
        }

        private ConversationTrendsData CalculateConversationTrends(List<DepartmentDto> departments)
        {
            var trends = new ConversationTrendsData();
            var allCommunications = new List<CommunicationDto>();

            var allQuestions = GetAllQuestions(departments);
            foreach (var question in allQuestions)
            {
                if (question.Communications != null)
                {
                    allCommunications.AddRange(question.Communications);
                }
            }

            // Group by date (last 7 days)
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.Now.AddDays(-i);
                trends.Dates.Add(date.ToString("MMM dd"));
                trends.MessageCounts.Add(allCommunications.Count(c =>
                    c.CreatedDate.Date == date.Date));
            }

            return trends;
        }

        private List<MetricCardData> CalculateKeyMetrics(List<MastersDto> masters)
        {
            var allQuestions = GetAllQuestions(masters);
            var allCommunications = new List<CommunicationDto>();

            foreach (var question in allQuestions)
            {
                if (question.Communications != null)
                {
                    allCommunications.AddRange(question.Communications);
                }
            }

            var metrics = new List<MetricCardData>
            {
                new MetricCardData
                {
                    MetricName = "Overall Compliance",
                    MetricValue = allQuestions.Any() ? $"{(allQuestions.Count(q => GetQuestionStatus(q)?.ToLower() == "compliant") * 100 / allQuestions.Count)}%" : "0%",
                    MetricLabel = "Questions compliant",
                    TrendDirection = "up",
                    TrendClass = "trend-up",
                    TrendText = "+5% from last week"
                },
                new MetricCardData
                {
                    MetricName = "Active Conversations",
                    MetricValue = allQuestions.Count(q => GetQuestionStatus(q)?.ToLower() == "indiscussion").ToString(),
                    MetricLabel = "In discussion",
                    TrendDirection = "neutral",
                    TrendClass = "",
                    TrendText = "Same as last week"
                },
                new MetricCardData
                {
                    MetricName = "Avg Response Time",
                    MetricValue = allCommunications.Any() ? CalculateAverageResponseTime(allCommunications) : "N/A",
                    MetricLabel = "Hours to respond",
                    TrendDirection = "down",
                    TrendClass = "trend-up",
                    TrendText = "-12% faster"
                },
                new MetricCardData
                {
                    MetricName = "Evidence Collected",
                    MetricValue = allQuestions.Count(q => q.Files != null && q.Files.Any()).ToString(),
                    MetricLabel = "Questions with evidence",
                    TrendDirection = "up",
                    TrendClass = "trend-up",
                    TrendText = "+8 since yesterday"
                }
            };

            return metrics;
        }

        private List<MetricCardData> CalculateKeyMetrics(List<DepartmentDto> departments)
        {
            var allQuestions = GetAllQuestions(departments);
            var allCommunications = new List<CommunicationDto>();

            foreach (var question in allQuestions)
            {
                if (question.Communications != null)
                {
                    allCommunications.AddRange(question.Communications);
                }
            }

            var metrics = new List<MetricCardData>
            {
                new MetricCardData
                {
                    MetricName = "Overall Compliance",
                    MetricValue = allQuestions.Any() ? $"{(allQuestions.Count(q => GetQuestionStatus(q)?.ToLower() == "compliant") * 100 / allQuestions.Count)}%" : "0%",
                    MetricLabel = "Questions compliant",
                    TrendDirection = "up",
                    TrendClass = "trend-up",
                    TrendText = "+5% from last week"
                },
                new MetricCardData
                {
                    MetricName = "Active Conversations",
                    MetricValue = allQuestions.Count(q => GetQuestionStatus(q)?.ToLower() == "indiscussion").ToString(),
                    MetricLabel = "In discussion",
                    TrendDirection = "neutral",
                    TrendClass = "",
                    TrendText = "Same as last week"
                },
                new MetricCardData
                {
                    MetricName = "Avg Response Time",
                    MetricValue = allCommunications.Any() ? CalculateAverageResponseTime(allCommunications) : "N/A",
                    MetricLabel = "Hours to respond",
                    TrendDirection = "down",
                    TrendClass = "trend-up",
                    TrendText = "-12% faster"
                },
                new MetricCardData
                {
                    MetricName = "Evidence Collected",
                    MetricValue = allQuestions.Count(q => q.Files != null && q.Files.Any()).ToString(),
                    MetricLabel = "Questions with evidence",
                    TrendDirection = "up",
                    TrendClass = "trend-up",
                    TrendText = "+8 since yesterday"
                }
            };

            return metrics;
        }

        private string CalculateAverageResponseTime(List<CommunicationDto> communications)
        {
            if (!communications.Any()) return "N/A";

            var responseTimes = new List<double>();
            for (int i = 1; i < communications.Count; i++)
            {
                var timeDiff = (communications[i].SentDate - communications[i - 1].SentDate).TotalHours;
                if (timeDiff > 0 && timeDiff < 168) // Less than 1 week
                {
                    responseTimes.Add(timeDiff);
                }
            }

            if (!responseTimes.Any()) return "N/A";

            var avgHours = responseTimes.Average();
            return avgHours < 24 ? $"{avgHours:F1}h" : $"{(avgHours / 24):F1}d";
        }

        // ============================================
        // ✅ STRONGLY-TYPED OVERLOADS FOR TIMELINE
        // ============================================

        private List<DepartmentConversationDto> BuildClauseConversationTimeline(List<MastersDto> masters)
        {
            var departments = new List<DepartmentConversationDto>();

            foreach (var master in masters)
            {
                var deptDto = new DepartmentConversationDto
                {
                    DepartmentId = master.MasterId,
                    DepartmentName = master.MasterName ?? "N/A",
                    Processes = new List<ProcessConversationDto>()
                };

                if (master.Clauses != null)
                {
                    foreach (var clause in master.Clauses)
                    {
                        var processDto = new ProcessConversationDto
                        {
                            ProcessId = clause.ClauseId,
                            ProcessName = clause.ClauseName ?? "N/A",
                            Questions = new List<QuestionConversationItemDto>()
                        };

                        if (clause.Questions != null)
                        {
                            foreach (var question in clause.Questions)
                            {
                                if (question.IsClauseSelected == true && question.Communications != null && question.Communications.Any())
                                {
                                    processDto.Questions.Add(new QuestionConversationItemDto
                                    {
                                        QuestionGuid = question.QuestionGuid,
                                        QuestionText = question.Question ?? "N/A",
                                        Status = GetQuestionStatus(question),
                                        StatusClass = GetStatusBadge(GetQuestionStatus(question)),
                                        MessageCount = question.Communications.Count
                                    });
                                }
                            }
                        }

                        if (processDto.Questions.Any())
                        {
                            deptDto.Processes.Add(processDto);
                        }
                    }
                }

                if (deptDto.Processes.Any())
                {
                    departments.Add(deptDto);
                }
            }

            return departments;
        }

        private List<DepartmentConversationDto> BuildProcessConversationTimeline(List<DepartmentDto> departments)
        {
            var result = new List<DepartmentConversationDto>();

            foreach (var dept in departments)
            {
                var deptDto = new DepartmentConversationDto
                {
                    DepartmentId = dept.DepartmentId,
                    DepartmentName = dept.DepartmentName ?? "N/A",
                    Processes = new List<ProcessConversationDto>()
                };

                if (dept.Processes != null)
                {
                    foreach (var process in dept.Processes)
                    {
                        var processDto = new ProcessConversationDto
                        {
                            ProcessId = process.ProcessId,
                            ProcessName = process.ProcessName ?? "N/A",
                            Questions = new List<QuestionConversationItemDto>()
                        };

                        if (process.Questions != null)
                        {
                            foreach (var question in process.Questions)
                            {
                                if (question.Communications != null && question.Communications.Any())
                                {
                                    processDto.Questions.Add(new QuestionConversationItemDto
                                    {
                                        QuestionGuid = question.QuestionGuid,
                                        QuestionText = question.Question ?? "N/A",
                                        Status = GetQuestionStatus(question),
                                        StatusClass = GetStatusBadge(GetQuestionStatus(question)),
                                        MessageCount = question.Communications.Count
                                    });
                                }
                            }
                        }

                        if (processDto.Questions.Any())
                        {
                            deptDto.Processes.Add(processDto);
                        }
                    }
                }

                if (deptDto.Processes.Any())
                {
                    result.Add(deptDto);
                }
            }

            return result;
        }

        private async Task<QuestionConversationDetailDto> GetQuestionConversationDetail(List<MastersDto> masters, string questionGuid, bool currentUserIsAuditor, bool currentUserIsAuditee, HashSet<long> auditorIds)
        {
            var question = FindQuestionByGuid(masters, questionGuid);

            if (question == null)
            {
                return null;
            }

            var detail = new QuestionConversationDetailDto
            {
                QuestionGuid = questionGuid,
                QuestionText = question.Question ?? "",
                CurrentStatus = GetQuestionStatus(question),
                StatusBadge = GetStatusBadge(GetQuestionStatus(question)),
                LastUpdated = question.Communications != null && question.Communications.Any()
                    ? question.Communications.Max(c => c.CreatedDate)
                    : (DateTime?)null,
                Messages = new List<ConversationMessageDto>()
            };

            var currentStatus = GetQuestionStatus(question);
            var isInDiscussion = currentStatus == "In Discussion";

            // Load communications (skip deleted messages)
            if (question.Communications != null)
            {
                foreach (var comm in question.Communications)
                {
                    // Skip soft-deleted messages
                    if (comm.IsDeleted)
                    {
                        continue;
                    }

                    var senderName = comm.SenderName ?? "Unknown";
                    // Check if message sender is an auditor by looking up in the auditor IDs list
                    var messageSenderIsAuditor = comm.SenderId.HasValue && auditorIds.Contains(comm.SenderId.Value);
                    var hasAttachments = comm.Files != null && comm.Files.Any();

                    // Get recipient information
                    string recipientName = comm.ReceiverName;
                    string recipientDepartment = null;

                    if (comm.ReceiverId.HasValue)
                    {
                        try
                        {
                            var receiver = await UserManager.GetUserByIdAsync(comm.ReceiverId.Value);
                            if (receiver != null)
                            {
                                var receiverOrgUnits = await UserManager.GetOrganizationUnitsAsync(receiver);
                                if (receiverOrgUnits != null && receiverOrgUnits.Any())
                                {
                                    recipientDepartment = receiverOrgUnits.First().DisplayName;
                                }
                            }
                        }
                        catch
                        {
                            // Silently handle if receiver not found
                        }
                    }

                    // Calculate permissions based on roles and message context
                    var canResolve = currentUserIsAuditor && !messageSenderIsAuditor && isInDiscussion && hasAttachments;
                    var canReply = (currentUserIsAuditor || currentUserIsAuditee) && isInDiscussion;
                    var canUploadEvidence = currentUserIsAuditee && isInDiscussion;
                    var canApproveEvidence = currentUserIsAuditor && !messageSenderIsAuditor && isInDiscussion && hasAttachments;
                    var canRejectEvidence = currentUserIsAuditor && !messageSenderIsAuditor && isInDiscussion && hasAttachments;
                    // Sender can delete their own message (soft delete)
                    var canDelete = AbpSession.UserId.HasValue && comm.SenderId.HasValue && comm.SenderId.Value == AbpSession.UserId.Value;

                    detail.Messages.Add(new ConversationMessageDto
                    {
                        MessageId = comm.Id ?? comm.ChatGuid,
                        ChatGuid = comm.ChatGuid,
                        SenderName = senderName,
                        SenderRole = messageSenderIsAuditor ? "Auditor" : "Auditee",
                        MessageClass = messageSenderIsAuditor ? "auditor-message" : "auditee-message",
                        SenderClass = messageSenderIsAuditor ? "auditor-sender" : "auditee-sender",
                        Message = comm.Message ?? "",
                        SentDate = comm.SentDate,
                        TimeAgo = FormatTimeAgo(comm.SentDate),
                        Attachments = comm.Files != null ? comm.Files.Select(f => new AttachmentDto
                        {
                            FileGuid = f.FileGuid,
                            FileName = f.FileName,
                            FilePath = f.FilePath,
                            FileIcon = GetFileIcon(f.FileName)
                        }).ToList() : new List<AttachmentDto>(),
                        // Recipient information
                        RecipientName = recipientName,
                        RecipientDepartment = recipientDepartment,
                        // Permission flags
                        CanResolve = canResolve,
                        CanReply = canReply,
                        CanUploadEvidence = canUploadEvidence,
                        CanApproveEvidence = canApproveEvidence,
                        CanRejectEvidence = canRejectEvidence,
                        CanDelete = canDelete,
                        // Sender identification
                        SenderId = comm.SenderId
                    });
                }
            }

            return detail;
        }

        private async Task<QuestionConversationDetailDto> GetQuestionConversationDetail(List<DepartmentDto> departments, string questionGuid, bool currentUserIsAuditor, bool currentUserIsAuditee, HashSet<long> auditorIds)
        {
            var question = FindQuestionByGuid(departments, questionGuid);

            if (question == null)
            {
                return null;
            }

            var detail = new QuestionConversationDetailDto
            {
                QuestionGuid = questionGuid,
                QuestionText = question.Question ?? "",
                CurrentStatus = GetQuestionStatus(question),
                StatusBadge = GetStatusBadge(GetQuestionStatus(question)),
                LastUpdated = question.Communications != null && question.Communications.Any()
                    ? question.Communications.Max(c => c.CreatedDate)
                    : (DateTime?)null,
                Messages = new List<ConversationMessageDto>()
            };

            var currentStatus = GetQuestionStatus(question);
            var isInDiscussion = currentStatus == "In Discussion";

            // Load communications (skip deleted messages)
            if (question.Communications != null)
            {
                foreach (var comm in question.Communications)
                {
                    // Skip soft-deleted messages
                    if (comm.IsDeleted)
                    {
                        continue;
                    }

                    var senderName = comm.SenderName ?? "Unknown";
                    // Check if message sender is an auditor by looking up in the auditor IDs list
                    var messageSenderIsAuditor = comm.SenderId.HasValue && auditorIds.Contains(comm.SenderId.Value);
                    var hasAttachments = comm.Files != null && comm.Files.Any();

                    // Get recipient information
                    string recipientName = comm.ReceiverName;
                    string recipientDepartment = null;

                    if (comm.ReceiverId.HasValue)
                    {
                        try
                        {
                            var receiver = await UserManager.GetUserByIdAsync(comm.ReceiverId.Value);
                            if (receiver != null)
                            {
                                var receiverOrgUnits = await UserManager.GetOrganizationUnitsAsync(receiver);
                                if (receiverOrgUnits != null && receiverOrgUnits.Any())
                                {
                                    recipientDepartment = receiverOrgUnits.First().DisplayName;
                                }
                            }
                        }
                        catch
                        {
                            // Silently handle if receiver not found
                        }
                    }

                    // Calculate permissions based on roles and message context
                    var canResolve = currentUserIsAuditor && !messageSenderIsAuditor && isInDiscussion && hasAttachments;
                    var canReply = (currentUserIsAuditor || currentUserIsAuditee) && isInDiscussion;
                    var canUploadEvidence = currentUserIsAuditee && isInDiscussion;
                    var canApproveEvidence = currentUserIsAuditor && !messageSenderIsAuditor && isInDiscussion && hasAttachments;
                    var canRejectEvidence = currentUserIsAuditor && !messageSenderIsAuditor && isInDiscussion && hasAttachments;
                    // Sender can delete their own message (soft delete)
                    var canDelete = AbpSession.UserId.HasValue && comm.SenderId.HasValue && comm.SenderId.Value == AbpSession.UserId.Value;

                    detail.Messages.Add(new ConversationMessageDto
                    {
                        MessageId = comm.Id ?? comm.ChatGuid,
                        ChatGuid = comm.ChatGuid,
                        SenderName = senderName,
                        SenderRole = messageSenderIsAuditor ? "Auditor" : "Auditee",
                        MessageClass = messageSenderIsAuditor ? "auditor-message" : "auditee-message",
                        SenderClass = messageSenderIsAuditor ? "auditor-sender" : "auditee-sender",
                        Message = comm.Message ?? "",
                        SentDate = comm.SentDate,
                        TimeAgo = FormatTimeAgo(comm.SentDate),
                        Attachments = comm.Files != null ? comm.Files.Select(f => new AttachmentDto
                        {
                            FileGuid = f.FileGuid,
                            FileName = f.FileName,
                            FilePath = f.FilePath,
                            FileIcon = GetFileIcon(f.FileName)
                        }).ToList() : new List<AttachmentDto>(),
                        // Recipient information
                        RecipientName = recipientName,
                        RecipientDepartment = recipientDepartment,
                        // Permission flags
                        CanResolve = canResolve,
                        CanReply = canReply,
                        CanUploadEvidence = canUploadEvidence,
                        CanApproveEvidence = canApproveEvidence,
                        CanRejectEvidence = canRejectEvidence,
                        CanDelete = canDelete,
                        // Sender identification
                        SenderId = comm.SenderId
                    });
                }
            }

            return detail;
        }

        // ============================================
        // ✅ STRONGLY-TYPED OVERLOADS FOR MATRIX
        // ============================================

        private List<MatrixRowDto> BuildClauseMatrixRows(List<MastersDto> masters)
        {
            var rows = new List<MatrixRowDto>();

            foreach (var clause in masters)
            {
                if (clause.Clauses != null)
                {
                    foreach (var subClause in clause.Clauses)
                    {
                        if (subClause.Questions != null)
                        {
                            foreach (var question in subClause.Questions)
                            {
                                if (question.IsClauseSelected == true)
                                {
                                    // Count evidence files from communications (where auditees attach files)
                                    var communicationFileCount = question.Communications?
                                        .Where(c => !c.IsDeleted)
                                        .Sum(c => (c.Files?.Count ?? 0) + (c.Attachments?.Count ?? 0)) ?? 0;
                                    // Also include question-level files (if any)
                                    var questionFileCount = question.Files?.Count ?? 0;
                                    var totalEvidenceCount = communicationFileCount + questionFileCount;

                                    rows.Add(new MatrixRowDto
                                    {
                                        Department = clause.MasterName ?? "N/A",
                                        Process = subClause.ClauseName ?? "N/A",
                                        QuestionGuid = question.QuestionGuid,
                                        QuestionText = TruncateText(question.Question ?? "", 80),
                                        Status = GetQuestionStatusText(question),
                                        StatusBadge = GetStatusBadge(GetQuestionStatus(question)),
                                        AskedDate = question.Communications != null && question.Communications.Any()
                                            ? question.Communications.First().CreatedDate.ToString("MMM dd") : "",
                                        LastResponseDate = question.Communications != null && question.Communications.Any()
                                            ? question.Communications.Last().CreatedDate.ToString("MMM dd") : "",
                                        EvidenceProvided = totalEvidenceCount > 0,
                                        EvidenceCount = totalEvidenceCount,
                                        IsResolved = question.CurrentStatus == "Compliant" || question.CurrentStatus == "NonCompliant"
                                    });
                                }
                            }
                        }
                    }
                }
            }

            return rows;
        }

        private List<MatrixRowDto> BuildProcessMatrixRows(List<DepartmentDto> departments)
        {
            var rows = new List<MatrixRowDto>();

            foreach (var dept in departments)
            {
                if (dept.Processes != null)
                {
                    foreach (var process in dept.Processes)
                    {
                        if (process.Questions != null)
                        {
                            foreach (var question in process.Questions)
                            {
                                // Count evidence files from communications (where auditees attach files)
                                var communicationFileCount = question.Communications?
                                    .Where(c => !c.IsDeleted)
                                    .Sum(c => (c.Files?.Count ?? 0) + (c.Attachments?.Count ?? 0)) ?? 0;
                                // Also include question-level files (if any)
                                var questionFileCount = question.Files?.Count ?? 0;
                                var totalEvidenceCount = communicationFileCount + questionFileCount;

                                rows.Add(new MatrixRowDto
                                {
                                    Department = dept.DepartmentName ?? "N/A",
                                    Process = process.ProcessName ?? "N/A",
                                    QuestionGuid = question.QuestionGuid,
                                    QuestionText = TruncateText(question.Question ?? "", 80),
                                    Status = GetQuestionStatusText(question),
                                    StatusBadge = GetStatusBadge(GetQuestionStatus(question)),
                                    AskedDate = question.Communications != null && question.Communications.Any()
                                        ? question.Communications.First().CreatedDate.ToString("MMM dd") : "",
                                    LastResponseDate = question.Communications != null && question.Communications.Any()
                                        ? question.Communications.Last().CreatedDate.ToString("MMM dd") : "",
                                    EvidenceProvided = totalEvidenceCount > 0,
                                    EvidenceCount = totalEvidenceCount,
                                    IsResolved = question.CurrentStatus == "Compliant" || question.CurrentStatus == "NonCompliant"
                                });
                            }
                        }
                    }
                }
            }

            return rows;
        }

        // ============================================
        // ✅ STRONGLY-TYPED OVERLOADS FOR KANBAN
        // ============================================

        private void PopulateClauseKanbanCards(List<MastersDto> masters, List<KanbanColumnDto> columns)
        {
            int questionCounter = 0;

            foreach (var clause in masters)
            {
                if (clause.Clauses != null)
                {
                    foreach (var subClause in clause.Clauses)
                    {
                        if (subClause.Questions != null)
                        {
                            foreach (var question in subClause.Questions)
                            {
                                if (question.IsClauseSelected == true)
                                {
                                    questionCounter++;
                                    var status = GetQuestionStatus(question);
                                    var targetColumn = GetKanbanColumnByStatus(status, columns);

                                    if (targetColumn != null)
                                    {
                                        targetColumn.Cards.Add(new KanbanCardDto
                                        {
                                            QuestionGuid = question.QuestionGuid,
                                            QuestionId = $"Q{questionCounter}",
                                            QuestionText = TruncateText(question.Question ?? "", 100),
                                            Department = clause.MasterName ?? "N/A",
                                            Process = subClause.ClauseName ?? "N/A",
                                            Participants = new List<UserAvatarDto>()
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void PopulateProcessKanbanCards(List<DepartmentDto> departments, List<KanbanColumnDto> columns)
        {
            int questionCounter = 0;

            foreach (var dept in departments)
            {
                if (dept.Processes != null)
                {
                    foreach (var process in dept.Processes)
                    {
                        if (process.Questions != null)
                        {
                            foreach (var question in process.Questions)
                            {
                                questionCounter++;
                                var status = GetQuestionStatus(question);
                                var targetColumn = GetKanbanColumnByStatus(status, columns);

                                if (targetColumn != null)
                                {
                                    targetColumn.Cards.Add(new KanbanCardDto
                                    {
                                        QuestionGuid = question.QuestionGuid,
                                        QuestionId = $"Q{questionCounter}",
                                        QuestionText = TruncateText(question.Question ?? "", 100),
                                        Department = dept.DepartmentName ?? "N/A",
                                        Process = process.ProcessName ?? "N/A",
                                        Participants = new List<UserAvatarDto>()
                                    });
                                }
                            }
                        }
                    }
                }
            }
        }

        // ============================================
        // ✅ STRONGLY-TYPED OVERLOADS FOR COUNTING
        // ============================================

        private int CountTotalQuestions(List<MastersDto> masters)
        {
            return GetAllQuestions(masters).Count;
        }

        private int CountTotalQuestions(List<DepartmentDto> departments)
        {
            return GetAllQuestions(departments).Count;
        }

        private int CountTotalConversations(List<MastersDto> masters)
        {
            var allQuestions = GetAllQuestions(masters);
            return allQuestions.Sum(q => q.Communications?.Count ?? 0);
        }

        private int CountTotalConversations(List<DepartmentDto> departments)
        {
            var allQuestions = GetAllQuestions(departments);
            return allQuestions.Sum(q => q.Communications?.Count ?? 0);
        }

        // ============================================
        // ✅ STRONGLY-TYPED OVERLOADS FOR FINDING
        // ============================================

        private QuesDto FindQuestionByGuid(List<MastersDto> masters, string guid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses != null)
                {
                    foreach (var clause in master.Clauses)
                    {
                        if (clause.Questions != null)
                        {
                            var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == guid);
                            if (question != null) return question;
                        }
                    }
                }
            }
            return null;
        }

        private QuesDto FindQuestionByGuid(List<DepartmentDto> departments, string guid)
        {
            foreach (var dept in departments)
            {
                if (dept.Processes != null)
                {
                    foreach (var process in dept.Processes)
                    {
                        if (process.Questions != null)
                        {
                            var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == guid);
                            if (question != null) return question;
                        }
                    }
                }
            }
            return null;
        }

        #endregion

        #region Common Helper Methods

        private string GetQuestionStatus(QuesDto question)
        {
            if (question == null) return "NotStarted";

            // Check CurrentStatus property first
            if (!string.IsNullOrEmpty(question.CurrentStatus))
            {
                return question.CurrentStatus;
            }

            // Infer from FindingId if CurrentStatus not set
            if (!question.FindingId.HasValue) return "NotStarted";

            switch (question.FindingId.Value)
            {
                case 1: return "Compliant";
                case 2: return "NonCompliant";
                case 3: return "NotAudited";
                case 4: return "NotApplicable";
                default: return "NotStarted";
            }
        }

        private string GetQuestionStatusFromDynamic(dynamic question)
        {
            if (question == null) return "NotStarted";

            // Check if question has active communications - indicates "In Discussion"
            bool hasCommunications = false;
            bool hasUnresolvedCommunications = false;

            try
            {
                if (question.communications != null)
                {
                    var comms = ((IEnumerable<dynamic>)question.communications).ToList();
                    hasCommunications = comms.Any();

                    // Check if any communications are unresolved (no final decision)
                    hasUnresolvedCommunications = comms.Any(c =>
                        c.finalDecision == null ||
                        string.IsNullOrEmpty(c.finalDecision.ToString()));
                }
            }
            catch
            {
                // If unable to parse communications, continue with normal status logic
            }

            // If has unresolved communications, it's "In Discussion"
            if (hasUnresolvedCommunications)
            {
                return "InDiscussion";
            }

            // Check CurrentStatus property
            if (question.CurrentStatus != null && !string.IsNullOrEmpty(question.CurrentStatus.ToString()))
            {
                return question.CurrentStatus.ToString();
            }

            // Infer from FindingId if CurrentStatus not set
            if (question.FindingId == null) return "NotStarted";

            int findingId = Convert.ToInt32(question.FindingId);
            switch (findingId)
            {
                case 1: return "Compliant";
                case 2: return "NonCompliant";
                case 3: return "NotAudited";
                case 4: return "NotApplicable";
                default: return "NotStarted";
            }
        }

        private string GetQuestionStatusText(QuesDto question)
        {
            var status = GetQuestionStatus(question);
            switch (status?.ToLower())
            {
                case "compliant": return "Compliant";
                case "noncompliant": return "Non-Compliant";
                case "indiscussion": return "In Discussion";
                case "awaitingresponse": return "Pending";
                case "notstarted": return "Not Started";
                default: return "Pending";
            }
        }

        private string GetStatusClass(string status)
        {
            switch (status?.ToLower())
            {
                case "compliant": return "status-compliant";
                case "noncompliant": return "status-noncompliant";
                case "indiscussion":
                case "awaitingresponse":
                case "pending": return "status-pending";
                case "notstarted": return "status-notstarted";
                default: return "status-pending";
            }
        }

        private string GetStatusBadge(string status)
        {
            switch (status?.ToLower())
            {
                case "compliant": return "badge-compliant";
                case "noncompliant": return "badge-noncompliant";
                case "indiscussion":
                case "awaitingresponse":
                case "pending": return "badge-pending";
                default: return "badge-pending";
            }
        }

        /// <summary>
        /// Helper method to check if a status is considered "pending" (awaiting action)
        /// Used for consistent pending count calculations across clause-based and process-based checklists
        /// </summary>
        private bool IsPendingStatus(string status)
        {
            if (string.IsNullOrEmpty(status)) return false;

            var lowerStatus = status.ToLower();
            return lowerStatus == "indiscussion" ||
                   lowerStatus == "in discussion" ||
                   lowerStatus == "awaitingresponse" ||
                   lowerStatus == "awaiting response" ||
                   lowerStatus == "pending" ||
                   lowerStatus == "notstarted" ||
                   lowerStatus == "not started";
        }

        private QuesDto FindQuestionByGuid(dynamic checklistData, string guid)
        {
            // Search in all questions
            List<QuesDto>allQuestions = GetAllQuestions(checklistData, 0);

            // Find question by GUID (check both QuestionGuid and QId properties)
            return allQuestions.FirstOrDefault(q =>
                q.QuestionGuid == guid ||
                q.QId.ToString() == guid
            );
        }

        /// <summary>
        /// Get all questions from clause-based checklist (MastersDto structure)
        /// </summary>
        private List<QuesDto> GetAllQuestions(List<MastersDto> checklistData)
        {
            var questions = new List<QuesDto>();

            if (checklistData == null) return questions;

            foreach (var master in checklistData)
            {
                if (master.Clauses == null) continue;

                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;

                    foreach (var question in clause.Questions)
                    {
                        // Only include questions that are selected for audit
                        if (question.IsClauseSelected == true)
                        {
                            questions.Add(question);
                        }
                    }
                }
            }

            return questions;
        }

        /// <summary>
        /// Get all questions from process-based checklist (DepartmentDto structure)
        /// </summary>
        private List<QuesDto> GetAllQuestions(List<DepartmentDto> checklistData)
        {
            var questions = new List<QuesDto>();

            if (checklistData == null) return questions;

            foreach (var dept in checklistData)
            {
                if (dept.Processes == null) continue;

                foreach (var process in dept.Processes)
                {
                    if (process.Questions == null) continue;

                    foreach (var question in process.Questions)
                    {
                        questions.Add(question);
                    }
                }
            }

            return questions;
        }

        /// <summary>
        /// Get all questions from OrganizationPDto structure (alternative process-based)
        /// </summary>
        private List<QuesDto> GetAllQuestions(List<OrganizationPDto> checklistData)
        {
            var questions = new List<QuesDto>();

            if (checklistData == null) return questions;

            foreach (var org in checklistData)
            {
                if (org.SubClause == null) continue;

                foreach (var clause in org.SubClause)
                {
                    if (clause.Questions == null) continue;

                    foreach (var question in clause.Questions)
                    {
                        questions.Add(question);
                    }
                }
            }

            return questions;
        }

        /// <summary>
        /// Legacy method for backward compatibility - attempts to deserialize and call appropriate typed method
        /// </summary>
        private List<QuesDto> GetAllQuestions(dynamic checklistData, int checklistType)
        {
            try
            {
                // Try to detect structure and convert to proper type
                string jsonData = JsonConvert.SerializeObject(checklistData);

                if (checklistType == 1) // Clause-based
                {
                    var masters = JsonConvert.DeserializeObject<List<MastersDto>>(jsonData);
                    if (masters != null) return GetAllQuestions(masters);
                }
                else if (checklistType == 2) // Process-based
                {
                    // Try DepartmentDto first
                    var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(jsonData);
                    if (departments != null && departments.Any()) return GetAllQuestions(departments);

                    // Try OrganizationPDto as fallback
                    var organizations = JsonConvert.DeserializeObject<List<OrganizationPDto>>(jsonData);
                    if (organizations != null && organizations.Any()) return GetAllQuestions(organizations);
                }
            }
            catch
            {
                // Return empty list if structure doesn't match
            }

            return new List<QuesDto>();
        }

        private List<QuesDto> GetQuestionsFromClause(MastersDto master)
        {
            var questions = new List<QuesDto>();
            if (master?.Clauses == null) return questions;

            foreach (var clause in master.Clauses)
            {
                if (clause?.Questions == null) continue;

                foreach (var question in clause.Questions)
                {
                    if (question.IsClauseSelected == true)
                    {
                        questions.Add(question);
                    }
                }
            }
            return questions;
        }

        private List<QuesDto> GetQuestionsFromDepartment(DepartmentDto dept)
        {
            var questions = new List<QuesDto>();
            if (dept?.Processes == null) return questions;

            foreach (var process in dept.Processes)
            {
                if (process?.Questions == null) continue;

                foreach (var question in process.Questions)
                {
                    questions.Add(question);
                }
            }
            return questions;
        }

        private int CountTotalQuestions(dynamic checklistData, int checklistType)
        {
            return GetAllQuestions(checklistData, checklistType).Count;
        }

        private int CountTotalConversations(dynamic checklistData)
        {
            List<QuesDto> allQuestions = GetAllQuestions(checklistData, 0);

            // Sum all communications across all questions
            return allQuestions.Sum(q => q.Communications?.Count ?? 0);
        }

        private string TruncateText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength) + "...";
        }

        private string FormatTimeAgo(DateTime date)
        {
            // Use Clock.Now (UTC) to match the saved dates which use Clock.Now
            var now = Clock.Now;
            var diff = now - date;

            if (diff.TotalMinutes < 1)
                return "Just now";
            if (diff.TotalMinutes < 60)
                return $"{(int)diff.TotalMinutes} minutes ago";
            if (diff.TotalHours < 24)
                return $"{(int)diff.TotalHours} hours ago";
            if (diff.TotalDays < 2)
                return "Yesterday, " + date.ToString("h:mm tt");
            if (diff.TotalDays < 7)
                return date.ToString("dddd, h:mm tt"); // Day name like "Monday, 3:45 PM"

            return date.ToString("MMM dd, yyyy h:mm tt");
        }

        private string GetFileIcon(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "fa-file";

            var ext = System.IO.Path.GetExtension(fileName).ToLower();
            switch (ext)
            {
                case ".pdf": return "fa-file-pdf";
                case ".doc":
                case ".docx": return "fa-file-word";
                case ".xls":
                case ".xlsx": return "fa-file-excel";
                case ".jpg":
                case ".jpeg":
                case ".png":
                case ".gif": return "fa-file-image";
                default: return "fa-file";
            }
        }

        #endregion

        #region Process Risk Indicators

        /// <summary>
        /// Get risk counts for process activities (for showing risk icons on tabs)
        /// </summary>
        public async Task<List<ProcessRiskCountDto>> GetProcessRiskCounts(List<string> activityNames)
        {
            if (activityNames == null || !activityNames.Any())
            {
                return new List<ProcessRiskCountDto>();
            }

            var riskCounts = await _riskActivityRepository.GetAll()
                .Where(ra => activityNames.Contains(ra.Activity))
                .Include(ra => ra.RiskHazards)
                .Select(ra => new ProcessRiskCountDto
                {
                    ActivityId = ra.Id,
                    ActivityName = ra.Activity,
                    RiskCount = ra.RiskHazards.Count
                })
                .Where(dto => dto.RiskCount > 0) // Only return activities with risks
                .ToListAsync();

            return riskCounts;
        }

        /// <summary>
        /// Get detailed risks for a specific activity (for modal display)
        /// </summary>
        public async Task<List<ProcessRiskDetailDto>> GetRisksByActivity(GetRisksByActivityInput input)
        {
            var risks = await _riskHazardRepository.GetAll()
                .Where(rh => rh.RiskActivityId == input.ActivityId)
                .Select(rh => new ProcessRiskDetailDto
                {
                    RiskHazardId = rh.Id,
                    RiskTitle = rh.Code ?? "N/A",
                    RiskDescription = rh.Description,
                    RiskLevel = rh.CurrentRiskRatingName,
                    RiskLevelId = rh.CurrentRiskMatrixToolId,
                    RiskStatus = rh.Progress.HasValue ? (rh.Progress.Value == 100 ? "Closed" : "Open") : "Open",
                    Mitigation = rh.ExistingControls,
                  //  Owner = rh.CreatorUser != null ? rh.CreatorUser.FullName : "N/A",
                    Likelihood = rh.CurrentRiskLikelihoodPercentage,
                    Impact = rh.CurrentRiskConsequenceMaxPercentage,
                    RiskScore = rh.CurrentMatrixScore
                })
                .ToListAsync();

            return risks;
        }
        public async Task<ChecklistDataForCommunicationDto> GetChecklistDataForCommunication(int checklistId)
        {
            var checklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);

            return new ChecklistDataForCommunicationDto
            {
                Id = checklist.Id,
                JsonData = checklist.JsonData,
                Type = checklist.Type
            };
        }

        #endregion

        #region Communication Methods for In-Page Chat Interface

        /// <summary>
        /// Add a new communication/reply to a question with optional file attachments
        /// </summary>
        public async Task<CommunicationDto> AddCommunication(AddCommunicationInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            var chatGuid = Guid.NewGuid().ToString();
            var currentUser = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
            var senderName = currentUser.FullName;

            // Create communication object
            var communication = new CommunicationDto
            {
                Id = Guid.NewGuid().ToString(),
                ChatGuid = chatGuid,
                SenderId = AbpSession.UserId.Value,
                SenderName = senderName,
                ReceiverId = input.ReceiverId,
                Message = input.Message,
                SentDate = Clock.Now,
                CreatedDate = Clock.Now,
                IsEdited = false,
                Files = new List<CommunicationFileDto>()
            };

            // Handle file uploads if any - Upload to Azure Blob Storage
            if (input.Files != null && input.Files.Count > 0)
            {
                var container = await _blobMethods.SetUpContainer();

                // Get the AuditPlanId for centralized folder structure
                var auditPlanId = planChecklist.InternalAuditPlanId;

                foreach (var file in input.Files)
                {
                    if (file.Length > 0)
                    {
                        using (var ms = new MemoryStream())
                        {
                            var fileName = file.FileName;
                            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                            var fileExtension = Path.GetExtension(fileName);
                            var fileGuid = Guid.NewGuid().ToString();

                            // Add timestamp to filename to ensure uniqueness
                            var newFileName = fileNameWithoutExtension + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + fileExtension;

                            // Build blob path: AuditPlan/{planId}/Communications/{questionGuid}/{chatGuid}/{newFileName}
                            var blobPath = $"AuditPlan/{auditPlanId}/Communications/{input.QuestionGuid}/{chatGuid}/{newFileName}";

                            // Copy file to memory stream
                            await file.CopyToAsync(ms);
                            ms.Position = 0;

                            // Upload to Azure Blob Storage
                            var blob = container.GetBlockBlobReference(blobPath);
                            await blob.UploadFromStreamAsync(ms);

                            communication.Files.Add(new CommunicationFileDto
                            {
                                FileGuid = fileGuid,
                                FileName = fileName,
                                FilePath = blobPath, // Store blob path for retrieval
                                FileExtension = fileExtension,
                                FileSize = (int)file.Length,
                                UploadedDate = Clock.Now,
                                UploadedBy = AbpSession.UserId.Value,
                                UploadedByName = senderName,
                                ApprovalStatus = "Pending" // Initial status
                            });
                        }
                    }
                }
            }

            // Add to JSON storage based on checklist type
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                AddCommunicationToClauseStructure(masters, input.QuestionGuid, communication);
                planChecklist.JsonData = JsonConvert.SerializeObject(masters);
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                AddCommunicationToProcessStructure(processes, input.QuestionGuid, communication);
                planChecklist.JsonData = JsonConvert.SerializeObject(processes);
            }

            await _internalAuditPlanChecklistRepository.UpdateAsync(planChecklist);

            // Broadcast via SignalR for real-time updates
            await BroadcastAuditCommunication(input.InternalAuditPlanChecklistId, input.QuestionGuid, communication, planChecklist);

            return communication;
        }

        /// <summary>
        /// Broadcast audit communication via SignalR to relevant users
        /// If ReceiverId is set, sends only to that user (targeted message)
        /// Otherwise broadcasts to all auditors and auditees
        /// </summary>
        private async Task BroadcastAuditCommunication(int checklistId, string questionGuid, CommunicationDto communication, InternalAuditPlanChecklist planChecklist)
        {
            try
            {
                // Get the audit plan to find auditors and auditees
                var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(p => p.InternalAuditScheduleId == planChecklist.InternalAuditScheduleId);
                if (plan == null) return;

                // Collect all user IDs who should receive the notification
                var recipientUserIds = new List<long>();

                // Get all auditors for this plan (needed for sender role determination)
                var auditors = await _internalAuditPlanAuditorRepository.GetAllListAsync(a => a.InternalAuditPlanId == plan.Id);

                // Check if this is a targeted message (has a specific receiver)
                if (communication.ReceiverId.HasValue && communication.ReceiverId.Value > 0)
                {
                    // Targeted message - only send to the mentioned user
                    recipientUserIds.Add(communication.ReceiverId.Value);
                }
                else
                {
                    // Broadcast message - send to all auditors and auditees
                    recipientUserIds.AddRange(auditors.Select(a => a.AuditorId));

                    // Get auditees (users) from schedule departments via OrganizationUnit
                    // Join: InternalAuditScheduleDepartments -> OrganizationUnit -> UserOrganizationUnit -> User
                    var auditeeUserIds = await (from scheduleDept in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                join orgUnit in _organizationUnitRepository.GetAll()
                                                    on scheduleDept.OrganizationUnitId equals orgUnit.Id
                                                join userOrgUnit in _userRepository.GetAll()
                                                    on orgUnit.Id equals userOrgUnit.OrganizationUnitId
                                                where scheduleDept.InternalAuditScheduleId == planChecklist.InternalAuditScheduleId
                                                select userOrgUnit.Id)
                                                .Distinct()
                                                .ToListAsync();

                    recipientUserIds.AddRange(auditeeUserIds);
                }

                // Remove duplicates and the sender (they don't need to receive their own message)
                recipientUserIds = recipientUserIds.Distinct().Where(id => id != AbpSession.UserId.Value).ToList();

                if (!recipientUserIds.Any()) return;

                // Determine sender role
                var senderRole = auditors.Any(a => a.AuditorId == AbpSession.UserId.Value) ? "Auditor" : "Auditee";
                var hasAttachments = communication.Files != null && communication.Files.Any();
                var senderIsAuditee = senderRole == "Auditee";

                // Build SignalR message
                // CanApproveEvidence/CanRejectEvidence are set if sender is Auditee and has attachments
                // The frontend will further check if the recipient is an Auditor
                var signalRMessage = new AuditCommunicationMessageDto
                {
                    InternalAuditPlanChecklistId = checklistId,
                    QuestionGuid = questionGuid,
                    ChatGuid = communication.ChatGuid,
                    Message = communication.Message,
                    SenderId = AbpSession.UserId.Value,
                    SenderName = communication.SenderName,
                    SenderRole = senderRole,
                    TimeAgo = FormatTimeAgo(communication.SentDate),
                    SentDate = communication.SentDate,
                    Attachments = communication.Files?.Select(f => new AuditCommunicationAttachmentDto
                    {
                        FileGuid = f.FileGuid,
                        FileName = f.FileName,
                        FilePath = f.FilePath,
                        FileIcon = GetFileIcon(f.FileExtension)
                    }).ToList() ?? new List<AuditCommunicationAttachmentDto>(),
                    HasAttachments = hasAttachments,
                    // Only allow approve/reject if sender is Auditee and has attachments
                    // Frontend will additionally check if recipient is an Auditor
                    CanApproveEvidence = senderIsAuditee && hasAttachments,
                    CanRejectEvidence = senderIsAuditee && hasAttachments
                };

                // Get online clients for recipients
                var onlineClients = new List<IOnlineClient>();
                foreach (var userId in recipientUserIds)
                {
                    var userIdentifier = new UserIdentifier(AbpSession.TenantId, userId);
                    var clients = _onlineClientManager.GetAllByUserId(userIdentifier);
                    onlineClients.AddRange(clients);
                }

                if (onlineClients.Any())
                {
                    await _chatCommunicator.SendAuditCommunication(onlineClients, signalRMessage);
                }
            }
            catch (Exception ex)
            {
                // Log but don't fail the main operation
                Logger.Error("Failed to broadcast audit communication via SignalR", ex);
            }
        }

        /// <summary>
        /// Get download URL for a communication file from Azure Blob Storage
        /// Returns a SAS URL with 60-minute expiry for secure access
        /// </summary>
        public async Task<CommunicationFileDownloadOutput> GetCommunicationFileUrl(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new UserFriendlyException("File path is required");
            }

            try
            {
                // Extract blob path from full Azure URL if necessary
                // Full URL format: https://{account}.blob.core.windows.net/{container}/{blobPath}
                var blobPath = ExtractBlobPathFromUrl(filePath);

                var container = await _blobMethods.SetUpContainer();

                // Get SAS URL with 60-minute expiry for secure access
                var sasUrl = await _blobMethods.GetSharedAccessUri(blobPath, container);

                return new CommunicationFileDownloadOutput
                {
                    Url = sasUrl,
                    FileName = Path.GetFileName(blobPath)
                };
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to get communication file URL for path: {filePath}", ex);
                throw new UserFriendlyException("Failed to get file URL. The file may not exist.");
            }
        }

        /// <summary>
        /// Download a communication file from Azure Blob Storage
        /// Returns file content as byte array with content type
        /// </summary>
        public async Task<CommunicationFileContentOutput> DownloadCommunicationFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new UserFriendlyException("File path is required");
            }

            try
            {
                // Extract blob path from full Azure URL if necessary
                // Full URL format: https://{account}.blob.core.windows.net/{container}/{blobPath}
                var blobPath = ExtractBlobPathFromUrl(filePath);

                var container = await _blobMethods.SetUpContainer();
                var blob = container.GetBlockBlobReference(blobPath);

                if (!await blob.ExistsAsync())
                {
                    throw new UserFriendlyException("File not found");
                }

                await blob.FetchAttributesAsync();

                using (var ms = new MemoryStream())
                {
                    await blob.DownloadToStreamAsync(ms);

                    return new CommunicationFileContentOutput
                    {
                        FileContent = ms.ToArray(),
                        FileName = Path.GetFileName(filePath),
                        ContentType = blob.Properties.ContentType ?? GetContentType(filePath)
                    };
                }
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to download communication file: {filePath}", ex);
                throw new UserFriendlyException("Failed to download file");
            }
        }

        /// <summary>
        /// Get content type based on file extension
        /// </summary>
        private string GetContentType(string fileName)
        {
            var ext = Path.GetExtension(fileName)?.ToLower();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };
        }

        /// <summary>
        /// Extract blob path from a full Azure blob URL or return the path as-is if it's already a relative path
        /// Full URL format: https://{account}.blob.core.windows.net/{container}/{blobPath}
        /// </summary>
        private string ExtractBlobPathFromUrl(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return filePath;
            }

            // Check if it's a full Azure blob URL
            if (filePath.Contains("blob.core.windows.net"))
            {
                try
                {
                    var uri = new Uri(filePath);
                    // Path format: /{container}/{blobPath}
                    // We need to skip the container name (first segment after /)
                    var segments = uri.AbsolutePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                    if (segments.Length > 1)
                    {
                        // Skip container name (first segment), join the rest as blob path
                        return string.Join("/", segments.Skip(1));
                    }
                }
                catch (UriFormatException)
                {
                    // If URL parsing fails, try string-based extraction as fallback
                    var blobNetIndex = filePath.IndexOf("blob.core.windows.net/");
                    if (blobNetIndex >= 0)
                    {
                        var afterHost = filePath.Substring(blobNetIndex + "blob.core.windows.net/".Length);
                        // Skip container name (everything before first /)
                        var firstSlash = afterHost.IndexOf('/');
                        if (firstSlash >= 0)
                        {
                            return afterHost.Substring(firstSlash + 1);
                        }
                    }
                }
            }

            // Return as-is if it's already a relative path
            return filePath;
        }

        /// <summary>
        /// Get list of users that can be @mentioned in audit communications
        /// </summary>
        private async Task<List<MentionUserDto>> GetMentionableUsers(int auditPlanId, int? scheduleId)
        {
            var users = new List<MentionUserDto>();

            try
            {
                // Fallback: If scheduleId is null, get it from the InternalAuditPlan
                if (!scheduleId.HasValue)
                {
                    var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(p => p.Id == auditPlanId);
                    if (plan != null)
                    {
                        scheduleId = plan.InternalAuditScheduleId;
                    }
                }

                // Get all auditors for this plan
                var auditors = await _internalAuditPlanAuditorRepository.GetAllListAsync(a => a.InternalAuditPlanId == auditPlanId);
                foreach (var auditor in auditors.Select(a => a.AuditorId))
                {
                    var user = await _userRepository.FirstOrDefaultAsync(auditor);
                    if (user != null && !users.Any(u => u.UserId == user.Id))
                    {
                        users.Add(new MentionUserDto
                        {
                            UserId = user.Id,
                            FullName = user.FullName,
                            Role = "Auditor",
                            Department = "",
                            ProfilePictureUrl = ""
                        });
                    }
                }

                // Get auditees from schedule departments
                if (scheduleId.HasValue)
                {
                    var scheduleDepartments = await _internalAuditScheduleDepartmentsRepository.GetAllListAsync(sd => sd.InternalAuditScheduleId == scheduleId.Value);

                    // Collect organization unit ids referenced by the schedule
                    var orgUnitIds = scheduleDepartments
                        .Select(sd => sd.OrganizationUnitId)
                        .Distinct()
                        .ToList();

                    if (orgUnitIds.Any())
                    {
                        // Find all users assigned to those organization units via UserOrganizationUnit join table
                        var userIds = await _userRepository.GetAll()
                            .Where(uou => orgUnitIds.Contains((long)uou.OrganizationUnitId))
                            .Select(uou => uou.Id)
                            .Distinct()
                            .ToListAsync();

                        foreach (var userId in userIds)
                        {
                            var user = await _userRepository.FirstOrDefaultAsync(userId);
                            if (user == null || users.Any(u => u.UserId == user.Id))
                                continue;

                            //// find one organization unit for display (prefer one that is part of the schedule)
                            //var userOrgUnitId = await _userOrganizationUnitRepository.GetAll()
                            //    .Where(uou => uou.UserId == user.Id && orgUnitIds.Contains(uou.OrganizationUnitId))
                            //    .Select(uou => uou.OrganizationUnitId)
                            //    .FirstOrDefaultAsync();

                            var orgUnit = await _organizationUnitRepository.FirstOrDefaultAsync((long)user.OrganizationUnitId);
                            //    ? 
                            //    : null;

                            users.Add(new MentionUserDto
                            {
                                UserId = user.Id,
                                FullName = user.FullName,
                                Role = "Auditee",
                                Department = orgUnit?.DisplayName ?? "",
                                ProfilePictureUrl = ""
                            });
                        }
                    }
                }            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load mentionable users", ex);
            }

            return users.OrderBy(u => u.FullName).ToList();
        }

        /// <summary>
        /// Get file icon class based on file extension
        /// </summary>
        //private string GetFileIcon(string extension)
        //{
        //    if (string.IsNullOrEmpty(extension)) return "fa-file";

        //    extension = extension.ToLower().TrimStart('.');
        //    return extension switch
        //    {
        //        "pdf" => "fa-file-pdf",
        //        "doc" or "docx" => "fa-file-word",
        //        "xls" or "xlsx" => "fa-file-excel",
        //        "ppt" or "pptx" => "fa-file-powerpoint",
        //        "jpg" or "jpeg" or "png" or "gif" => "fa-file-image",
        //        "zip" or "rar" or "7z" => "fa-file-archive",
        //        _ => "fa-file"
        //    };
        //}

        /// <summary>
        /// Approve evidence submitted by auditee
        /// </summary>
        public async Task ApproveEvidence(ApproveCommunicationInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            bool updated = false;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = SetCommunicationApprovalInClauseStructure(masters, input.QuestionGuid, input.ChatGuid, true, false);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = SetCommunicationApprovalInProcessStructure(processes, input.QuestionGuid, input.ChatGuid, true, false);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Communication with GUID {input.ChatGuid} not found");
            }

            await _internalAuditPlanChecklistRepository.UpdateAsync(planChecklist);
        }

        /// <summary>
        /// Reject evidence submitted by auditee
        /// </summary>
        public async Task RejectEvidence(RejectCommunicationInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            bool updated = false;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = SetCommunicationApprovalInClauseStructure(masters, input.QuestionGuid, input.ChatGuid, false, true);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = SetCommunicationApprovalInProcessStructure(processes, input.QuestionGuid, input.ChatGuid, false, true);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Communication with GUID {input.ChatGuid} not found");
            }

            await _internalAuditPlanChecklistRepository.UpdateAsync(planChecklist);
        }

        /// <summary>
        /// Soft delete a communication message (only sender can delete their own message)
        /// </summary>
        public async Task DeleteCommunication(DeleteCommunicationInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            var currentUserId = AbpSession.UserId.Value;
            bool updated = false;

            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = SoftDeleteCommunicationInClauseStructure(masters, input.QuestionGuid, input.ChatGuid, currentUserId);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = SoftDeleteCommunicationInProcessStructure(processes, input.QuestionGuid, input.ChatGuid, currentUserId);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException("Communication not found or you are not authorized to delete this message");
            }

            await _internalAuditPlanChecklistRepository.UpdateAsync(planChecklist);

            // Broadcast delete via SignalR for real-time updates
            await BroadcastDeleteCommunication(input.InternalAuditPlanChecklistId, input.QuestionGuid, input.ChatGuid, planChecklist);
        }

        /// <summary>
        /// Broadcast communication deletion via SignalR to relevant users
        /// </summary>
        private async Task BroadcastDeleteCommunication(int checklistId, string questionGuid, string chatGuid, InternalAuditPlanChecklist planChecklist)
        {
            try
            {
                // Get the audit plan to find auditors and auditees
                var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(p => p.InternalAuditScheduleId == planChecklist.InternalAuditScheduleId);
                if (plan == null) return;

                // Collect all user IDs who should receive the notification
                var recipientUserIds = new List<long>();

                // Get all auditors for this plan
                var auditors = await _internalAuditPlanAuditorRepository.GetAllListAsync(a => a.InternalAuditPlanId == plan.Id);
                recipientUserIds.AddRange(auditors.Select(a => a.AuditorId));

                // Get auditees from schedule departments
                var auditeeUserIds = await (from scheduleDept in _internalAuditScheduleDepartmentsRepository.GetAll()
                                            join orgUnit in _organizationUnitRepository.GetAll()
                                                on scheduleDept.OrganizationUnitId equals orgUnit.Id
                                            join userOrgUnit in _userRepository.GetAll()
                                                on orgUnit.Id equals userOrgUnit.OrganizationUnitId
                                            where scheduleDept.InternalAuditScheduleId == planChecklist.InternalAuditScheduleId
                                            select userOrgUnit.Id)
                                            .Distinct()
                                            .ToListAsync();

                recipientUserIds.AddRange(auditeeUserIds);
                recipientUserIds = recipientUserIds.Distinct().ToList();

                // Get current user info
                var currentUser = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);

                // Build SignalR message for delete notification
                var signalRMessage = new AuditCommunicationMessageDto
                {
                    InternalAuditPlanChecklistId = checklistId,
                    QuestionGuid = questionGuid,
                    ChatGuid = chatGuid,
                    Message = "",
                    SenderId = AbpSession.UserId.Value,
                    SenderName = currentUser.FullName,
                    SenderRole = auditors.Any(a => a.AuditorId == AbpSession.UserId.Value) ? "Auditor" : "Auditee",
                    TimeAgo = "Just now",
                    SentDate = Clock.Now,
                    IsDeleted = true // This indicates it's a delete notification
                };

                // Get online clients for all recipients
                var onlineClients = _onlineClientManager.GetAllClients()
                    .Where(c => c.UserId.HasValue && recipientUserIds.Contains(c.UserId.Value))
                    .ToList();

                if (onlineClients.Any())
                {
                    await _chatCommunicator.SendAuditCommunication(onlineClients, signalRMessage);
                }
            }
            catch (Exception ex)
            {
                // Log but don't fail the main operation
                Logger.Error("Failed to broadcast delete communication via SignalR", ex);
            }
        }

        // Helper method to soft delete communication in clause-based structure
        private bool SoftDeleteCommunicationInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid, long currentUserId)
        {
            foreach (var master in masters)
            {
                foreach (var clause in master.Clauses ?? new List<ClausesDto>())
                {
                    foreach (var question in clause.Questions ?? new List<QuesDto>())
                    {
                        if (question.QuestionGuid == questionGuid && question.Communications != null)
                        {
                            var communication = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                            if (communication != null)
                            {
                                // Only allow sender to delete their own message
                                if (communication.SenderId != currentUserId)
                                {
                                    throw new UserFriendlyException("You can only delete your own messages");
                                }

                                communication.IsDeleted = true;
                                communication.DeletedDate = Clock.Now;
                                communication.DeletedBy = currentUserId;
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        // Helper method to soft delete communication in process-based structure
        private bool SoftDeleteCommunicationInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid, long currentUserId)
        {
            foreach (var dept in departments)
            {
                foreach (var process in dept.Processes ?? new List<ProcessDto>())
                {
                    foreach (var question in process.Questions ?? new List<QuesDto>())
                    {
                        if (question.QuestionGuid == questionGuid && question.Communications != null)
                        {
                            var communication = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                            if (communication != null)
                            {
                                // Only allow sender to delete their own message
                                if (communication.SenderId != currentUserId)
                                {
                                    throw new UserFriendlyException("You can only delete your own messages");
                                }

                                communication.IsDeleted = true;
                                communication.DeletedDate = Clock.Now;
                                communication.DeletedBy = currentUserId;
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        // Helper method to add communication to clause-based structure
        private void AddCommunicationToClauseStructure(List<MastersDto> masters, string questionGuid, CommunicationDto communication)
        {
            foreach (var master in masters)
            {
                foreach (var clause in master.Clauses ?? new List<ClausesDto>())
                {
                   
                        foreach (var question in clause.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid)
                            {
                                question.Communications = question.Communications ?? new List<CommunicationDto>();
                                question.Communications.Add(communication);
                                return;
                            }
                        }
                    
                }
            }
        }

        // Helper method to add communication to process-based structure
        private void AddCommunicationToProcessStructure(List<DepartmentDto> departments, string questionGuid, CommunicationDto communication)
        {
            foreach (var dept in departments)
            {
                foreach (var process in dept.Processes ?? new List<ProcessDto>())
                {
                   
                        foreach (var question in process.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid)
                            {
                                question.Communications = question.Communications ?? new List<CommunicationDto>();
                                question.Communications.Add(communication);
                                return;
                            }
                        }
                    
                }
            }
        }

        // Helper method to set approval/rejection status in clause-based structure
        private bool SetCommunicationApprovalInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid, bool isApproved, bool isRejected)
        {
            foreach (var master in masters)
            {
                
                    foreach (var subClause in master.Clauses ?? new List<ClausesDto>())
                    {
                        foreach (var question in subClause.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid && question.Communications != null)
                            {
                                var communication = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                                if (communication != null)
                                {
                                    communication.IsApproved = isApproved;
                                    communication.IsRejected = isRejected;
                                    communication.ApprovedDate = isApproved ? Clock.Now : (DateTime?)null;
                                    communication.RejectedDate = isRejected ? Clock.Now : (DateTime?)null;
                                    return true;
                                }
                            }
                        }
                    }
                
            }
            return false;
        }

        // Helper method to set approval/rejection status in process-based structure
        private bool SetCommunicationApprovalInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid, bool isApproved, bool isRejected)
        {
            foreach (var dept in departments)
            {
                foreach (var process in dept.Processes ?? new List<ProcessDto>())
                {
                   
                        foreach (var question in process.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid && question.Communications != null)
                            {
                                var communication = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                                if (communication != null)
                                {
                                    communication.IsApproved = isApproved;
                                    communication.IsRejected = isRejected;
                                    communication.ApprovedDate = isApproved ? Clock.Now : (DateTime?)null;
                                    communication.RejectedDate = isRejected ? Clock.Now : (DateTime?)null;
                                    return true;
                                }
                            }
                        }
                    
                }
            }
            return false;
        }

        #endregion

        #region Finding Evidence Methods for JSON-Based Storage

        /// <summary>
        /// Upload finding evidence file to Azure Blob Storage and save metadata to JSON
        /// Supports both Type 1 (Clause-based) and Type 2 (Process-based) checklists
        /// </summary>
        public async Task<FindingFileDto> UploadFindingFile(UploadFindingFileInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            var container = await _blobMethods.SetUpContainer();
            FindingFileDto uploadedFile = null;

            // Get the AuditPlanId for centralized folder structure
            var auditPlanId = planChecklist.InternalAuditPlanId;

            if (input.File.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    var fileName = input.File.FileName;
                    var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                    var fileExtension = Path.GetExtension(fileName);
                    var fileGuid = Guid.NewGuid().ToString();

                    // Add timestamp to filename to ensure uniqueness
                    var newFileName = fileNameWithoutExtension + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + fileExtension;

                    // Build blob path: AuditPlan/{planId}/Findings/{questionGuid}/{findingGuid}/{newFileName}
                    var blobPath = $"AuditPlan/{auditPlanId}/Findings/{input.QuestionGuid}/{input.FindingGuid}/{newFileName}";

                    // Copy file to memory stream
                    await input.File.CopyToAsync(ms);
                    ms.Position = 0;

                    // Upload to Azure Blob Storage
                    var blob = container.GetBlockBlobReference(blobPath);
                    await blob.UploadFromStreamAsync(ms);

                    // Get current user
                    var currentUser = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);

                    uploadedFile = new FindingFileDto
                    {
                        FileGuid = fileGuid,
                        FileName = fileName,
                        FilePath = blobPath,
                        FileExtension = fileExtension,
                        ContentType = input.File.ContentType,
                        FileSize = (int)input.File.Length,
                        UploadedDate = Clock.Now,
                        UploadedBy = AbpSession.UserId.Value,
                        UploadedByName = currentUser.FullName
                    };
                }
            }

            // Add file metadata to JSON storage based on checklist type
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                AddFindingFileToClauseStructure(masters, input.QuestionGuid, input.FindingGuid, uploadedFile);
                planChecklist.JsonData = JsonConvert.SerializeObject(masters);
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                AddFindingFileToProcessStructure(processes, input.QuestionGuid, input.FindingGuid, uploadedFile);
                planChecklist.JsonData = JsonConvert.SerializeObject(processes);
            }

            await _internalAuditPlanChecklistRepository.UpdateAsync(planChecklist);

            return uploadedFile;
        }

        /// <summary>
        /// Upload multiple finding evidence files
        /// </summary>
        public async Task<List<FindingFileDto>> UploadMultipleFindingFiles(int checklistId, string questionGuid, string findingGuid, List<IFormFile> files)
        {
            var uploadedFiles = new List<FindingFileDto>();

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var input = new UploadFindingFileInput
                    {
                        InternalAuditPlanChecklistId = checklistId,
                        QuestionGuid = questionGuid,
                        FindingGuid = findingGuid,
                        File = file
                    };

                    var uploadedFile = await UploadFindingFile(input);
                    uploadedFiles.Add(uploadedFile);
                }
            }

            return uploadedFiles;
        }

        /// <summary>
        /// Delete finding file from Azure Blob Storage and JSON
        /// </summary>
        public async Task DeleteFindingFile(int checklistId, string questionGuid, string findingGuid, string filePath)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(checklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Delete from Azure Blob Storage
            try
            {
                var container = await _blobMethods.SetUpContainer();
                var blob = container.GetBlockBlobReference(filePath);
                await blob.DeleteIfExistsAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Error deleting finding file from Azure Blob Storage", ex);
            }

            // Remove from JSON storage based on checklist type
            bool updated = false;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = RemoveFindingFileFromClauseStructure(masters, questionGuid, findingGuid, filePath);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = RemoveFindingFileFromProcessStructure(processes, questionGuid, findingGuid, filePath);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (updated)
            {
                await _internalAuditPlanChecklistRepository.UpdateAsync(planChecklist);
            }
        }

        // Helper method to add finding file to clause-based structure
        private void AddFindingFileToClauseStructure(List<MastersDto> masters, string questionGuid, string findingGuid, FindingFileDto file)
        {
            foreach (var master in masters)
            {
                foreach (var standard in master.Clauses ?? new List<ClausesDto>())
                {
                   
                        foreach (var question in standard.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid && question.Findings != null)
                            {
                                var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                                if (finding != null)
                                {
                                    finding.Files = finding.Files ?? new List<FindingFileDto>();
                                    finding.Files.Add(file);
                                    return;
                                }
                            }
                        }
                    
                }
            }
        }

        // Helper method to add finding file to process-based structure
        private void AddFindingFileToProcessStructure(List<DepartmentDto> departments, string questionGuid, string findingGuid, FindingFileDto file)
        {
            foreach (var dept in departments)
            {
                foreach (var process in dept.Processes ?? new List<ProcessDto>())
                {
                   
                        foreach (var question in process.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid && question.Findings != null)
                            {
                                var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                                if (finding != null)
                                {
                                    finding.Files = finding.Files ?? new List<FindingFileDto>();
                                    finding.Files.Add(file);
                                    return;
                                }
                            }
                        }
                    
                }
            }
        }

        // Helper method to remove finding file from clause-based structure
        private bool RemoveFindingFileFromClauseStructure(List<MastersDto> masters, string questionGuid, string findingGuid, string filePath)
        {
            foreach (var master in masters)
            {
                foreach (var standard in master.Clauses ?? new List<ClausesDto>())
                {
                  
                        foreach (var question in standard.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid && question.Findings != null)
                            {
                                var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                                if (finding != null && finding.Files != null)
                                {
                                    var fileToRemove = finding.Files.FirstOrDefault(f => f.FilePath == filePath);
                                    if (fileToRemove != null)
                                    {
                                        finding.Files.Remove(fileToRemove);
                                        return true;
                                    }
                                }
                            }
                        }
                    
                }
            }
            return false;
        }

        // Helper method to remove finding file from process-based structure
        private bool RemoveFindingFileFromProcessStructure(List<DepartmentDto> departments, string questionGuid, string findingGuid, string filePath)
        {
            foreach (var dept in departments)
            {
                foreach (var process in dept.Processes ?? new List<ProcessDto>())
                {
                    
                        foreach (var question in process.Questions ?? new List<QuesDto>())
                        {
                            if (question.QuestionGuid == questionGuid && question.Findings != null)
                            {
                                var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                                if (finding != null && finding.Files != null)
                                {
                                    var fileToRemove = finding.Files.FirstOrDefault(f => f.FilePath == filePath);
                                    if (fileToRemove != null)
                                    {
                                        finding.Files.Remove(fileToRemove);
                                        return true;
                                    }
                                }
                            }
                        }
                    
                }
            }
            return false;
        }

        #endregion

        #region Send Plan File Email

        /// <summary>
        /// Send email with plan file attachment to selected users
        /// </summary>
        public async Task SendPlanFileEmail(int planId, List<long> userIds, string emailBody)
        {
            // Get the plan
            var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(planId);
            if (plan == null)
            {
                throw new UserFriendlyException(L("PlanNotFound"));
            }

            // Check if plan has a file
            if (string.IsNullOrEmpty(plan.FilePath))
            {
                throw new UserFriendlyException(L("NoPlanFileAvailable"));
            }

            // Download file from blob storage
            byte[] fileBytes;
            try
            {
                fileBytes = await DownloadAuditPlanDocument(plan.FilePath);
            }
            catch (Exception ex)
            {
                Logger.Error("Error downloading plan file from blob storage", ex);
                throw new UserFriendlyException(L("ErrorDownloadingPlanFile"));
            }

            // Get users
            var users = await _userRepository.GetAll()
                .Where(u => userIds.Contains(u.Id) && !string.IsNullOrEmpty(u.EmailAddress))
                .ToListAsync();

            if (!users.Any())
            {
                throw new UserFriendlyException(L("NoValidRecipientsFound"));
            }

            // Prepare file name with extension
            var fileName = plan.FileName + plan.FileExtension;

            // Get sender info
            var currentUser = await _userManager.GetUserByIdAsync(AbpSession.UserId.Value);
            var senderName = currentUser?.FullName ?? "System";

            // Send email to each user
            foreach (var user in users)
            {
                try
                {
                    using (var ms = new MemoryStream(fileBytes))
                    {
                        var attachment = new System.Net.Mail.Attachment(ms, fileName, plan.ContentType ?? "application/octet-stream");

                        var mail = new MailMessage
                        {
                            Subject = L("AuditPlanDocument"),
                            Body = !string.IsNullOrEmpty(emailBody) ? emailBody : $"<p>{L("PleaseReviewTheAttachedAuditPlanDocument")}</p>",
                            IsBodyHtml = true
                        };
                        mail.To.Add(user.EmailAddress);
                        mail.Attachments.Add(attachment);

                        await _emailSender.SendAsync(mail);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"Error sending plan file email to user {user.EmailAddress}", ex);
                    // Continue sending to other users even if one fails
                }
            }
        }

        /// <summary>
        /// Get plan file info for the email modal
        /// </summary>
        public async Task<InternalAuditPlanFileDto> GetPlanFileInfo(int planId)
        {
            var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(planId);
            if (plan == null)
            {
                return null;
            }

            return new InternalAuditPlanFileDto
            {
                FileName = plan.FileName,
                FilePath = plan.FilePath,
                FileExtension = plan.FileExtension,
                ContentType = plan.ContentType,
                FileSize = plan.FileSize ?? 0
            };
        }

        #endregion

    }
}