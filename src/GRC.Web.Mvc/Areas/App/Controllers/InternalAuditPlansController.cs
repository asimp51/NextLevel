using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization.Users;
using Abp.Dapper.Repositories;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Organizations;
using Abp.UI;
using Abp.Web.Models;
using ChartJSCore.Models;
using DocumentFormat.OpenXml.Bibliography;
using GRC.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using GRC.MRM;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.QMS.InternalAudit.Question;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.Web.Areas.App.Models.AuditQuestions;
using GRC.Web.Areas.App.Models.ChecklistDetails;
using GRC.Web.Areas.App.Models.InternalAuditPlans;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Controllers;
using GRC.Web.Session;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OpenXmlPowerTools;
using Org.BouncyCastle.Pkcs;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.ByAudit.ByAuditViewComponent;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class InternalAuditPlansController : GRCControllerBase
    {
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
        private readonly IManagementReviewsAppService _managementReviewsAppService;

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<LTAuditType, int> _lookup_ltAuditTypeRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IPerRequestSessionCache _sessionCache;

        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly UserManager _userManager;

        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<InternalAuditActivityAuditTeam> _internalAuditActivityAuditTeamRepository;

        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;

        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<InternalAuditActivityDepartment> _internalAuditActivityDepartmentRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;
        private readonly AuditQuestionJsonAppService _auditQuestionJsonAppService;
        private readonly IAuditQuestionsAppService _auditQuestionsAppService;

        public InternalAuditPlansController(IAuditQuestionsAppService auditQuestionsAppService, AuditQuestionJsonAppService auditQuestionJsonAppService, IRepository<AuditFinding> auditFindingRepository,UserManager userManager, IRepository<InternalAuditActivityDepartment> internalAuditActivityDepartmentRepository, IRepository<InternalAuditActivity> internalAuditActivityRepository, IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository, IPerRequestSessionCache sessionCache, IUnitOfWorkManager unitOfWorkManager, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<User, long> userRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, IInternalAuditPlansAppService internalAuditPlansAppService, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository, IManagementReviewsAppService managementReviewsAppService)
        {
            _auditQuestionsAppService = auditQuestionsAppService;
            _auditQuestionJsonAppService = auditQuestionJsonAppService;
            _auditFindingRepository = auditFindingRepository;
            _userManager = userManager;
            _internalAuditPlansAppService = internalAuditPlansAppService;
            _internalAuditPlanRepository = internalAuditPlanRepository;
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
            _organizationUnitRepository = organizationUnitRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _lookup_ltAuditTypeRepository = lookup_ltAuditTypeRepository;
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _ltAuditTypeRepository = ltAuditTypeRepository;
            _userRepository = userRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _checklistMastersRepository = checklistMastersRepository;
            _managementSystemTypeRepository = managementSystemTypeRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _sessionCache = sessionCache;
            _internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
            _internalAuditActivityRepository = internalAuditActivityRepository;
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
            _managementReviewsAppService = managementReviewsAppService;

        }

        public async Task<ActionResult> Index()
        {
            var internalAuditSchedules = await _internalAuditPlansAppService.GetAllSchedulesForIndex();
            return View(internalAuditSchedules);
        }

        public async Task<ActionResult> CreateOrEdit(int? id, int? InternalAuditScheduleId)
        {
            GetInternalAuditPlanForEditOutput getInternalAuditPlanForEditOutput;
            GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput = null;
            string MemberedCompanies = null;
            string MemberedOrganizationUnits = null;
            string MemberedAuditCriteria = null;
            long? MemberedAuditor = null;
            List<long> MemberedAuditTeam = null;

            if (id.HasValue)
            {
                getInternalAuditPlanForEditOutput = await _internalAuditPlansAppService.GetInternalAuditPlanForEdit(new EntityDto { Id = (int)id });
                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)getInternalAuditPlanForEditOutput.InternalAuditPlan.InternalAuditScheduleId });

                MemberedCompanies = await _internalAuditPlansAppService.GetCompanyNamesForPlan(getInternalAuditPlanForEditOutput.InternalAuditPlan.InternalAuditScheduleId);
                MemberedAuditCriteria = await _internalAuditPlansAppService.GetMemberedAuditCriteriaNamesForPlan(getInternalAuditPlanForEditOutput.InternalAuditPlan.InternalAuditScheduleId);
                MemberedOrganizationUnits = await _internalAuditPlansAppService.GetMemberedOrganizationUnitNamesForPlan(getInternalAuditPlanForEditOutput.InternalAuditPlan.InternalAuditScheduleId);
                MemberedAuditor = await _internalAuditPlansAppService.GetPlanAuditor(id.Value);
                MemberedAuditTeam = await _internalAuditPlansAppService.GetPlanAuditTeam(id.Value);
            }
            else
            {
                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)InternalAuditScheduleId });

                MemberedCompanies = await _internalAuditPlansAppService.GetCompanyNamesForPlan(InternalAuditScheduleId.Value);
                MemberedAuditCriteria = await _internalAuditPlansAppService.GetMemberedAuditCriteriaNamesForPlan(InternalAuditScheduleId.Value);
                MemberedOrganizationUnits = await _internalAuditPlansAppService.GetMemberedOrganizationUnitNamesForPlan(InternalAuditScheduleId.Value);

                getInternalAuditPlanForEditOutput = new GetInternalAuditPlanForEditOutput
                {
                    InternalAuditPlan = new CreateOrEditInternalAuditPlanDto()
                };
            }

            var viewModel = new CreateOrEditInternalAuditPlanViewModel()
            {
                InternalAuditPlan = getInternalAuditPlanForEditOutput.InternalAuditPlan,
                InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
                MemberedCompanies = MemberedCompanies,
                MemberedOrganizationUnits = MemberedOrganizationUnits,
                MemberedAuditCriteria = MemberedAuditCriteria,
                Auditor = await _internalAuditPlansAppService.Auditor(),
                AuditTeam = null,
                MemberedAuditor = MemberedAuditor,
                MemberedAuditTeam = MemberedAuditTeam,
                InterAuditPlanActivity = null
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditInternalAuditPlanDto obj)
        {
            // Step 1: Save the InternalAuditPlan first to get the ID
            var id = await _internalAuditPlansAppService.CreateOrEdit(obj);

            // Step 2: Upload file if provided
            if (Request.Form.Files.Count > 0)
            {
                var file = Request.Form.Files[0];

                // Validate file
                if (file == null)
                {
                    throw new UserFriendlyException(L("File_Empty_Error"));
                }

                if (file.Length > 10000000) // 10MB
                {
                    throw new UserFriendlyException(L("File_SizeLimit_Error"));
                }

                // Upload to Azure Blob and get URL - Centralized folder: AuditPlan/{planId}/Documents
                var fileUrl = await _internalAuditPlansAppService.UploadAuditPlanDocument(file, "AuditPlan/" + id + "/Documents");

                // Step 3: Update the InternalAuditPlan with file info
                await _internalAuditPlansAppService.UpdatePlanWithFileInfo((int)id, new InternalAuditPlanFileDto
                {
                    FileName = System.IO.Path.GetFileNameWithoutExtension(file.FileName),
                    FilePath = fileUrl,
                    FileExtension = System.IO.Path.GetExtension(file.FileName),
                    ContentType = file.ContentType,
                    FileSize = (int)file.Length
                });
            }

            return Json(id);
        }

        [HttpGet]
        public async Task<ActionResult> DownloadAuditPlanFile(int id)
        {
            var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(id);

            if (plan == null || string.IsNullOrEmpty(plan.FilePath))
            {
                throw new UserFriendlyException(L("FileNotFound"));
            }

            // Download from Azure Blob
            var fileBytes = await _internalAuditPlansAppService.DownloadAuditPlanDocument(plan.FilePath);

            var fileName = plan.FileName + plan.FileExtension;
            var contentType = plan.ContentType ?? "application/octet-stream";

            return File(fileBytes, contentType, fileName);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteAuditPlanFile(int id)
        {
            await _internalAuditPlansAppService.DeleteAuditPlanFile(id);
            return Json(new { success = true });
        }

        /// <summary>
        /// Send email with plan file attachment to selected users
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> SendPlanFileEmail(int planId, List<long> userIds, string emailBody)
        {
            try
            {
                await _internalAuditPlansAppService.SendPlanFileEmail(planId, userIds, emailBody);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> DownloadQuestionEvidenceFile(int questionId)
        {
            var question = await _auditQuestionRepository.FirstOrDefaultAsync(questionId);

            if (question == null || string.IsNullOrEmpty(question.FilePath))
            {
                throw new UserFriendlyException(L("FileNotFound"));
            }

            // Download from Azure Blob
            var fileBytes = await _auditQuestionsAppService.DownloadQuestionEvidenceFile(question.FilePath);

            var fileName = question.FileName + question.FileExtension;
            var contentType = "application/octet-stream";

            return File(fileBytes, contentType, fileName);
        }

        [HttpPost]
        public async Task<JsonResult> DeleteQuestionEvidenceFile(int questionId)
        {
            await _auditQuestionsAppService.DeleteQuestionEvidenceFile(questionId);
            return Json(new { success = true });
        }

        #region Multiple Evidence Files Endpoints

        /// <summary>
        /// Upload multiple evidence files
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> UploadMultipleEvidenceFiles(List<IFormFile> files, int? auditQuestionId, string questionGuid, int? internalAuditPlanChecklistId, bool isJsonBased)
        {
            var input = new UploadMultipleEvidenceFilesInput
            {
                AuditQuestionId = auditQuestionId,
                QuestionGuid = questionGuid,
                InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
                IsJsonBased = isJsonBased
            };

            var uploadedPaths = await _auditQuestionsAppService.UploadMultipleEvidenceFiles(files, input);
            return Json(new { success = true, filePaths = uploadedPaths });
        }

        /// <summary>
        /// Get evidence files list
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetEvidenceFiles(int? auditQuestionId, string questionGuid, int? internalAuditPlanChecklistId, bool isJsonBased)
        {
            var input = new GetEvidenceFilesInput
            {
                AuditQuestionId = auditQuestionId,
                QuestionGuid = questionGuid,
                InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
                IsJsonBased = isJsonBased
            };

            var output = await _auditQuestionsAppService.GetEvidenceFiles(input);
            return Json(output);
        }

        /// <summary>
        /// Download evidence file by file path
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> DownloadEvidenceFile(string filePath, string fileName)
        {
            // Download from Azure Blob
            var fileBytes = await _auditQuestionsAppService.DownloadQuestionEvidenceFile(filePath);

            var contentType = "application/octet-stream";
            return File(fileBytes, contentType, fileName);
        }

        /// <summary>
        /// View evidence file inline (opens in browser)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> ViewEvidenceFile(string filePath, string fileName)
        {
            // Download from Azure Blob
            var fileBytes = await _auditQuestionsAppService.DownloadQuestionEvidenceFile(filePath);

            // Determine content type based on file extension
            var extension = System.IO.Path.GetExtension(fileName)?.ToLowerInvariant();
            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".txt" => "text/plain",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };

            // Return file for inline viewing
            Response.Headers.Add("Content-Disposition", $"inline; filename=\"{fileName}\"");
            return File(fileBytes, contentType);
        }
        /// <summary>
        /// Delete evidence file
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> DeleteEvidenceFile(int? auditQuestionId, string questionGuid, int? internalAuditPlanChecklistId, bool isJsonBased, string filePath)
        {
            var input = new DeleteEvidenceFileInput
            {
                AuditQuestionId = auditQuestionId,
                QuestionGuid = questionGuid,
                InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
                IsJsonBased = isJsonBased,
                FilePath = filePath
            };

            await _auditQuestionsAppService.DeleteEvidenceFile(input);
            return Json(new { success = true });
        }

        #endregion

        public async Task<ActionResult> GetPlan(int id)
        {
            var data = await _internalAuditPlansAppService.GetPlanActivities(id);
            var internalAuditSchedules = await _internalAuditPlansAppService.GetPlanDetails(id);

            ViewData["Detail"] = internalAuditSchedules;

            var userList = await _userManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative);

            if (userList == null || !userList.Any())
            {
                ViewBag.MR = "";
            }
            else
            {
                ViewBag.MR = string.Join(", ", userList.Select(user => user.FullName));
            }

            return PartialView("_GetPlan", data);
        }



        public async Task<ActionResult> SendNotification(int id)
        {
            await _internalAuditPlansAppService.UpdateScheduleStatusForNotification(id);
            return Json(true);
        }


        [HttpPost]
        public async Task<ViewComponentResult> GetDays(DateTime Startdate, DateTime Enddate, int? planId)
        {


            return ViewComponent("DayActivity", new { Startdate = Startdate, Enddate = Enddate, planId = planId });
        }




        public async Task<ActionResult> ViewInternalAuditPlan(int id)
        {
            var getInternalAuditPlanForViewDto = await _internalAuditPlansAppService.GetInternalAuditPlanForView(id);

            var model = new InternalAuditPlanViewModel()
            {
                InternalAuditPlan = getInternalAuditPlanForViewDto.InternalAuditPlan
            };

            return View(model);
        }

        public async Task<JsonResult> AuditChecklistChecking(int AuditTypeId)
        {
            var model = await _internalAuditPlansAppService.GetAuditPlanChecklist(AuditTypeId);
            return Json(model);
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetSignature(int userId)
        {

            return ViewComponent("UserSignature", new { Id = userId });
        }
        public async Task<JsonResult> IsFinish(int AuditTypeId, bool IsProcess)
        {
            var result = await _internalAuditPlansAppService.CheckAuditFinishStatus(AuditTypeId, IsProcess);
            return Json(result);
        }

        public async Task<ActionResult> ViewAuditPlanChecklistModel(int? checklistId, int chklistType, string Title, string Description)
        {
            ViewBag.chklistType = chklistType;
            ViewBag.Title = Title;
            ViewBag.Description = Description;

            var data = await _internalAuditPlansAppService.GetChecklistViewData(checklistId.Value, chklistType);
            ViewData["Data"] = data;

            return PartialView("_ViewAuditPlanChecklistModel");
        }

        /// <summary>
        /// Get list of answered question page numbers for pagination highlighting
        /// </summary>
        //[HttpPost]
        //public async Task<JsonResult> GetAnsweredQuestions(
        //    int checklistSubClauseId,
        //    int planId,
        //    int internalAuditPlanChecklistId)
        //{
        //    var answeredPages = await _internalAuditPlansAppService.GetAnsweredQuestions(
        //        checklistSubClauseId,
        //        planId,
        //        internalAuditPlanChecklistId
        //    );

        //    return Json(answeredPages);
        //}

        public async Task<ActionResult> GetProcecces(int? checklistId, int chklistType, string Title, string Description)
        {
            ViewBag.chklistType = chklistType;
            ViewBag.Title = Title;
            ViewBag.Description = Description;

            var OP = await _internalAuditPlansAppService.GetOrganizationProcessesForChecklist(checklistId.Value);

            return PartialView("_GetProcecces", OP);
        }

        #region Checklist By Clause
        public async Task<ActionResult> InternalAuditPlanChecklist(int? auditPlanId, int? checklistId, int? auditscheduleId, bool isthere = false)
        {
            // Call AppService to handle all database operations
            var input = new GetChecklistByClauseInput
            {
                AuditPlanId = auditPlanId,
                ChecklistId = checklistId,
                AuditScheduleId = auditscheduleId,
                IsThere = isthere
            };

            var result = await _internalAuditPlansAppService.GetInternalAuditPlanChecklistByClauseData(input);

            // Convert DTOs to view models for backward compatibility with view
            var viewData = result.Data.Select(d => new Masters
            {
                MasterId = d.MasterId,
                MasterName = d.MasterName,
                HasCommunications = d.Clauses.Any(c => c.Questions.Any(q => q.Communications != null && q.Communications.Count > 0)),
                Clauses = d.Clauses.Select(c => new Clauses
                {
                    ClauseId = c.ClauseId,
                    ClauseName = c.ClauseName,
                    ClauseGuid = c.ClauseGuid,  // Pass SubClause GUID for JSON-based checklists
                    HasCommunications = c.Questions.Any(q => q.Communications != null && q.Communications.Count > 0),
                    Questions = c.Questions.Select(q => new Ques
                    {
                        QId = q.QId,
                        Question = q.Question,
                        QuestionGuid = q.QuestionGuid
                    }).ToList()
                }).ToList()
            }).ToList();

            ViewData["Data"] = viewData;

            // Get AuditCode from InternalAuditSchedule
            string auditCode = "";
            if (auditscheduleId.HasValue)
            {
                var schedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(auditscheduleId.Value);
                auditCode = schedule?.AutoCode ?? "";
            }

            var viewModel = new CreateOrEditChecklistDetailViewModel()
            {
                InternalAuditChecklistId = result.InternalAuditChecklistId,
                InternalAuditPlanId = result.InternalAuditPlanId.Value,
                AuditScheduleId = result.AuditScheduleId,
                ChecklistType = result.ChecklistType,
                AuditCode = auditCode
            };

            return View(viewModel);
        }
        [HttpPost]
        public async Task<ActionResult> AddEditQuestion(int id, int ChecklistSubClauseId, int PlanId,
    int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1, int PageNumber = 1, string SubClauseGuid = null)
        {
            // Initialize variables
            //ChecklistQuestion getChecklistQuestionForEditOutput;
            //CreateOrEditAuditQuestionDto auditQ;
            GetChecklistQuestionForEditOutput getChecklistQuestionForEditOutput;
            getChecklistQuestionForEditOutput = await _internalAuditPlansAppService.AddEditQuestion(id, ChecklistSubClauseId, PlanId,
                 InternalAuditPlanChecklistId, flow, CLC, PageNumber, SubClauseGuid);

            // Get AuditCode from InternalAuditSchedule
            string auditCode = "";
            var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(PlanId);
            if (plan != null)
            {
                var schedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(plan.InternalAuditScheduleId);
                auditCode = schedule?.AutoCode ?? "";
            }

                      // Create and return the view model
            var model = new CreateOrEditAuditQuestionViewModel()
            {
                AuditQuestion = getChecklistQuestionForEditOutput.AuditQuestion,
                Question = getChecklistQuestionForEditOutput.ChecklistQuestion.Question,
                QuestionId = (int)getChecklistQuestionForEditOutput.ChecklistQuestion.Id,
                ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistQuestion.ChecklistSubClauseId,
                InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
                // Pagination properties
                CurrentPage = getChecklistQuestionForEditOutput.CurrentPage,
                TotalPages = getChecklistQuestionForEditOutput.TotalPages,
                HasPrevious = getChecklistQuestionForEditOutput.HasPrevious,
                HasNext = getChecklistQuestionForEditOutput.HasNext,
                IsAnswered = getChecklistQuestionForEditOutput.IsAnswered,
                ProgressPercent = getChecklistQuestionForEditOutput.ProgressPercent,
                TotalAnswered = getChecklistQuestionForEditOutput.TotalAnswered,
                CompletionPercent = getChecklistQuestionForEditOutput.CompletionPercent,
                // JSON-based checklist properties
                QuestionGuid = getChecklistQuestionForEditOutput.AuditQuestion?.QuestionGuid,
                SaveToJson = !string.IsNullOrEmpty(getChecklistQuestionForEditOutput.AuditQuestion?.QuestionGuid),
                SubClauseGuid = getChecklistQuestionForEditOutput.SubClauseGuid,

                // Overall audit progress (for JSON-based checklists)
                OverallTotalQuestions = getChecklistQuestionForEditOutput.OverallTotalQuestions,
                OverallAnsweredQuestions = getChecklistQuestionForEditOutput.OverallAnsweredQuestions,
                OverallCompletionPercent = getChecklistQuestionForEditOutput.OverallCompletionPercent,

                // Audit Schedule Info
                AuditCode = auditCode
            };

            return PartialView(model);
        }

        /// <summary>
        /// Get list of answered question page numbers for pagination highlighting
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> GetAnsweredQuestions(
            int checklistSubClauseId,
            int planId,
            int internalAuditPlanChecklistId)
        {
            var answeredPages = await _internalAuditPlansAppService.GetAnsweredQuestions(
                checklistSubClauseId,
                planId,
                internalAuditPlanChecklistId
            );

            return Json(answeredPages);
        }
        //public async Task<PartialViewResult> AddEditQuestion(int id, int ChecklistSubClauseId,int PlanId, int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        //{
        //    ChecklistQuestion getChecklistQuestionForEditOutput = null;
        //    //int CLQ = 0;
        //    //int AQ = 0;

        //    CreateOrEditAuditQuestionDto AuditQ = new CreateOrEditAuditQuestionDto();
        //    if (flow == "Next")
        //    {
        //        getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();

        //        //getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id > id) ?? new ChecklistQuestion();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId > ChecklistSubClauseId) ?? new ChecklistQuestion();
        //        //    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId;
        //        //    CLC = 0;
        //        //}
        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                 join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                 && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                 && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                && pck.InternalAuditPlanId == PlanId
        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else if (flow == "Previous")
        //    {
        //        getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();

        //        //getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id < id).ToList().LastOrDefault() ?? new ChecklistQuestion();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId < ChecklistSubClauseId).ToList().LastOrDefault() ?? new ChecklistQuestion();

        //        //}
        //        if (CLC == 0)
        //        {
        //            CLC = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id < id).ToList().Count + 1;
        //        }
        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                 join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                 && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                 && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                && pck.InternalAuditPlanId == PlanId
        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else
        //    {
        //        //if(ChecklistMasterClauseId != 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = (from clm in _checklistMastersRepository.GetAll()
        //        //                                         join cls in _checklistSubClauseRepository.GetAll() on clm.Id equals cls.ChecklistMasterId
        //        //                                         join clq in _checklistQuestionRepository.GetAll() on cls.Id equals clq.ChecklistSubClauseId
        //        //                                         where clm.Id == ChecklistMasterClauseId
        //        //                                         select clq).FirstOrDefault();
        //        //    if (getChecklistQuestionForEditOutput.Id != 0)
        //        //    {
        //        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id 
        //        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //        //    }
        //        //    else
        //        //    {
        //        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //        //    }

        //        //}
        //        // else
        //        if (id == 0)
        //        {
        //            getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.IsClauseQuestion == true).FirstOrDefault();
        //            if (getChecklistQuestionForEditOutput.Id != 0)
        //            {
        //                AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                         join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                         where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                         && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                        && pck.InternalAuditPlanId == PlanId
        //                                                                         select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //            }
        //            else
        //            {
        //                AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                         join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                         where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                         && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                        && pck.InternalAuditPlanId == PlanId
        //                                                                         select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //            }
        //        }
        //        else
        //        {
        //            getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.Id == id && c.ChecklistSubClauseId == ChecklistSubClauseId).FirstOrDefault();
        //            AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                     join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                     where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                     && aq.ChecklistSubClauseId == ChecklistSubClauseId 
        //                                                                     && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                    && pck.InternalAuditPlanId == PlanId
        //                                                                      select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();

        //        }
        //    }


        //    //if (flow == "Next")
        //    //{
        //    //    CLC = CLC + 1;
        //    //}
        //    //else if (flow == "Previous")
        //    //{
        //    //    CLC = CLC - 1;
        //    //}


        //    if (AuditQ.Id != null)
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            //CLQ=CLQ,
        //            //AQ=AQ,
        //            //   CLC = CLC
        //        };
        //        return PartialView(model);
        //    }
        //    else
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            //CLQ = CLQ,
        //            //AQ = AQ

        //        };
        //        return PartialView(model);
        //    }

        //}
        [HttpPost]
        public async Task<ViewComponentResult> AddEditQuestionClauseVC(int id, int ChecklistSubClauseId, int PlanId,
    int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {

            return ViewComponent("AddEditQuestionClause", new { id, ChecklistSubClauseId, PlanId, ChecklistMasterClauseId, InternalAuditPlanChecklistId, flow, CLC });


        }
        [HttpPost]
        public async Task<ViewComponentResult> ChecklistProgress(int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool isProcess, bool isOverall, int? OrganizationProessId)
        {

            return ViewComponent("ChecklistProgress", new { ChecklistSubClauseId = ChecklistSubClauseId, InternalAuditPlanChecklistId = InternalAuditPlanChecklistId, isProcess = isProcess, isOverall = isOverall, OrganizationProcessId = OrganizationProessId });


        }
        [HttpPost]
        public async Task<ViewComponentResult> AuditQuestionProfile(int? Id, int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool IsProcess, int? OrganizationProcessId)
        {

            return ViewComponent("AuditQuestionProfile", new { Id = Id, ChecklistSubClauseId = ChecklistSubClauseId, InternalAuditPlanChecklistId = InternalAuditPlanChecklistId, IsProcess = IsProcess, OrganizationProcessId = OrganizationProcessId });


        }

        [HttpPost]
        public async Task<ViewComponentResult> GetPrevAndNextClauseVC(int id, int ChecklistSubClauseId)
        {

            return ViewComponent("GetPrevAndNextClause", new { id = id, ChecklistSubClauseId });


        }
        #endregion


        #region Checklist By Process
        public async Task<ActionResult> InternalAuditPlanChecklistByProcess(int? auditPlanId, int? checklistId, int? auditscheduleId, string Processes, bool isthere = false)
        {
            // Call AppService to handle all database operations
            var input = new GetChecklistByProcessInput
            {
                AuditPlanId = auditPlanId,
                ChecklistId = checklistId,
                AuditScheduleId = auditscheduleId,
                DepartmentIds = Processes,
                IsThere = isthere
            };

            var result = await _internalAuditPlansAppService.GetInternalAuditPlanChecklistByProcessData(input);

            // Convert DTOs to view models for backward compatibility with view
            var viewData = result.Data.Select(d => new OrganizationP
            {
                ProcessId = d.ProcessId,
                ProcessName = d.ProcessName,
                PlanchecklistId = d.PlanchecklistId,
                HasCommunications = d.SubClause.Any(s => s.Questions.Any(q => q.Communications != null && q.Communications.Count > 0)),
                SubClause = d.SubClause.Select(s => new Clauses
                {
                    ClauseId = s.ClauseId,
                    ClauseName = s.ClauseName,
                    ClauseGuid = s.ClauseGuid,  // Pass SubClause GUID for JSON-based checklists
                    HasCommunications = s.Questions.Any(q => q.Communications != null && q.Communications.Count > 0),
                    Questions = s.Questions.Select(q => new Ques
                    {
                        QId = q.QId,
                        Question = q.Question,
                        QuestionGuid = q.QuestionGuid
                    }).ToList()
                }).ToList()
            }).ToList();

            ViewData["Data"] = viewData;

            // Get AuditCode from InternalAuditSchedule
            string auditCode = "";
            if (auditscheduleId.HasValue)
            {
                var schedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(auditscheduleId.Value);
                auditCode = schedule?.AutoCode ?? "";
            }

            var viewModel = new CreateOrEditChecklistDetailViewModel()
            {
                ChecklistDetail = null,
                InternalAuditPlanId = result.InternalAuditPlanId,
                AuditScheduleId = result.AuditScheduleId,
                ChecklistType = result.ChecklistType,
                InternalAuditChecklistId = result.InternalAuditChecklistId,
                AuditCode = auditCode
            };

            return View(viewModel);
        }

        // Old code removed - all database operations moved to AppService
        #region Old Code Backup (Removed)
        /*
            List<ChecklistQuestionDto> ChecklistQuestion = new List<ChecklistQuestionDto>();
            List<ChecklistQuestionDto> ChecklistQuestions = new List<ChecklistQuestionDto>();
            CreateOrEditChecklistDetailDto ChecklistDetail = null;
            List<ChecklistSubClauseDto> ChecklistSubClauses = new List<ChecklistSubClauseDto>();
            List<int> integers=null;
            int icId = 0;
            if (!isthere)
            {

                var AuditCheck = (from ac in _internalAuditPlanChecklistRepository.GetAll()
                                  where ac.InternalAuditPlanId == auditPlanId
                                  select ac).FirstOrDefault();

                if (AuditCheck == null)
                {
                    integers = Processes.Split(',').Select(int.Parse).ToList();

                    var IC = new InternalAuditPlanChecklist();
                    IC.ChecklistId = checklistId.Value;
                    IC.InternalAuditPlanId = auditPlanId.Value;
                    IC.Type = 2;
                    IC.Processes = Processes;
                    if (AbpSession.TenantId != null)
                    {
                        IC.TenantId = (int?)AbpSession.TenantId;
                    }
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {

                        icId = await _internalAuditPlanChecklistRepository.InsertAndGetIdAsync(IC);

                        CreateOrEditInternalAuditScheduleDto auditS = new CreateOrEditInternalAuditScheduleDto
                        {
                            Id = auditscheduleId,
                            Status = (int?)GRC.Status.ModuleStatusNames.Audit.InProgress
                        };
                        var id = await _internalAuditSchedulesAppService.CreateOrEdit(auditS);
                        await _unitOfWorkManager.Current.SaveChangesAsync();

                        unitOfWork.Complete();
                    }



                }
                else
                {
                    icId = AuditCheck.Id;
                    if(AuditCheck.Processes!=null)
                    integers = AuditCheck.Processes.Split(',').Select(int.Parse).ToList();

                }
            }
            else
            {
                var Iucl = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                            where acId.InternalAuditPlanId == auditPlanId
                            select acId).FirstOrDefault();
                icId = Iucl.Id;
                if (Iucl.Processes != null)
                    integers = Iucl.Processes.Split(',').Select(int.Parse).ToList();

            }


            if (integers != null)
            {
                var OP = (from op in _organizationProcessRepository.GetAll()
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
                          where cl.InternalAuditPlanId == auditPlanId && integers.Contains(op.Id)
                          group new { cm, sl, clqp, op } by new { planchecklistId = cl.Id, checklistid = cm.ChecklistDetailId, checkquesId = ql.Id, organizationP = op.OrganizationProcessName, organiId = op.Id, checklistsubId = sl.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause } into grp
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
                          }
                                    ).ToList();

                var data20 = OP.GroupBy(c => new { c.OrganizationProcess, c.Opid, c.planchecklistId }).ToList();
                //  var data21 = OP.GroupBy(c => new { c.SubId, c.SubName }).ToList();

                List<OrganizationP> Ar = new List<OrganizationP>();


                foreach (var itm in data20)
                {

                    OrganizationP Ars = new OrganizationP();
                    List<Clauses> S = new List<Clauses>();

                    Ars.ProcssName = itm.Key.OrganizationProcess;
                    Ars.ProcessId = itm.Key.Opid;
                    Ars.PlanchecklistId = itm.Key.planchecklistId;
                    var data21 = itm.GroupBy(c => new { c.SubName, c.SubId });

                    foreach (var itm1 in data21)
                    {
                        Clauses S1 = new Clauses();
                        List<Ques> Q3 = new List<Ques>();


                        S1.ClauseName = itm1.Key.SubName;
                        S1.ClauseId = itm1.Key.SubId;
                        S.Add(S1);
                        foreach (var itm2 in itm1)
                        {
                            Ques Q2 = new Ques();
                            Q2.QId = itm2.checkquesId;
                            Q2.Question = itm2.Question;
                            Q3.Add(Q2);
                        }

                        S1.Questions = new List<Ques>();

                        S1.Questions.AddRange(Q3);

                    }
                    Ars.SubClause = new List<Clauses>();
                    Ars.SubClause.AddRange(S);
                    Ar.Add(Ars);
                }

                ViewData["Data"] = Ar;
                //  TempData["Data"] = Ar.ToList();
                var viewModel = new CreateOrEditChecklistDetailViewModel()
                {
                    ChecklistDetail = ChecklistDetail,
                    InternalAuditPlanId = auditPlanId,
                    AuditScheduleId = auditscheduleId,

                    ChecklistType = 2,

                    //  ChecklistSubClause=subClause,
                    //   ChecklistQuestionSingle =cq,
                    InternalAuditChecklistId = icId
                };





                return View(viewModel);
            }
            else
            {
                var OP = (from op in _organizationProcessRepository.GetAll()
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
                          group new { cm, sl, clqp, op } by new { planchecklistId = cl.Id, checklistid = cm.ChecklistDetailId, checkquesId = ql.Id, organizationP = op.OrganizationProcessName, organiId = op.Id, checklistsubId = sl.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause } into grp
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
                          }
                              ).ToList();

                var data20 = OP.GroupBy(c => new { c.OrganizationProcess, c.Opid, c.planchecklistId }).ToList();
                //  var data21 = OP.GroupBy(c => new { c.SubId, c.SubName }).ToList();

                List<OrganizationP> Ar = new List<OrganizationP>();


                foreach (var itm in data20)
                {

                    OrganizationP Ars = new OrganizationP();
                    List<Clauses> S = new List<Clauses>();

                    Ars.ProcssName = itm.Key.OrganizationProcess;
                    Ars.ProcessId = itm.Key.Opid;
                    Ars.PlanchecklistId = itm.Key.planchecklistId;
                    var data21 = itm.GroupBy(c => new { c.SubName, c.SubId });

                    foreach (var itm1 in data21)
                    {
                        Clauses S1 = new Clauses();
                        List<Ques> Q3 = new List<Ques>();


                        S1.ClauseName = itm1.Key.SubName;
                        S1.ClauseId = itm1.Key.SubId;
                        S.Add(S1);
                        foreach (var itm2 in itm1)
                        {
                            Ques Q2 = new Ques();
                            Q2.QId = itm2.checkquesId;
                            Q2.Question = itm2.Question;
                            Q3.Add(Q2);
                        }

                        S1.Questions = new List<Ques>();

                        S1.Questions.AddRange(Q3);

                    }
                    Ars.SubClause = new List<Clauses>();
                    Ars.SubClause.AddRange(S);
                    Ar.Add(Ars);
                }

                ViewData["Data"] = Ar;
                //  TempData["Data"] = Ar.ToList();
                var viewModel = new CreateOrEditChecklistDetailViewModel()
                {
                    ChecklistDetail = ChecklistDetail,
                    InternalAuditPlanId = auditPlanId,
                    AuditScheduleId = auditscheduleId,

                    ChecklistType = 2,

                    //  ChecklistSubClause=subClause,
                    //   ChecklistQuestionSingle =cq,
                    InternalAuditChecklistId = icId
                };





                return View(viewModel);
            }
        */
        #endregion
        #endregion

        [HttpPost]
        public async Task<ActionResult> AddEditQuestionByProcess(
            int pageNumber = 1,  // NEW: Page number parameter for pagination
            int checklistSubClauseId = 0,
            int organizationProcessId = 0,
            int internalAuditPlanChecklistId = 0,
            int planId = 0,
            int id = 0,  // Keep for backward compatibility but not used in pagination mode
            string flow = "",  // Keep for backward compatibility
            int CLC = 1)  // Keep for backward compatibility
        {
            // Use pagination method
            GetChecklistQuestionForEditOutput getChecklistQuestionForEditOutput;
            getChecklistQuestionForEditOutput = await _internalAuditPlansAppService.AddEditQuestionByProcess(
                pageNumber,
                checklistSubClauseId,
                organizationProcessId,
                internalAuditPlanChecklistId,
                planId
            );

            // Get AuditCode from InternalAuditSchedule
            string auditCode = "";
            var plan = await _internalAuditPlanRepository.FirstOrDefaultAsync(planId);
            if (plan != null)
            {
                var schedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(plan.InternalAuditScheduleId);
                auditCode = schedule?.AutoCode ?? "";
            }

            // Prepare view model with pagination properties
            var model = new CreateOrEditAuditQuestionViewModel()
            {
                AuditQuestion = getChecklistQuestionForEditOutput.AuditQuestion,
                Question = getChecklistQuestionForEditOutput.ChecklistQuestion?.Question ?? string.Empty,
                QuestionId = getChecklistQuestionForEditOutput.ChecklistQuestion?.Id ?? 0,
                ChecklistSubClauseId = checklistSubClauseId,
                InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
                OrganizationProcessId = organizationProcessId,

                // Pagination properties
                CurrentPage = getChecklistQuestionForEditOutput.CurrentPage,
                TotalPages = getChecklistQuestionForEditOutput.TotalPages,
                HasPrevious = getChecklistQuestionForEditOutput.HasPrevious,
                HasNext = getChecklistQuestionForEditOutput.HasNext,
                IsAnswered = getChecklistQuestionForEditOutput.IsAnswered,
                ProgressPercent = getChecklistQuestionForEditOutput.ProgressPercent,
                TotalAnswered = getChecklistQuestionForEditOutput.TotalAnswered,
                CompletionPercent = getChecklistQuestionForEditOutput.CompletionPercent,

                // JSON-based checklist properties
                QuestionGuid = getChecklistQuestionForEditOutput.AuditQuestion?.QuestionGuid,
                SaveToJson = !string.IsNullOrEmpty(getChecklistQuestionForEditOutput.AuditQuestion?.QuestionGuid),

                // Overall audit progress (for JSON-based checklists)
                OverallTotalQuestions = getChecklistQuestionForEditOutput.OverallTotalQuestions,
                OverallAnsweredQuestions = getChecklistQuestionForEditOutput.OverallAnsweredQuestions,
                OverallCompletionPercent = getChecklistQuestionForEditOutput.OverallCompletionPercent,

                // Audit Schedule Info
                AuditCode = auditCode,

                CLQ = 0, // Not used in pagination mode
                AQ = 0   // Not used in pagination mode
            };

            return PartialView(model);
        }

        /// <summary>
        /// Get list of answered question page numbers for Process-based pagination highlighting
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> GetAnsweredQuestionsForProcess(
            int checklistSubClauseId,
            int organizationProcessId,
            int internalAuditPlanChecklistId,
            int planId)
        {
            var answeredPages = await _internalAuditPlansAppService.GetAnsweredQuestionsForProcess(
                checklistSubClauseId,
                organizationProcessId,
                internalAuditPlanChecklistId,
                planId
            );

            return Json(answeredPages);
        }
        //public PartialViewResult AddEditQuestionByProcess(int id, int OrganizationProcessId, int PlanId, int ChecklistSubClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        //{
        //    ChecklistQuestion getChecklistQuestionForEditOutput = null;
        //    int CLQ = 0;
        //    int AQ = 0;
        //    //  var getChecklistQuestion = JsonConvert.DeserializeObject<List<OrganizationP>>(TempData["Data"].ToString()) ;
        //    //   getChecklistQuestion = getChecklistQuestion.Distinct().ToList(); 
        //    //TempData["Question"] = JsonConvert.SerializeObject(cqs);
        //    //TempData["SubClause"] = JsonConvert.SerializeObject(subClause);

        //    CreateOrEditAuditQuestionDto AuditQ = new CreateOrEditAuditQuestionDto();

        //    if (flow == "Next")
        //    {
        //        getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                             join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                             join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                             where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                             select clq).FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();

        //        // commented by asim on 12-30-2021 because change in next and prev logic
        //        //(from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //        //                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //        //                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //        //                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //        //                                 select clq).FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id > id) ?? new ChecklistQuestion();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId > ChecklistSubClauseId) ?? new ChecklistQuestion();
        //        //    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId;
        //        //    CLC = 0;
        //        //}
        //        AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                  join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id 
        //                  where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                  && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                && aq.OrganizationProessId == OrganizationProcessId
        //                && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                && pck.InternalAuditPlanId==PlanId
        //                  select new CreateOrEditAuditQuestionDto
        //                  {
        //                      Id = aq.Id,
        //                      Description = aq.Description,
        //                      FindingId = aq.FindingId,
        //                      ReportFinding = aq.ReportFinding,
        //                      FilePath = aq.FilePath,
        //                      QuestionId = aq.QuestionId,
        //                      InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                      ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                      OrganizationProessId = aq.OrganizationProessId,
        //                      CreatorUserId = aq.CreatorUserId,
        //                      LastModifierUserId = aq.LastModifierUserId

        //                  }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else if (flow == "Previous")
        //    {
        //        getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                             join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                             join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                             where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                             select clq).FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();


        //        // commented by asim on 12-30-2021 because change in next and prev logic
        //        //(from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //        //                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //        //                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //        //                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //        //                                 && clq.Id < id
        //        //                                 select clq).ToList().LastOrDefault() ?? new ChecklistQuestion();
        //        //(from up in getChecklistQuestion
        //        //                                     join clr in _checklistQuestionOrganizationProcessRepository.GetAll() on up.Id equals clr.ChecklistQuestionId
        //        //                                     where up.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //        //                                     && up.Id < id
        //        //                                     select up).ToList().LastOrDefault() ?? new ChecklistQuestionDto();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId < ChecklistSubClauseId).ToList().LastOrDefault() ?? new ChecklistQuestion();

        //        //}
        //        if (CLC == 0)
        //        {
        //            CLC = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                   join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                   join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                   where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                   && clq.Id < id
        //                   select clq).ToList().Count + 1;
        //        }
        //        AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                  join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id 
        //                  where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                  && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                && aq.OrganizationProessId == OrganizationProcessId
        //                && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                && pck.InternalAuditPlanId==PlanId
        //                  select new CreateOrEditAuditQuestionDto
        //                  {
        //                      Id = aq.Id,
        //                      Description = aq.Description,
        //                      FindingId = aq.FindingId,
        //                      ReportFinding = aq.ReportFinding,
        //                      FilePath = aq.FilePath,
        //                      QuestionId = aq.QuestionId,
        //                      InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                      ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                      OrganizationProessId = aq.OrganizationProessId,
        //                      CreatorUserId = aq.CreatorUserId,
        //                      LastModifierUserId = aq.LastModifierUserId


        //                  }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else
        //    {
        //        if (id == 0)
        //        {
        //            getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                                 select clq).FirstOrDefault() ?? new ChecklistQuestion();
        //            if (getChecklistQuestionForEditOutput.Id != 0)
        //            {
        //                AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                           join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                           where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                           && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                         && aq.OrganizationProessId == OrganizationProcessId
        //                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                         && pck.InternalAuditPlanId == PlanId
        //                           select new CreateOrEditAuditQuestionDto
        //                          {
        //                              Id = aq.Id,
        //                              Description = aq.Description,
        //                              FindingId = aq.FindingId,
        //                              ReportFinding = aq.ReportFinding,
        //                              FilePath = aq.FilePath,
        //                              QuestionId = aq.QuestionId,
        //                              InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                              ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                              OrganizationProessId = aq.OrganizationProessId,
        //                              CreatorUserId = aq.CreatorUserId,
        //                              LastModifierUserId = aq.LastModifierUserId
        //                          }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //            }
        //            else
        //            {
        //                AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                           join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                           where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                           && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                         && aq.OrganizationProessId == OrganizationProcessId
        //                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                         && pck.InternalAuditPlanId == PlanId
        //                           select new CreateOrEditAuditQuestionDto
        //                          {
        //                              Id = aq.Id,
        //                              Description = aq.Description,
        //                              FindingId = aq.FindingId,
        //                              ReportFinding = aq.ReportFinding,
        //                              FilePath = aq.FilePath,
        //                              QuestionId = aq.QuestionId,
        //                              InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                              ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                              OrganizationProessId = aq.OrganizationProessId,
        //                              CreatorUserId = aq.CreatorUserId,
        //                              LastModifierUserId = aq.LastModifierUserId
        //                          }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //            }
        //        }
        //        else
        //        {
        //            getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                                 select clq).FirstOrDefault();
        //            AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                       join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                       where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                       && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                     && aq.OrganizationProessId == OrganizationProcessId
        //                     && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                     && pck.InternalAuditPlanId == PlanId
        //                       select new CreateOrEditAuditQuestionDto
        //                      {
        //                          Id = aq.Id,
        //                          Description = aq.Description,
        //                          FindingId = aq.FindingId,
        //                          ReportFinding = aq.ReportFinding,
        //                          FilePath = aq.FilePath,
        //                          QuestionId = aq.QuestionId,
        //                          InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                          ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                          OrganizationProessId = aq.OrganizationProessId,
        //                          CreatorUserId = aq.CreatorUserId,
        //                          LastModifierUserId = aq.LastModifierUserId
        //                      }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();

        //        }
        //    }
        //    // var question = getChecklistQuestion.Distinct();
        //    // CLQ =(from up in question
        //    //       join clr in _checklistQuestionOrganizationProcessRepository.GetAll() on up.Id equals clr.ChecklistQuestionId
        //    //       where up.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId==OrganizationProcessId
        //    //       select up).Count();
        //    //AQ = _auditQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.OrganizationProessId== OrganizationProcessId).Count();

        //    //if (flow == "Next")
        //    //{
        //    //    CLC = CLC + 1;
        //    //}
        //    //else if (flow == "Previous")
        //    //{
        //    //    CLC = CLC - 1;
        //    //}


        //    if (AuditQ.Id != null)
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            //  CLQ = CLQ,
        //            // AQ = AQ,
        //            //  CLC = CLC,
        //            OrganizationProessId = OrganizationProcessId
        //        };
        //        return PartialView(model);
        //    }
        //    else
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            OrganizationProessId = OrganizationProcessId,

        //            CLQ = CLQ,
        //            AQ = AQ

        //        };
        //        return PartialView(model);
        //    }

        //}


        [HttpPost]
        public async Task<ViewComponentResult> AddEditQuestionProcessVC(int id, int OrganizationProcessId, int PlanId,
    int ChecklistSubClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {

            return ViewComponent("AddEditQuestionProcess", new { id, OrganizationProcessId, PlanId, ChecklistSubClauseId, InternalAuditPlanChecklistId, flow , CLC });


        }


        [HttpPost]
        public async Task<ViewComponentResult> GetPrevAndNextProcessVC(int id, int ChecklistSubClauseId, int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {

            return ViewComponent("GetPrevAndNextClause", new { id = id, ChecklistSubClauseId, ChecklistMasterClauseId, InternalAuditPlanChecklistId });


        }

        public class DistinctAuthor : IEquatable<DistinctAuthor>
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }

            public bool Equals(DistinctAuthor other)
            {
                if (FirstName == other.FirstName && LastName == other.LastName)
                    return true;

                return false;
            }

            public override int GetHashCode()
            {
                int hashFirstName = FirstName == null ? 0 : FirstName.GetHashCode();
                int hashLastName = LastName == null ? 0 : LastName.GetHashCode();

                return hashFirstName ^ hashLastName;
            }
        }


     

        public class Masters
        {
            public string MasterName { get; set; }
            public int MasterId { get; set; }
            public string MasterGuid { get; set; }
            public bool HasCommunications { get; set; }

            public List<Clauses> Clauses { get; set; }

        }
        public class Clauses
        {
            public string ClauseName { get; set; }
            public int ClauseId { get; set; }
            public string ClauseGuid { get; set; }
            public bool HasCommunications { get; set; }

            public List<Ques> Questions { get; set; }

        }
        public class Ques
        {
            public string Question { get; set; }
            public int QId { get; set; }
            public string QuestionGuid { get; set; }
        }
        public class OrganizationP
        {
            public List<Clauses> SubClause { get; set; }
            public string ProcessName { get; set; }
            public int ProcessId { get; set; }
            public int PlanchecklistId { get; set; }
            public bool HasCommunications { get; set; }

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
            return await _internalAuditPlansAppService.GetAuditorsUserList(id);
        }

        public async Task<List<UserListDto>> GetAuditTeams(int id)
        {
            return await _internalAuditPlansAppService.GetAuditTeamUserList(id);
        }

        public async Task<List<string>> GetDepartments(int id)
        {
            return await _internalAuditPlansAppService.GetDepartmentsNames(id);
        }
        public async Task<List<string>> GetCriteria(int id)
        {
            return await _internalAuditPlansAppService.GetCriteriaNames(id);
        }

    
        public async Task<ActionResult> AuditPlanReport(int id)
        {
            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
            var data = await _internalAuditPlansAppService.GetPlanActivitiesForReport(id);
            var internalAuditSchedules = await _internalAuditPlansAppService.GetAuditPlanReportData(id, AbpSession.UserId, AbpSession.TenantId);

            // Null check - return error view if plan data not found
            if (internalAuditSchedules == null)
            {
                return RedirectToAction("Index", new { error = "Audit plan not found" });
            }

            internalAuditSchedules.LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync();

            // Ensure InternalAuditPlan is not null before setting activities
            if (internalAuditSchedules.InternalAuditPlan != null)
            {
                internalAuditSchedules.InternalAuditPlan.InternalAuditActivities = data ?? new List<InternalAuditActivityDto>();
            }

            var report = new PredefinedReports.AuditPlanReport();
            report.DataSource = new List<GetInternalAuditScheduleForViewDto> { internalAuditSchedules };
           
            report.Parameters["Culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            // Example result: "en" or "ar"

            if (culture == "en")
            {

                return View(report);
            }
            else if(culture == "ar")
            {
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
                
                return View(report);
            }
            
                return View(report);
        }

        public async Task<string> GetAuditTeamsReport(int id)
        {
            var userNames = await _internalAuditPlansAppService.GetAuditTeamNames(id);
            return string.Join(", ", userNames);
        }
        public async Task<string> GetAuditorsReport(int id)
        {
            var userAuditor = await _internalAuditPlansAppService.GetAuditorsNames(id);
            return string.Join(", ", userAuditor);
        }
        public async Task<ActionResult> SendEmail()
        {
            ViewBag.UserList = await _internalAuditPlansAppService.UserListWithDepartmentEmail();

            return PartialView("_SendEmail");

        }

        #region Audit Question JSON Operations

        // ============================================
        // File Upload Operations
        // ============================================

        [HttpPost]
        public async Task<JsonResult> UploadQuestionFile(IFormFile file, int checklistId, int planId, string questionGuid)
        {
            try
            {
                var input = new UploadQuestionFileInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    InternalAuditPlanId = planId,
                    QuestionGuid = questionGuid,
                    File = file
                };

                var result = await _auditQuestionJsonAppService.UploadQuestionFile(input);
                return Json(new { success = true, data = result, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> UploadFindingFile(IFormFile file, int checklistId, int planId, string questionGuid, string findingGuid)
        {
            try
            {
                var input = new UploadFindingFileInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    InternalAuditPlanId = planId,
                    QuestionGuid = questionGuid,
                    FindingGuid = findingGuid,
                    File = file
                };

                var result = await _auditQuestionJsonAppService.UploadFindingFile(input);
                return Json(new { success = true, data = result, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> UploadCommunicationFile(IFormFile file, int checklistId, int planId, string questionGuid, string chatGuid)
        {
            try
            {
                var input = new UploadCommunicationFileInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    InternalAuditPlanId = planId,
                    QuestionGuid = questionGuid,
                    ChatGuid = chatGuid,
                    File = file
                };

                var result = await _auditQuestionJsonAppService.UploadCommunicationFile(input);
                return Json(new { success = true, data = result, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================
        // File Delete Operations (Hard Delete)
        // ============================================

        [HttpPost]
        public async Task<JsonResult> DeleteQuestionFile(int checklistId, string questionGuid, string fileGuid, string filePath)
        {
            try
            {
                var input = new DeleteQuestionFileInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    QuestionGuid = questionGuid,
                    FileGuid = fileGuid,
                    FilePath = filePath
                };

                await _auditQuestionJsonAppService.DeleteQuestionFile(input);
                return Json(new { success = true, message = L("SuccessfullyDeleted") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteFindingFile(int checklistId, string questionGuid, string findingGuid, string fileGuid, string filePath)
        {
            try
            {
                var input = new DeleteFindingFileInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    QuestionGuid = questionGuid,
                    FindingGuid = findingGuid,
                    FileGuid = fileGuid,
                    FilePath = filePath
                };

                await _auditQuestionJsonAppService.DeleteFindingFile(input);
                return Json(new { success = true, message = L("SuccessfullyDeleted") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteCommunicationFile(int checklistId, string questionGuid, string chatGuid, string fileGuid, string filePath)
        {
            try
            {
                var input = new DeleteCommunicationFileInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    QuestionGuid = questionGuid,
                    ChatGuid = chatGuid,
                    FileGuid = fileGuid,
                    FilePath = filePath
                };

                await _auditQuestionJsonAppService.DeleteCommunicationFile(input);
                return Json(new { success = true, message = L("SuccessfullyDeleted") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================
        // Communication Operations
        // ============================================

        [HttpPost]
        public async Task<JsonResult> AddCommunication([FromBody] AddCommunicationInput input)
        {
            try
            {
                var result = await _auditQuestionJsonAppService.AddCommunication(input);
                return Json(new { success = true, data = result, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Add communication with file attachments using FormData
        /// This endpoint is used when files are attached to the communication
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> AddCommunicationWithFiles(
            int internalAuditPlanChecklistId,
            string questionGuid,
            string receiverId,
            string message,
            bool requestMoreInfo,
            List<IFormFile> files)
        {
            try
            {
                // Parse receiverId to long? (nullable for broadcast messages)
                long? parsedReceiverId = null;
                if (!string.IsNullOrEmpty(receiverId) && long.TryParse(receiverId, out long rid) && rid > 0)
                {
                    parsedReceiverId = rid;
                }

                var input = new AddCommunicationInput
                {
                    InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
                    QuestionGuid = questionGuid,
                    ReceiverId = parsedReceiverId,
                    Message = message,
                    Files = files
                };

                var result = await _auditQuestionJsonAppService.AddCommunication(input);
                return Json(new { success = true, data = result, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> EditCommunication([FromBody] EditCommunicationInput input)
        {
            try
            {
                await _auditQuestionJsonAppService.EditCommunication(input);
                return Json(new { success = true, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteCommunication([FromBody] DeleteCommunicationInput input)
        {
            try
            {
                await _auditQuestionJsonAppService.DeleteCommunication(input);
                return Json(new { success = true, message = L("SuccessfullyDeleted") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> MarkCommunicationAsRead([FromBody] MarkCommunicationAsReadInput input)
        {
            try
            {
                await _auditQuestionJsonAppService.MarkCommunicationAsRead(input);
                return Json(new { success = true, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> ApproveCommunication([FromBody] ApproveCommunicationInput input)
        {
            try
            {
                await _auditQuestionJsonAppService.ApproveCommunication(input);
                return Json(new { success = true, message = L("ApprovedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> RejectCommunication([FromBody] RejectCommunicationInput input)
        {
            try
            {
                await _auditQuestionJsonAppService.RejectCommunication(input);
                return Json(new { success = true, message = L("RejectedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetCommunications(int checklistId, string questionGuid)
        {
            try
            {
                var input = new GetCommunicationsInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    QuestionGuid = questionGuid
                };

                var result = await _auditQuestionJsonAppService.GetCommunications(input);
                return Json(new { success = true, data = result.Communications });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================
        // Finding Operations
        // ============================================

        [HttpPost]
        public async Task<JsonResult> AddFinding([FromBody] AddFindingToJsonInput input)
        {
            try
            {
                var result = await _auditQuestionJsonAppService.AddFinding(input);
                return Json(new { success = true, data = result, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> UpdateFinding([FromBody] UpdateFindingInJsonInput input)
        {
            try
            {
                await _auditQuestionJsonAppService.UpdateFinding(input);
                return Json(new { success = true, message = L("SavedSuccessfully") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteFinding([FromBody] DeleteFindingFromJsonInput input)
        {
            try
            {
                await _auditQuestionJsonAppService.DeleteFinding(input);
                return Json(new { success = true, message = L("SuccessfullyDeleted") });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetFindings(int checklistId, string questionGuid)
        {
            try
            {
                var input = new GetFindingsInput
                {
                    InternalAuditPlanChecklistId = checklistId,
                    QuestionGuid = questionGuid
                };

                var result = await _auditQuestionJsonAppService.GetFindings(input);
                return Json(new { success = true, data = result.Findings });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion


        public static string CalculateCurrentStatus(QuesDto question)
        {
            // Rule 1: No communications = NotStarted
            if (question.Communications == null || question.Communications.Count == 0)
            {
                return "NotStarted";
            }

            // Rule 2: Check if there's a file in recent communication
            var recentCommunication = question.Communications
                .OrderByDescending(c => c.SentDate)
                .FirstOrDefault();

            var hasRecentFile = recentCommunication?.IsFileAttached == true;
            var hasApprovedFile = question.Files?.Any(f => f.ApprovalStatus == "Approved") == true;
            var hasRejectedFile = question.Files?.Any(f => f.ApprovalStatus == "Rejected") == true;

            // Rule 3: If file exists and approved = Compliant
            if (hasApprovedFile)
            {
                return "Compliant";
            }

            // Rule 4: If file exists and rejected = NonCompliant
            if (hasRejectedFile)
            {
                return "NonCompliant";
            }

            // Rule 5: If file attached but not reviewed = AwaitingReview
            if (hasRecentFile)
            {
                var recentFile = question.Communications
                    .SelectMany(c => c.Attachments)
                    .Where(a => a != null)
                    .OrderByDescending(a => a.UploadedDate)
                    .FirstOrDefault();

                if (recentFile?.ApprovalStatus == "Pending")
                {
                    return "AwaitingReview";
                }
            }

            // Rule 6: If communications exist but no file = InDiscussion
            if (question.Communications.Count > 0 && !hasRecentFile)
            {
                return "InDiscussion";
            }

            // Rule 7: If resolved
            if (!string.IsNullOrEmpty(question.ResolutionType))
            {
                return question.ResolutionType == "Accepted" ? "ResolvedCompliant" : "ResolvedNonCompliant";
            }

            return "NotStarted";
        }

        public static void UpdateStatus(QuesDto question, string newStatus, string changedBy, string notes = null)
        {
            // Add to history
            question.StatusHistory.Add(new StatusHistoryDto
            {
                Status = newStatus,
                ChangedBy = changedBy,
                ChangedDate = DateTime.Now,
                Notes = notes
            });

            // Update current status
            question.CurrentStatus = newStatus;

            // Handle specific status changes
            switch (newStatus)
            {
                case "Compliant":
                    question.ResolutionType = "Accepted";
                    question.ResolvedBy = changedBy;
                    question.ResolvedDate = DateTime.Now;
                    break;

                case "NonCompliant":
                    question.ResolutionType = "Rejected";
                    question.ResolvedBy = changedBy;
                    question.ResolvedDate = DateTime.Now;
                    break;

                case "Resolved":
                    question.ResolvedBy = changedBy;
                    question.ResolvedDate = DateTime.Now;
                    break;
            }
        }

        public static void ReviewFile(QuesDto question, string fileId, string approvalStatus,
            string reviewedBy, string rejectionReason = null)
        {
            // Find the file in communications
            foreach (var comm in question.Communications)
            {
                var file = comm.Attachments?.FirstOrDefault(f => f.Id == fileId);
                if (file != null)
                {
                    file.ApprovalStatus = approvalStatus;
                    file.ReviewedBy = reviewedBy;
                    file.ReviewDate = DateTime.Now;
                    file.RejectionReason = approvalStatus == "Rejected" ? rejectionReason : null;

                    // Update communication
                    comm.FileApprovalStatus = approvalStatus;
                    comm.FileReviewDate = DateTime.Now;
                    comm.FileReviewedBy = reviewedBy;

                    // Update question status
                    var newStatus = approvalStatus == "Approved" ? "Compliant" : "NonCompliant";
                    UpdateStatus(question, newStatus, reviewedBy,
                        $"File {approvalStatus.ToLower()}: {file.FileName}");

                    break;
                }
            }
        }


      
       

        // ============================================
        // Audit Communication Controller Methods
        // ============================================

        /// <summary>
        /// GET: Modal for starting communication on selected questions
        /// </summary>
        [HttpGet]
        public async Task<PartialViewResult> StartCommunicationModal(string questionGuids)
        {
            // Parse question GUIDs
            var guids = questionGuids?.Split(',').ToList() ?? new List<string>();

            ViewBag.QuestionGuids = guids;
            ViewBag.CurrentUserId = AbpSession.UserId;
            ViewBag.CurrentUserName = $"{_userManager.GetUserById((long)AbpSession.UserId).Name} {_userManager.GetUserById((long)AbpSession.UserId).Surname}";

            return PartialView("_StartCommunicationModal");
        }

        /// <summary>
        /// POST: Start communication on a question
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> StartCommunication([FromBody] StartCommunicationInput input)
        {
            try
            {
                var result = await _internalAuditPlansAppService.StartCommunication(input);
                return Json(new AjaxResponse(result));
            }
            catch (Exception ex)
            {
                Logger.Error("Error starting communication", ex);
                return Json(new AjaxResponse(new ErrorInfo("Error starting communication: " + ex.Message)));
            }
        }

        /// <summary>
        /// GET: Get communication thread for a question
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetCommunications(int auditPlanId, int checklistType, string questionGuid)
        {
            try
            {
                var input = new GetCommunicationsInput
                {
                    AuditPlanId = auditPlanId,
                    ChecklistType = checklistType,
                    QuestionGuid = questionGuid
                };

                var result = await _internalAuditPlansAppService.GetCommunications(input);
                return Json(new AjaxResponse(result));
            }
            catch (Exception ex)
            {
                Logger.Error("Error getting communications", ex);
                return Json(new AjaxResponse(new ErrorInfo("Error getting communications: " + ex.Message)));
            }
        }

        /// <summary>
        /// POST: Review and approve/reject file attachment
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> ReviewFile([FromBody] ReviewFileInput input)
        {
            try
            {
                var result = await _internalAuditPlansAppService.ReviewFile(input);
                return Json(new AjaxResponse(result));
            }
            catch (Exception ex)
            {
                Logger.Error("Error reviewing file", ex);
                return Json(new AjaxResponse(new ErrorInfo("Error reviewing file: " + ex.Message)));
            }
        }

        /// <summary>
        /// POST: Resolve question as Compliant or NonCompliant
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> ResolveQuestion([FromBody] ResolveQuestionInput input)
        {
            try
            {
                var result = await _internalAuditPlansAppService.ResolveQuestion(input);
                return Json(new AjaxResponse(result));
            }
            catch (Exception ex)
            {
                Logger.Error("Error resolving question", ex);
                return Json(new AjaxResponse(new ErrorInfo("Error resolving question: " + ex.Message)));
            }
        }




        // Request Models
        public class StartCommunicationRequest
        {
            public int AuditPlanId { get; set; }
            public int ChecklistType { get; set; }
            public string QuestionGuid { get; set; }
            public string Message { get; set; }
            public int SenderId { get; set; }
            public string SenderName { get; set; }
            public string SenderRole { get; set; }
            public List<CommunicationFileDto> Attachments { get; set; }
        }

        public class FileReviewRequest
        {
            public int AuditPlanId { get; set; }
            public string ChecklistType { get; set; }
            public string QuestionGuid { get; set; }
            public string FileId { get; set; }
            public string ApprovalStatus { get; set; } // "Approved" or "Rejected"
            public string ReviewedBy { get; set; }
            public string RejectionReason { get; set; }
        }

        public class ResolveQuestionRequest
        {
            public int AuditPlanId { get; set; }
            public string ChecklistType { get; set; }
            public string QuestionGuid { get; set; }
            public string ResolutionType { get; set; } // "Accept" or "Reject"
            public string ResolvedBy { get; set; }
        }
    }

}