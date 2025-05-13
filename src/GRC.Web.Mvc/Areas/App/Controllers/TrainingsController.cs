using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Trainings;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Web.Areas.App.Models.Risks;
using DevExpress.DashboardWeb;
using Microsoft.AspNetCore.Http;
using System.Collections;
using System.Linq;
using Abp.Runtime.Session;
using GRC.MultiTenancy;
using GRC.DocumentControl;
using GRC.WorkManagement;
using Microsoft.Extensions.Hosting;
using System.IO;
using Azure.AI.OpenAI;
using Azure;
using OpenAI.Chat;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using System.Reflection.Metadata;
using Azure.Storage.Blobs;


namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Trainings)]
    public class TrainingsController : GRCControllerBase
    {
        private readonly ITrainingsAppService _trainingsAppService;
        private readonly IProjectFilesAppService _projectFilesAppService;
        private readonly IHostEnvironment _env;
        private readonly TenantManager _tenantManager;
        private readonly IConfigurationRoot _appConfiguration;

        public TrainingsController(IAppConfigurationAccessor configurationAccessor, TenantManager tenantManager, IHostEnvironment env,IProjectFilesAppService projectFilesAppService,ITrainingsAppService trainingsAppService)
        {
            _trainingsAppService = trainingsAppService;
            _projectFilesAppService = projectFilesAppService;
            _env = env;
            _tenantManager = tenantManager;
            _appConfiguration = configurationAccessor.Configuration;


        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Training");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }
        public async Task<ActionResult> Index()
        {
            var model = new TrainingsViewModel
            {
                FilterText = "",
                OrganizationUnits = await _trainingsAppService.GetAllCompaniesForTableDropdown(),

            };

            return View(model);
        }

        public async Task<ActionResult> Setup()
        {

            var model = new TrainingsViewModel
            {
                FilterText = "",
                OrganizationUnits = await _trainingsAppService.GetAllCompaniesForTableDropdown(),

            };

            return View(model);
        }
        
             public async Task<PartialViewResult> GetTrainingsList(int Id)
             {
            var data = await _trainingsAppService.GetTrainingList(Id);
            //var model = new TrainingsViewModel
            //{
            //    FilterText = ""
            //};

            return PartialView("GetTrainigsList", data);
        }


        public async Task<IActionResult> ViewFile(int id)
        {
            var getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

            if (getProjectFileForEditOutput.ProjectFile.FileExtension == ".docx" || getProjectFileForEditOutput.ProjectFile.FileExtension == ".xlsx" || getProjectFileForEditOutput.ProjectFile.FileExtension == ".pptx")
            {
                string tenant = "Next Level";

                if (AbpSession.TenantId != null)
                {
                    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
                }
                var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                string filePath = Path.Combine(dir, (getProjectFileForEditOutput.ProjectFile.FileName + getProjectFileForEditOutput.ProjectFile.FileExtension));
                using var stream = System.IO.File.Create(filePath);
                stream.Write(getProjectFileForEditOutput.ProjectFile.Bytes, 0, getProjectFileForEditOutput.ProjectFile.Bytes.Length);
                //Uri siteUri = new Uri("http://www.contoso.com/");

                string url = "https://mynextlevel.online/Clients/" + $"{tenant}/{getProjectFileForEditOutput.ProjectFile.FileName + getProjectFileForEditOutput.ProjectFile.FileExtension}";
                return View(model: url);
            }
            else
            {
                return File(getProjectFileForEditOutput.ProjectFile.Bytes, getProjectFileForEditOutput.ProjectFile.ContentType);

            }
        }


        public async Task<PartialViewResult> Quiz(string Path,string Title)
        {
            ViewBag.Title = Title;

            string blobContent;
                     
                blobContent = await ReadBlobFromUrlAsync(Path);
            string prompt = @"Analyze the following document and generate 10 questions in the following format:

{
    id: ""q1-base"",
    text: ""What is the primary purpose of ISO 19011?"",
    options: [
        { id: ""q1o1"", text: ""To certify management systems"" },
        { id: ""q1o2"", text: ""To provide guidelines for auditing management systems"", isCorrect: true },
        { id: ""q1o3"", text: ""To replace all other ISO standards"" },
        { id: ""q1o4"", text: ""To create new management systems"" }
    ],
    explanation: ""ISO 19011 provides guidelines for auditing management systems, not for certification or creating new systems."",
    documentReference: ""Page 10""
}";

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
            ChatMessage[] messages =
               {
                new UserChatMessage($"{prompt}\n\n{blobContent}")
                };

            ChatCompletion completion = chatClient.CompleteChat(messages);

            var result = completion.Content[0].Text;
            return PartialView("_QuizModal", result);

        }


        public async Task<string> ReadBlobFromUrlAsync(string blobUrl)
        {
            // Create BlobClient directly from URL
            var blobClient = new BlobClient(new Uri(blobUrl));

            // Download blob content
            var response = await blobClient.DownloadContentAsync();

            // Return content as string
            return response.Value.Content.ToString();
        }

        public async Task<PartialViewResult> GetDesignationTrainingsList(int Id)
        {
            var data = await _trainingsAppService.GetDesignationTrainingList(Id);

            return PartialView("_GetDesignationTrainigsList",data);
        }

        public async Task<PartialViewResult> GetDepartmentTrainingsList(int Id)
        {
            var data = await _trainingsAppService.GetDepartmentTrainingList(Id);

            return PartialView("_GetDepartmentTrainigsList", data);
        }

        public async Task<PartialViewResult> GetTrainigsMatrix(long?[] UserIds, int?[] SkillSetIds, long?[] DepartmentIds, DateTime? From, DateTime? To, bool IsSelf=true)
		{
			var data = await _trainingsAppService.GetTrainingMatrix(UserIds, SkillSetIds, DepartmentIds);
            var model = new TrainingsViewModel
            {
                FilterText = "",
                SkillSetData = data,
                IsSelf=IsSelf,
                OrganizationUnitList = await _trainingsAppService.GetAllOrganizationUnitForTableDropdown(),
                SkillSetList = await _trainingsAppService.GetAllSkillSetForTableDropdown(),
         //       TrainingList = await _trainingsAppService.GetAllTrainingForTableDropdown(),
                UserList = await _trainingsAppService.UserListWithDepartment(),
            };
            //var data1= data.Select(c => c.SkillSetRoleList);
            //foreach (var item in data1.Select(c=>c.Key).GroupBy(c=>c.))
            //{
            //    foreach (var item1 in item.GroupBy(c=>c.SkillSetRoleList.g))
            //    {
            //        item1.Key;
            //    }
            //}
            return PartialView("GetTrainigsMatrix", model);
		}


		[AbpMvcAuthorize(AppPermissions.Pages_Trainings_Create, AppPermissions.Pages_Trainings_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetTrainingForEditOutput getTrainingForEditOutput;

            if (id.HasValue)
            {
                getTrainingForEditOutput = await _trainingsAppService.GetTrainingForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTrainingForEditOutput = new GetTrainingForEditOutput
                {
                    Training = new CreateOrEditTrainingDto()
                };
            }

            var viewModel = new CreateOrEditTrainingModalViewModel()
            {
                Training = getTrainingForEditOutput.Training,
                OrganizationUnitList = await _trainingsAppService.GetAllCompaniesForTableDropdown(),
                CompaniesList = getTrainingForEditOutput.Training.Companies != null ? getTrainingForEditOutput.Training.Companies.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewTrainingModal(int id)
        {
            var getTrainingForViewDto = await _trainingsAppService.GetTrainingForView(id);

            var model = new TrainingViewModel()
            {
                Training = getTrainingForViewDto.Training
            };

            return PartialView("_ViewTrainingModal", model);
        }

    }
}