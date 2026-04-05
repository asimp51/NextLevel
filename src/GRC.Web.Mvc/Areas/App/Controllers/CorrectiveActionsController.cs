using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.CorrectiveActions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Authorization.Users;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using System.Linq;
using System.IO;
using Abp.Runtime.Session;
using Abp.Domain.Repositories;
using GRC.InternalAudit;
using System.Collections.Generic;
using GRC.Authorization.Users.Dto;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MOC.Dtos;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskHazards;
using OpenAI;
using DevExpress.Data.WizardFramework;
using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using Abp.IO.Extensions;
using Abp.UI;
using DevExpress.DashboardWeb;
using Microsoft.AspNetCore.Http;
using OpenAI.Chat;
using System.ClientModel;
using DevExpress.XtraReports.Native.CodeCompletion;
using GRC.WorkManagement;
using Abp.Organizations;
using Abp.Runtime.Security;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using Abp.BackgroundJobs;
using GRC.CAR.CorrectiveActionNotification;
using Microsoft.VisualBasic;
using System.Net.Mail;
using Twilio.TwiML.Fax;
using System.Text;
using Abp.Net.Mail;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions)]
    public class CorrectiveActionsController : GRCControllerBase
    {
        private readonly ICorrectiveActionsAppService _correctiveActionsAppService;
        private readonly ICorrectiveActionFilesAppService _correctiveActionFilesAppService;
        private readonly IProposedActionCommunicatesAppService _proposedActionCommunicatesAppService;
        private readonly IRCAProposedPersonsAppService _rcaProposedPersonsAppService;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<InternalAuditSchedule, int> _lookup_internalAuditScheduleRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;
        private readonly IRepository<CorrectiveActionFile> _correctiveActionFileRepository;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IAbpSession _session;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IUserEmailer _userEmailer;
        private readonly IEmailSender _emailSender;
        public CorrectiveActionsController(IAbpSession session, IHttpContextAccessor contextAccessor, IRepository<ProjectFile> projectFileRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<Project> projectRepository, IAppConfigurationAccessor configurationAccessor, IRepository<CorrectiveActionFile> correctiveActionFileRepository, IRepository<AuditFinding> auditFindingRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, ICorrectiveActionFilesAppService correctiveActionFilesAppService, TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IRCAProposedPersonsAppService rcaProposedPersonsAppService, IProposedActionCommunicatesAppService proposedActionCommunicatesAppService, ICorrectiveActionsAppService correctiveActionsAppService, IUserEmailer userEmailer, IEmailSender emailSender, IRepository<InternalAuditSchedule, int> lookup_internalAuditScheduleRepository)
        {
            _projectFileRepository = projectFileRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _projectRepository = projectRepository;
            _correctiveActionsAppService = correctiveActionsAppService;
            _proposedActionCommunicatesAppService = proposedActionCommunicatesAppService;
            _rcaProposedPersonsAppService = rcaProposedPersonsAppService;
            _env = env;
            _internalAuditPlanRepository = internalAuditPlanRepository;
            _userManager = userManager;
            _tenantManager = tenantManager;
            _correctiveActionFilesAppService = correctiveActionFilesAppService;
            _auditFindingRepository = auditFindingRepository;
            _correctiveActionFileRepository = correctiveActionFileRepository;
            _appConfiguration = configurationAccessor.Configuration;
            _userEmailer = userEmailer;
            _emailSender = emailSender;
            _contextAccessor = contextAccessor;
            _session = session;
            _lookup_internalAuditScheduleRepository = lookup_internalAuditScheduleRepository;
        }

        public ActionResult Index()
        {
            var model = new CorrectiveActionsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "CorrectiveAction");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;
            var dataSourceStorage = new CustomDataSourceStorage(_contextAccessor, _session);
            // Reinitialize or update your data source here  
            DashboardConfigurator.Default.SetDataSourceStorage(dataSourceStorage);
            return View(workingMode); 
           
        }
        public ActionResult Setup()
        {

            var model = new CorrectiveActionsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions_Create, AppPermissions.Pages_CorrectiveActions_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetCorrectiveActionForEditOutput getCorrectiveActionForEditOutput;

            if (id.HasValue)
            {
                getCorrectiveActionForEditOutput = await _correctiveActionsAppService.GetCorrectiveActionForEdit(new EntityDto { Id = (int)id });
                if (getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakekBy != null && getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakekBy != "")
                {
                    getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakekByList = getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakekBy.Split(',').Select(long.Parse).ToArray();
                }
                if (getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationUsers != null && getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationUsers != "")
                {
                    getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationUserList = getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationUsers.Split(',').Select(long.Parse).ToArray();
                }
                if (getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndApprovedBy != null && getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndApprovedBy != "")
                {
                    getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndApprovedByList = getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndApprovedBy.Split(',').Select(long.Parse).ToArray();
                }
                if (getCorrectiveActionForEditOutput.CorrectiveAction.ChangesCommunicated != null && getCorrectiveActionForEditOutput.CorrectiveAction.ChangesCommunicated != "")
                {
                    getCorrectiveActionForEditOutput.CorrectiveAction.ChangesCommunicatedList = getCorrectiveActionForEditOutput.CorrectiveAction.ChangesCommunicated.Split(',').Select(long.Parse).ToArray();
                }
                if (getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionImplementedUsers != null && getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionImplementedUsers != "")
                {
                    getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionImplementedUserList = getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionImplementedUsers.Split(',').Select(long.Parse).ToArray();
                }
                if (getCorrectiveActionForEditOutput.CorrectiveAction.ActionVerfiedUsers != null && getCorrectiveActionForEditOutput.CorrectiveAction.ActionVerfiedUsers != "")
                {
                    getCorrectiveActionForEditOutput.CorrectiveAction.ActionVerfiedUsersList = getCorrectiveActionForEditOutput.CorrectiveAction.ActionVerfiedUsers.Split(',').Select(long.Parse).ToArray();
                }
            }
            else
            {
                getCorrectiveActionForEditOutput = new GetCorrectiveActionForEditOutput
                {
                    CorrectiveAction = new CreateOrEditCorrectiveActionDto
                    {
                        Status = (int?)Status.ModuleStatusNames.CAR.WaitingForApproval
                    }
                };
                //getCorrectiveActionForEditOutput.CorrectiveAction.ProductionDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.DateOfService = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.DateofProduct = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionDueDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionVerificationDueDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.InvestigationDueDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndApproveDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerificationDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionImplementationDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationDate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.RCADate = DateTime.Now;
                //getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditCorrectiveActionViewModel()
            {
                CorrectiveAction = getCorrectiveActionForEditOutput.CorrectiveAction,
                MyFiles = getCorrectiveActionForEditOutput.MyFiles,

                NCSourceName = getCorrectiveActionForEditOutput.NCSourceName,
                InternalAuditScheduleAuditPurpose = getCorrectiveActionForEditOutput.InternalAuditScheduleAuditPurpose,
                OrganizationUnitDisplayName = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName,
                DocumentManagementDocumentName = getCorrectiveActionForEditOutput.DocumentManagementDocumentName,
                OrganizationUnitDisplayName2 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName2,
                UserName = getCorrectiveActionForEditOutput.UserName,
                OrganizationUnitDisplayName3 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName3,
                UserName2 = getCorrectiveActionForEditOutput.UserName2,
                UserName3 = getCorrectiveActionForEditOutput.UserName3,
                UserName4 = getCorrectiveActionForEditOutput.UserName4,
                UserName5 = getCorrectiveActionForEditOutput.UserName5,
                UserName6 = getCorrectiveActionForEditOutput.UserName6,
                UserName7 = getCorrectiveActionForEditOutput.UserName7,
                UserName8 = getCorrectiveActionForEditOutput.UserName8,
                UserName9 = getCorrectiveActionForEditOutput.UserName9,
                UserName10 = getCorrectiveActionForEditOutput.UserName10,
                UserName11 = getCorrectiveActionForEditOutput.UserName11,
                UserName12 = getCorrectiveActionForEditOutput.UserName12,
                UserName13 = getCorrectiveActionForEditOutput.UserName13,
                UserName14 = getCorrectiveActionForEditOutput.UserName14,
                OrganizationUnitDisplayName4 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName4,
                CorrectiveActionNCSourceList = await _correctiveActionsAppService.GetAllNCSourceForTableDropdown(),
               // CorrectiveActionInternalAuditScheduleList = await _correctiveActionsAppService.GetAllInternalAuditScheduleForTableDropdown(),
                CorrectiveActionInternalAuditScheduleList = await _correctiveActionsAppService.GetAllInternalAuditScheduleForTableDropdown1(),
                CorrectiveActionOrganizationUnitList = await _correctiveActionsAppService.GetAllOrganizationUnitForTableDropdown(),
                CorrectiveActionDocumentManagementList = await _correctiveActionsAppService.GetAllDocumentManagementForTableDropdown(),
                CorrectiveActionUserWithoutDepartmentList = await _correctiveActionsAppService.GetAllUserWithoutForTableDropdown(),
                CorrectiveActionUserList = await _correctiveActionsAppService.UserListWithDepartments(),
                CorrectionActionTakenByUsers = getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakekBy != null ? getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakekBy.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                ChangesCommunicatedList = getCorrectiveActionForEditOutput.CorrectiveAction.ChangesCommunicated != null ? getCorrectiveActionForEditOutput.CorrectiveAction.ChangesCommunicated.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                RCAUserList = getCorrectiveActionForEditOutput.CorrectiveAction.RCAUsers != null ? getCorrectiveActionForEditOutput.CorrectiveAction.RCAUsers.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                CorrectiveActionImplementedUserList = getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionImplementedUsers != null ? getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionImplementedUsers.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                ActionVerfiedUsersList = getCorrectiveActionForEditOutput.CorrectiveAction.ActionVerfiedUsers != null ? getCorrectiveActionForEditOutput.CorrectiveAction.ActionVerfiedUsers.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                CorrectionActionTakekByList = getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakenByIds != null ? getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionActionTakenByIds.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                ReviewAndVerficationUserList = getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationUsers != null ? getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationUsers.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,

            };


            return View(viewModel);
        }


        public async Task<PartialViewResult> CreateOrEditModal(int? id, string subject)
        {
            GetCorrectiveActionForEditOutput getCorrectiveActionForEditOutput;

            getCorrectiveActionForEditOutput = await _correctiveActionsAppService.GetCorrectiveActionForEditRisk(new EntityDto { Id = (int)id });
            if (getCorrectiveActionForEditOutput.CorrectiveAction == null)
            {
                getCorrectiveActionForEditOutput = new GetCorrectiveActionForEditOutput
                {
                    CorrectiveAction = new CreateOrEditCorrectiveActionDto
                    {
                        Status = (int?)Status.ModuleStatusNames.CAR.WaitingForApproval,
                        NCSubject = subject,
                        ModuleId = (int?)Status.ModuleStatusNames.ChatModuleName.Risk,
                        MasterRecordId = id,
                        NCCategoryId = 13
                    }
                };

            }

            var viewModel = new CreateOrEditCorrectiveActionViewModel()
            {
                CorrectiveAction = getCorrectiveActionForEditOutput.CorrectiveAction,
                NCSourceName = getCorrectiveActionForEditOutput.NCSourceName,
                InternalAuditScheduleAuditPurpose = getCorrectiveActionForEditOutput.InternalAuditScheduleAuditPurpose,
                OrganizationUnitDisplayName = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName,
                DocumentManagementDocumentName = getCorrectiveActionForEditOutput.DocumentManagementDocumentName,
                OrganizationUnitDisplayName2 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName2,
                UserName = getCorrectiveActionForEditOutput.UserName,
                OrganizationUnitDisplayName3 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName3,
                UserName2 = getCorrectiveActionForEditOutput.UserName2,
                UserName3 = getCorrectiveActionForEditOutput.UserName3,
                UserName4 = getCorrectiveActionForEditOutput.UserName4,
                UserName5 = getCorrectiveActionForEditOutput.UserName5,
                UserName6 = getCorrectiveActionForEditOutput.UserName6,
                UserName7 = getCorrectiveActionForEditOutput.UserName7,
                UserName8 = getCorrectiveActionForEditOutput.UserName8,
                UserName9 = getCorrectiveActionForEditOutput.UserName9,
                UserName10 = getCorrectiveActionForEditOutput.UserName10,
                UserName11 = getCorrectiveActionForEditOutput.UserName11,
                UserName12 = getCorrectiveActionForEditOutput.UserName12,
                UserName13 = getCorrectiveActionForEditOutput.UserName13,
                UserName14 = getCorrectiveActionForEditOutput.UserName14,
                OrganizationUnitDisplayName4 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName4,
                CorrectiveActionNCSourceList = await _correctiveActionsAppService.GetAllNCSourceForTableDropdown(),
                CorrectiveActionInternalAuditScheduleList = await _correctiveActionsAppService.GetAllInternalAuditScheduleForTableDropdown(),
                CorrectiveActionOrganizationUnitList = await _correctiveActionsAppService.GetAllOrganizationUnitForTableDropdown(),
                CorrectiveActionDocumentManagementList = await _correctiveActionsAppService.GetAllDocumentManagementForTableDropdown(),
                CorrectiveActionUserWithoutDepartmentList = await _correctiveActionsAppService.GetAllUserWithoutForTableDropdown(),
                CorrectiveActionUserList = await _correctiveActionsAppService.UserListWithDepartment(),
                MasterRecordId = id,
                ModuleId = (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk,

            };
            return PartialView("_CreateOrEditModal", viewModel);
        }


        public async Task<ActionResult> ViewCorrectiveAction(int id)
        {
            var getCorrectiveActionForViewDto = await _correctiveActionsAppService.GetCorrectiveActionForView(id);

            var model = new CorrectiveActionViewModel()
            {
                CorrectiveAction = getCorrectiveActionForViewDto.CorrectiveAction
                ,
                NCSourceName = getCorrectiveActionForViewDto.NCSourceName

                ,
                InternalAuditScheduleAuditPurpose = getCorrectiveActionForViewDto.InternalAuditScheduleAuditPurpose

                ,
                OrganizationUnitDisplayName = getCorrectiveActionForViewDto.OrganizationUnitDisplayName

                ,
                DocumentManagementDocumentName = getCorrectiveActionForViewDto.DocumentManagementDocumentName

                ,
                OrganizationUnitDisplayName2 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName2

                ,
                UserName = getCorrectiveActionForViewDto.UserName

                ,
                OrganizationUnitDisplayName3 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName3

                ,
                UserName2 = getCorrectiveActionForViewDto.UserName2

                ,
                UserName3 = getCorrectiveActionForViewDto.UserName3

                ,
                UserName4 = getCorrectiveActionForViewDto.UserName4

                ,
                UserName5 = getCorrectiveActionForViewDto.UserName5

                ,
                UserName6 = getCorrectiveActionForViewDto.UserName6

                ,
                UserName7 = getCorrectiveActionForViewDto.UserName7

                ,
                UserName8 = getCorrectiveActionForViewDto.UserName8

                ,
                UserName9 = getCorrectiveActionForViewDto.UserName9

                ,
                UserName10 = getCorrectiveActionForViewDto.UserName10

                ,
                UserName11 = getCorrectiveActionForViewDto.UserName11

                ,
                UserName12 = getCorrectiveActionForViewDto.UserName12

                ,
                UserName13 = getCorrectiveActionForViewDto.UserName13

                ,
                UserName14 = getCorrectiveActionForViewDto.UserName14

                ,
                OrganizationUnitDisplayName4 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName4

            };

            return View(model);
        }
        public async Task<JsonResult> GetAllFindingDropdown(int id)
        {
            var InterauditId = (from a in _internalAuditPlanRepository.GetAll()
                                where a.InternalAuditScheduleId == id
                                select a.Id).FirstOrDefault();
            var model = await _correctiveActionsAppService.GetAllFindingDropdown(InterauditId);

            return Json(model);
        }
        public async Task<JsonResult> GetAllFindingDropdown1(int id)
        {
            var InterauditId = (from a in _internalAuditPlanRepository.GetAll()
                                where a.InternalAuditScheduleId == id
                                select a.Id).FirstOrDefault();
           
            var model = await _correctiveActionsAppService.GetAllFindingDropdown(InterauditId);
            var finding = await _correctiveActionsAppService.GetExistingFinding(id);
            return Json(new
            {
                Model = model,
                Finding = finding
            });
            //return Json(model);
        }

        [HttpPost]
        public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId)
        {

            return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = 12 });
        }
        [HttpPost]
        public async Task<PartialViewResult> GetSuggestions(string CAname)
        {

            List<string> apiresult = new List<string>();
            List<string> data = new List<string>();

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

            }

            ChatCompletion completion = chatClient.CompleteChat(

            new UserChatMessage("Can you only list 10 possible causes of the following problem in lisitng : " + CAname)
            );



            var result = completion.Content[0].Text;

            data = result.Split("\n").ToList();


            data.RemoveAll(s => s == "" || s == " ");


            return PartialView("_GetSuggestions", data);
        }
        public async Task<JsonResult> GetAllFindingData(int id)
        {
            var data = (from a in await _auditFindingRepository.GetAllListAsync()
                        where a.Id == id
                        select a).FirstOrDefault();

            return Json(data);
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetSignature()
        {

            return ViewComponent("UserSignature");
        }

        public ActionResult GetAttachments(int? id)
        {
            var data = (from caf in _correctiveActionFileRepository.GetAll()
                        where caf.CorrectiveActionId == id
                        select caf).ToList();
            //Get the images list from repository
            var attachmentsList = new List<AttachmentsModel>();
            foreach (var itm in data)
            {
                attachmentsList.Add(new AttachmentsModel
                {
                    AttachmentID = itm.Id,
                    FileName = itm.FileName,
                    FileSize = itm.FileSize,
                    FileExtention = itm.FileExtension,
                    FilePath = itm.FilePath,
                    Status = itm.Status
                });

            }



            return Json(attachmentsList);
        }

        [HttpPost]
        [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions_Create, AppPermissions.Pages_CorrectiveActions_Edit)]
        public async Task<ActionResult> AddFile(CreateOrEditCorrectiveActionDto obj)
        {

            var id = await _correctiveActionsAppService.CreateOrEdit(obj);
            int projectId;


          //  var ou = _lookup_organizationUnitRepository.FirstOrDefault(c => c.Id == obj.NCOrganizationUnitId);
            var projectOU = (from pf in _projectRepository.GetAll()
                             where pf.OrganizationUnitId == obj.NCOrganizationUnitId
                             select pf).FirstOrDefault();

            projectId = await _correctiveActionsAppService.MakeFolder(projectOU.Id);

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

                    var URL = await _correctiveActionsAppService.UploadDocument(file, "CorrectiveAction/" + id);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
                    Pf.ContentType = file.ContentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.FileSize = file.Length;
                    Pf.RecordId = (int)id; //subfolders.FirstOrDefault().Project.Id;
                    //Pf.DocumentTemplateType = obj.DocumentTemplateType;
                    //Pf.OrganizationUnitId = obj.OrganizationUnitId;
                    //Pf.DocumentCategoryId = obj.DocumentCategoryId;
                    //Pf.DocumentTypeId = obj.DocumentTypeId;
                    Pf.ProjectId = projectId;
                    Pf.OldProjectId = projectId;
                    Pf.Hierarchy = "Corective >";
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;
                    //    Pf.DocumentNo = obj.DocumentNo;
                    //  Pf.Version = "1";
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.CorrectiveAction;
                    if (AbpSession.TenantId != null)
                    {
                        Pf.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _projectFileRepository.InsertAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();
                    //byte[] fileBytes;
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    //IncidentFile.FileExtension = Path.GetExtension(file.FileName);
                    //IncidentFile.Bytes = fileBytes;
                    //IncidentFile.ContentType = file.ContentType;
                    //IncidentFile.FileName = file.FileName;
                    //IncidentFile.FileSize = file.Length;

                    //await _incidentFilesAppService.CreateOrEdit(IncidentFile);
                }
            }

            return Json(true);
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC()
        {

            return ViewComponent("CARStats");
        }

        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }


        [HttpPost]
        public async Task<ActionResult> ByCARCategoryChart()
        {
            IEnumerable<dynamic> ByCARCategoryChart = await _correctiveActionsAppService.ByCARCategoryChart();

            if (ByCARCategoryChart.Count() != 0)
            {

                ViewBag.CategoryData = ByCARCategoryChart;
                ViewBag.CategoryDataField = Convert(ByCARCategoryChart);
            }
            return PartialView("_ByCARCategoryChart");
        }


        [HttpPost]
        public async Task<ActionResult> ByCARSourceChart()
        {
            IEnumerable<dynamic> ByCARSourceChart = await _correctiveActionsAppService.ByCARSourceChart();

            if (ByCARSourceChart.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in ByCARSourceChart)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "NCTypeName")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(ByCARSourceChart, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.ByCARSourceChart = JsonConvert.SerializeObject(series);
                ViewBag.ByCARSourceChartField = JsonConvert.SerializeObject(ByCARSourceChart.Select(c => c.NCTypeName).ToArray());

            }
            return PartialView("_ByCARSourceChart");
        }

        [HttpPost]
        public async Task<ActionResult> ByCARCountBySource()
        {
            IEnumerable<dynamic> ByCARCountBySource = await _correctiveActionsAppService.ByCARCountBySource();

            if (ByCARCountBySource.Count() != 0)
            {
                ViewBag.SourceDataField = JsonConvert.SerializeObject(ByCARCountBySource.Select(c => c.bySource).ToArray());
                ViewBag.SourceData = JsonConvert.SerializeObject(ByCARCountBySource.Select(c => c.Series).ToArray());

            }
            return PartialView("_ByCARCountBySource");
        }

        [HttpPost]
        public async Task<ActionResult> ByCARCountByStatus()
        {
            IEnumerable<dynamic> CARCountByStatus = await _correctiveActionsAppService.CARCountByStatus();

            if (CARCountByStatus.Count() != 0)
            {
                ViewBag.CARCountByStatus = JsonConvert.SerializeObject(CARCountByStatus.Select(c => c.byStatus).ToArray());
                ViewBag.CARCountByStatusData = JsonConvert.SerializeObject(CARCountByStatus.Select(c => c.Series).ToArray());

            }
            return PartialView("_ByCARCountByStatus");
        }

        [HttpPost]
        public async Task<ActionResult> CARByDepartmentChart()
        {
            IEnumerable<dynamic> CARByDepartmentChart = await _correctiveActionsAppService.CARByDepartmentChart();

            if (CARByDepartmentChart.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in CARByDepartmentChart)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "DepartmentName")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(CARByDepartmentChart, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.DepartmentData = JsonConvert.SerializeObject(series);
                ViewBag.DepartmentDataField = JsonConvert.SerializeObject(CARByDepartmentChart.Select(c => c.DepartmentName).ToArray());


            }
            return PartialView("_CARByDepartmentChart");
        }


        [HttpPost]
        public async Task<ActionResult> CARIssuanceByMonth()
        {
            IEnumerable<dynamic> CARIssuanceByMonth = await _correctiveActionsAppService.CARIssuanceByMonth();

            if (CARIssuanceByMonth.Count() != 0)
            {

                ViewBag.CARIssuanceByMonth = JsonConvert.SerializeObject(ChartDataYTD(CARIssuanceByMonth));
            }
            return PartialView("_CARIssuanceByMonth");
        }


        [HttpPost]
        public async Task<ActionResult> CARIssuanceByMonthByDepartment()
        {
            IEnumerable<dynamic> CARIssuanceByMonthByDepartment = await _correctiveActionsAppService.CARIssuanceByMonthByDepartment();

            if (CARIssuanceByMonthByDepartment.Count() != 0)
            {

                ViewBag.CARIssuanceByMonthByDepartment = JsonConvert.SerializeObject(ChartDataYTD(CARIssuanceByMonthByDepartment));
            }
            return PartialView("_CARIssuanceByMonthByDepartment");
        }


        [HttpPost]
        public async Task<ActionResult> CARStatusByDepartmentChart()
        {
            IEnumerable<dynamic> CARStatusByDepartmentChart = await _correctiveActionsAppService.CARStatusByDepartmentChart();

            if (CARStatusByDepartmentChart.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in CARStatusByDepartmentChart)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Department")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(CARStatusByDepartmentChart, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.CARStatusByDepartmentChart = JsonConvert.SerializeObject(series);
                ViewBag.CARStatusByDepartmentChartField = JsonConvert.SerializeObject(CARStatusByDepartmentChart.Select(c => c.Department).ToArray());


            }
            return PartialView("_CARStatusByDepartmentChart");
        }


        [HttpPost]
        public async Task<ActionResult> CARCategoryByDepartmentChart()
        {
            IEnumerable<dynamic> CARCategoryByDepartmentChart = await _correctiveActionsAppService.CARCategoryByDepartmentChart();
            if (CARCategoryByDepartmentChart.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in CARCategoryByDepartmentChart)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Department")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(CARCategoryByDepartmentChart, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.CARCategoryByDepartmentChart = JsonConvert.SerializeObject(series);
                ViewBag.CARCategoryByDepartmentChartField = JsonConvert.SerializeObject(CARCategoryByDepartmentChart.Select(c => c.Department).ToArray());



            }
            return PartialView("_CARCategoryByDepartmentChart");
        }
        public async Task<IActionResult> DownloadFile(int id)
        {
            var getProjectFileForEditOutput = await _correctiveActionFilesAppService.GetCorrectiveActionFileForView((int)id);

            byte[] bytes = getProjectFileForEditOutput.CorrectiveActionFile.Bytes;
            return File(bytes, getProjectFileForEditOutput.CorrectiveActionFile.ContentType, getProjectFileForEditOutput.CorrectiveActionFile.FileName);
        }

        public static object[] ChartDataYTD(dynamic chartdata, string Key)
        {

            object[] array = new object[chartdata.Count];
            int k = 0;
            foreach (var item in chartdata)
            {
                foreach (var itm in item)
                {
                    if (itm.Key == Key)
                    {
                        array[k] = itm.Value;
                        k++;
                    }

                }
            }

            return array;
        }



        public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];
                int k = -1;

                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Key;
                    }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                    k++;
                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];

                int k = -1;
                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Value;
                    }

                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
        }


        public static object[] ChartData(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];
            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Key;

                    k++;

                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Value;

                    k++;

                }
                array[j] = (array1);
                j++;

            }



            return array;
        }

        public static object[] ConvertYTD(dynamic data)
        {

            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
            object[] array = new object[anonymousDictionary.Count - 1];
            int k = -1;

            foreach (var item in anonymousDictionary)
            {
                if (k != -1)
                {
                    array[k] = item.Key;
                }
                // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                k++;
            }
            return array;
        }

        public static object[] Convert(dynamic data)
        {

            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
            object[] array = new object[anonymousDictionary.Count];
            int k = 0;

            foreach (var item in anonymousDictionary)
            {
                array[k] = item.Key;

                k++;
            }
            return array;
        }
        public async Task<PartialViewResult> SendEmail()
        {
            ViewBag.UserList = await _correctiveActionsAppService.UserListWithDepartment();

            return PartialView("_SendEmail");

        }
        public async Task<ActionResult> CorrectiveActionReport(int id)
        {
            GetCorrectiveActionReportDto getCorrectiveActionReportOutput;
            getCorrectiveActionReportOutput = await _correctiveActionsAppService.GetCorrectiveActionForReport(new EntityDto { Id = (int)id });


            var report = new PredefinedReports.CorrectiveActionsReport();
            report.DataSource = new List<GetCorrectiveActionReportDto> { getCorrectiveActionReportOutput };

            return View(report);
        }
        public async Task<ActionResult> Report(int id)
        {
            GetCorrectiveActionReportDto getCorrectiveActionReportOutput;
            getCorrectiveActionReportOutput = await _correctiveActionsAppService.GetCorrectiveActionForReport(new EntityDto { Id = (int)id });


            var report = new PredefinedReports.CorrectiveActionsReport();
            report.DataSource = new List<GetCorrectiveActionReportDto> { getCorrectiveActionReportOutput };

            return View(report);
        }
        //public async Task<List<TodolistUserLookupTableDto>> SendContainmentEmail(string containmentcorrectionAssignedTo, string containmentcorrectionDueDate)
        //{
        //    var sd = new CreateOrEditCorrectiveActionDto();
        //    await BackgroundJobManager.EnqueueAsync<CANotificationJob, CANotificationJobArgs>(new CANotificationJobArgs
        //    {
        //        TenantId = (int?)AbpSession.TenantId,
        //        Corrective = sd,
        //        CADate = DateTime.Parse(containmentcorrectionDueDate),
        //        UserId = int.Parse(containmentcorrectionAssignedTo),
        //        NotificationType = 4,
        //        Status = (int?)Status.ModuleStatusNames.CAR.Containment,
        //        SenderId = AbpSession.UserId,

        //    });
        //    return null;

        //}
        [HttpPost]
        public async  Task<JsonResult> SendContainmentEmail(string containmentcorrectionAssignedTo, string containmentcorrectionDueDate,string caId)
        {
            try
            {
                var correctiveAction = await _correctiveActionsAppService.GetCorrectiveAction(int.Parse(caId));
                int NotificationType = 4;
                var sender =  _userManager.Users.Where(x=>x.Id==AbpSession.UserId).FirstOrDefault();
                var containmentCorrectionDueDate = DateTime.Parse(containmentcorrectionDueDate);


                var receiver = _userManager.Users.FirstOrDefault(y => y.Id.ToString() == containmentcorrectionAssignedTo);
                var ReasignedMessage = $"You have been assigned to take containment / correction actions for Corrective Action ID ({correctiveAction.AutoCode}) You have until  {containmentCorrectionDueDate.ToString("MM/dd/yyyy")} to complete it.Please report any issues or questions to the task assignor";

                var mailMessageReasigned = new StringBuilder();

                mailMessageReasigned = await _userEmailer.RepalceNotificationBody(NotificationType, AbpSession.TenantId);
                mailMessageReasigned.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR CORRECTION");
                mailMessageReasigned.Replace("{FullName}", receiver.FullName);
                mailMessageReasigned.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageReasigned.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageReasigned.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR CORRECTION",
                    Body = mailMessageReasigned.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new { success = false, error = ex.Message });
            }
        }
        
        // Containment Verification
        [HttpPost]
        public async Task<JsonResult> SendContainmentVerficationEmail(string containmentcorrectionVerificationUserID, string containmentVerificationDuration, string containmentVerificationFrequency, string caId)
        {
            try
            {
                var correctiveAction = await _correctiveActionsAppService.GetCorrectiveAction(int.Parse(caId));
                int NotificationType = 4;
                var sender = _userManager.Users.Where(x => x.Id == AbpSession.UserId).FirstOrDefault();
                correctiveAction.CorrectionVerificationDueDate = (correctiveAction.CorrectionVerificationFrequency == 1 ? correctiveAction.CorrectionActionTakekByLastModifiedTime.Value.AddDays(correctiveAction.CorrectionVerificationDuration.Value) : correctiveAction.CorrectionVerificationFrequency == 2 ? correctiveAction.CorrectionActionTakekByLastModifiedTime.Value.AddDays(7 * correctiveAction.CorrectionVerificationDuration.Value) : correctiveAction.CorrectionActionTakekByLastModifiedTime.Value.AddMonths(correctiveAction.CorrectionVerificationDuration.Value));
      
                var receiver = _userManager.Users.FirstOrDefault(y => y.Id.ToString() == containmentcorrectionVerificationUserID);
                var ContainmentCorrectionVerificationMessage = $"You have been assigned to review and verify the containment/ correction for Corrective Action ID ({correctiveAction.AutoCode}) You have until  {correctiveAction.CorrectionVerificationDueDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var mailMessageContainmentVerification = new StringBuilder();

                mailMessageContainmentVerification = await _userEmailer.RepalceNotificationBody(NotificationType, AbpSession.TenantId);
                mailMessageContainmentVerification.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR VERIFICATION OF CORRECTION");
                mailMessageContainmentVerification.Replace("{FullName}", receiver.FullName);
                mailMessageContainmentVerification.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageContainmentVerification.Replace("{Corrective_Title}", ContainmentCorrectionVerificationMessage);
                mailMessageContainmentVerification.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailContainmentVerification = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR VERIFICATION OF CORRECTION",
                    Body = mailMessageContainmentVerification.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailContainmentVerification);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new { success = false, error = ex.Message });
            }
        }


        //InvetigationEmail
        [HttpPost]
        public async Task<JsonResult> SendInvestigationEmail(string investigationCorrectionUserId, string investigationcorrectionDueDate, string caId)
        {
            try
            {
                var correctiveAction = await _correctiveActionsAppService.GetCorrectiveAction(int.Parse(caId));
                int NotificationType = 4;
                var sender = _userManager.Users.Where(x => x.Id == AbpSession.UserId).FirstOrDefault();
                var investigationDueDate = DateTime.Parse(investigationcorrectionDueDate);
                //input.ReviewAndApproveDate = (input.ReviewApprovalFrequency == 1 ? input.RCALastModifeidDate.Value.AddDays(input.ReviewApprovalDuration.Value) : input.CorrectiveFrequency == 2 ? input.RCALastModifeidDate.Value.AddDays(7 * input.ReviewApprovalDuration.Value) : input.RCALastModifeidDate.Value.AddMonths(input.ReviewApprovalDuration.Value));

                var receiver = _userManager.Users.FirstOrDefault(y => y.Id.ToString() == investigationCorrectionUserId);
                var InvestigationMessage = $"Investigate and determine the root cause for Corrective Action ID ({correctiveAction.AutoCode}). You have until  {investigationDueDate.ToString("MM/dd/yyyy")} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var mailMessageInvestigation = new StringBuilder();

                mailMessageInvestigation = await _userEmailer.RepalceNotificationBody(NotificationType, AbpSession.TenantId);
                mailMessageInvestigation.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR INVESTIGATION");
                mailMessageInvestigation.Replace("{FullName}", receiver.FullName);
                mailMessageInvestigation.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageInvestigation.Replace("{Corrective_Title}", InvestigationMessage);
                mailMessageInvestigation.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR INVESTIGATION",
                    Body = mailMessageInvestigation.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new { success = false, error = ex.Message });
            }
        }
        //Proposed Email
        [HttpPost]
        public async Task<JsonResult> SendProposedEmail(string proposedreviewAndApproveUserId, string proposedReviewAndApprovedDate, string caId)
        {
            try
            {
                var correctiveAction = await _correctiveActionsAppService.GetCorrectiveAction(int.Parse(caId));
                int NotificationType = 4;
                var sender = _userManager.Users.Where(x => x.Id == AbpSession.UserId).FirstOrDefault();
                correctiveAction.ReviewAndApproveDate = (correctiveAction.ReviewApprovalFrequency == 1 ? correctiveAction.RCALastModifeidDate.Value.AddDays(correctiveAction.ReviewApprovalDuration.Value) : correctiveAction.CorrectiveFrequency == 2 ? correctiveAction.RCALastModifeidDate.Value.AddDays(7 * correctiveAction.ReviewApprovalDuration.Value) : correctiveAction.RCALastModifeidDate.Value.AddMonths(correctiveAction.ReviewApprovalDuration.Value));


                var receiver = _userManager.Users.FirstOrDefault(y => y.Id.ToString() == proposedreviewAndApproveUserId);
                var ProposedMessage = $"You have been assigned to review and approve the proposed corrective actions for Corrective Action ID  ({correctiveAction.AutoCode}). You have until  {correctiveAction.ReviewAndApproveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";

                var mailMessageProposed = new StringBuilder();

                mailMessageProposed = await _userEmailer.RepalceNotificationBody(NotificationType, AbpSession.TenantId);
                mailMessageProposed.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR APPROVAL OF PROPOSED ACTIONS");
                mailMessageProposed.Replace("{FullName}", receiver.FullName);
                mailMessageProposed.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageProposed.Replace("{Corrective_Title}", ProposedMessage);
                mailMessageProposed.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailProposed = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR APPROVAL OF PROPOSED ACTIONS",
                    Body = mailMessageProposed.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailProposed);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new { success = false, error = ex.Message });
            }
        }
        //Implementation Email
        [HttpPost]
        public async Task<JsonResult> SendImplementationEmail(string implementationcorrectiveUserId, string implementationDuration,string implementationFrequency, string caId)
        {
            try
            {
                var correctiveAction = await _correctiveActionsAppService.GetCorrectiveAction(int.Parse(caId));
                int NotificationType = 4;
                var sender = _userManager.Users.Where(x => x.Id == AbpSession.UserId).FirstOrDefault();
                var receiver = _userManager.Users.FirstOrDefault(y => y.Id.ToString() == implementationcorrectiveUserId);
                correctiveAction.CorrectiveDate = (correctiveAction.CorrectiveFrequency == 1 ? correctiveAction.ReviewAndApprovedLastModifiedTime.Value.AddDays(correctiveAction.CorrectiveDuration.Value) : correctiveAction.CorrectiveFrequency == 2 ? correctiveAction.ReviewAndApprovedLastModifiedTime.Value.AddDays(7 * correctiveAction.CorrectiveDuration.Value) : correctiveAction.ReviewAndApprovedLastModifiedTime.Value.AddMonths(correctiveAction.CorrectiveDuration.Value));

                var implementationMessage = $"You have been assigned to implement the approved corrective actions related to Corrective Action ID ({correctiveAction.AutoCode}). You have until  {correctiveAction.CorrectiveDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var mailMessageimplementation = new StringBuilder();
                mailMessageimplementation = await _userEmailer.RepalceNotificationBody(NotificationType, AbpSession.TenantId);
                mailMessageimplementation.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR IMPLEMENTATION");
                mailMessageimplementation.Replace("{FullName}", receiver.FullName);
                mailMessageimplementation.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageimplementation.Replace("{Corrective_Title}", implementationMessage);
                mailMessageimplementation.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailReasigned = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + " FOR IMPLEMENTATION",
                    Body = mailMessageimplementation.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailReasigned);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new { success = false, error = ex.Message });
            }
        }
       
        
        //Effectiveness Email
        [HttpPost]
        public async Task<JsonResult> SendEffectivenessEmail(string effectivereviewAndVerificationUserId, string effectiveDuration, string effectiveFrequency, string caId)
        {
            try
            {
                var correctiveAction = await _correctiveActionsAppService.GetCorrectiveAction(int.Parse(caId));
                int NotificationType = 4;
                var sender = _userManager.Users.Where(x => x.Id == AbpSession.UserId).FirstOrDefault();
                var receiver = _userManager.Users.FirstOrDefault(y => y.Id.ToString() == effectivereviewAndVerificationUserId);
                correctiveAction.ReviewAndVerificationDate = (correctiveAction.ReviewVerificationFrequency == 1 ? correctiveAction.ImplementationModifiedDate.Value.AddDays(correctiveAction.ReviewVerificationDuration.Value) : correctiveAction.ReviewVerificationFrequency == 2 ? correctiveAction.ImplementationModifiedDate.Value.AddDays(7 * correctiveAction.ReviewVerificationDuration.Value) : correctiveAction.ImplementationModifiedDate.Value.AddMonths(correctiveAction.ReviewVerificationDuration.Value));

                var ReasignedMessage = $"You have been assigned to review and verify the effectiveness of Corrective Action ID ({correctiveAction.AutoCode}). You have until  {correctiveAction.ReviewAndVerificationDate?.ToString("MM/dd/yyyy") ?? " "} to complete it.Please report any issues or questions to the task assignor.";
                //  Email preparation
                var mailMessageEffective = new StringBuilder();

                mailMessageEffective = await _userEmailer.RepalceNotificationBody(NotificationType, AbpSession.TenantId);
                mailMessageEffective.Replace("{EMAIL_TITLE}", "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + ") FOR VERIFICATION");
                mailMessageEffective.Replace("{FullName}", receiver.FullName);
                mailMessageEffective.Replace("{Sender}", sender.FullName);
                // mailMessage.Replace("{Date}", args.Corrective.CorrectionDueDate.Value.ToString("dd/MM/yyyy"));
                mailMessageEffective.Replace("{Corrective_Title}", ReasignedMessage);
                mailMessageEffective.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());

                MailMessage mailEffective = new MailMessage
                {
                    Subject = "CORRECTIVE ACTION ASSIGNED " + correctiveAction.AutoCode + ") FOR VERIFICATION",
                    Body = mailMessageEffective.ToString(),
                    IsBodyHtml = true,
                    To = { receiver.EmailAddress },
                    From = new MailAddress(sender.EmailAddress)
                };
                await _emailSender.SendAsync(mailEffective);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new { success = false, error = ex.Message });
            }
        }
       
        public async Task<JsonResult> CheckAllFindingExisting(int id)
        {
            var InterauditId = (from a in _internalAuditPlanRepository.GetAll()
                                where a.InternalAuditScheduleId == id
                                select a.Id).FirstOrDefault();

            var model = await _correctiveActionsAppService.GetAllFindingDropdown(InterauditId);
            var finding = await _correctiveActionsAppService.GetExistingFinding(id);


            var modelIds = model?.Select(m => m.Id).ToList();
            var findingIds = finding?.Select(f => f.FindingId).ToList();

            // Check if ALL model IDs exist in findings
            bool allExistInFindings = modelIds.All(modelId => findingIds.Contains((int?)modelId));
            return Json(allExistInFindings);
            
        }


    }

    public class AttachmentsModel
    {
        public long AttachmentID { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileExtention { get; set; }
        public int? Status { get; set; }

        public decimal? FileSize { get; set; }

    }
}