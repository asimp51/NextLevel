using Abp;
using Abp.Application.Services;
using Abp.Authorization;
using Abp.BackgroundJobs;
using Abp.Domain.Repositories;
using Abp.Localization;
using Abp.Notifications;
using Abp.RealTime;
using Abp.Timing;
using Abp.UI;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Chat;
using GRC.FileStorage;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.Notifications;
using GRC.QMS.App.InternalAudit;
using GRC.WorkManagement.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.QMS.InternalAudit.Question
{
    /// <summary>
    /// Application service for managing JSON-based audit question operations
    /// Handles files, communications, and findings stored in JSON structure
    /// </summary>
    [AbpAuthorize]
    public class AuditQuestionJsonAppService : GRCAppServiceBase, IApplicationService
    {
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly UserManager _userManager;
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly IOnlineClientManager _onlineClientManager;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IAppNotifier _appNotifier;
        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;

        public AuditQuestionJsonAppService(
            IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,
            IRepository<InternalAuditPlan> internalAuditPlanRepository,
            IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,
            IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository,
            IBlobMethods blobMethods,
            UserManager userManager,
            IRepository<InternalAuditSchedule> internalAuditScheduleRepository,
            IBackgroundJobManager backgroundJobManager,
            IOnlineClientManager onlineClientManager,
            IChatCommunicator chatCommunicator,
            IAppNotifier appNotifier)
        {
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _blobMethods = blobMethods;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _userManager = userManager;
            _backgroundJobManager = backgroundJobManager;
            _onlineClientManager = onlineClientManager;
            _chatCommunicator = chatCommunicator;
            _appNotifier = appNotifier;
        }

        #region File Upload Methods

        /// <summary>
        /// Upload file to question level
        /// Path: Auditplan/{planId}/Question/{questionGuid}/{fileName}
        /// </summary>
        public async Task<CommunicationFileDto> UploadQuestionFile(UploadQuestionFileInput input)
        {
            // Validate
            if (input.File == null || input.File.Length == 0)
            {
                throw new UserFriendlyException("File is required");
            }

            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Build blob path
            var fileName = Path.GetFileName(input.File.FileName);
            var fileExtension = Path.GetExtension(fileName);
            var blobPath = $"Auditplan/{input.InternalAuditPlanId}/Question/{input.QuestionGuid}/{fileName}";

            // Upload to blob
            var container = await _blobMethods.SetUpContainer();
            using (var ms = new MemoryStream())
            {
                input.File.CopyTo(ms);
                var fileBytes = ms.ToArray();

                var metaData = new Dictionary<string, string>
                {
                    { "MediaType", input.File.ContentType },
                    { "TenantId", AbpSession.TenantId.ToString() },
                    { "UserId", AbpSession.UserId.ToString() },
                    { "QuestionGuid", input.QuestionGuid },
                    { "DocumentFolder", blobPath }
                };

                var blob = await _blobMethods.UploadFromByteArray(fileBytes, blobPath, input.File.ContentType, metaData, "no-cache");

                // Create file DTO
                var fileDto = new CommunicationFileDto
                {
                    FileGuid = Guid.NewGuid().ToString(),
                    FilePath = blob.Uri.ToString(),
                    FileName = fileName,
                    FileExtension = fileExtension,
                    ContentType = input.File.ContentType,
                    FileSize = (int)input.File.Length,
                    UploadedDate = Clock.Now,
                    UploadedBy = AbpSession.UserId,
                    UploadedByName = _userManager.GetUserById((long)AbpSession.UserId).FullName
                };

                // Update JSON
                await AddFileToQuestionInJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, fileDto, planChecklist.Type ?? 1);

                return fileDto;
            }
        }

        /// <summary>
        /// Upload file to finding level
        /// Path: Auditplan/{planId}/Question/{questionGuid}/Finding/{fileName}
        /// </summary>
        public async Task<FindingFileDto> UploadFindingFile(UploadFindingFileInput input)
        {
            // Validate
            if (input.File == null || input.File.Length == 0)
            {
                throw new UserFriendlyException("File is required");
            }

            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Build blob path
            var fileName = Path.GetFileName(input.File.FileName);
            var fileExtension = Path.GetExtension(fileName);
            var blobPath = $"Auditplan/{input.InternalAuditPlanId}/Question/{input.QuestionGuid}/Finding/{fileName}";

            // Upload to blob
            var container = await _blobMethods.SetUpContainer();
            using (var ms = new MemoryStream())
            {
                input.File.CopyTo(ms);
                var fileBytes = ms.ToArray();

                var metaData = new Dictionary<string, string>
                {
                    { "MediaType", input.File.ContentType },
                    { "TenantId", AbpSession.TenantId.ToString() },
                    { "UserId", AbpSession.UserId.ToString() },
                    { "QuestionGuid", input.QuestionGuid },
                    { "FindingGuid", input.FindingGuid },
                    { "DocumentFolder", blobPath }
                };

                var blob = await _blobMethods.UploadFromByteArray(fileBytes, blobPath, input.File.ContentType, metaData, "no-cache");

                // Create file DTO
                var fileDto = new FindingFileDto
                {
                    FileGuid = Guid.NewGuid().ToString(),
                    FilePath = blob.Uri.ToString(),
                    FileName = fileName,
                    FileExtension = fileExtension,
                    ContentType = input.File.ContentType,
                    FileSize = (int)input.File.Length,
                    UploadedDate = Clock.Now,
                    UploadedBy = AbpSession.UserId,
                    UploadedByName = _userManager.GetUserById((long)AbpSession.UserId).FullName
                };

                // Update JSON
                await AddFileToFindingInJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, input.FindingGuid, fileDto, planChecklist.Type ?? 1);

                return fileDto;
            }
        }

        /// <summary>
        /// Upload file to communication level
        /// Path: Auditplan/{planId}/Question/{questionGuid}/Communication/{chatGuid}/{fileName}
        /// </summary>
        public async Task<CommunicationFileDto> UploadCommunicationFile(UploadCommunicationFileInput input)
        {
            // Validate
            if (input.File == null || input.File.Length == 0)
            {
                throw new UserFriendlyException("File is required");
            }

            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Build blob path
            var fileName = Path.GetFileName(input.File.FileName);
            var fileExtension = Path.GetExtension(fileName);
            var blobPath = $"Auditplan/{input.InternalAuditPlanId}/Question/{input.QuestionGuid}/Communication/{input.ChatGuid}/{fileName}";

            // Upload to blob
            var container = await _blobMethods.SetUpContainer();
            using (var ms = new MemoryStream())
            {
                input.File.CopyTo(ms);
                var fileBytes = ms.ToArray();

                var metaData = new Dictionary<string, string>
                {
                    { "MediaType", input.File.ContentType },
                    { "TenantId", AbpSession.TenantId.ToString() },
                    { "UserId", AbpSession.UserId.ToString() },
                    { "QuestionGuid", input.QuestionGuid },
                    { "ChatGuid", input.ChatGuid },
                    { "DocumentFolder", blobPath }
                };

                var blob = await _blobMethods.UploadFromByteArray(fileBytes, blobPath, input.File.ContentType, metaData, "no-cache");

                // Create file DTO
                var fileDto = new CommunicationFileDto
                {
                    FileGuid = Guid.NewGuid().ToString(),
                    FilePath = blob.Uri.ToString(),
                    FileName = fileName,
                    FileExtension = fileExtension,
                    ContentType = input.File.ContentType,
                    FileSize = (int)input.File.Length,
                    UploadedDate = Clock.Now,
                    UploadedBy = AbpSession.UserId,
                    UploadedByName = _userManager.GetUserById((long)AbpSession.UserId).FullName
                };

                // Update JSON
                await AddFileToCommunicationInJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, input.ChatGuid, fileDto, planChecklist.Type ?? 1);

                return fileDto;
            }
        }

        #endregion

        #region File Delete Methods

        /// <summary>
        /// Delete question file (hard delete from blob + JSON)
        /// </summary>
        public async Task DeleteQuestionFile(DeleteQuestionFileInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Delete from blob
            var container = await _blobMethods.SetUpContainer();
            await _blobMethods.DeleteBlob(container, input.FilePath);

            // Delete from JSON
            await RemoveFileFromQuestionInJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, input.FileGuid, planChecklist.Type ?? 1);
        }

        /// <summary>
        /// Delete finding file (hard delete from blob + JSON)
        /// </summary>
        public async Task DeleteFindingFile(DeleteFindingFileInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Delete from blob
            var container = await _blobMethods.SetUpContainer();
            await _blobMethods.DeleteBlob(container, input.FilePath);

            // Delete from JSON
            await RemoveFileFromFindingInJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, input.FindingGuid, input.FileGuid, planChecklist.Type ?? 1);
        }

        /// <summary>
        /// Delete communication file (hard delete from blob + JSON)
        /// </summary>
        public async Task DeleteCommunicationFile(DeleteCommunicationFileInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Delete from blob
            var container = await _blobMethods.SetUpContainer();
            await _blobMethods.DeleteBlob(container, input.FilePath);

            // Delete from JSON
            await RemoveFileFromCommunicationInJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, input.ChatGuid, input.FileGuid, planChecklist.Type ?? 1);
        }

        #endregion

        #region JSON Helper Methods for Files

        // These methods will be implemented in the next part to handle adding/removing files from JSON structure
        // They need to handle both clause-based (Type=1) and process-based (Type=2) structures

        private async Task AddFileToQuestionInJson(int checklistId, string questionGuid, CommunicationFileDto file, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = AddFileToQuestionInClauseStructure(masters, questionGuid, file);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = AddFileToQuestionInProcessStructure(processes, questionGuid, file);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Question with GUID {questionGuid} not found");
            }
        }

        private bool AddFileToQuestionInClauseStructure(List<MastersDto> masters, string questionGuid, CommunicationFileDto file)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        if (question.Files == null)
                        {
                            question.Files = new List<CommunicationFileDto>();
                        }
                        question.Files.Add(file);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool AddFileToQuestionInProcessStructure(List<DepartmentDto> processes, string questionGuid, CommunicationFileDto file)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        if (question.Files == null)
                        {
                            question.Files = new List<CommunicationFileDto>();
                        }
                        question.Files.Add(file);
                        return true;
                    }
                }
            }
            return false;
        }

        private async Task RemoveFileFromQuestionInJson(int checklistId, string questionGuid, string fileGuid, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = RemoveFileFromQuestionInClauseStructure(masters, questionGuid, fileGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = RemoveFileFromQuestionInProcessStructure(processes, questionGuid, fileGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"File with GUID {fileGuid} not found");
            }
        }

        private bool RemoveFileFromQuestionInClauseStructure(List<MastersDto> masters, string questionGuid, string fileGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null && question.Files != null)
                    {
                        var file = question.Files.FirstOrDefault(f => f.FileGuid == fileGuid);
                        if (file != null)
                        {
                            question.Files.Remove(file);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool RemoveFileFromQuestionInProcessStructure(List<DepartmentDto> processes, string questionGuid, string fileGuid)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null && question.Files != null)
                    {
                        var file = question.Files.FirstOrDefault(f => f.FileGuid == fileGuid);
                        if (file != null)
                        {
                            question.Files.Remove(file);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Similar methods for Finding and Communication files will be added in next part

        private async Task AddFileToFindingInJson(int checklistId, string questionGuid, string findingGuid, FindingFileDto file, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = AddFileToFindingInClauseStructure(masters, questionGuid, findingGuid, file);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = AddFileToFindingInProcessStructure(processes, questionGuid, findingGuid, file);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Finding with GUID {findingGuid} not found");
            }
        }

        private bool AddFileToFindingInClauseStructure(List<MastersDto> masters, string questionGuid, string findingGuid, FindingFileDto file)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                        if (finding != null)
                        {
                            if (finding.Files == null)
                            {
                                finding.Files = new List<FindingFileDto>();
                            }
                            finding.Files.Add(file);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool AddFileToFindingInProcessStructure(List<DepartmentDto> processes, string questionGuid, string findingGuid, FindingFileDto file)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                        if (finding != null)
                        {
                            if (finding.Files == null)
                            {
                                finding.Files = new List<FindingFileDto>();
                            }
                            finding.Files.Add(file);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private async Task RemoveFileFromFindingInJson(int checklistId, string questionGuid, string findingGuid, string fileGuid, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = RemoveFileFromFindingInClauseStructure(masters, questionGuid, findingGuid, fileGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = RemoveFileFromFindingInProcessStructure(processes, questionGuid, findingGuid, fileGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"File with GUID {fileGuid} not found in finding");
            }
        }

        private bool RemoveFileFromFindingInClauseStructure(List<MastersDto> masters, string questionGuid, string findingGuid, string fileGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                        if (finding?.Files != null)
                        {
                            var file = finding.Files.FirstOrDefault(f => f.FileGuid == fileGuid);
                            if (file != null)
                            {
                                finding.Files.Remove(file);
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool RemoveFileFromFindingInProcessStructure(List<DepartmentDto> processes, string questionGuid, string findingGuid, string fileGuid)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                        if (finding?.Files != null)
                        {
                            var file = finding.Files.FirstOrDefault(f => f.FileGuid == fileGuid);
                            if (file != null)
                            {
                                finding.Files.Remove(file);
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        private async Task AddFileToCommunicationInJson(int checklistId, string questionGuid, string chatGuid, CommunicationFileDto file, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = AddFileToCommunicationInClauseStructure(masters, questionGuid, chatGuid, file);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = AddFileToCommunicationInProcessStructure(processes, questionGuid, chatGuid, file);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Communication with GUID {chatGuid} not found");
            }
        }

        private bool AddFileToCommunicationInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid, CommunicationFileDto file)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            if (comm.Files == null)
                            {
                                comm.Files = new List<CommunicationFileDto>();
                            }
                            comm.Files.Add(file);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool AddFileToCommunicationInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid, CommunicationFileDto file)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            if (comm.Files == null)
                            {
                                comm.Files = new List<CommunicationFileDto>();
                            }
                            comm.Files.Add(file);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private async Task RemoveFileFromCommunicationInJson(int checklistId, string questionGuid, string chatGuid, string fileGuid, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = RemoveFileFromCommunicationInClauseStructure(masters, questionGuid, chatGuid, fileGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = RemoveFileFromCommunicationInProcessStructure(processes, questionGuid, chatGuid, fileGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"File with GUID {fileGuid} not found in communication");
            }
        }

        private bool RemoveFileFromCommunicationInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid, string fileGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm?.Files != null)
                        {
                            var file = comm.Files.FirstOrDefault(f => f.FileGuid == fileGuid);
                            if (file != null)
                            {
                                comm.Files.Remove(file);
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool RemoveFileFromCommunicationInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid, string fileGuid)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm?.Files != null)
                        {
                            var file = comm.Files.FirstOrDefault(f => f.FileGuid == fileGuid);
                            if (file != null)
                            {
                                comm.Files.Remove(file);
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        #endregion

        #region Finding CRUD Methods

        /// <summary>
        /// Add a new finding to JSON question
        /// </summary>
        public async Task<AuditFindingDataDto> AddFinding(AddFindingToJsonInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Create finding DTO
            var findingGuid = Guid.NewGuid().ToString();
            var finding = new AuditFindingDataDto
            {
                FindingGuid = findingGuid,
                Standard = input.Standard,
                Requirement = input.Requirement,
                Finding = input.Finding,
                Evidence = input.Evidence,
                Classification = input.Classification,
                StatusId = (int)Status.ModuleStatusNames.Finding.Open, // Default to Open
                StatusName = "Open",
                CreatedDate = Clock.Now,
                CreatedUserId = AbpSession.UserId,
                CreatedByName = _userManager.GetUserById((long)AbpSession.UserId).FullName,
                Files = new List<FindingFileDto>()
            };

            // Handle file uploads if any
            if (input.Files != null && input.Files.Count > 0)
            {
                foreach (var file in input.Files)
                {
                    var uploadInput = new UploadFindingFileInput
                    {
                        InternalAuditPlanChecklistId = input.InternalAuditPlanChecklistId,
                        InternalAuditPlanId = planChecklist.InternalAuditPlanId.Value,
                        QuestionGuid = input.QuestionGuid,
                        FindingGuid = findingGuid,
                        File = file
                    };
                    var uploadedFile = await UploadFindingFile(uploadInput);
                    finding.Files.Add(uploadedFile);
                }
            }

            // Add to JSON
            await AddFindingToJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, finding, planChecklist.Type ?? 1);

            return finding;
        }

        /// <summary>
        /// Update an existing finding in JSON
        /// </summary>
        public async Task UpdateFinding(UpdateFindingInJsonInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Update JSON
            bool updated = false;
            if (planChecklist.Type == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = UpdateFindingInClauseStructure(masters, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = UpdateFindingInProcessStructure(processes, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Finding with GUID {input.FindingGuid} not found");
            }
        }

        /// <summary>
        /// Delete a finding from JSON (hard delete)
        /// </summary>
        public async Task DeleteFinding(DeleteFindingFromJsonInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Get the finding to delete its files first
            AuditFindingDataDto finding = null;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                finding = FindFindingInClauseStructure(masters, input.QuestionGuid, input.FindingGuid);
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                finding = FindFindingInProcessStructure(processes, input.QuestionGuid, input.FindingGuid);
            }

            // Delete all files from blob storage
            if (finding?.Files != null && finding.Files.Count > 0)
            {
                var container = await _blobMethods.SetUpContainer();
                foreach (var file in finding.Files)
                {
                    await _blobMethods.DeleteBlob(container, file.FilePath);
                }
            }

            // Remove from JSON
            bool updated = false;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = RemoveFindingFromClauseStructure(masters, input.QuestionGuid, input.FindingGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = RemoveFindingFromProcessStructure(processes, input.QuestionGuid, input.FindingGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Finding with GUID {input.FindingGuid} not found");
            }
        }

        /// <summary>
        /// Get all findings for a question
        /// </summary>
        public async Task<GetFindingsOutput> GetFindings(GetFindingsInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            List<AuditFindingDataDto> findings = null;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                findings = GetFindingsFromClauseStructure(masters, input.QuestionGuid);
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                findings = GetFindingsFromProcessStructure(processes, input.QuestionGuid);
            }

            return new GetFindingsOutput
            {
                Findings = findings ?? new List<AuditFindingDataDto>()
            };
        }

        #endregion

        #region Finding JSON Helper Methods

        private async Task AddFindingToJson(int checklistId, string questionGuid, AuditFindingDataDto finding, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = AddFindingInClauseStructure(masters, questionGuid, finding);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = AddFindingInProcessStructure(processes, questionGuid, finding);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Question with GUID {questionGuid} not found");
            }
        }

        private bool AddFindingInClauseStructure(List<MastersDto> masters, string questionGuid, AuditFindingDataDto finding)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        if (question.Findings == null)
                        {
                            question.Findings = new List<AuditFindingDataDto>();
                        }
                        question.Findings.Add(finding);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool AddFindingInProcessStructure(List<DepartmentDto> processes, string questionGuid, AuditFindingDataDto finding)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        if (question.Findings == null)
                        {
                            question.Findings = new List<AuditFindingDataDto>();
                        }
                        question.Findings.Add(finding);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool UpdateFindingInClauseStructure(List<MastersDto> masters, UpdateFindingInJsonInput input)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == input.QuestionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == input.FindingGuid);
                        if (finding != null)
                        {
                            // Update fields
                            finding.Standard = input.Standard ?? finding.Standard;
                            finding.Requirement = input.Requirement ?? finding.Requirement;
                            finding.Finding = input.Finding ?? finding.Finding;
                            finding.Evidence = input.Evidence ?? finding.Evidence;
                            finding.Classification = input.Classification ?? finding.Classification;
                            finding.StatusId = input.StatusId ?? finding.StatusId;
                            finding.LastModifiedDate = Clock.Now;
                            finding.LastModifiedUserId = AbpSession.UserId;
                            finding.LastModifiedByName = _userManager.GetUserById((long)AbpSession.UserId).FullName;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool UpdateFindingInProcessStructure(List<DepartmentDto> processes, UpdateFindingInJsonInput input)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == input.QuestionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == input.FindingGuid);
                        if (finding != null)
                        {
                            // Update fields
                            finding.Standard = input.Standard ?? finding.Standard;
                            finding.Requirement = input.Requirement ?? finding.Requirement;
                            finding.Finding = input.Finding ?? finding.Finding;
                            finding.Evidence = input.Evidence ?? finding.Evidence;
                            finding.Classification = input.Classification ?? finding.Classification;
                            finding.StatusId = input.StatusId ?? finding.StatusId;
                            finding.LastModifiedDate = Clock.Now;
                            finding.LastModifiedUserId = AbpSession.UserId;
                            finding.LastModifiedByName = _userManager.GetUserById((long)AbpSession.UserId).FullName;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private AuditFindingDataDto FindFindingInClauseStructure(List<MastersDto> masters, string questionGuid, string findingGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        return question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                    }
                }
            }
            return null;
        }

        private AuditFindingDataDto FindFindingInProcessStructure(List<DepartmentDto> processes, string questionGuid, string findingGuid)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        return question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                    }
                }
            }
            return null;
        }

        private bool RemoveFindingFromClauseStructure(List<MastersDto> masters, string questionGuid, string findingGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                        if (finding != null)
                        {
                            question.Findings.Remove(finding);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool RemoveFindingFromProcessStructure(List<DepartmentDto> processes, string questionGuid, string findingGuid)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Findings != null)
                    {
                        var finding = question.Findings.FirstOrDefault(f => f.FindingGuid == findingGuid);
                        if (finding != null)
                        {
                            question.Findings.Remove(finding);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private List<AuditFindingDataDto> GetFindingsFromClauseStructure(List<MastersDto> masters, string questionGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        return question.Findings ?? new List<AuditFindingDataDto>();
                    }
                }
            }
            return new List<AuditFindingDataDto>();
        }

        private List<AuditFindingDataDto> GetFindingsFromProcessStructure(List<DepartmentDto> processes, string questionGuid)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;
                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;
                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        return question.Findings ?? new List<AuditFindingDataDto>();
                    }
                }
            }
            return new List<AuditFindingDataDto>();
        }

        #endregion

        #region Communication CRUD Methods

        /// <summary>
        /// Add a new communication message to question
        /// </summary>
        public async Task<CommunicationDto> AddCommunication(AddCommunicationInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Get receiver name if provided
            string receiverName = null;
            if (input.ReceiverId.HasValue)
            {
                var receiver = _userManager.GetUserById(input.ReceiverId.Value);
                receiverName = receiver?.FullName;
            }

            // Determine sender role from plan assignment
            var senderRole = "Auditee";
            if (planChecklist.InternalAuditPlanId.HasValue)
            {
                senderRole = await GetSenderRoleForPlanAsync(planChecklist.InternalAuditPlanId.Value);
            }

            // Create communication DTO
            var chatGuid = Guid.NewGuid().ToString();
            var communication = new CommunicationDto
            {
                ChatGuid = chatGuid,
                SenderId = AbpSession.UserId.Value,
                SenderName = _userManager.GetUserById((long)AbpSession.UserId).FullName,
                SenderRole = senderRole,
                ReceiverId = input.ReceiverId,
                ReceiverName = receiverName,
                Message = input.Message,
                IsRead = false,
                IsApproved = null,
                IsRejected = null,
                CreatedDate = Clock.Now,
                IsEdited = false,
                EditedDate = null,
                Files = new List<CommunicationFileDto>()
            };

            // Handle file uploads if any
            if (input.Files != null && input.Files.Count > 0)
            {
                foreach (var file in input.Files)
                {
                    var uploadInput = new UploadCommunicationFileInput
                    {
                        InternalAuditPlanChecklistId = input.InternalAuditPlanChecklistId,
                        InternalAuditPlanId = planChecklist.InternalAuditPlanId.Value,
                        QuestionGuid = input.QuestionGuid,
                        ChatGuid = chatGuid,
                        File = file
                    };
                    var uploadedFile = await UploadCommunicationFile(uploadInput);
                    communication.Files.Add(uploadedFile);
                }
            }

            // Add to JSON
            await AddCommunicationToJson(input.InternalAuditPlanChecklistId, input.QuestionGuid, communication, planChecklist.Type ?? 1);

            // ✅ Send Email & Notification
            if (input.ReceiverId.HasValue)
            {
                await SendCommunicationNotificationAsync(
                    planChecklist,
                    input.QuestionGuid,
                    communication,
                    input.ReceiverId.Value
                );
            }

            return communication;
        }

        /// <summary>
        /// Edit an existing communication message
        /// </summary>
        public async Task EditCommunication(EditCommunicationInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Update JSON
            bool updated = false;
            if (planChecklist.Type == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = EditCommunicationInClauseStructure(masters, input.QuestionGuid, input.ChatGuid, input.Message);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2) // Process-based
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = EditCommunicationInProcessStructure(processes, input.QuestionGuid, input.ChatGuid, input.Message);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Communication with GUID {input.ChatGuid} not found");
            }
        }

        /// <summary>
        /// Delete a communication message (hard delete)
        /// </summary>
        public async Task DeleteCommunication(DeleteCommunicationInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            // Get the communication to delete its files first
            CommunicationDto communication = null;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                communication = FindCommunicationInClauseStructure(masters, input.QuestionGuid, input.ChatGuid);
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                communication = FindCommunicationInProcessStructure(processes, input.QuestionGuid, input.ChatGuid);
            }

            // Delete all files from blob storage
            if (communication?.Files != null && communication.Files.Count > 0)
            {
                var container = await _blobMethods.SetUpContainer();
                foreach (var file in communication.Files)
                {
                    await _blobMethods.DeleteBlob(container, file.FilePath);
                }
            }

            // Remove from JSON
            bool updated = false;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = RemoveCommunicationFromClauseStructure(masters, input.QuestionGuid, input.ChatGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = RemoveCommunicationFromProcessStructure(processes, input.QuestionGuid, input.ChatGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Communication with GUID {input.ChatGuid} not found");
            }
        }

        /// <summary>
        /// Mark communication as read
        /// </summary>
        public async Task MarkCommunicationAsRead(MarkCommunicationAsReadInput input)
        {
            // Get checklist
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            bool updated = false;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = MarkCommunicationAsReadInClauseStructure(masters, input.QuestionGuid, input.ChatGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = MarkCommunicationAsReadInProcessStructure(processes, input.QuestionGuid, input.ChatGuid);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Communication with GUID {input.ChatGuid} not found");
            }
        }

        /// <summary>
        /// Approve communication
        /// </summary>
        public async Task ApproveCommunication(ApproveCommunicationInput input)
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
        }

        /// <summary>
        /// Reject communication
        /// </summary>
        public async Task RejectCommunication(RejectCommunicationInput input)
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
        }

        /// <summary>
        /// Bulk update communication status at the question level (Accept/Reject all evidence)
        /// Called when auditor clicks "Accept Evidence" or "Reject Evidence" for the entire question
        /// </summary>
        public async Task UpdateCommunicationStatus(UpdateCommunicationStatusInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            bool isApproved = input.Status == "Approved";
            bool isRejected = input.Status == "Rejected";

            bool updated = false;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = SetAllCommunicationsStatusInClauseStructure(masters, input.QuestionGuid, isApproved, isRejected);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = SetAllCommunicationsStatusInProcessStructure(processes, input.QuestionGuid, isApproved, isRejected);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"No communications found for question {input.QuestionGuid}");
            }
        }

        /// <summary>
        /// Get all communications for a question
        /// </summary>
        public async Task<GetCommunicationsOutput> GetCommunications(GetCommunicationsInput input)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId);
            if (planChecklist == null)
            {
                throw new UserFriendlyException("Audit plan checklist not found");
            }

            List<CommunicationDto> communications = null;
            if (planChecklist.Type == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                communications = GetCommunicationsFromClauseStructure(masters, input.QuestionGuid);
            }
            else if (planChecklist.Type == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                communications = GetCommunicationsFromProcessStructure(processes, input.QuestionGuid);
            }

            // Determine if current user is Auditor for this plan
            var isAuditor = false;
            if (planChecklist.InternalAuditPlanId.HasValue)
            {
                isAuditor = await IsUserAuditorForPlanAsync(planChecklist.InternalAuditPlanId.Value);
            }

            return new GetCommunicationsOutput
            {
                Communications = communications ?? new List<CommunicationDto>(),
                IsAuditor = isAuditor
            };
        }

        #endregion

        #region Communication JSON Helper Methods

        private async Task AddCommunicationToJson(int checklistId, string questionGuid, CommunicationDto communication, int checklistType)
        {
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);
            bool updated = false;

            if (checklistType == 1)
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = AddCommunicationInClauseStructure(masters, questionGuid, communication);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (checklistType == 2)
            {
                var processes = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                updated = AddCommunicationInProcessStructure(processes, questionGuid, communication);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new UserFriendlyException($"Question with GUID {questionGuid} not found");
            }

            // Explicitly save changes to ensure the update is persisted before the next request reads
            // This prevents race condition when multiple communications are added in rapid succession
            await CurrentUnitOfWork.SaveChangesAsync();
        }

        private bool AddCommunicationInClauseStructure(List<MastersDto> masters, string questionGuid, CommunicationDto communication)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        if (question.Communications == null)
                        {
                            question.Communications = new List<CommunicationDto>();
                        }
                        question.Communications.Add(communication);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool AddCommunicationInProcessStructure(List<DepartmentDto> departments, string questionGuid, CommunicationDto communication)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        if (question.Communications == null)
                        {
                            question.Communications = new List<CommunicationDto>();
                        }
                        question.Communications.Add(communication);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool EditCommunicationInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid, string message)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            comm.Message = message;
                            comm.IsEdited = true;
                            comm.EditedDate = Clock.Now;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool EditCommunicationInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid, string message)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            comm.Message = message;
                            comm.IsEdited = true;
                            comm.EditedDate = Clock.Now;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private CommunicationDto FindCommunicationInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        return question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                    }
                }
            }
            return null;
        }

        private CommunicationDto FindCommunicationInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        return question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                    }
                }
            }
            return null;
        }

        private bool RemoveCommunicationFromClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            question.Communications.Remove(comm);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool RemoveCommunicationFromProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            question.Communications.Remove(comm);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool MarkCommunicationAsReadInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            comm.IsRead = true;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool MarkCommunicationAsReadInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            comm.IsRead = true;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool SetCommunicationApprovalInClauseStructure(List<MastersDto> masters, string questionGuid, string chatGuid, bool isApproved, bool isRejected)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            comm.IsApproved = isApproved;
                            comm.IsRejected = isRejected;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool SetCommunicationApprovalInProcessStructure(List<DepartmentDto> departments, string questionGuid, string chatGuid, bool isApproved, bool isRejected)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null)
                    {
                        var comm = question.Communications.FirstOrDefault(c => c.ChatGuid == chatGuid);
                        if (comm != null)
                        {
                            comm.IsApproved = isApproved;
                            comm.IsRejected = isRejected;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Bulk set all communications for a question in clause-based structure
        /// </summary>
        private bool SetAllCommunicationsStatusInClauseStructure(List<MastersDto> masters, string questionGuid, bool isApproved, bool isRejected)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null && question.Communications.Count > 0)
                    {
                        foreach (var comm in question.Communications)
                        {
                            comm.IsApproved = isApproved;
                            comm.IsRejected = isRejected;
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Bulk set all communications for a question in process-based structure
        /// </summary>
        private bool SetAllCommunicationsStatusInProcessStructure(List<DepartmentDto> departments, string questionGuid, bool isApproved, bool isRejected)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question?.Communications != null && question.Communications.Count > 0)
                    {
                        foreach (var comm in question.Communications)
                        {
                            comm.IsApproved = isApproved;
                            comm.IsRejected = isRejected;
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        private List<CommunicationDto> GetCommunicationsFromClauseStructure(List<MastersDto> masters, string questionGuid)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;
                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;
                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        return question.Communications ?? new List<CommunicationDto>();
                    }
                }
            }
            return new List<CommunicationDto>();
        }

        private List<CommunicationDto> GetCommunicationsFromProcessStructure(List<DepartmentDto> departments, string questionGuid)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;
                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;
                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                    if (question != null)
                    {
                        return question.Communications ?? new List<CommunicationDto>();
                    }
                }
            }
            return new List<CommunicationDto>();
        }

        /// <summary>
        /// Send email and real-time notification for new audit communication
        /// </summary>
        private async Task SendCommunicationNotificationAsync(
            InternalAuditPlanChecklist planChecklist,
            string questionGuid,
            CommunicationDto communication,
            long receiverId)
        {
            // Get audit plan
            var auditPlan = await _internalAuditPlanRepository.GetAsync(planChecklist.InternalAuditPlanId.Value);
            var auditCode = await _internalAuditScheduleRepository.GetAsync(auditPlan.InternalAuditScheduleId);

            // Get sender and receiver user identifiers
            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);
            var receiver = new UserIdentifier(AbpSession.TenantId, receiverId);

            // Get question details for the email
            string questionText = "";
            string clauseOrProcess = "";

            if (planChecklist.Type == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                foreach (var master in masters)
                {
                    if (master.Clauses == null) continue;
                    foreach (var clause in master.Clauses)
                    {
                        if (clause.Questions == null) continue;
                        var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                        if (question != null)
                        {
                            questionText = question.Question ?? "";
                            clauseOrProcess = $"{master.MasterName} > {clause.ClauseName}";
                            break;
                        }
                    }
                    if (!string.IsNullOrEmpty(questionText)) break;
                }
            }
            else if (planChecklist.Type == 2) // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                foreach (var dept in departments)
                {
                    if (dept.SubClause == null) continue;
                    foreach (var subClause in dept.SubClause)
                    {
                        if (subClause.Questions == null) continue;
                        var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                        if (question != null)
                        {
                            questionText = question.Question ?? "";
                            clauseOrProcess = $"{dept.DisplayName} > {subClause.ClauseName}";
                            break;
                        }
                    }
                    if (!string.IsNullOrEmpty(questionText)) break;
                }
            }

            // Send real-time notification via SignalR
            await _appNotifier.SendMessageAsync(
                receiver,
// With this line:
new LocalizableString("NewAuditCommunication", GRCConsts.LocalizationSourceName),
                new Dictionary<string, object>
                {
                    { "AuditCode", auditCode.AutoCode },
                    { "SenderName", communication.SenderName },
                    { "Message", (communication.Message?.Length > 50 ? communication.Message.Substring(0, 47) + "..." : communication.Message) ?? "" }
                },
                NotificationSeverity.Info
            );

            // Update online users count and send real-time communication via SignalR
            var clients = _onlineClientManager.GetAllByUserId(receiver);
            if (clients.Any())
            {
                await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails
                {
                    Message = $"New audit communication: {communication.Message?.Substring(0, Math.Min(50, communication.Message?.Length ?? 0))}...",
                    UserId = receiverId
                });

                // Send real-time audit communication via SignalR
                await _chatCommunicator.SendAuditCommunication(clients, new AuditCommunicationMessageDto
                {
                    InternalAuditPlanChecklistId = planChecklist.Id,
                    QuestionGuid = questionGuid,
                    ChatGuid = communication.ChatGuid,
                    Message = communication.Message,
                    SenderId = communication.SenderId ?? 0,
                    SenderName = communication.SenderName,
                    SenderRole = communication.SenderRole ?? "Auditee",
                    SentDate = communication.CreatedDate,
                    TimeAgo = "Just now",
                    HasAttachments = communication.Files != null && communication.Files.Any(),
                    Attachments = communication.Files?.Select(f => new AuditCommunicationAttachmentDto
                    {
                        FileGuid = f.FileGuid,
                        FileName = f.FileName,
                        FilePath = f.FilePath,
                        FileIcon = GetFileIcon(f.FileName)
                    }).ToList() ?? new List<AuditCommunicationAttachmentDto>()
                });
            }

            // Send email notification via background job
            await _backgroundJobManager.EnqueueAsync<AuditCommunicationNotificationJob, AuditCommunicationNotificationJobArgs>(
                new AuditCommunicationNotificationJobArgs
                {
                    TenantId = AbpSession.TenantId,
                    InternalAuditPlanChecklistId = planChecklist.Id,
                    AuditPlanId = auditPlan.Id,
                    AuditPlanName = auditCode.AutoCode,
                    QuestionGuid = questionGuid,
                    QuestionText = questionText,
                    ClauseOrProcess = clauseOrProcess,
                    CommunicationData = communication,
                    ReceiverId = receiverId,
                    SenderId = AbpSession.UserId.Value
                });
        }

        /// <summary>
        /// Gets the Font Awesome icon class for a file based on its extension
        /// </summary>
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

        #region Auditor/Auditee Role Detection

        /// <summary>
        /// Determines if the current user is an Auditor for the given audit plan.
        /// Checks both InternalAuditPlanAuditors (AuditorId) and InternalAuditPlanAuditTeams (AuditTeamId).
        /// If the user is not in either table, they are considered an Auditee.
        /// </summary>
        private async Task<bool> IsUserAuditorForPlanAsync(int internalAuditPlanId)
        {
            var userId = AbpSession.UserId.Value;

            // Check InternalAuditPlanAuditors table
            var isAuditor = await _internalAuditPlanAuditorRepository.GetAll()
                .AnyAsync(a => a.InternalAuditPlanId == internalAuditPlanId && a.AuditorId == userId);

            if (isAuditor) return true;

            // Check InternalAuditPlanAuditTeams table (AuditTeamId is actually UserId)
            var isTeamMember = await _internalAuditPlanAuditTeamRepository.GetAll()
                .AnyAsync(t => t.InternalAuditPlanId == internalAuditPlanId && t.AuditTeamId == userId);

            return isTeamMember;
        }

        /// <summary>
        /// Gets the sender role ("Auditor" or "Auditee") for the current user based on plan assignment.
        /// </summary>
        private async Task<string> GetSenderRoleForPlanAsync(int internalAuditPlanId)
        {
            var isAuditor = await IsUserAuditorForPlanAsync(internalAuditPlanId);
            return isAuditor ? "Auditor" : "Auditee";
        }

        #endregion
    }
}
