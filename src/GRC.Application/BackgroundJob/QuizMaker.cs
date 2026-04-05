using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.ObjectMapping;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.Threading.BackgroundWorkers;
using Abp.Threading.Timers;
using Abp.Timing;
using OpenAI;
using System.ClientModel;
using Azure.Storage.Blobs;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Configuration;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.MultiTenancy;
using GRC.TrainingManagement;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Transactions;
using UglyToad.PdfPig;

namespace GRC.BackgroundJob
{
    public class QuizMaker : PeriodicBackgroundWorkerBase, ITransientDependency
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IObjectMapper _objectMapper;
        private readonly ITrainingsAppService _trainingsAppService;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly int _chunkSizeTokens;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IHostEnvironment _env;
        private readonly TenantManager _tenantManager;


        public QuizMaker(
            IAppConfigurationAccessor configurationAccessor,
            IObjectMapper objectMapper,
            IBackgroundJobManager backgroundJobManager,
            AbpTimer timer,
            IUnitOfWorkManager unitOfWorkManager,
            IRepository<Todolist> todolistRepository,
            IRepository<ProjectFile> projectFileRepository,
            ITrainingsAppService trainingsAppService,
            IHostEnvironment env,
            TenantManager tenantManager)
            : base(timer)
        {
            _todolistRepository = todolistRepository;
            _projectFileRepository = projectFileRepository;
            BackgroundJobManager = backgroundJobManager;
            _objectMapper = objectMapper;
            _trainingsAppService = trainingsAppService;
            _appConfiguration = configurationAccessor.Configuration;
            _unitOfWorkManager = unitOfWorkManager;
            _env = env;
            _tenantManager = tenantManager;

            _chunkSizeTokens = 100000;
            Timer.Period = 3600000; // 1 hour
        }

