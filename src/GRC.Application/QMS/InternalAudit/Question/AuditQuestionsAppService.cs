

using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Timing;
using Abp.UI;
using GRC.Authorization;
using GRC.Dto;
using GRC.FileStorage;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question.Dtos;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace GRC.QMS.InternalAudit.Question
{
    public class AuditQuestionsAppService : GRCAppServiceBase, IAuditQuestionsAppService
    {
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IBlobMethods _blobMethods;


        public AuditQuestionsAppService(
            IRepository<AuditQuestion> auditQuestionRepository,
            IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,
            IBlobMethods blobMethods)
        {
            _auditQuestionRepository = auditQuestionRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _blobMethods = blobMethods;
        }

        public async Task<PagedResultDto<GetAuditQuestionForViewDto>> GetAll(GetAllAuditQuestionsInput input)
        {

            var filteredAuditQuestions = _auditQuestionRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
                        .WhereIf(input.MinQuestionIdFilter != null, e => e.QuestionId >= input.MinQuestionIdFilter)
                        .WhereIf(input.MaxQuestionIdFilter != null, e => e.QuestionId <= input.MaxQuestionIdFilter)
                        .WhereIf(input.MinFindingIdFilter != null, e => e.FindingId >= input.MinFindingIdFilter)
                        .WhereIf(input.MaxFindingIdFilter != null, e => e.FindingId <= input.MaxFindingIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
                        .WhereIf(input.ReportFindingFilter > -1, e => (input.ReportFindingFilter == 1 && e.ReportFinding) || (input.ReportFindingFilter == 0 && !e.ReportFinding))
                        .WhereIf(input.MinChecklistSubClauseIdFilter != null, e => e.ChecklistSubClauseId >= input.MinChecklistSubClauseIdFilter)
                        .WhereIf(input.MaxChecklistSubClauseIdFilter != null, e => e.ChecklistSubClauseId <= input.MaxChecklistSubClauseIdFilter);

            var pagedAndFilteredAuditQuestions = filteredAuditQuestions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var auditQuestions = from o in pagedAndFilteredAuditQuestions
                                 select new GetAuditQuestionForViewDto()
                                 {
                                     AuditQuestion = new AuditQuestionDto
                                     {
                                         QuestionId = o.QuestionId,
                                         FindingId = o.FindingId,
                                         Description = o.Description,
                                         FilePath = o.FilePath,
                                         ReportFinding = o.ReportFinding,
                                         InternalAuditPlanChecklistId = o.InternalAuditPlanChecklistId,
                                         ChecklistSubClauseId = o.ChecklistSubClauseId,
                                         Id = o.Id
                                     }
                                 };

            var totalCount = await filteredAuditQuestions.CountAsync();

            return new PagedResultDto<GetAuditQuestionForViewDto>(
                totalCount,
                await auditQuestions.ToListAsync()
            );
        }

        public async Task<GetAuditQuestionForViewDto> GetAuditQuestionForView(int id)
        {
            var auditQuestion = await _auditQuestionRepository.GetAsync(id);

            var output = new GetAuditQuestionForViewDto { AuditQuestion = ObjectMapper.Map<AuditQuestionDto>(auditQuestion) };

            return output;
        }

        public async Task<GetAuditQuestionForEditOutput> GetAuditQuestionForEdit(EntityDto input)
        {
            var auditQuestion = await _auditQuestionRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetAuditQuestionForEditOutput { AuditQuestion = ObjectMapper.Map<CreateOrEditAuditQuestionDto>(auditQuestion) };

            return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditAuditQuestionDto1 input)
        {
            // Check if this is a JSON-based save
            if (input.SaveToJson && !string.IsNullOrEmpty(input.QuestionGuid) && input.InternalAuditPlanChecklistId.HasValue)
            {
                return await SaveToJsonAsync(input);
            }

            // Traditional database save
            int? id;
            if (input.Id == null)
            {
                id = await Create(input);
            }
            else
            {
                id = await Update(input);
            }
            return id;
        }

        /// <summary>
        /// Saves audit question answer data directly into the JSON structure in InternalAuditPlanChecklist
        /// </summary>
        private async Task<object> SaveToJsonAsync(CreateOrEditAuditQuestionDto1 input)
        {
            // Get the InternalAuditPlanChecklist that contains the JSON
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId.Value);
            if (planChecklist == null)
            {
                throw new Abp.UI.UserFriendlyException("Audit plan checklist not found");
            }

            if (string.IsNullOrEmpty(planChecklist.JsonData))
            {
                throw new Abp.UI.UserFriendlyException("JSON data not found in audit plan checklist");
            }

            // Auto-detect JSON structure type by checking actual JSON content
            // Clause-based JSON is array of clauses, Process-based is array of departments
            bool updated = false;

            var jsonTrimmed = planChecklist.JsonData.Trim();
            bool isClauseBased = jsonTrimmed.Contains("\"mainClause\"") || jsonTrimmed.Contains("\"subClauses\"");
            bool isProcessBased = jsonTrimmed.Contains("\"departmentId\"") || jsonTrimmed.Contains("\"processes\"");

            if (isClauseBased)
            {
                // Parse as clause-based structure (List<MastersDto>) - Uses QuesDto which preserves Finding object
                var masters = JsonConvert.DeserializeObject<List<GRC.InternalAudit.Dtos.MastersDto>>(planChecklist.JsonData);
                updated = await UpdateQuestionInClauseStructure(masters, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (isProcessBased)
            {
                // Parse as process-based structure (List<DepartmentDto>)
                var departments = JsonConvert.DeserializeObject<List<GRC.InternalAudit.InternalAuditPlansAppService.DepartmentDto>>(planChecklist.JsonData);
                updated = await UpdateQuestionInDepartmentStructure(departments, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(departments);
                }
            }
            else
            {
                throw new Abp.UI.UserFriendlyException("Unable to determine JSON structure type. JSON must contain either clause or department/process data.");
            }

            if (!updated)
            {
                throw new Abp.UI.UserFriendlyException($"Question with GUID {input.QuestionGuid} not found in JSON structure");
            }

            // Return the QuestionGuid as the identifier for JSON-based questions
            return input.QuestionGuid;
        }

        /// <summary>
        /// Updates a question in clause-based JSON structure (MastersDto -> ClausesDto -> QuesDto)
        /// Uses QuesDto which preserves Finding object and all other properties
        /// </summary>
        private async Task<bool> UpdateQuestionInClauseStructure(List<GRC.InternalAudit.Dtos.MastersDto> masters, CreateOrEditAuditQuestionDto1 input)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;

                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;

                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == input.QuestionGuid);
                    if (question != null)
                    {
                        // Update the audit answer data
                        // QuesDto has Finding property, so it will be preserved during serialization
                        question.FindingId = input.FindingId;
                        question.Description = input.Description;
                        question.FilePath = input.FilePath;
                        question.ReportFinding = input.ReportFinding;

                        // Set audit trail for JSON-based question-level tracking
                        var currentUser = await UserManager.GetUserByIdAsync((long)AbpSession.UserId);
                        if (question.CreatedBy == null)
                        {
                            question.CreatedBy = AbpSession.UserId;
                            question.CreatedByName = currentUser.FullName;
                            question.CreatedOn = Clock.Now;
                        }
                        question.LastModifiedBy = AbpSession.UserId;
                        question.LastModifiedByName = currentUser.FullName;
                        question.LastModifiedOn = Clock.Now;

                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Updates a question in department/process-based JSON structure (DepartmentDto -> ProcessDto -> QuesDto)
        /// Uses QuesDto which preserves Finding object and all other properties
        /// </summary>
        private async Task<bool> UpdateQuestionInDepartmentStructure(List<GRC.InternalAudit.InternalAuditPlansAppService.DepartmentDto> departments, CreateOrEditAuditQuestionDto1 input)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;

                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;

                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == input.QuestionGuid);
                    if (question != null)
                    {
                        // Update the audit answer data
                        // QuesDto has Finding property, so it will be preserved during serialization
                        question.FindingId = input.FindingId;
                        question.Description = input.Description;
                        question.FilePath = input.FilePath;
                        question.ReportFinding = input.ReportFinding;

                        // Set audit trail for JSON-based question-level tracking
                        var currentUser = await UserManager.GetUserByIdAsync((long)AbpSession.UserId);
                        if (question.CreatedBy == null)
                        {
                            question.CreatedBy = AbpSession.UserId;
                            question.CreatedByName = currentUser.FullName;
                            question.CreatedOn = Clock.Now;
                        }
                        question.LastModifiedBy = AbpSession.UserId;
                        question.LastModifiedByName = currentUser.FullName;
                        question.LastModifiedOn = Clock.Now;

                        return true;
                    }
                }
            }
            return false;
        }


        public async Task UpdateQuestion(CreateOrEditAuditQuestionDto2 input)
        {
            var auditQuestion = await _auditQuestionRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, auditQuestion);
        }

        protected virtual async Task<int?> Create(CreateOrEditAuditQuestionDto1 input)
        {
            var auditQuestion = ObjectMapper.Map<AuditQuestion>(input);


            if (AbpSession.TenantId != null)
            {
                auditQuestion.TenantId = (int?)AbpSession.TenantId;
            }


           return await _auditQuestionRepository.InsertAndGetIdAsync(auditQuestion);
        }

        protected virtual async Task<int?> Update(CreateOrEditAuditQuestionDto1 input)
        {
            var auditQuestion = await _auditQuestionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, auditQuestion);
            return input.Id;
        }

        public async Task Delete(EntityDto input)
        {
            await _auditQuestionRepository.DeleteAsync(input.Id);
        }

        /// <summary>
        /// Upload audit question evidence file to Azure Blob Storage
        /// </summary>
        public async Task<string> UploadQuestionEvidenceFile(Microsoft.AspNetCore.Http.IFormFile file, string folderName)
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
                    var blobName = folderName + "/" + newFileName;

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
        /// Download audit question evidence file from Azure Blob Storage
        /// </summary>
        public async Task<byte[]> DownloadQuestionEvidenceFile(string fileUrl)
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
        /// Delete audit question evidence file from Azure Blob Storage and database
        /// </summary>
        public async Task DeleteQuestionEvidenceFile(int questionId)
        {
            var question = await _auditQuestionRepository.GetAsync(questionId);

            if (question == null)
            {
                throw new UserFriendlyException(L("QuestionNotFound"));
            }

            // Delete from Azure Blob Storage if file exists
            if (!string.IsNullOrEmpty(question.FilePath))
            {
                try
                {
                    var container = await _blobMethods.SetUpContainer();

                    // Extract blob name from URL
                    var uri = new Uri(question.FilePath);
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
            question.FileName = null;
            question.FilePath = null;
            question.FileExtension = null;

            await _auditQuestionRepository.UpdateAsync(question);
        }

        #region Multiple Evidence Files Methods

        /// <summary>
        /// Upload multiple evidence files
        /// For Database-based: Save to AuditQuestion.JsonData
        /// For JSON-based: Save to InternalAuditPlanChecklist.JsonData organized by QuestionGuid
        /// </summary>
        public async Task<List<string>> UploadMultipleEvidenceFiles(List<Microsoft.AspNetCore.Http.IFormFile> files, UploadMultipleEvidenceFilesInput input)
        {
            var uploadedFilePaths = new List<string>();
            var container = await _blobMethods.SetUpContainer();

            // Upload all files to Azure Blob Storage
            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        var fileName = file.FileName;
                        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                        var extension = Path.GetExtension(fileName);

                        // Add timestamp to filename to ensure uniqueness
                        var newFileName = fileNameWithoutExtension + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;
                        var blobName = "AuditQuestions/" + newFileName;

                        await file.CopyToAsync(ms);
                        ms.Position = 0;

                        // Upload to Azure Blob
                        var blob = container.GetBlockBlobReference(blobName);
                        await blob.UploadFromStreamAsync(ms);

                        uploadedFilePaths.Add(blob.Uri.ToString());
                    }
                }
            }

            // Create evidence file DTOs
            var evidenceFiles = new List<AuditQuestionEvidenceDto>();
            for (int i = 0; i < files.Count; i++)
            {
                var file = files[i];
                evidenceFiles.Add(new AuditQuestionEvidenceDto
                {
                    FileId = Guid.NewGuid().ToString(),
                    FileName = file.FileName, // Keep full filename with extension
                    FilePath = uploadedFilePaths[i],
                    FileExtension = Path.GetExtension(file.FileName),
                    FileSize = file.Length,
                    UploadedOn = Clock.Now,
                    UploadedDate = Clock.Now,
                    UploadedBy = AbpSession.UserId.ToString()
                });
            }

            // Save metadata based on checklist type
            if (input.IsJsonBased)
            {
                // JSON-based: Save to InternalAuditPlanChecklist.JsonData
                await SaveToChecklistJsonData(input.InternalAuditPlanChecklistId.Value, input.QuestionGuid, evidenceFiles);
            }
            else
            {
                // Database-based: Save to AuditQuestion.JsonData
                await SaveToQuestionJsonData(input.AuditQuestionId.Value, evidenceFiles);
            }

            return uploadedFilePaths;
        }

        /// <summary>
        /// Get evidence files list
        /// </summary>
        public async Task<GetEvidenceFilesOutput> GetEvidenceFiles(GetEvidenceFilesInput input)
        {
            var output = new GetEvidenceFilesOutput();

            if (input.IsJsonBased)
            {
                // JSON-based: Get from InternalAuditPlanChecklist.JsonData
                output.Files = await GetFromChecklistJsonData(input.InternalAuditPlanChecklistId.Value, input.QuestionGuid);
            }
            else
            {
                // Database-based: Get from AuditQuestion.JsonData
                output.Files = await GetFromQuestionJsonData(input.AuditQuestionId.Value);
            }

            return output;
        }

        /// <summary>
        /// Delete evidence file
        /// </summary>
        public async Task DeleteEvidenceFile(DeleteEvidenceFileInput input)
        {
            // Delete from Azure Blob Storage
            try
            {
                var container = await _blobMethods.SetUpContainer();
                var uri = new Uri(input.FilePath);
                var blobName = uri.AbsolutePath.Substring(uri.AbsolutePath.IndexOf('/', 1) + 1);
                var blob = container.GetBlockBlobReference(blobName);
                await blob.DeleteIfExistsAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Error deleting file from Azure Blob Storage", ex);
            }

            // Remove from JsonData based on checklist type
            if (input.IsJsonBased)
            {
                // JSON-based: Remove from InternalAuditPlanChecklist.JsonData
                await RemoveFromChecklistJsonData(input.InternalAuditPlanChecklistId.Value, input.QuestionGuid, input.FilePath);
            }
            else
            {
                // Database-based: Remove from AuditQuestion.JsonData
                await RemoveFromQuestionJsonData(input.AuditQuestionId.Value, input.FilePath);
            }
        }

        #region Helper Methods

        /// <summary>
        /// Save evidence files to AuditQuestion.JsonData (Database-based)
        /// </summary>
        private async Task SaveToQuestionJsonData(int questionId, List<AuditQuestionEvidenceDto> newFiles)
        {
            var question = await _auditQuestionRepository.GetAsync(questionId);

            var existingFiles = new List<AuditQuestionEvidenceDto>();
            if (!string.IsNullOrEmpty(question.JsonData))
            {
                var jsonData = JsonConvert.DeserializeObject<Dictionary<string, object>>(question.JsonData);
                if (jsonData != null && jsonData.ContainsKey("evidenceFiles"))
                {
                    existingFiles = JsonConvert.DeserializeObject<List<AuditQuestionEvidenceDto>>(jsonData["evidenceFiles"].ToString());
                }
            }

            // Add new files
            existingFiles.AddRange(newFiles);

            // Save back to JsonData
            var jsonDataToSave = new Dictionary<string, object>
            {
                { "evidenceFiles", existingFiles }
            };

            question.JsonData = JsonConvert.SerializeObject(jsonDataToSave);
            await _auditQuestionRepository.UpdateAsync(question);
        }

        /// <summary>
        /// Save evidence files to InternalAuditPlanChecklist.JsonData (JSON-based)
        /// Uses the actual checklist structure: List<MastersDto> (Type 1) or List<DepartmentDto> (Type 2)
        /// </summary>
        private async Task SaveToChecklistJsonData(int checklistId, string questionGuid, List<AuditQuestionEvidenceDto> newFiles)
        {
            var checklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);

            if (string.IsNullOrEmpty(checklist.JsonData))
            {
                throw new UserFriendlyException("Checklist JSON data not found");
            }

            // Convert AuditQuestionEvidenceDto to CommunicationFileDto for storage
            var filesToAdd = newFiles.Select(f => new CommunicationFileDto
            {
                FileGuid = f.FileId ?? Guid.NewGuid().ToString(),
                FileName = f.FileName,
                FilePath = f.FilePath,
                FileExtension = f.FileExtension ?? Path.GetExtension(f.FileName), // Use stored extension or derive from filename
                FileSize = (int)(f.FileSize ?? 0),
                UploadedDate = f.UploadedOn ?? f.UploadedDate, // Use UploadedOn first, fallback to UploadedDate
                UploadedBy = AbpSession.UserId,
                UploadedByName = f.UploadedBy
            }).ToList();

            if (checklist.Type == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                var question = FindQuestionInMasters(masters, questionGuid);
                if (question != null)
                {
                    question.Files = question.Files ?? new List<CommunicationFileDto>();
                    question.Files.AddRange(filesToAdd);
                    checklist.JsonData = JsonConvert.SerializeObject(masters);
                    await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);
                }
            }
            else if (checklist.Type == 2) // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                var question = FindQuestionInDepartments(departments, questionGuid);
                if (question != null)
                {
                    question.Files = question.Files ?? new List<CommunicationFileDto>();
                    question.Files.AddRange(filesToAdd);
                    checklist.JsonData = JsonConvert.SerializeObject(departments);
                    await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);
                }
            }
        }

        /// <summary>
        /// Get evidence files from AuditQuestion.JsonData (Database-based)
        /// </summary>
        private async Task<List<AuditQuestionEvidenceDto>> GetFromQuestionJsonData(int questionId)
        {
            var question = await _auditQuestionRepository.GetAsync(questionId);

            if (string.IsNullOrEmpty(question.JsonData))
            {
                return new List<AuditQuestionEvidenceDto>();
            }

            var jsonData = JsonConvert.DeserializeObject<Dictionary<string, object>>(question.JsonData);
            if (jsonData != null && jsonData.ContainsKey("evidenceFiles"))
            {
                return JsonConvert.DeserializeObject<List<AuditQuestionEvidenceDto>>(jsonData["evidenceFiles"].ToString());
            }

            return new List<AuditQuestionEvidenceDto>();
        }

        /// <summary>
        /// Get evidence files from InternalAuditPlanChecklist.JsonData (JSON-based)
        /// Uses the actual checklist structure: List<MastersDto> (Type 1) or List<DepartmentDto> (Type 2)
        /// </summary>
        private async Task<List<AuditQuestionEvidenceDto>> GetFromChecklistJsonData(int checklistId, string questionGuid)
        {
            var checklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);

            if (string.IsNullOrEmpty(checklist.JsonData))
            {
                return new List<AuditQuestionEvidenceDto>();
            }

            QuesDto question = null;

            if (checklist.Type == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                question = FindQuestionInMasters(masters, questionGuid);
            }
            else if (checklist.Type == 2) // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                question = FindQuestionInDepartments(departments, questionGuid);
            }

            if (question?.Files != null && question.Files.Any())
            {
                // Convert CommunicationFileDto to AuditQuestionEvidenceDto for output
                return question.Files.Select(f => new AuditQuestionEvidenceDto
                {
                    FileId = f.FileGuid,
                    FileName = f.FileName,
                    FilePath = f.FilePath,
                    FileExtension = f.FileExtension ?? Path.GetExtension(f.FileName),
                    FileSize = f.FileSize,
                    UploadedOn = f.UploadedDate,
                    UploadedDate = f.UploadedDate ?? Clock.Now, // Also set UploadedDate for JS compatibility
                    UploadedBy = f.UploadedByName
                }).ToList();
            }

            return new List<AuditQuestionEvidenceDto>();
        }

        /// <summary>
        /// Remove evidence file from AuditQuestion.JsonData (Database-based)
        /// </summary>
        private async Task RemoveFromQuestionJsonData(int questionId, string filePath)
        {
            var question = await _auditQuestionRepository.GetAsync(questionId);

            if (string.IsNullOrEmpty(question.JsonData))
            {
                return;
            }

            var jsonData = JsonConvert.DeserializeObject<Dictionary<string, object>>(question.JsonData);
            if (jsonData != null && jsonData.ContainsKey("evidenceFiles"))
            {
                var files = JsonConvert.DeserializeObject<List<AuditQuestionEvidenceDto>>(jsonData["evidenceFiles"].ToString());
                files.RemoveAll(f => f.FilePath == filePath);
                jsonData["evidenceFiles"] = files;

                question.JsonData = JsonConvert.SerializeObject(jsonData);
                await _auditQuestionRepository.UpdateAsync(question);
            }
        }

        /// <summary>
        /// Remove evidence file from InternalAuditPlanChecklist.JsonData (JSON-based)
        /// Uses the actual checklist structure: List<MastersDto> (Type 1) or List<DepartmentDto> (Type 2)
        /// </summary>
        private async Task RemoveFromChecklistJsonData(int checklistId, string questionGuid, string filePath)
        {
            var checklist = await _internalAuditPlanChecklistRepository.GetAsync(checklistId);

            if (string.IsNullOrEmpty(checklist.JsonData))
            {
                return;
            }

            if (checklist.Type == 1) // Clause-based
            {
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                var question = FindQuestionInMasters(masters, questionGuid);
                if (question?.Files != null)
                {
                    question.Files.RemoveAll(f => f.FilePath == filePath);
                    checklist.JsonData = JsonConvert.SerializeObject(masters);
                    await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);
                }
            }
            else if (checklist.Type == 2) // Process-based
            {
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                var question = FindQuestionInDepartments(departments, questionGuid);
                if (question?.Files != null)
                {
                    question.Files.RemoveAll(f => f.FilePath == filePath);
                    checklist.JsonData = JsonConvert.SerializeObject(departments);
                    await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);
                }
            }
        }

        /// <summary>
        /// Find question by GUID in clause-based (MastersDto) structure
        /// Structure: MastersDto -> Clauses (List<ClausesDto>) -> Questions (List<QuesDto>)
        /// </summary>
        private QuesDto FindQuestionInMasters(List<MastersDto> masters, string questionGuid)
        {
            if (masters == null || string.IsNullOrEmpty(questionGuid))
                return null;

            foreach (var master in masters)
            {
                if (master.Clauses != null)
                {
                    foreach (var clause in master.Clauses)
                    {
                        if (clause.Questions != null)
                        {
                            var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                            if (question != null)
                                return question;
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Find question by GUID in process-based (DepartmentDto) structure
        /// Structure: DepartmentDto -> Processes (List<ProcessDto>) -> Questions (List<QuesDto>)
        /// </summary>
        private QuesDto FindQuestionInDepartments(List<DepartmentDto> departments, string questionGuid)
        {
            if (departments == null || string.IsNullOrEmpty(questionGuid))
                return null;

            foreach (var dept in departments)
            {
                if (dept.Processes != null)
                {
                    foreach (var process in dept.Processes)
                    {
                        if (process.Questions != null)
                        {
                            var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
                            if (question != null)
                                return question;
                        }
                    }
                }
            }

            return null;
        }

        #endregion

        #endregion
    }
}