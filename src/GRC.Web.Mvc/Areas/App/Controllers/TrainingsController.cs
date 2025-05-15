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
using System.Collections.Generic;
using System.Text.Json;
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

        public TrainingsController(IAppConfigurationAccessor configurationAccessor, TenantManager tenantManager, IHostEnvironment env, IProjectFilesAppService projectFilesAppService, ITrainingsAppService trainingsAppService)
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


        public async Task<PartialViewResult> Quiz(string Path, string Title)
        {
            ViewBag.Title = Title;
            ViewBag.Path = Path;

            return PartialView("_QuizModal");

        }

        public async Task<List<Question>> GenerateQuestionsFromDocumentAsync(string blobPath)
        {
            try
            {
                // 1. Read document content from blob
                string blobContent = await ReadBlobFromUrlAsync(blobPath);

                // 2. Prepare the prompt with clear instructions
                string prompt = @"
        Analyze the following document and generate 10-15 multiple-choice questions in JSON array format.
        Each question should follow this EXACT structure:
        
        [
            {
                ""id"": ""q1-base"",
                ""text"": ""Question text here"",
                ""options"": [
                    { ""id"": ""q1o1"", ""text"": ""Option 1"" },
                    { ""id"": ""q1o2"", ""text"": ""Option 2"", ""isCorrect"": true },
                    { ""id"": ""q1o3"", ""text"": ""Option 3"" },
                    { ""id"": ""q1o4"", ""text"": ""Option 4"" }
                ],
                ""explanation"": ""Clear explanation why the correct answer is right"",
                ""documentReference"": ""Page or section reference""
            }
            // 9 more questions in the same format
        ]
        
        Important requirements:
        - Return ONLY the JSON array, no additional text or explanations
        - Ensure all questions are relevant to the document content
        - Include exactly 4 options per question
        - Mark only one correct answer per question
        - Provide specific document references
        
        Document content:
        " + blobContent;

                // 3. Initialize Azure OpenAI client
                string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
                string key = _appConfiguration["AzureOpenAI:Key"];

                var azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
                var chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");

                // 4. Create chat messages
                ChatMessage[] messages =
                {
            new SystemChatMessage("You are a helpful assistant that generates quiz questions in perfect JSON format."),
            new UserChatMessage(prompt)
        };

                // 5. Get completion from Azure OpenAI
                ChatCompletion completion = chatClient.CompleteChat(messages);
                string jsonResponse = completion.Content[0].Text;

                // 6. Clean and parse the JSON response
                jsonResponse = jsonResponse.Trim();

                // Sometimes the response might include markdown code blocks
                if (jsonResponse.StartsWith("```json"))
                {
                    jsonResponse = jsonResponse.Substring(7);
                }
                if (jsonResponse.EndsWith("```"))
                {
                    jsonResponse = jsonResponse.Substring(0, jsonResponse.Length - 3);
                }

                // 7. Deserialize to strongly-typed objects
                var questions = JsonSerializer.Deserialize<List<Question>>(jsonResponse);

                // 8. Validate we got the expected number of questions
                //if (questions == null || questions.Count != 10)
                //{
                //    throw new Exception("Did not receive the expected 10 questions");
                //}

                return questions;
            }
            catch (Exception ex)
            {
                // Log error and rethrow or handle appropriately
                //  _logger.LogError(ex, "Error generating questions from document");
                throw;
            }
        }

        public async Task<IActionResult> PostGenerateQuestions(string Path)
        {
            try
            {
                var questions = await GenerateQuestionsFromDocumentAsync(Path);
                return new JsonResult(questions);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error generating questions: {ex.Message}");
            }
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
        // Model classes
        public class Question
        {
            public string id { get; set; }
            public string text { get; set; }
            public List<Option> options { get; set; }
            public string explanation { get; set; }
            public string documentReference { get; set; }
        }

        public class Option
        {
            public string id { get; set; }
            public string text { get; set; }
            public bool isCorrect { get; set; }
        }

        public async Task<PartialViewResult> GetDesignationTrainingsList(int Id)
        {
            var data = await _trainingsAppService.GetDesignationTrainingList(Id);

            return PartialView("_GetDesignationTrainigsList", data);
        }

        public async Task<PartialViewResult> GetDepartmentTrainingsList(int Id)
        {
            var data = await _trainingsAppService.GetDepartmentTrainingList(Id);

            return PartialView("_GetDepartmentTrainigsList", data);
        }

        public async Task<PartialViewResult> GetTrainigsMatrix(long?[] UserIds, int?[] SkillSetIds, long?[] DepartmentIds, DateTime? From, DateTime? To, bool IsSelf = true)
        {
            var data = await _trainingsAppService.GetTrainingMatrix(UserIds, SkillSetIds, DepartmentIds);
            var model = new TrainingsViewModel
            {
                FilterText = "",
                SkillSetData = data,
                IsSelf = IsSelf,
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