using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq;
using Abp.Organizations;
using Abp.Runtime.Security;
using Abp.UI;
using OpenAI;
using System.ClientModel;
using GRC.Authorization;
using GRC.Configuration;
using GRC.Inspection.Dtos;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.LookUps;
using GRC.Web.Areas.App.Models.AuditFindings;
using GRC.Web.Controllers;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class AuditFindingsController : GRCControllerBase
    {
        private readonly IAuditFindingsAppService _auditFindingsAppService;
        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IConfigurationRoot _appConfiguration;

        public IAsyncQueryableExecuter AsyncQueryableExecuter
        {
            get;
            set;
        }
        public AuditFindingsController(IAppConfigurationAccessor configurationAccessor,IRepository<ProjectFile> projectFileRepository,IRepository<Project> projectRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository,IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IAuditFindingsAppService auditFindingsAppService)
        {
            _projectFileRepository = projectFileRepository;
            _projectRepository = projectRepository;
            _appConfiguration = configurationAccessor.Configuration;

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


        public async Task<PartialViewResult> CreateOrEditModal(int isReportRefresh, int? id, int qId, string SubClauseText, int? AuditScheduleId, int? InternalAuditChecklistId, int?  ChecklistType,int? OrganizationProcessId,bool Isview, int? planId=0, string questionGuid = null)
        {
            GetAuditFindingForEditOutput getAuditFindingForEditOutput;


            List<AuditFindingOrganizationUnitLookupTableDto> Department1;
            List<AuditFindingOrganizationUnitLookupTableDto> AuditCriteria;

            // Check if this is JSON-based or database-based checklist
            // Use planId to find the checklist
            bool isJsonBased = await _auditFindingsAppService.IsJsonBasedChecklist(planId);

            if (id.HasValue || (isJsonBased && !string.IsNullOrEmpty(questionGuid) && Isview))
            {
                // Load existing finding
                if (isJsonBased)
                {
                    // JSON-based: Use QuestionGuid to load from JSON
                    if (string.IsNullOrEmpty(questionGuid))
                    {
                        throw new UserFriendlyException("QuestionGuid is required for JSON-based findings");
                    }
                    getAuditFindingForEditOutput = await _auditFindingsAppService.GetJsonBasedFindingForEdit(questionGuid, planId, InternalAuditChecklistId);
                }
                else
                {
                    // Database-based: Use ID to load from database (existing logic)
                    getAuditFindingForEditOutput = await _auditFindingsAppService.GetAuditFindingForEdit(new EntityDto { Id = (int)id }, planId =planId, Isview= Isview);
                }
            }
            else
            {
                // Creating new finding
                getAuditFindingForEditOutput = new GetAuditFindingForEditOutput
                {
                    AuditFinding = new CreateOrEditAuditFindingDto
                    {
                        InternalAuditPlanId = planId,
                        ChecklistQuestionId = qId,
                        OrganizationProcessId= OrganizationProcessId,
                        Requirement = SubClauseText,
                        InternalAuditChecklistId= InternalAuditChecklistId
                    }
                };
            }

            // Store questionGuid in ViewBag for passing to save action
            ViewBag.QuestionGuid = questionGuid;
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
                   MyFiles=getAuditFindingForEditOutput.MyFiles,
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
                   InternalAuditChecklistId = InternalAuditChecklistId

            };

				return PartialView("_CreateOrEditModal", viewModel);
			}




        //public async Task GetStatement(string standard, string clause, string observation)
        //{

        //    var response = Response;
        //    response.Headers.Add("Content-Type", "text/event-stream");



        //    string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
        //    string key = _appConfiguration["AzureOpenAI:Key"];
        //    ChatClient chatClient = null; // was AzureOpenAIClient

        //    try
        //    {
        //        chatClient = new ChatClient(credential: new ApiKeyCredential(key), model: deployment, options: new OpenAIClientOptions { Endpoint = new Uri(endpoint) });
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
        //    string FinishReason = "stop";


            

        //    ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(
        //    new UserChatMessage(aiPrompt)
        //);

        //    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
        //    {
        //        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        //        {
        //            await response.WriteAsync($"data: {FinishReason}C\n\n");

        //            await response.Body.FlushAsync();
        //            await response.CompleteAsync();

        //        }
        //        else
        //        {
        //            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
        //            {

        //                if (!string.IsNullOrWhiteSpace(contentPart.Text))
        //                {
        //                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
        //                    await response.Body.FlushAsync();


        //                }


        //            }
        //        }
        //    }


        //}

        public async Task GetStatement(
        string standard, string clause, string observation,
         bool IncludeExamples = true)
        {
            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");

            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            var deployment = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";
            ChatClient chatClient = null;

            try
            {
                chatClient = new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deployment,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });
            }
            catch (Exception ex)
            {
                await response.WriteAsync($"data: ERROR: Failed to initialize OpenAI client: {ex.Message}\n\n");
                await response.Body.FlushAsync();
                await response.CompleteAsync();
                return;
            }
            string FinishReason = "stop";

            // Build the AI prompt dynamically
            var aiPrompt = BuildNonConformityPrompt(
                standard,
             //   ClauseReference,
                clause,
                observation,
                IncludeExamples);

            // Create chat messages
            var messages = new ChatMessage[]
            {
            new SystemChatMessage(
                "You are an expert audit professional specializing in writing Nonconformity Statements. " +
                "Your task is to generate professional, well-written, concise yet comprehensive " +
                "Nonconformity Statements based on provided audit evidence. " +
                "You MUST format your response exactly as: 'DRAFT NON-CONFORMITY' followed by " +
                "'Non-Conformity Statement OPTION 1:', 'OPTION 2:', and optionally 'OPTION 3:'. " +
                "Do not include any additional text, explanations, or commentary before or after these options. " +
                "If the evidence is not related to the requirement (no direct/indirect link), state this instead."
            ),
            new UserChatMessage(aiPrompt)
            };

            // Get streaming response
            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(messages);

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");
                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                    break;
                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {
                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();
                        }
                    }
                }
            }
        }

        private string BuildNonConformityPrompt(
            string auditStandard,
            //     string clauseReference,
            string requirementDescription,
            string observedSituation,
            bool includeExamples)
        {
            // Start building the prompt
            var prompt = $"Select Audit Standard: {auditStandard}\n" +
                        //$"Clause Reference Number: {clauseReference}\n" +
                        "*Requirement Description from the Standard:\n" +
                        $"{requirementDescription}\n" +
                        "*Observed Non-Conformity Situation:\n" +
                        $"{observedSituation}";

            // Add examples if requested
            if (includeExamples)
            {
                prompt += "\n\nHere are some sample examples of good NC Statements:\n\n" +
                         @"Example 1 (ISO 9001:2015 Clause 7.5):
Contrary to ISO 9001:2015 clause 7.5 Documented information, the organization has failed to maintain the integrity of its documented information and ensure its availability, as required by its own process and the standard. This is evidenced by:
Lack of Availability: The approved organization charts for the Jeddah and Dammam locations were not available in the designated official document management system (Sofidya), making them inaccessible at their point of need.
Failure to Ensure Integrity: Discrepancies exist between the approval dates recorded within the documents themselves and the approval dates registered in the Sofidya DMS for multiple documented procedures (e.g., PG-23, PG-20, PF-15). This creates uncertainty about the valid approval status and current revision of these documents.
Ineffective Authorization Control: The systematic assignment of the roles of preparer, reviewer, and approver to a single individual for multiple documents fails to ensure appropriate review and authorization, undermining the intent of the control process.

Example 2 (ISO 14001:2015 Clause 6.1.2):
The organization has established a process for identifying environmental aspects but has failed to define and apply criteria for determining their significance. Consequently, a valid list of significant environmental aspects has not been determined, and communication of these significant aspects to relevant levels and functions of the organization has not occurred. This is contrary to ISO 14001:2015 Clause: 6.1.2 Environmental aspects, which requires that ""within the defined scope of the EMS, the organization shall determine the environmental aspects of its activities, products and services ...... The organization shall determine those aspects that have or can have a significant environmental impact, i.e., significant environmental aspects by using established criteria …… The organization shall communicate its significant environmental aspects among the various levels and functions of the organization, as appropriate"".

Example 3 (ISO 14001:2015 Clause 9.1.1):
Contrary to clause 9.1.1 of ISO 14001:2015 that requires the organization to ensure that calibrated or verified monitoring and measurement equipment is used and maintained, as appropriate, the organization failed to ensure that calibrated monitoring equipment was used for environmental monitoring. A non-calibrated sound level meter was used for noise level monitoring at the Dammam facility. Since the accuracy of the equipment cannot be demonstrated, the validity of the noise monitoring data is unreliable. This may prevent the organization from accurately evaluating its environmental performance against legal, regulatory, or other compliance obligations related to noise emissions.";
            }

            return prompt;
        }

        public async Task<IActionResult> ViewFile(string url, string ext)
        {

            if (ext == ".docx" || ext == ".xlsx" || ext == ".pptx")
            {

                return View(model: url);
            }
            else
            {
                var file = await _auditFindingsAppService.DownloadDocument(url);

                return File(file.Item1, file.Item2);

            }
        }

        public async Task<IActionResult> DownloadFile(string url)
        {
            var file = await _auditFindingsAppService.DownloadDocument(url);

            return File(file.Item1, file.Item2);
        }

        [HttpPost]
        public async Task<JsonResult> UploadFile(CreateOrEditAuditFindingDto model, string questionGuid = null)
        {
            // Pass questionGuid to AppService for JSON-based finding routing
            var auditFinding = ObjectMapper.Map<CreateOrEditAuditFindingDto>(await _auditFindingsAppService.CreateOrEdit(model, questionGuid));
            int projectId;
            string projectname = string.Empty;
            var projectChk = _projectRepository.GetAll().Where(c => c.Name=="Audits").ToList();
            if (projectChk.Count() == 0)
            {
                var ou = _organizationUnitRepository.FirstOrDefault(c => c.Id == model.OrganizationUnitId);
                var project = (from pf in _projectRepository.GetAll()
                               where pf.Name.Contains(ou.DisplayName)
                               select pf).FirstOrDefault();

                var project1 = new Project();
                project1.Name = "Audits";
                project1.Icon = "fas fa-folder text-warning";
                if (AbpSession.TenantId != null)
                {
                    project1.TenantId = (int?)AbpSession.TenantId;
                }
                project.ParentId = project.Id;
                project1.Code = await GetNextChildCodeAsync(project.ParentId);
                project1.AccessType = 2;
                project1.Type = 3;
                projectId = await _projectRepository.InsertAndGetIdAsync(project1);
            }
            else
            {
                projectId = (from pf in _projectRepository.GetAll()
                               where pf.Name.Contains("Audits")
                               select pf.Id).FirstOrDefault();
            }
               

            if (Request.Form.Files.Count > 0)
            {
                foreach (var itm in Request.Form.Files)
                {
                    ProjectFile Pf = new ProjectFile();
                    var file = itm;

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    var URL = await _auditFindingsAppService.UploadDocument(file, "AuditPlan/" + model.InternalAuditPlanId + "/" + model.ChecklistQuestionId);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
                    Pf.ContentType = file.ContentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.FileSize = file.Length;
                    Pf.RecordId = (int)auditFinding.Id; //subfolders.FirstOrDefault().Project.Id;
                    //Pf.DocumentTemplateType = obj.DocumentTemplateType;
                    //Pf.OrganizationUnitId = obj.OrganizationUnitId;
                    //Pf.DocumentCategoryId = obj.DocumentCategoryId;
                    //Pf.DocumentTypeId = obj.DocumentTypeId;
                    Pf.ProjectId = projectId;
                    Pf.OldProjectId = projectId;
                    Pf.Hierarchy = "AuditPlan";
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;
                    //    Pf.DocumentNo = obj.DocumentNo;
                    //  Pf.Version = "1";
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.InternalAuditPlan;
                    if (AbpSession.TenantId != null)
                    {
                        Pf.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _projectFileRepository.InsertAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();
       
                }
            }

            return Json(true);
        }

      
        public async Task<JsonResult> DeleteFile(string url)
        {
            var file = await _auditFindingsAppService.DeleteDocument(url);

            return Json(file);
        }
        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }

        public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
        {
            Project project = await GetLastChildOrNullAsync(parentId);
            if (project == null)
            {
                string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync(parentId.Value));
                return Project.AppendCode(parentCode, Project.CreateCode(1));
            }

            return Project.CalculateNextCode(project.Code);
        }
        public virtual async Task<Project> GetLastChildOrNullAsync(int? parentId)
        {
            IOrderedQueryable<Project> queryable = from ou in _projectRepository.GetAll()
                                                   where ou.ParentId == parentId
                                                   orderby ou.Code descending
                                                   select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual async Task<string> GetCodeAsync(int id)
        {
            return (await _projectRepository.GetAsync(id)).Code;
        }
        public ActionResult GetAttachments(int Id)
        {
            //var data = (from caf in _incidentFileRepository.GetAll()
            //            where caf.IncidentId == id
            //            select caf).ToList();
            //Get the images list from repository
            var attachmentsList = new List<AttachmentsModel>();
            //foreach (var itm in data)
            //{
            //    attachmentsList.Add(new AttachmentsModel
            //    {
            //        AttachmentID = itm.Id,
            //        FileName = itm.FileName,
            //        FileSize = itm.FileSize,
            //        FileExtention = itm.FileExtension,
            //        FilePath = itm.FilePath,
            //        Status = itm.Status
            //    });

            //}



            return Json(attachmentsList);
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