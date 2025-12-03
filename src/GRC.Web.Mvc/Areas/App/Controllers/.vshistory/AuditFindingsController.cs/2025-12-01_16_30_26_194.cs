using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq;
using Abp.Organizations;
using Abp.Runtime.Security;
using Abp.UI;
using Azure;
using Azure.AI.OpenAI;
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


        public async Task<PartialViewResult> CreateOrEditModal(int isReportRefresh, int? id, int qId, string SubClauseText, int? AuditScheduleId, int? InternalAuditChecklistId, int?  ChecklistType,int? OrganizationProcessId,bool Isview, int? planId=0)
        {
            GetAuditFindingForEditOutput getAuditFindingForEditOutput;


            List<AuditFindingOrganizationUnitLookupTableDto> Department1;
            List<AuditFindingOrganizationUnitLookupTableDto> AuditCriteria;
            if (id.HasValue)
            {
                getAuditFindingForEditOutput = await _auditFindingsAppService.GetAuditFindingForEdit(new EntityDto { Id = (int)id }, planId =planId, Isview= Isview);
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
                        Requirement = SubClauseText,
                        InternalAuditChecklistId= InternalAuditChecklistId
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




        public async Task GetStatement(string standard, string clause, string observation)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";

            var trendValue = Trend == "fal fa-arrow-alt-up" ? "Upward" : Trend == "fal fa-arrow-alt-down" ? "Downward" : "Neutral";
            var aiPrompt = L("AIRiskManagementSummaryPrompt") + " " +
                          L("RiskConcern") + ": " + Hazard.Trim() + ", " +
                          L("BaseRiskRating") + ": " + Inherent + ", " +
                          L("ResidualRiskRating") + ": " + Residual + ", " +
                          L("Trend") + ": " + trendValue + ", " +
                          L("ControlEffectiveness") + ": " + Control.Trim() + ", " +
                          L("OpenTasks") + ": " + Task.Trim() + ".";

            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(
            new UserChatMessage(aiPrompt)
        );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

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
        public async Task<JsonResult> UploadFile(CreateOrEditAuditFindingDto model)
        {

            var auditFinding = ObjectMapper.Map<CreateOrEditAuditFindingDto>(await _auditFindingsAppService.CreateOrEdit(model));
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