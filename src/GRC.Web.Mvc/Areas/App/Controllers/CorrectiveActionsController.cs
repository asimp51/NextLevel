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
using Azure.AI.OpenAI;
using Azure;
using DevExpress.Data.WizardFramework;
using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using Abp.IO.Extensions;
using Abp.UI;
using DevExpress.DashboardWeb;
using Microsoft.AspNetCore.Http;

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
        private readonly IRepository<AuditFinding> _auditFindingRepository;
        private readonly IRepository<CorrectiveActionFile> _correctiveActionFileRepository;
        private readonly IConfigurationRoot _appConfiguration;

        public CorrectiveActionsController(IAppConfigurationAccessor configurationAccessor, IRepository<CorrectiveActionFile> correctiveActionFileRepository, IRepository<AuditFinding> auditFindingRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, ICorrectiveActionFilesAppService correctiveActionFilesAppService, TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IRCAProposedPersonsAppService rcaProposedPersonsAppService, IProposedActionCommunicatesAppService proposedActionCommunicatesAppService, ICorrectiveActionsAppService correctiveActionsAppService)
        {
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

            if (id.HasValue) {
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
            else {
                getCorrectiveActionForEditOutput = new GetCorrectiveActionForEditOutput {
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
                CorrectiveActionUserList = await _correctiveActionsAppService.GetAllUserForTableDropdown(),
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
                CorrectiveActionUserList = await _correctiveActionsAppService.GetAllUserForTableDropdown(),
                MasterRecordId = id,
                ModuleId = (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk
            };
            return PartialView("_CreateOrEditModal", viewModel);
        }


        public async Task<ActionResult> ViewCorrectiveAction(int id)
        {
            var getCorrectiveActionForViewDto = await _correctiveActionsAppService.GetCorrectiveActionForView(id);

            var model = new CorrectiveActionViewModel()
            {
                CorrectiveAction = getCorrectiveActionForViewDto.CorrectiveAction
                , NCSourceName = getCorrectiveActionForViewDto.NCSourceName

                , InternalAuditScheduleAuditPurpose = getCorrectiveActionForViewDto.InternalAuditScheduleAuditPurpose

                , OrganizationUnitDisplayName = getCorrectiveActionForViewDto.OrganizationUnitDisplayName

                , DocumentManagementDocumentName = getCorrectiveActionForViewDto.DocumentManagementDocumentName

                , OrganizationUnitDisplayName2 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName2

                , UserName = getCorrectiveActionForViewDto.UserName

                , OrganizationUnitDisplayName3 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName3

                , UserName2 = getCorrectiveActionForViewDto.UserName2

                , UserName3 = getCorrectiveActionForViewDto.UserName3

                , UserName4 = getCorrectiveActionForViewDto.UserName4

                , UserName5 = getCorrectiveActionForViewDto.UserName5

                , UserName6 = getCorrectiveActionForViewDto.UserName6

                , UserName7 = getCorrectiveActionForViewDto.UserName7

                , UserName8 = getCorrectiveActionForViewDto.UserName8

                , UserName9 = getCorrectiveActionForViewDto.UserName9

                , UserName10 = getCorrectiveActionForViewDto.UserName10

                , UserName11 = getCorrectiveActionForViewDto.UserName11

                , UserName12 = getCorrectiveActionForViewDto.UserName12

                , UserName13 = getCorrectiveActionForViewDto.UserName13

                , UserName14 = getCorrectiveActionForViewDto.UserName14

                , OrganizationUnitDisplayName4 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName4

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
            OpenAIClient client = null;

            try
            {
                client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                Messages =
                {
                   //new ChatMessage(ChatRole.System, "You are the worlds' best risk consultant who is familiar with all risk assessment models and methodologies."),
                    new ChatMessage(ChatRole.User, "Can you only list 10 possible causes of the following problem in lisitng : " + CAname),
                },
                MaxTokens = 300,
                Temperature = (float)0.7,

                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var result = response.Value.Choices[0].Message.Content;
            data = result.Split("\n").ToList();

            //var api = new OpenAIClient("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", null);
            ////  var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
            //// Console.WriteLine(result.ToString().Split('.').Skip(1));
            //try
            //{
            //    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
            //    var result = await api.CompletionEndpoint.CreateCompletionAsync("Can you list 10 possible causes of the following problem : " + CAname, engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
            //    if (result != null)
            //    {
            //        try
            //        {
            //            apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();
            //        }
            //        catch (Exception ex)
            //        {
            //            apiresult = result.ToString().Split('.').Skip(1).ToList();

            //        }
            //    }
            //}
            //catch (Exception ex)
            //{

            //    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-curie-001");

            //    var result = await api.CompletionEndpoint.CreateCompletionAsync("Can you list 10 possible causes of the following problem  : " + CAname, engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
            //    apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();

            //}
            //int i = 1;
            //foreach (var itm in apiresult)
            //{
            //    if (!itm.Contains("\n") && itm != "")
            //    {
            //        data.Add(itm);

            //    }

            //}

            data.RemoveAll(s => s == "" || s== " ");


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
            foreach(var itm in data)
            {
                attachmentsList.Add(new AttachmentsModel
                {
                    AttachmentID = itm.Id,
                    FileName = itm.FileName,
                    FileSize = itm.FileSize,
                    FileExtention = itm.FileExtension,
                    FilePath = itm.FilePath,
                    Status=itm.Status
                });
       
            }
            
   

            return Json(attachmentsList);
        }

        [HttpPost]
        [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions_Create, AppPermissions.Pages_CorrectiveActions_Edit)]
        public async Task<ActionResult> AddFile(CreateOrEditCorrectiveActionDto obj)
        {

            var id = await _correctiveActionsAppService.CreateOrEdit(obj);


            ////////////////////// AjaxBased ///////////////////////////////
           // var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            //string tenant = "Next Level";

            //if (AbpSession.TenantId != null)
            //{
            //    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            //}

            //string filePath = string.Empty;
            //string DirPath = "/Clients/" + tenant + "/CAR/" + id + "/";
            //string DirPathWithFileName = string.Empty;
            //string fileName = string.Empty;
            //string fileExt = string.Empty;
            //var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "CAR\\" + id);

            if (Request.Form.Files.Count > 0)
            {
                for (int i = 0; i < Request.Form.Files.Count; i++)
                {
                    var file = Request.Form.Files[i];
                    var uniqueFileName = GetUniqueFileName(file.FileName);

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    byte[] fileBytes;
                    using (var stream = file.OpenReadStream())
                    {
                        fileBytes = stream.GetAllBytes();
                        //long fileSizeibKbs = fileSizeibBytes / 1024;
                        //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    }
                      CorrectiveActionFile CorectiveFile = new CorrectiveActionFile();
                    CorectiveFile.CorrectiveActionId = (int)id;
                    CorectiveFile.StatusName = obj.StatusName;
                    CorectiveFile.Status = obj.Status;
                    CorectiveFile.FileName = uniqueFileName;
                    CorectiveFile.FileExtension = Path.GetExtension(file.FileName);
                    CorectiveFile.Bytes = fileBytes;
                    CorectiveFile.ContentType = file.ContentType;
                    CorectiveFile.FileSize = file.Length;
                    await _correctiveActionFileRepository.InsertAsync(CorectiveFile);
                    await CurrentUnitOfWork.SaveChangesAsync();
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
                            serie.Data = ApexDataYTD(ByCARSourceChart, ser.Key);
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
                            serie.Data = ApexDataYTD(CARByDepartmentChart, ser.Key);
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
                            serie.Data = ApexDataYTD(CARStatusByDepartmentChart, ser.Key);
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
                            serie.Data = ApexDataYTD(CARCategoryByDepartmentChart, ser.Key);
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

        public static object[] ApexDataYTD(dynamic chartdata, string Key)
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