        [UnitOfWork]
        protected override async void DoWork()
        {

            using (var uow = _unitOfWorkManager.Begin(TransactionScopeOption.RequiresNew))
            {
                try
                {
                    using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
                    { 
                        var quizCheck = await _projectFileRepository.GetAllListAsync(c => c.Quiz == null && c.ModuleId==6 && (c.FileExtension == ".docx" || c.FileExtension == ".pptx" || c.FileExtension == "pdf") && c.IsApproved);

                        foreach (var quiz in quizCheck)
                        {
                            try
                            {
                                if (quiz.FilePath==null && quiz.FileExtension == ".docx" || quiz.FileExtension == ".xlsx" || quiz.FileExtension == ".pptx")
                                {
                                    string tenant = "Next Level";

                                    if (quiz.TenantId != null)
                                    {
                                        tenant = _tenantManager.GetByIdAsync((int)quiz.TenantId).Result.TenancyName;
                                    }
                                    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant);
                                    if (!Directory.Exists(dir))
                                    {
                                        Directory.CreateDirectory(dir);
                                    }
                                    string filePath = Path.Combine(dir, (quiz.FileName + quiz.FileExtension));
                                  //  using var stream = System.IO.File.Create(filePath);
                                    using (var stream = System.IO.File.Create(filePath))
                                    {
                                        stream.Write(quiz.Bytes, 0, quiz.Bytes.Length);
                                    }
                                //    stream.Write(quiz.Bytes, 0, quiz.Bytes.Length);
                                    //Uri siteUri = new Uri("http://www.contoso.com/");

                                    string url = "https://mynextlevel.online/Clients/" + $"{tenant}/{quiz.FileName + quiz.FileExtension}";
                                
                                    var questions = await GenerateQuestionsFromChunksAsync(url);
                                    quiz.Quiz = JsonSerializer.Serialize(questions);
                                    await _projectFileRepository.UpdateAsync(quiz);
                                }
                                else
                                {
                                    string path = SimpleStringCipher.Instance.Decrypt(quiz.FilePath);

                                    var questions = await GenerateQuestionsFromChunksAsync(path);
                                    quiz.Quiz = JsonSerializer.Serialize(questions);
                                    await _projectFileRepository.UpdateAsync(quiz);
                                }

                            }
                            catch (Exception ex)
                            {
                                continue;
                            }
                        }
                    }
                    await uow.CompleteAsync();
                    Logger.Info("Unit of work completed successfully");
                }
                catch (Exception ex)
                {
                    Logger.Error("QuizMaker job failed", ex);
                    throw;
                }

            }
        }

        public async Task<List<Question>> GenerateQuestionsFromChunksAsync(string documentPath)
        {
            try
            {
                var chunks = ExtractDocumentChunks(documentPath);
                var allQuestions = new List<Question>();

                foreach (var chunk in chunks)
                {
                    var chunkQuestions = await ProcessChunkAsync(chunk);
                    allQuestions.AddRange(chunkQuestions);

                    if (allQuestions.Count >= 20)
                        break;

                    await Task.Delay(1000);
                }

                return FormatQuestions(allQuestions.Take(20).ToList());
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        private List<DocumentChunk> ExtractDocumentChunks(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();
            return extension switch
            {
                ".pdf" => ExtractPdfChunks(filePath),
                ".docx" => ExtractWordChunks(filePath),
                ".pptx" => ExtractWordChunks(filePath),
                _ => throw new NotSupportedException($"File type {extension} not supported")
            };
        }

        private List<DocumentChunk> ExtractPdfChunks(string filePath)
        {
            var chunks = new List<DocumentChunk>();
            int chunkIndex = 0;
            StringBuilder currentChunk = new StringBuilder();
            int currentTokenCount = 0;
            int currentPosition = 0;
            var blobClient = new BlobClient(new Uri(filePath));

            using (MemoryStream stream = new MemoryStream())
            {
                blobClient.DownloadTo(stream);
                stream.Position = 0;

                using (var document = PdfDocument.Open(stream, new ParsingOptions()))
                {
                    foreach (var page in document.GetPages())
                    {
                        var pageText = string.Join(" ", page.GetWords().Select(w => w.Text));
                        var pageTokens = EstimateTokenCount(pageText);

                        if (currentTokenCount + pageTokens > _chunkSizeTokens && currentChunk.Length > 0)
                        {
                            chunks.Add(new DocumentChunk(
                                chunkIndex++,
                                currentChunk.ToString(),
                                currentPosition - currentChunk.Length,
                                currentPosition - 1
                            ));
                            currentChunk.Clear();
                            currentTokenCount = 0;
                        }

                        currentChunk.AppendLine(pageText);
                        currentTokenCount += pageTokens;
                        currentPosition += pageText.Length + Environment.NewLine.Length;
                    }
                }
            }

            if (currentChunk.Length > 0)
            {
                chunks.Add(new DocumentChunk(
                    chunkIndex,
                    currentChunk.ToString(),
                    currentPosition - currentChunk.Length,
                    currentPosition - 1
                ));
            }

            return chunks;
        }

        private List<DocumentChunk> ExtractWordChunks(string filePath)
        {
            var chunks = new List<DocumentChunk>();
            int chunkIndex = 0;
            StringBuilder currentChunk = new StringBuilder();
            int currentTokenCount = 0;
            int currentPosition = 0;
            var blobClient = new BlobClient(new Uri(filePath));

            using (MemoryStream stream = new MemoryStream())
            {
                blobClient.DownloadTo(stream);
                stream.Position = 0;

                using (WordprocessingDocument doc = WordprocessingDocument.Open(stream, false))
                {
                    var paragraphs = doc.MainDocumentPart.Document.Body.Elements<Paragraph>().ToList();

                    foreach (var para in paragraphs)
                    {
                        var paraText = para.InnerText;
                        var paraTokens = EstimateTokenCount(paraText);

                        if (currentTokenCount + paraTokens > _chunkSizeTokens && currentChunk.Length > 0)
                        {
                            chunks.Add(new DocumentChunk(
                                chunkIndex++,
                                currentChunk.ToString(),
                                currentPosition - currentChunk.Length,
                                currentPosition - 1
                            ));
                            currentChunk.Clear();
                            currentTokenCount = 0;
                        }

                        currentChunk.AppendLine(paraText);
                        currentTokenCount += paraTokens;
                        currentPosition += paraText.Length + Environment.NewLine.Length;
                    }
                }
            }

            if (currentChunk.Length > 0)
            {
                chunks.Add(new DocumentChunk(
                    chunkIndex,
                    currentChunk.ToString(),
                    currentPosition - currentChunk.Length,
                    currentPosition - 1
                ));
            }

            return chunks;
        }

        private async Task<List<Question>> ProcessChunkAsync(DocumentChunk chunk)
        {
            try
            {
                string prompt = BuildChunkPrompt(chunk);
                string jsonResponse = await GetAzureOpenAIResponseAsync(prompt);

                var questions = ParseQuestions(jsonResponse);
                questions.ForEach(q => q.DocumentReference = $"Chunk {chunk.Index} (Pos: {chunk.StartPosition}-{chunk.EndPosition})");

                return questions;
            }
            catch (Exception ex)
            {
                // Log error
                return new List<Question>();
            }
        }

        private async Task<string> GetAzureOpenAIResponseAsync(string prompt)
        {
            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];

            if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Azure OpenAI configuration is missing");
            }

            var deployment = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";
            var chatClient = new ChatClient(
                credential: new ApiKeyCredential(key),
                model: deployment,
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri(endpoint),
                    NetworkTimeout = TimeSpan.FromMinutes(25)
                });

            ChatMessage[] messages =
            {
                new SystemChatMessage("You are a helpful assistant that generates quiz questions in perfect JSON format."),
                new UserChatMessage(prompt)
            };

            ChatCompletion completion = await chatClient.CompleteChatAsync(messages);
            return completion.Content[0].Text;
        }

        private string BuildChunkPrompt(DocumentChunk chunk)
        {
            return $@"Analyze this document section and atleast 15 multiple-choice questions in JSON format.if the document is a Template type or Form type or Format type then no need to generate question in JSON format or read document, just return empty string.
Return ONLY a JSON array following this structure:
[
    {{
        ""Id"": ""q1-base"",
        ""Text"": ""Question text here"",
        ""Options"": [
            {{ ""Id"": ""q1o1"", ""Text"": ""Option 1"" }},
            {{ ""Id"": ""q1o2"", ""Text"": ""Option 2"", ""IsCorrect"": true }},
            {{ ""Id"": ""q1o3"", ""Text"": ""Option 3"" }},
            {{ ""Id"": ""q1o4"", ""Text"": ""Option 4"" }}
        ],
        ""Explanation"": ""Clear explanation why the correct answer is right with page number"",
        ""DocumentReference"": ""page number with reference of the question"",
        ""TimesUsed: 0 // Track how many times this question has been used default is 0""

    }}
]

Document section:
{chunk.Content}";
        }

        private List<Question> ParseQuestions(string jsonResponse)
        {
            try
            {
                if (jsonResponse.StartsWith("```json"))
                {
                    jsonResponse = jsonResponse[7..^3];
                }

                return JsonSerializer.Deserialize<List<Question>>(jsonResponse)
                    ?? throw new Exception("Invalid question format");
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        private List<Question> FormatQuestions(List<Question> questions)
        {
            for (int i = 0; i < questions.Count; i++)
            {
                questions[i].Id = $"q{i + 1}";
                for (int j = 0; j < questions[i].Options.Count; j++)
                {
                    questions[i].Options[j].Id = $"{questions[i].Id}o{j + 1}";
                }
            }
            return questions;
        }

        private int EstimateTokenCount(string text) => (int)Math.Ceiling(text.Length / 4.0);

        public class Question
        {
            public string Id { get; set; }
            public string Text { get; set; }
            public List<Option> Options { get; set; }
            public string Explanation { get; set; }
            public string DocumentReference { get; set; }
            public int? TimesUsed { get; set; }

        }

        public class Option
        {
            public string Id { get; set; }
            public string Text { get; set; }
            public bool IsCorrect { get; set; }
        }

        public class DocumentChunk
        {
            public int Index { get; }
            public string Content { get; }
            public int StartPosition { get; }
            public int EndPosition { get; }

            public DocumentChunk(int index, string content, int startPosition, int endPosition)
            {
                Index = index;
                Content = content;
                StartPosition = startPosition;
                EndPosition = endPosition;
            }
        }
    }
}