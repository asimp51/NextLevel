using Abp.Organizations;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inpection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using GRC.Authorization.Users;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using GRC.StoreProcedure;
using GRC.QMS.App.InternalAudit;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using GRC.FileStorage;
using GRC.BCM;
using Abp.BackgroundJobs;
using GRC.Chat;
using Abp.RealTime;
using Abp.Timing;

namespace GRC.Inpection
{
    [AbpAuthorize(AppPermissions.Pages_Inspections)]
    public class InspectionsAppService : GRCAppServiceBase, IInspectionsAppService
    {
        private readonly IRepository<GRC.Inpection.Inspection> _inspectionRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<InpectionType> _lookup_inspectionTypeRepository;
        private readonly IRepository<InspectionLocation> _lookup_inspectionLocationRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly IRepository<Vendor> _vendorRepository;
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IOnlineClientManager _onlineClientManager;

        public InspectionsAppService(
            IRepository<GRC.Inpection.Inspection> inspectionRepository,
            IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,
            IRepository<InpectionType> lookup_inspectionTypeRepository,
            IRepository<InspectionLocation> lookup_inspectionLocationRepository,
            IRepository<User, long> lookup_userRepository,
            IStoreProcedureRepository storeProcedureRepository,
            IRepository<ChecklistDetail> checklistDetailRepository,
            IBlobMethods blobMethods,
            IRepository<Vendor> vendorRepository,
            IBackgroundJobManager backgroundJobManager,
            IChatCommunicator chatCommunicator,
            IOnlineClientManager onlineClientManager)
        {
            _inspectionRepository = inspectionRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_inspectionTypeRepository = lookup_inspectionTypeRepository;
            _lookup_inspectionLocationRepository = lookup_inspectionLocationRepository;
            _lookup_userRepository = lookup_userRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _blobMethods = blobMethods;
            _vendorRepository = vendorRepository;
            _backgroundJobManager = backgroundJobManager;
            _chatCommunicator = chatCommunicator;
            _onlineClientManager = onlineClientManager;
        }

        public async Task<PagedResultDto<GetInspectionForViewDto>> GetAll(GetAllInspectionsInput input)
        {

            var filteredInspections = _inspectionRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Purpose.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.ExternalUser.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.InternalUser.Contains(input.Filter) || e.FileName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinDateFilter != null, e => e.Date >= input.MinDateFilter)
                        .WhereIf(input.MaxDateFilter != null, e => e.Date <= input.MaxDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PurposeFilter), e => e.Purpose == input.PurposeFilter)
                        .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        .WhereIf(input.MinChecklistIdFilter != null, e => e.ChecklistId >= input.MinChecklistIdFilter)
                        .WhereIf(input.MaxChecklistIdFilter != null, e => e.ChecklistId <= input.MaxChecklistIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ShiftFilter), e => e.Shift == input.ShiftFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ExternalUserFilter), e => e.ExternalUser == input.ExternalUserFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.InternalUserFilter), e => e.InternalUser == input.InternalUserFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
                        .WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
                        .WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

            var pagedAndFilteredInspections = filteredInspections
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var inspections = from o in pagedAndFilteredInspections
                              join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()

                              join o2 in _lookup_inspectionTypeRepository.GetAll() on o.InspectionTypeId equals o2.Id into j2
                              from s2 in j2.DefaultIfEmpty()

                              join o3 in _lookup_inspectionLocationRepository.GetAll() on o.InspectionLocationId equals o3.Id into j3
                              from s3 in j3.DefaultIfEmpty()

                              join o4 in _checklistDetailRepository.GetAll() on o.ChecklistId equals o4.Id into j4
                              from s4 in j4.DefaultIfEmpty()

                              select new
                              {

                                  o.Title,
                                  o.Date,
                                  o.Purpose,
                                  o.Status,
                                  o.ChecklistId,
                                  o.Shift,
                                  o.ExternalUser,
                                  o.FilePath,
                                  o.FileExtension,
                                  o.InternalUser,
                                  o.FileName,
                                  o.FileSize,
                                  o.InspectionTypeId,
                                  o.InspectionLocationId,
                                  Id = o.Id,
                                  OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                  InspectionTypeTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString(),
                                  InspectionLocationTitle = s3 == null || s3.Title == null ? "" : s3.Title.ToString(),
                                  ChecklistName = s4 == null || s4.ChecklistName == null ? "" : s4.ChecklistName.ToString()
                              };

            var totalCount = await filteredInspections.CountAsync();

            var dbList = await inspections.ToListAsync();
            var results = new List<GetInspectionForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetInspectionForViewDto()
                {
                    Inspection = new InspectionDto
                    {

                        Title = o.Title,
                        Date = o.Date,
                        Purpose = o.Purpose,
                        Status = o.Status,
                        ChecklistId = o.ChecklistId,
                        Shift = o.Shift,
                        ExternalUser = o.ExternalUser,
                        FilePath = o.FilePath,
                        FileExtension = o.FileExtension,
                        InternalUser = o.InternalUser,
                        FileName = o.FileName,
                        FileSize = o.FileSize,
                        InspectionTypeId = o.InspectionTypeId,
                        InspectionLocationId = o.InspectionLocationId,
                        Id = o.Id,
                    },
                    OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                    InspectionTypeTitle = o.InspectionTypeTitle,
                    InspectionLocationTitle = o.InspectionLocationTitle,
                    ChecklistName = o.ChecklistName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetInspectionForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<GetInspectionForEditOutput> GetInspectionForEdit(EntityDto input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetInspectionForEditOutput { Inspection = ObjectMapper.Map<CreateOrEditInspectionDto>(inspection) };

            if (output.Inspection.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Inspection.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.Inspection.InspectionTypeId != null)
            {
                var _lookupInspectionType = await _lookup_inspectionTypeRepository.FirstOrDefaultAsync((int)output.Inspection.InspectionTypeId);
                output.InspectionTypeTitle = _lookupInspectionType?.Title?.ToString();
            }

            if (output.Inspection.InspectionLocationId != null)
            {
                var _lookupInspectionLocation = await _lookup_inspectionLocationRepository.FirstOrDefaultAsync((int)output.Inspection.InspectionLocationId);
                output.InspectionLocationTitle = _lookupInspectionLocation?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditInspectionDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Create)]
        protected virtual async Task Create(CreateOrEditInspectionDto input)
        {
            var inspection = ObjectMapper.Map<GRC.Inpection.Inspection>(input);

            if (AbpSession.TenantId != null)
            {
                inspection.TenantId = (int?)AbpSession.TenantId;
            }

            // Set default status to Scheduled (1) on create
            inspection.Status = (int)GRC.Status.ModuleStatusNames.Inspection.Scheduled;

            await _inspectionRepository.InsertAsync(inspection);

        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        protected virtual async Task Update(CreateOrEditInspectionDto input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, inspection);

        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _inspectionRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<InspectionOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new InspectionOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<InspectionTypeLookupTableDto>> GetAllInspectionTypeForTableDropdown()
        {
            return await _lookup_inspectionTypeRepository.GetAll()
                .Select(inspectionType => new InspectionTypeLookupTableDto
                {
                    Id = inspectionType.Id,
                    DisplayName = inspectionType == null || inspectionType.Title == null ? "" : inspectionType.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<InspectionLocationLookupTableDto>> GetAllInspectionLocationForTableDropdown()
        {
            return await _lookup_inspectionLocationRepository.GetAll()
                .Select(inspectionLocation => new InspectionLocationLookupTableDto
                {
                    Id = inspectionLocation.Id,
                    DisplayName = inspectionLocation == null || inspectionLocation.Title == null ? "" : inspectionLocation.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<IEnumerable<Employee>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = false,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
            }
            return result;
        }

        public async Task<List<IncidentUserLookupTableDto1>> GetAllUserForTableDropdown()
        {
            return await (from u in _lookup_userRepository.GetAll()
                          select new IncidentUserLookupTableDto1
                          {
                              Id = u.FullName,
                              Text = u.FullName
                          }).ToListAsync();
        }

        /// <summary>
        /// Gets all vendors for dropdown selection
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<VendorLookupDto>> GetAllVendorsForDropdown()
        {
            return await _vendorRepository.GetAll()
                .Select(v => new VendorLookupDto
                {
                    Id = v.Id,
                    SupplierName = v.SupplierName,
                    PrimaryEmail = v.PrimaryEmail,
                    PrimaryContactPerson = v.PrimaryContactPerson,
                    PrimaryPhone = v.PrimaryPhone,
                    Location = v.Location,
                    Services = v.Services
                })
                .OrderBy(v => v.SupplierName)
                .ToListAsync();
        }

        /// <summary>
        /// Gets vendor details by ID
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<VendorLookupDto> GetVendorById(int vendorId)
        {
            var vendor = await _vendorRepository.FirstOrDefaultAsync(vendorId);
            if (vendor == null) return null;

            return new VendorLookupDto
            {
                Id = vendor.Id,
                SupplierName = vendor.SupplierName,
                PrimaryEmail = vendor.PrimaryEmail,
                PrimaryContactPerson = vendor.PrimaryContactPerson,
                PrimaryPhone = vendor.PrimaryPhone,
                Location = vendor.Location,
                Services = vendor.Services
            };
        }

        /// <summary>
        /// Attaches a checklist to an inspection by copying the checklist's JsonData to the inspection.
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task AttachChecklist(int inspectionId, int checklistId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var checklist = await _checklistDetailRepository.FirstOrDefaultAsync(checklistId);
            if (checklist == null)
            {
                throw new UserFriendlyException(L("ChecklistNotFound"));
            }

            // Copy the checklist JsonData to inspection
            inspection.ChecklistId = checklistId;
            inspection.JsonData = checklist.JsonData;

            await _inspectionRepository.UpdateAsync(inspection);
        }

        /// <summary>
        /// Gets an inspection with its checklist data for execution.
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<GetInspectionForViewDto> GetInspectionWithChecklist(int inspectionId)
        {
            var inspection = await _inspectionRepository.GetAll()
                .Include(e => e.OrganizationUnitFk)
                .Include(e => e.InspectionTypeFk)
                .Include(e => e.InspectionLocationFk)
                .FirstOrDefaultAsync(e => e.Id == inspectionId);

            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            string checklistName = null;
            if (inspection.ChecklistId.HasValue)
            {
                var checklist = await _checklistDetailRepository.FirstOrDefaultAsync(inspection.ChecklistId.Value);
                checklistName = checklist?.ChecklistName;
            }

            return new GetInspectionForViewDto
            {
                Inspection = new InspectionDto
                {
                    Id = inspection.Id,
                    Title = inspection.Title,
                    Date = inspection.Date,
                    Purpose = inspection.Purpose,
                    Status = inspection.Status,
                    ChecklistId = inspection.ChecklistId,
                    JsonData = inspection.JsonData,
                    Shift = inspection.Shift,
                    ExternalUser = inspection.ExternalUser,
                    InternalUser = inspection.InternalUser,
                    FilePath = inspection.FilePath,
                    FileExtension = inspection.FileExtension,
                    FileName = inspection.FileName,
                    FileSize = inspection.FileSize,
                    OrganizationUnitId = inspection.OrganizationUnitId,
                    InspectionTypeId = inspection.InspectionTypeId,
                    InspectionLocationId = inspection.InspectionLocationId
                },
                OrganizationUnitDisplayName = inspection.OrganizationUnitFk?.DisplayName,
                InspectionTypeTitle = inspection.InspectionTypeFk?.Title,
                InspectionLocationTitle = inspection.InspectionLocationFk?.Title,
                ChecklistName = checklistName
            };
        }

        /// <summary>
        /// Updates the inspection's JsonData with answers from the checklist execution.
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task UpdateInspectionJsonData(UpdateInspectionJsonDataInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            inspection.JsonData = input.JsonData;
            await _inspectionRepository.UpdateAsync(inspection);
        }

        /// <summary>
        /// Uploads a response image (photo, media, annotation, signature) to Azure Blob storage.
        /// Returns the blob URL to replace base64 data in the checklist JSON.
        /// </summary>
        public async Task<string> UploadResponseImage(string base64Data, int inspectionId, int checklistId, string questionId, string imageType)
        {
            if (string.IsNullOrEmpty(base64Data))
                return string.Empty;

            // Strip data URL prefix if present (e.g., "data:image/png;base64,")
            var base64Content = base64Data;
            var contentType = "image/png";
            if (base64Data.Contains(","))
            {
                var parts = base64Data.Split(',');
                base64Content = parts[1];
                if (parts[0].Contains(":") && parts[0].Contains(";"))
                {
                    contentType = parts[0].Split(':')[1].Split(';')[0];
                }
            }

            var fileBytes = Convert.FromBase64String(base64Content);

            // Determine file extension from content type
            var extension = ".png";
            if (contentType.Contains("jpeg") || contentType.Contains("jpg")) extension = ".jpg";
            else if (contentType.Contains("gif")) extension = ".gif";
            else if (contentType.Contains("webp")) extension = ".webp";
            else if (contentType.Contains("mp4")) extension = ".mp4";
            else if (contentType.Contains("webm")) extension = ".webm";

            // Build storage path: inspection-responses/{inspectionId}/{checklistId}/{questionId}/{imageType}-{timestamp}.ext
            var timestamp = DateTime.UtcNow.Ticks;
            var blobPath = $"inspection-responses/{inspectionId}/{checklistId}/{questionId}/{imageType}-{timestamp}{extension}";

            var container = await _blobMethods.SetUpContainer();

            var metaData = new Dictionary<string, string>
            {
                { "MediaType", contentType },
                { "TenantId", AbpSession.TenantId.ToString() },
                { "UserId", AbpSession.UserId.ToString() },
                { "InspectionId", inspectionId.ToString() },
                { "QuestionId", questionId ?? "" },
                { "ImageType", imageType ?? "response" },
                { "DocumentFolder", "inspection-responses" }
            };

            var blob = await _blobMethods.UploadFromByteArray(fileBytes, blobPath, contentType, metaData, "no-cache");
            return blob.Uri.ToString();
        }

        #region Helper Methods

        /// <summary>
        /// Parses the JsonData to the structured DTO
        /// </summary>
        private InspectionChecklistJsonDto ParseJsonData(string jsonData)
        {
            if (string.IsNullOrWhiteSpace(jsonData))
            {
                return new InspectionChecklistJsonDto();
            }

            try
            {
                return JsonConvert.DeserializeObject<InspectionChecklistJsonDto>(jsonData) ?? new InspectionChecklistJsonDto();
            }
            catch
            {
                return new InspectionChecklistJsonDto();
            }
        }

        /// <summary>
        /// Serializes the structured DTO to JSON string
        /// </summary>
        private string SerializeJsonData(InspectionChecklistJsonDto data)
        {
            return JsonConvert.SerializeObject(data, Formatting.None, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
        }

        /// <summary>
        /// Finds a question in the JSON structure by ID
        /// </summary>
        private InspectionQuestionDto FindQuestion(InspectionChecklistJsonDto data, string questionId)
        {
            foreach (var title in data.Titles)
            {
                foreach (var subtitle in title.Subtitles)
                {
                    var question = subtitle.Questions.FirstOrDefault(q => q.Id == questionId);
                    if (question != null) return question;
                }
            }
            return null;
        }

        /// <summary>
        /// Finds a Non-Conformity by NC ID
        /// </summary>
        private (InspectionQuestionDto Question, NonConformityDto Nc) FindNonConformity(InspectionChecklistJsonDto data, string ncId)
        {
            foreach (var title in data.Titles)
            {
                foreach (var subtitle in title.Subtitles)
                {
                    foreach (var question in subtitle.Questions)
                    {
                        if (question.NonConformity?.NcId == ncId)
                        {
                            return (question, question.NonConformity);
                        }
                    }
                }
            }
            return (null, null);
        }

        /// <summary>
        /// Adds an audit trail entry
        /// </summary>
        private void AddAuditTrailEntry(InspectionChecklistJsonDto data, string action, string ncId, string questionId, string fileId, string details, string oldValue = null, string newValue = null, bool isExternal = false, string externalUserName = null, Dictionary<string, object> metadata = null)
        {
            var entry = new AuditTrailEntryDto
            {
                Id = Guid.NewGuid().ToString(),
                Action = action,
                NcId = ncId,
                QuestionId = questionId,
                FileId = fileId,
                Timestamp = DateTime.UtcNow,
                UserId = isExternal ? null : AbpSession.UserId,
                UserName = isExternal ? externalUserName : GetCurrentUserName(),
                IsExternal = isExternal,
                Details = details,
                OldValue = oldValue,
                NewValue = newValue,
                Metadata = metadata ?? new Dictionary<string, object>()
            };

            data.AuditTrail.Add(entry);
        }

        /// <summary>
        /// Gets the current user's name
        /// </summary>
        private string GetCurrentUserName()
        {
            if (AbpSession.UserId.HasValue)
            {
                var user = _lookup_userRepository.FirstOrDefault(AbpSession.UserId.Value);
                return user?.FullName ?? "Unknown";
            }
            return "System";
        }

        /// <summary>
        /// Generates a unique NC ID
        /// </summary>
        private string GenerateNcId()
        {
            return $"NC-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()}";
        }

        /// <summary>
        /// Generates organized blob path for inspection files
        /// Folder Structure:
        /// Inspections/
        ///   └── Inspection_{Id}/
        ///       ├── General/                    - General inspection files
        ///       ├── NonConformities/
        ///       │   └── {NcId}/
        ///       │       ├── Evidence/           - NC evidence files
        ///       │       └── Communications/     - Communication attachments
        ///       └── Reports/                    - Generated reports
        /// </summary>
        // Replace the problematic switch expression with a standard switch statement for C# 8.0 compatibility
        private string GenerateBlobPath(int inspectionId, string fileType, string fileName, string ncId = null, string fileId = null)
        {
            fileId = fileId ?? Guid.NewGuid().ToString();
            var basePath = $"Inspections/Inspection_{inspectionId}";
            var fileTypeLower = fileType?.ToLower();

            switch (fileTypeLower)
            {
                case "evidence":
                    return $"{basePath}/NonConformities/{ncId}/Evidence/{fileId}_{fileName}";
                case "communication":
                    return $"{basePath}/NonConformities/{ncId}/Communications/{fileId}_{fileName}";
                case "report":
                    return $"{basePath}/Reports/{fileId}_{fileName}";
                case "general":
                default:
                    return $"{basePath}/General/{fileId}_{fileName}";
            }
        }

        #endregion

        #region Non-Conformity Management

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<NonConformityDto> UpdateQuestionFinding(UpdateQuestionFindingInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var question = FindQuestion(data, input.QuestionId);

            if (question == null)
            {
                throw new UserFriendlyException(L("QuestionNotFound"));
            }

            var oldFindingId = question.FindingId;
            question.FindingId = input.FindingId;
            question.Description = input.Description;
            question.InspectedBy = GetCurrentUserName();
            question.InspectedAt = DateTime.UtcNow;

            NonConformityDto nc = null;

            // Create NC if Non-Compliant
            if (input.FindingId == FindingType.NonCompliant)
            {
                if (question.NonConformity == null)
                {
                    nc = new NonConformityDto
                    {
                        NcId = GenerateNcId(),
                        Title = input.NcTitle ?? question.Question,
                        Description = input.NcDescription ?? input.Description,
                        Location = input.Location,
                        ReportedAt = DateTime.UtcNow,
                        ReportedBy = GetCurrentUserName(),
                        ReportedByUserId = AbpSession.UserId,
                        Status = NcStatus.Open,
                        Communications = new List<CommunicationDto>(),
                        Files = new List<FileEvidenceDto>(),
                        RootCause = new RootCauseDto { Id = Guid.NewGuid().ToString(), Status = RootCauseStatus.NotStarted }
                    };
                    question.NonConformity = nc;

                    AddAuditTrailEntry(data, AuditTrailActions.NC_CREATED, nc.NcId, input.QuestionId, null,
                        $"Non-conformity created: {nc.Title}");
                }
                else
                {
                    nc = question.NonConformity;
                }
            }
            else if (oldFindingId == FindingType.NonCompliant && input.FindingId != FindingType.NonCompliant)
            {
                // Finding changed from NC to something else - log it
                AddAuditTrailEntry(data, AuditTrailActions.FINDING_CHANGED, question.NonConformity?.NcId, input.QuestionId, null,
                    $"Finding changed from Non-Compliant to {GetFindingName(input.FindingId)}",
                    "Non-Compliant", GetFindingName(input.FindingId));
            }

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);

            return nc;
        }

        private string GetFindingName(int findingId)
        {
            return findingId switch
            {
                FindingType.Compliant => "Compliant",
                FindingType.NonCompliant => "Non-Compliant",
                FindingType.NotApplicable => "Not Applicable",
                FindingType.NotAudited => "Not Audited",
                _ => "Unknown"
            };
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task SendToExternal(SendToExternalInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            // Set up external access
            var expiresAt = DateTime.UtcNow.AddDays(input.ExpiryDays);
            nc.ExternalAccess = new ExternalAccessDto
            {
                Id = Guid.NewGuid().ToString(),
                VendorId = input.VendorId,
                VendorName = input.VendorName,
                VendorEmail = input.VendorEmail,
                AdditionalEmails = input.AdditionalEmails ?? new List<string>(),
                Message = input.Message,
                DueDate = input.DueDate ?? expiresAt, // Use provided DueDate or default to expiry
                AccessToken = Guid.NewGuid().ToString(),
                SentAt = DateTime.UtcNow,
                ExpiresAt = expiresAt,
                SentBy = GetCurrentUserName(),
                SentByUserId = AbpSession.UserId
            };

            // Update status to In Progress
            if (nc.Status == NcStatus.Open)
            {
                nc.Status = NcStatus.InProgress;
            }

            // Set root cause requirement
            if (input.RequiresRootCause && nc.RootCause != null)
            {
                nc.RootCause.Status = RootCauseStatus.Pending;
            }

            AddAuditTrailEntry(data, AuditTrailActions.EXTERNAL_ACCESS_SENT, input.NcId, question.Id, null,
                $"External access sent to {input.VendorName} ({input.VendorEmail})",
                metadata: new Dictionary<string, object>
                {
                    { "vendorId", input.VendorId },
                    { "vendorEmail", input.VendorEmail },
                    { "additionalEmails", input.AdditionalEmails },
                    { "expiresAt", nc.ExternalAccess.ExpiresAt }
                });

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);

            // Send email notification to vendor
            await _backgroundJobManager.EnqueueAsync<ExternalInspectionNotificationJob, ExternalInspectionNotificationJobArgs>(
                new ExternalInspectionNotificationJobArgs
                {
                    TenantId = AbpSession.TenantId,
                    InspectionId = input.InspectionId,
                    InspectionTitle = inspection.Title,
                    NcId = input.NcId,
                    NcDescription = nc.Description,
                    VendorId = input.VendorId,
                    VendorName = input.VendorName,
                    VendorEmail = input.VendorEmail,
                    AdditionalEmails = input.AdditionalEmails,
                    AccessToken = nc.ExternalAccess.AccessToken,
                    Message = input.Message,
                    RequiresRootCause = input.RequiresRootCause,
                    SentAt = nc.ExternalAccess.SentAt ?? DateTime.UtcNow,
                    ExpiresAt = nc.ExternalAccess.ExpiresAt ?? DateTime.UtcNow.AddDays(7),
                    SentByUserId = AbpSession.UserId,
                    SentByName = GetCurrentUserName()
                });
        }

        /// <summary>
        /// Sends question to external vendors. Creates a separate external access entry (with unique token)
        /// per vendor on the question's JSON. Each vendor gets their own isolated communication thread.
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task SendToExternalForQuestion(SendToExternalForQuestionInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
                throw new UserFriendlyException(L("InspectionNotFound"));

            if (input.Vendors == null || input.Vendors.Count == 0)
                throw new UserFriendlyException(L("PleaseSelectAtLeastOneVendor"));

            var data = Newtonsoft.Json.Linq.JObject.Parse(inspection.JsonData ?? "{}");

            // Find the question in the JSON structure
            var questionToken = FindQuestionToken(data, input.QuestionId);
            if (questionToken == null)
                throw new UserFriendlyException(L("QuestionNotFound"));

            // Get or create externalAccesses array on the question
            var externalAccesses = questionToken["externalAccesses"] as Newtonsoft.Json.Linq.JArray;
            if (externalAccesses == null)
            {
                externalAccesses = new Newtonsoft.Json.Linq.JArray();
                questionToken["externalAccesses"] = externalAccesses;
            }

            var expiresAt = DateTime.UtcNow.AddDays(input.ExpiryDays);
            var sentBy = GetCurrentUserName();
            var sentByUserId = AbpSession.UserId;

            foreach (var vendor in input.Vendors)
            {
                // Check if vendor already has access for this question
                var existingAccess = externalAccesses.FirstOrDefault(a =>
                    a["vendorId"]?.ToObject<int>() == vendor.VendorId);
                if (existingAccess != null)
                {
                    // Update existing access with new token
                    existingAccess["accessToken"] = Guid.NewGuid().ToString();
                    existingAccess["message"] = input.Message;
                    existingAccess["dueDate"] = input.DueDate?.ToString("o");
                    existingAccess["sentAt"] = DateTime.UtcNow.ToString("o");
                    existingAccess["expiresAt"] = expiresAt.ToString("o");
                    existingAccess["sentBy"] = sentBy;
                    existingAccess["sentByUserId"] = sentByUserId;
                }
                else
                {
                    // Create new external access entry for this vendor
                    var accessEntry = new Newtonsoft.Json.Linq.JObject
                    {
                        ["id"] = Guid.NewGuid().ToString(),
                        ["vendorId"] = vendor.VendorId,
                        ["vendorName"] = vendor.VendorName,
                        ["vendorEmail"] = vendor.VendorEmail,
                        ["accessToken"] = Guid.NewGuid().ToString(),
                        ["message"] = input.Message,
                        ["dueDate"] = input.DueDate?.ToString("o"),
                        ["sentAt"] = DateTime.UtcNow.ToString("o"),
                        ["expiresAt"] = expiresAt.ToString("o"),
                        ["sentBy"] = sentBy,
                        ["sentByUserId"] = sentByUserId
                    };
                    externalAccesses.Add(accessEntry);
                }
            }

            inspection.JsonData = data.ToString();
            await _inspectionRepository.UpdateAsync(inspection);

            // Send email notification to each vendor
            foreach (var vendor in input.Vendors)
            {
                var accessEntry = externalAccesses.FirstOrDefault(a =>
                    a["vendorId"]?.ToObject<int>() == vendor.VendorId);
                if (accessEntry != null)
                {
                    await _backgroundJobManager.EnqueueAsync<ExternalInspectionNotificationJob, ExternalInspectionNotificationJobArgs>(
                        new ExternalInspectionNotificationJobArgs
                        {
                            TenantId = AbpSession.TenantId,
                            InspectionId = input.InspectionId,
                            InspectionTitle = inspection.Title,
                            NcId = null, // Question-level, not NC
                            NcDescription = questionToken["question"]?.ToString() ?? questionToken["text"]?.ToString(),
                            VendorId = vendor.VendorId,
                            VendorName = vendor.VendorName,
                            VendorEmail = vendor.VendorEmail,
                            AccessToken = accessEntry["accessToken"]?.ToString(),
                            Message = input.Message,
                            RequiresRootCause = false,
                            SentAt = DateTime.UtcNow,
                            ExpiresAt = expiresAt,
                            SentByUserId = AbpSession.UserId,
                            SentByName = sentBy
                        });
                }
            }
        }

        /// <summary>
        /// Gets external accesses for a question (for vendor tabs on internal side)
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<QuestionExternalAccessDto>> GetQuestionExternalAccesses(int inspectionId, string questionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
                throw new UserFriendlyException(L("InspectionNotFound"));

            var data = Newtonsoft.Json.Linq.JObject.Parse(inspection.JsonData ?? "{}");
            var result = new List<QuestionExternalAccessDto>();

            var questionToken = FindQuestionToken(data, questionId);
            if (questionToken == null) return result;

            var externalAccesses = questionToken["externalAccesses"] as Newtonsoft.Json.Linq.JArray;
            if (externalAccesses == null) return result;

            foreach (var access in externalAccesses)
            {
                result.Add(new QuestionExternalAccessDto
                {
                    Id = access["id"]?.ToString(),
                    VendorId = access["vendorId"]?.ToObject<int>() ?? 0,
                    VendorName = access["vendorName"]?.ToString(),
                    VendorEmail = access["vendorEmail"]?.ToString(),
                    AccessToken = access["accessToken"]?.ToString(),
                    Message = access["message"]?.ToString(),
                    DueDate = access["dueDate"] != null ? DateTime.Parse(access["dueDate"].ToString()) : (DateTime?)null,
                    SentAt = access["sentAt"] != null ? DateTime.Parse(access["sentAt"].ToString()) : (DateTime?)null,
                    ExpiresAt = access["expiresAt"] != null ? DateTime.Parse(access["expiresAt"].ToString()) : (DateTime?)null,
                    SentBy = access["sentBy"]?.ToString(),
                    SentByUserId = access["sentByUserId"]?.ToObject<long?>()
                });
            }

            return result;
        }

        /// <summary>
        /// Gets communications for a question filtered by vendorId (for per-vendor thread).
        /// vendorId = 0 returns internal-only communications (vendorId is null).
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<CommunicationDto>> GetQuestionCommunicationsForVendor(int inspectionId, string questionId, int vendorId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
                throw new UserFriendlyException(L("InspectionNotFound"));

            var data = Newtonsoft.Json.Linq.JObject.Parse(inspection.JsonData ?? "{}");
            var comms = new List<CommunicationDto>();

            try
            {
                var commArray = FindOrCreateQuestionCommunications(data, questionId);
                foreach (var item in commArray)
                {
                    var itemVendorId = item["vendorId"]?.ToObject<int?>();

                    // Filter: vendorId=0 means internal (null vendorId), otherwise match specific vendor
                    if (vendorId == 0 && itemVendorId != null) continue;
                    if (vendorId > 0 && itemVendorId != vendorId) continue;

                    var comm = new CommunicationDto
                    {
                        Id = item["id"]?.ToString(),
                        UserId = item["userId"]?.ToObject<long?>(),
                        UserName = item["userName"]?.ToString(),
                        IsExternal = item["isExternal"]?.ToObject<bool>() ?? false,
                        Message = item["message"]?.ToString(),
                        Timestamp = item["timestamp"] != null ? DateTime.Parse(item["timestamp"].ToString()) : DateTime.UtcNow,
                        IsRead = true,
                        IsApproved = item["isApproved"]?.ToObject<bool>() ?? false,
                        IsRejected = item["isRejected"]?.ToObject<bool>() ?? false
                    };

                    // Parse file attachments
                    var filesToken = item["files"] as Newtonsoft.Json.Linq.JArray;
                    if (filesToken != null)
                    {
                        foreach (var f in filesToken)
                        {
                            comm.Files.Add(new CommFileDto
                            {
                                FileName = f["fileName"]?.ToString(),
                                FilePath = f["filePath"]?.ToString(),
                                FileExtension = f["fileExtension"]?.ToString(),
                                FileSize = f["fileSize"]?.ToObject<long>() ?? 0
                            });
                        }
                    }

                    comms.Add(comm);
                }
            }
            catch
            {
                // Question not found or no communications
            }

            return comms;
        }

        /// <summary>
        /// Finds a question JToken in the JSON data by questionId.
        /// Searches through titles/subtitles/items structure.
        /// </summary>
        private Newtonsoft.Json.Linq.JToken FindQuestionToken(Newtonsoft.Json.Linq.JObject data, string questionId)
        {
            var titles = data["titles"] as Newtonsoft.Json.Linq.JArray;
            if (titles == null) return null;

            foreach (var title in titles)
            {
                // Check subtitles structure
                var subtitles = title["subtitles"] as Newtonsoft.Json.Linq.JArray;
                if (subtitles != null)
                {
                    foreach (var subtitle in subtitles)
                    {
                        var questions = subtitle["questions"] as Newtonsoft.Json.Linq.JArray;
                        if (questions != null)
                        {
                            foreach (var q in questions)
                            {
                                if (q["id"]?.ToString() == questionId) return q;
                            }
                        }
                    }
                }

                // Check items structure
                var items = title["items"] as Newtonsoft.Json.Linq.JArray;
                if (items != null)
                {
                    foreach (var item in items)
                    {
                        var questions = item["questions"] as Newtonsoft.Json.Linq.JArray;
                        if (questions != null)
                        {
                            foreach (var q in questions)
                            {
                                if (q["id"]?.ToString() == questionId) return q;
                            }
                        }
                        if (item["id"]?.ToString() == questionId) return item;
                    }
                }
            }

            return null;
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task SendToInternal(SendToInternalInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            // Set up internal access
            nc.InternalAccess = new InternalAccessDto
            {
                Id = Guid.NewGuid().ToString(),
                AssignedUserIds = input.AssignedUserIds ?? new List<string>(),
                AssignedUserNames = input.AssignedUserNames ?? new List<string>(),
                Message = input.Message,
                DueDate = input.DueDate,
                SentAt = DateTime.UtcNow,
                SentBy = GetCurrentUserName(),
                SentByUserId = AbpSession.UserId
            };

            // Update status to In Progress
            if (nc.Status == NcStatus.Open)
            {
                nc.Status = NcStatus.InProgress;
            }

            // Set root cause requirement
            if (input.RequiresRootCause && nc.RootCause != null)
            {
                nc.RootCause.Status = RootCauseStatus.Pending;
            }

            AddAuditTrailEntry(data, AuditTrailActions.INTERNAL_ACCESS_SENT, input.NcId, question.Id, null,
                $"Internal access sent to {string.Join(", ", input.AssignedUserNames)}",
                metadata: new Dictionary<string, object>
                {
                    { "assignedUserIds", input.AssignedUserIds },
                    { "assignedUserNames", input.AssignedUserNames },
                    { "dueDate", input.DueDate }
                });

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);

            // TODO: Send notification to assigned internal users via SignalR or email
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task ChangeNcStatus(ChangeNcStatusInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            var oldStatus = nc.Status;
            nc.Status = input.NewStatus;

            AddAuditTrailEntry(data, AuditTrailActions.NC_STATUS_CHANGED, input.NcId, question.Id, null,
                $"Status changed: {input.Comment}",
                GetStatusName(oldStatus), GetStatusName(input.NewStatus));

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);
        }

        private string GetStatusName(int status)
        {
            return status switch
            {
                NcStatus.Open => "Open",
                NcStatus.InProgress => "In Progress",
                NcStatus.Closed => "Closed",
                _ => "Unknown"
            };
        }

        private string GetRootCauseStatusText(int status)
        {
            return status switch
            {
                RootCauseStatus.NotStarted => "Not Started",
                RootCauseStatus.Pending => "Pending Review",
                RootCauseStatus.Approved => "Approved",
                RootCauseStatus.Rejected => "Rejected",
                _ => "Not Started"
            };
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task CloseNc(CloseNcInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            nc.Status = NcStatus.Closed;
            nc.ClosedAt = DateTime.UtcNow;
            nc.ClosedBy = GetCurrentUserName();
            nc.ClosedByUserId = AbpSession.UserId;
            nc.ClosureComment = input.ClosureComment;

            AddAuditTrailEntry(data, AuditTrailActions.NC_CLOSED, input.NcId, question.Id, null,
                $"Non-conformity closed: {input.ClosureComment}");

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);
        }

        /// <summary>
        /// Updates NC title and description
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task UpdateNonConformity(UpdateNonConformityInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            // Store old values for audit trail
            var oldTitle = nc.Title;
            var oldDescription = nc.Description;

            // Update NC
            nc.Title = input.Title;
            nc.Description = input.Description;

            // Add audit trail entry
            var changes = new List<string>();
            if (oldTitle != input.Title)
            {
                changes.Add($"Title changed from '{oldTitle}' to '{input.Title}'");
            }
            if (oldDescription != input.Description)
            {
                changes.Add($"Description updated");
            }

            if (changes.Any())
            {
                AddAuditTrailEntry(data, AuditTrailActions.NC_UPDATED, input.NcId, question.Id, null,
                    string.Join("; ", changes));
            }

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<NonConformityListItemDto>> GetNonConformitiesList(int inspectionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var ncList = new List<NonConformityListItemDto>();

            foreach (var title in data.Titles)
            {
                foreach (var subtitle in title.Subtitles)
                {
                    foreach (var question in subtitle.Questions)
                    {
                        if (question.NonConformity != null)
                        {
                            var nc = question.NonConformity;
                            var latestExternal = nc.Communications?
                                .Where(c => c.IsExternal)
                                .OrderByDescending(c => c.Timestamp)
                                .FirstOrDefault();

                            ncList.Add(new NonConformityListItemDto
                            {
                                NcId = nc.NcId,
                                QuestionId = question.Id,
                                QuestionText = question.Question,  // The actual question text
                                Title = nc.Title,
                                Description = nc.Description,
                                Location = nc.Location,
                                ReportedAt = nc.ReportedAt,
                                ReportedBy = nc.ReportedBy,
                                Status = nc.Status,
                                StatusText = GetStatusName(nc.Status),
                                HasExternalAccess = nc.ExternalAccess != null,
                                VendorName = nc.ExternalAccess?.VendorName,
                                ExternalMessage = nc.ExternalAccess?.Message,
                                ExternalDueDate = nc.ExternalAccess?.DueDate,
                                UnreadCommunicationCount = nc.Communications?.Count(c => c.IsExternal && !c.IsRead) ?? 0,
                                PendingEvidenceCount = nc.Files?.Count(f => f.Status == FileEvidenceStatus.Pending) ?? 0,
                                LatestExternalFeedback = latestExternal?.Message,
                                LatestExternalFeedbackAt = latestExternal?.Timestamp,
                                // Internal access info
                                HasInternalAccess = nc.InternalAccess != null,
                                AssignedUserIds = nc.InternalAccess?.AssignedUserIds ?? new List<string>(),
                                AssignedUserNames = nc.InternalAccess?.AssignedUserNames ?? new List<string>(),
                                InternalMessage = nc.InternalAccess?.Message,
                                InternalDueDate = nc.InternalAccess?.DueDate,
                                // Root cause info
                                RequiresRootCause = nc.RootCause != null,
                                RootCauseStatus = nc.RootCause?.Status ?? 0,
                                RootCauseStatusText = GetRootCauseStatusText(nc.RootCause?.Status ?? 0)
                            });
                        }
                    }
                }
            }

            return ncList;
        }

        #endregion

        #region Communication

        public async Task<CommunicationDto> AddCommunication(AddCommunicationInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            bool isExternal = input.IsExternal || !string.IsNullOrEmpty(input.AccessToken);

            var communication = new CommunicationDto
            {
                Id = Guid.NewGuid().ToString(),
                UserId = isExternal ? null : AbpSession.UserId,
                UserName = isExternal ? input.ExternalUserName : GetCurrentUserName(),
                UserEmail = isExternal ? input.ExternalUserEmail : null,
                IsExternal = isExternal,
                Message = input.Message,
                Timestamp = DateTime.UtcNow,
                AttachmentIds = input.AttachmentIds ?? new List<string>(),
                ParentId = input.ParentId,
                IsRead = !isExternal
            };

            // NC-based communication (existing flow)
            if (!string.IsNullOrEmpty(input.NcId))
            {
                var data = ParseJsonData(inspection.JsonData);
                var (question, nc) = FindNonConformity(data, input.NcId);

                if (nc == null)
                {
                    throw new UserFriendlyException(L("NonConformityNotFound"));
                }

                // Validate external access if applicable
                if (!string.IsNullOrEmpty(input.AccessToken))
                {
                    if (nc.ExternalAccess?.AccessToken != input.AccessToken)
                    {
                        throw new UserFriendlyException(L("InvalidAccessToken"));
                    }
                    if (nc.ExternalAccess.ExpiresAt < DateTime.UtcNow)
                    {
                        throw new UserFriendlyException(L("AccessTokenExpired"));
                    }
                }

                nc.Communications.Add(communication);

                AddAuditTrailEntry(data, AuditTrailActions.COMMUNICATION_ADDED, input.NcId, question?.Id, null,
                    $"Message: {(input.Message.Length > 50 ? input.Message.Substring(0, 50) + "..." : input.Message)}",
                    isExternal: isExternal, externalUserName: input.ExternalUserName);

                inspection.JsonData = SerializeJsonData(data);
                await _inspectionRepository.UpdateAsync(inspection);

                await BroadcastNcCommunication(input.InspectionId, input.NcId, communication, "add");
            }
            // Question-level communication (visual checklist flow)
            else if (!string.IsNullOrEmpty(input.QuestionId))
            {
                var data = Newtonsoft.Json.Linq.JObject.Parse(inspection.JsonData ?? "{}");
                var commArray = FindOrCreateQuestionCommunications(data, input.QuestionId);

                var commObj = new Newtonsoft.Json.Linq.JObject
                {
                    ["id"] = communication.Id,
                    ["userId"] = (long?)communication.UserId,
                    ["userName"] = communication.UserName,
                    ["isExternal"] = isExternal,
                    ["message"] = input.Message,
                    ["timestamp"] = DateTime.UtcNow.ToString("o"),
                    ["dueDate"] = input.DueDate?.ToString("o")
                };

                // Tag with vendorId for per-vendor thread filtering
                if (input.VendorId.HasValue && input.VendorId.Value > 0)
                    commObj["vendorId"] = input.VendorId.Value;

                if (input.UserIds != null && input.UserIds.Count > 0)
                    commObj["userIds"] = new Newtonsoft.Json.Linq.JArray(input.UserIds);
                if (input.VendorIds != null && input.VendorIds.Count > 0)
                    commObj["vendorIds"] = new Newtonsoft.Json.Linq.JArray(input.VendorIds);

                // Add file references (already uploaded to blob by controller)
                if (input.Files != null && input.Files.Count > 0)
                {
                    var filesArray = Newtonsoft.Json.Linq.JArray.FromObject(input.Files);
                    commObj["files"] = filesArray;
                }

                commArray.Add(commObj);

                inspection.JsonData = data.ToString();
                await _inspectionRepository.UpdateAsync(inspection);
            }
            else
            {
                throw new UserFriendlyException(L("NcIdOrQuestionIdRequired"));
            }

            return communication;
        }

        /// <summary>
        /// Finds or creates a "communications" array on a question in the JSON data.
        /// Searches through titles/subtitles/items structure.
        /// </summary>
        private Newtonsoft.Json.Linq.JArray FindOrCreateQuestionCommunications(Newtonsoft.Json.Linq.JObject data, string questionId)
        {
            var titles = data["titles"] as Newtonsoft.Json.Linq.JArray;
            if (titles == null) return new Newtonsoft.Json.Linq.JArray();

            foreach (var title in titles)
            {
                // Check subtitles structure
                var subtitles = title["subtitles"] as Newtonsoft.Json.Linq.JArray;
                if (subtitles != null)
                {
                    foreach (var subtitle in subtitles)
                    {
                        var questions = subtitle["questions"] as Newtonsoft.Json.Linq.JArray;
                        if (questions != null)
                        {
                            foreach (var q in questions)
                            {
                                if (q["id"]?.ToString() == questionId)
                                {
                                    if (q["communications"] == null)
                                        q["communications"] = new Newtonsoft.Json.Linq.JArray();
                                    return q["communications"] as Newtonsoft.Json.Linq.JArray;
                                }
                            }
                        }
                    }
                }

                // Check items structure (mixed sections/questions)
                var items = title["items"] as Newtonsoft.Json.Linq.JArray;
                if (items != null)
                {
                    foreach (var item in items)
                    {
                        // Section with questions
                        var questions = item["questions"] as Newtonsoft.Json.Linq.JArray;
                        if (questions != null)
                        {
                            foreach (var q in questions)
                            {
                                if (q["id"]?.ToString() == questionId)
                                {
                                    if (q["communications"] == null)
                                        q["communications"] = new Newtonsoft.Json.Linq.JArray();
                                    return q["communications"] as Newtonsoft.Json.Linq.JArray;
                                }
                            }
                        }
                        // Standalone question
                        if (item["id"]?.ToString() == questionId)
                        {
                            if (item["communications"] == null)
                                item["communications"] = new Newtonsoft.Json.Linq.JArray();
                            return item["communications"] as Newtonsoft.Json.Linq.JArray;
                        }
                    }
                }
            }

            throw new UserFriendlyException(L("QuestionNotFound"));
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<CommunicationListDto>> GetAllCommunications(int inspectionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var commList = new List<CommunicationListDto>();

            foreach (var title in data.Titles)
            {
                foreach (var subtitle in title.Subtitles)
                {
                    foreach (var question in subtitle.Questions)
                    {
                        if (question.NonConformity?.Communications?.Any() == true)
                        {
                            commList.Add(new CommunicationListDto
                            {
                                NcId = question.NonConformity.NcId,
                                NcTitle = question.NonConformity.Title,
                                Communications = question.NonConformity.Communications
                            });
                        }
                    }
                }
            }

            return commList;
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<CommunicationDto>> GetNcCommunications(int inspectionId, string ncId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (_, nc) = FindNonConformity(data, ncId);

            // Filter out soft-deleted messages
            return nc?.Communications?.Where(c => !c.IsDeleted).ToList() ?? new List<CommunicationDto>();
        }

        /// <summary>
        /// Gets communications stored directly on a question (visual checklist flow).
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<CommunicationDto>> GetQuestionCommunications(int inspectionId, string questionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = Newtonsoft.Json.Linq.JObject.Parse(inspection.JsonData ?? "{}");
            var comms = new List<CommunicationDto>();

            try
            {
                var commArray = FindOrCreateQuestionCommunications(data, questionId);
                foreach (var item in commArray)
                {
                    var comm = new CommunicationDto
                    {
                        Id = item["id"]?.ToString(),
                        UserId = item["userId"]?.ToObject<long?>(),
                        UserName = item["userName"]?.ToString(),
                        IsExternal = item["isExternal"]?.ToObject<bool>() ?? false,
                        Message = item["message"]?.ToString(),
                        Timestamp = item["timestamp"] != null ? DateTime.Parse(item["timestamp"].ToString()) : DateTime.UtcNow,
                        IsRead = true,
                        IsApproved = item["isApproved"]?.ToObject<bool>() ?? false,
                        IsRejected = item["isRejected"]?.ToObject<bool>() ?? false
                    };

                    // Parse file attachments
                    var filesToken = item["files"] as Newtonsoft.Json.Linq.JArray;
                    if (filesToken != null)
                    {
                        foreach (var f in filesToken)
                        {
                            comm.Files.Add(new CommFileDto
                            {
                                FileName = f["fileName"]?.ToString(),
                                FilePath = f["filePath"]?.ToString(),
                                FileExtension = f["fileExtension"]?.ToString(),
                                FileSize = f["fileSize"]?.ToObject<long>() ?? 0
                            });
                        }
                    }

                    comms.Add(comm);
                }
            }
            catch
            {
                // Question not found or no communications - return empty list
            }

            return comms;
        }

        public async Task DeleteCommunication(DeleteCommunicationInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            var communication = nc.Communications?.FirstOrDefault(c => c.Id == input.CommunicationId);
            if (communication == null)
            {
                throw new UserFriendlyException(L("CommunicationNotFound"));
            }

            // Validate ownership - only sender can delete their own message
            bool canDelete = false;

            if (input.IsExternal)
            {
                // External user - validate token and check if they sent the message
                if (nc.ExternalAccess?.AccessToken == input.AccessToken && communication.IsExternal)
                {
                    canDelete = true;
                }
            }
            else
            {
                // Internal user - check if they are the sender
                if (communication.UserId == AbpSession.UserId)
                {
                    canDelete = true;
                }
            }

            if (!canDelete)
            {
                throw new UserFriendlyException(L("YouCanOnlyDeleteYourOwnMessages"));
            }

            // Soft delete
            communication.IsDeleted = true;
            communication.DeletedAt = DateTime.UtcNow;
            communication.DeletedByUserId = AbpSession.UserId;

            // Add audit trail
            AddAuditTrailEntry(data, AuditTrailActions.COMMUNICATION_DELETED, input.NcId, question.Id, null,
                "Message deleted by sender");

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);

            // Broadcast delete to all connected clients via SignalR
            await BroadcastNcCommunication(input.InspectionId, input.NcId, communication, "delete");
        }

        /// <summary>
        /// Broadcast NC communication message to all connected clients via SignalR
        /// </summary>
        private async Task BroadcastNcCommunication(int inspectionId, string ncId, CommunicationDto communication, string action)
        {
            try
            {
                var onlineClients = _onlineClientManager.GetAllClients();
                if (onlineClients == null || !onlineClients.Any()) return;

                var message = new NcCommunicationMessageDto
                {
                    InspectionId = inspectionId,
                    NcId = ncId,
                    MessageId = communication.Id,
                    Message = communication.Message,
                    UserId = communication.UserId,
                    UserName = communication.UserName,
                    IsExternal = communication.IsExternal,
                    Timestamp = communication.Timestamp,
                    TimeAgo = GetTimeAgo(communication.Timestamp),
                    AttachmentIds = communication.AttachmentIds,
                    Action = action
                };

                await _chatCommunicator.SendNcCommunication(onlineClients.ToList(), message);
            }
            catch (Exception ex)
            {
                Logger.Error("Error broadcasting NC communication via SignalR", ex);
            }
        }

        private string GetTimeAgo(DateTime timestamp)
        {
            var span = DateTime.UtcNow - timestamp;
            if (span.TotalMinutes < 1) return "Just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            return timestamp.ToString("MMM dd, yyyy HH:mm");
        }

        #endregion

        #region Evidence/Files

        public async Task<FileEvidenceDto> UploadEvidence(UploadEvidenceInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            bool isExternal = !string.IsNullOrEmpty(input.AccessToken);

            // Validate external access if applicable
            if (isExternal)
            {
                if (nc.ExternalAccess?.AccessToken != input.AccessToken)
                {
                    throw new UserFriendlyException(L("InvalidAccessToken"));
                }
                if (nc.ExternalAccess.ExpiresAt < DateTime.UtcNow)
                {
                    throw new UserFriendlyException(L("AccessTokenExpired"));
                }
            }

            // Upload to Azure Blob with organized folder structure
            var container = await _blobMethods.SetUpContainer();
            var fileId = Guid.NewGuid().ToString();
            var blobPath = GenerateBlobPath(input.InspectionId, "evidence", input.FileName, input.NcId, fileId);

            byte[] fileBytes;
            if (input.FileContent != null)
            {
                fileBytes = input.FileContent;
            }
            else if (!string.IsNullOrEmpty(input.Base64Content))
            {
                fileBytes = Convert.FromBase64String(input.Base64Content);
            }
            else
            {
                throw new UserFriendlyException(L("NoFileContent"));
            }

            var blob = await _blobMethods.UploadFromByteArray(fileBytes, blobPath, input.FileType);

            var fileEvidence = new FileEvidenceDto
            {
                Id = fileId,
                FileName = input.FileName,
                BlobUrl = blob.Uri.AbsoluteUri,
                FileType = input.FileType,
                FileSize = fileBytes.Length,
                UploadedBy = isExternal ? input.ExternalUserName : GetCurrentUserName(),
                UploadedByUserId = isExternal ? null : AbpSession.UserId,
                IsExternal = isExternal,
                UploadedAt = DateTime.UtcNow,
                Status = isExternal ? FileEvidenceStatus.Pending : FileEvidenceStatus.Accepted // External uploads need review
            };

            nc.Files.Add(fileEvidence);

            AddAuditTrailEntry(data, AuditTrailActions.EVIDENCE_UPLOADED, input.NcId, question.Id, fileId,
                $"File uploaded: {input.FileName}",
                isExternal: isExternal, externalUserName: input.ExternalUserName,
                metadata: new Dictionary<string, object>
                {
                    { "fileName", input.FileName },
                    { "fileSize", fileBytes.Length },
                    { "fileType", input.FileType }
                });

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);

            return fileEvidence;
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task ReviewEvidence(ReviewEvidenceInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            var file = nc.Files.FirstOrDefault(f => f.Id == input.FileId);
            if (file == null)
            {
                throw new UserFriendlyException(L("FileNotFound"));
            }

            file.Status = input.Accept ? FileEvidenceStatus.Accepted : FileEvidenceStatus.Rejected;
            file.ReviewedBy = GetCurrentUserName();
            file.ReviewedByUserId = AbpSession.UserId;
            file.ReviewedAt = DateTime.UtcNow;
            file.ReviewComment = input.Comment;

            var action = input.Accept ? AuditTrailActions.EVIDENCE_ACCEPTED : AuditTrailActions.EVIDENCE_REJECTED;
            AddAuditTrailEntry(data, action, input.NcId, question.Id, input.FileId,
                $"Evidence {(input.Accept ? "accepted" : "rejected")}: {file.FileName}" +
                (input.Accept ? "" : $" - Reason: {input.Comment}"),
                metadata: new Dictionary<string, object>
                {
                    { "fileName", file.FileName },
                    { "reviewComment", input.Comment }
                });

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<FileEvidenceListDto> GetAllFiles(int inspectionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var fileList = new FileEvidenceListDto
            {
                InspectionId = inspectionId,
                Files = new List<FileEvidenceWithNcDto>()
            };

            foreach (var title in data.Titles)
            {
                foreach (var subtitle in title.Subtitles)
                {
                    foreach (var question in subtitle.Questions)
                    {
                        if (question.NonConformity?.Files?.Any() == true)
                        {
                            foreach (var file in question.NonConformity.Files)
                            {
                                fileList.Files.Add(new FileEvidenceWithNcDto
                                {
                                    Id = file.Id,
                                    FileName = file.FileName,
                                    BlobUrl = file.BlobUrl,
                                    FileType = file.FileType,
                                    FileSize = file.FileSize,
                                    UploadedBy = file.UploadedBy,
                                    UploadedByUserId = file.UploadedByUserId,
                                    IsExternal = file.IsExternal,
                                    UploadedAt = file.UploadedAt,
                                    Status = file.Status,
                                    ReviewedBy = file.ReviewedBy,
                                    ReviewedByUserId = file.ReviewedByUserId,
                                    ReviewedAt = file.ReviewedAt,
                                    ReviewComment = file.ReviewComment,
                                    NcId = question.NonConformity.NcId,
                                    NcTitle = question.NonConformity.Title
                                });
                            }
                        }
                    }
                }
            }

            return fileList;
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<FileEvidenceDto>> GetNcFiles(int inspectionId, string ncId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, ncId);

            if (nc == null)
            {
                return new List<FileEvidenceDto>();
            }

            return nc.Files?.Select(f => new FileEvidenceDto
            {
                Id = f.Id,
                FileName = f.FileName,
                BlobUrl = f.BlobUrl,
                FileType = f.FileType,
                FileSize = f.FileSize,
                UploadedBy = f.UploadedBy,
                UploadedByUserId = f.UploadedByUserId,
                IsExternal = f.IsExternal,
                UploadedAt = f.UploadedAt,
                Status = f.Status,
                ReviewedBy = f.ReviewedBy,
                ReviewedByUserId = f.ReviewedByUserId,
                ReviewedAt = f.ReviewedAt,
                ReviewComment = f.ReviewComment
            }).ToList() ?? new List<FileEvidenceDto>();
        }

        /// <summary>
        /// Uploads a communication attachment file
        /// </summary>
        public async Task<FileEvidenceDto> UploadCommunicationAttachment(UploadEvidenceInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            bool isExternal = !string.IsNullOrEmpty(input.AccessToken);

            // Validate external access if applicable
            if (isExternal)
            {
                if (nc.ExternalAccess?.AccessToken != input.AccessToken)
                {
                    throw new UserFriendlyException(L("InvalidAccessToken"));
                }
                if (nc.ExternalAccess.ExpiresAt < DateTime.UtcNow)
                {
                    throw new UserFriendlyException(L("AccessTokenExpired"));
                }
            }

            // Upload to Azure Blob in Communications folder
            var container = await _blobMethods.SetUpContainer();
            var fileId = Guid.NewGuid().ToString();
            var blobPath = GenerateBlobPath(input.InspectionId, "communication", input.FileName, input.NcId, fileId);

            byte[] fileBytes;
            if (input.FileContent != null)
            {
                fileBytes = input.FileContent;
            }
            else if (!string.IsNullOrEmpty(input.Base64Content))
            {
                fileBytes = Convert.FromBase64String(input.Base64Content);
            }
            else
            {
                throw new UserFriendlyException(L("NoFileContent"));
            }

            var blob = await _blobMethods.UploadFromByteArray(fileBytes, blobPath, input.FileType);

            // Return file info (but don't add to NC.Files list - this is a communication attachment)
            return new FileEvidenceDto
            {
                Id = fileId,
                FileName = input.FileName,
                BlobUrl = blob.Uri.AbsoluteUri,
                FileType = input.FileType,
                FileSize = fileBytes.Length,
                UploadedBy = isExternal ? input.ExternalUserName : GetCurrentUserName(),
                UploadedByUserId = isExternal ? null : AbpSession.UserId,
                IsExternal = isExternal,
                UploadedAt = DateTime.UtcNow,
                Status = FileEvidenceStatus.Accepted // Communication attachments don't need review
            };
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task DeleteEvidence(int inspectionId, string ncId, string fileId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, ncId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            var file = nc.Files.FirstOrDefault(f => f.Id == fileId);
            if (file == null)
            {
                throw new UserFriendlyException(L("FileNotFound"));
            }

            // Delete from Azure Blob
            if (!string.IsNullOrEmpty(file.BlobUrl))
            {
                var container = await _blobMethods.SetUpContainer();
                await _blobMethods.DeleteBlob(container, file.BlobUrl);
            }

            nc.Files.Remove(file);

            AddAuditTrailEntry(data, AuditTrailActions.EVIDENCE_DELETED, ncId, question.Id, fileId,
                $"Evidence deleted: {file.FileName}",
                metadata: new Dictionary<string, object> { { "fileName", file.FileName } });

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);
        }

        #endregion

        #region Root Cause

        public async Task SubmitRootCause(SubmitRootCauseInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null)
            {
                throw new UserFriendlyException(L("NonConformityNotFound"));
            }

            bool isExternal = !string.IsNullOrEmpty(input.AccessToken);

            // Validate external access if applicable
            if (isExternal)
            {
                if (nc.ExternalAccess?.AccessToken != input.AccessToken)
                {
                    throw new UserFriendlyException(L("InvalidAccessToken"));
                }
                if (nc.ExternalAccess.ExpiresAt < DateTime.UtcNow)
                {
                    throw new UserFriendlyException(L("AccessTokenExpired"));
                }
            }

            if (nc.RootCause == null)
            {
                nc.RootCause = new RootCauseDto { Id = Guid.NewGuid().ToString() };
            }

            nc.RootCause.ImmediateCause = input.ImmediateCause;
            nc.RootCause.UnderlyingCause = input.UnderlyingCause;
            nc.RootCause.CorrectiveAction = input.CorrectiveAction;
            nc.RootCause.PreventiveAction = input.PreventiveAction;
            nc.RootCause.SubmittedBy = isExternal ? input.ExternalUserName : GetCurrentUserName();
            nc.RootCause.SubmittedByUserId = isExternal ? null : AbpSession.UserId;
            nc.RootCause.IsExternalSubmission = isExternal;
            nc.RootCause.SubmittedAt = DateTime.UtcNow;
            nc.RootCause.Status = RootCauseStatus.Pending;

            AddAuditTrailEntry(data, AuditTrailActions.ROOT_CAUSE_SUBMITTED, input.NcId, question.Id, null,
                "Root cause analysis submitted",
                isExternal: isExternal, externalUserName: input.ExternalUserName);

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task ReviewRootCause(ReviewRootCauseInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, input.NcId);

            if (nc == null || nc.RootCause == null)
            {
                throw new UserFriendlyException(L("RootCauseNotFound"));
            }

            if (input.Approve)
            {
                nc.RootCause.Status = RootCauseStatus.Approved;
                nc.RootCause.ApprovedBy = GetCurrentUserName();
                nc.RootCause.ApprovedByUserId = AbpSession.UserId;
                nc.RootCause.ApprovedAt = DateTime.UtcNow;

                AddAuditTrailEntry(data, AuditTrailActions.ROOT_CAUSE_APPROVED, input.NcId, question.Id, null,
                    "Root cause analysis approved");
            }
            else
            {
                nc.RootCause.Status = RootCauseStatus.Rejected;
                nc.RootCause.RejectedBy = GetCurrentUserName();
                nc.RootCause.RejectedByUserId = AbpSession.UserId;
                nc.RootCause.RejectedAt = DateTime.UtcNow;
                nc.RootCause.RejectionReason = input.Comment;

                AddAuditTrailEntry(data, AuditTrailActions.ROOT_CAUSE_REJECTED, input.NcId, question.Id, null,
                    $"Root cause analysis rejected: {input.Comment}");
            }

            inspection.JsonData = SerializeJsonData(data);
            await _inspectionRepository.UpdateAsync(inspection);
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<RootCauseDto> GetRootCause(int inspectionId, string ncId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var (_, nc) = FindNonConformity(data, ncId);

            return nc?.RootCause;
        }

        #endregion

        #region Dashboard & Reports

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<InspectionDashboardDto> GetInspectionDashboard(int inspectionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var dashboard = new InspectionDashboardDto
            {
                InspectionId = inspectionId,
                InspectionTitle = inspection.Title,
                InspectionDate = inspection.Date
            };

            int compliant = 0, nonCompliant = 0, notApplicable = 0, notAudited = 0, answered = 0;
            int openNc = 0, inProgressNc = 0, closedNc = 0;
            int pendingExternal = 0, pendingEvidence = 0;

            foreach (var title in data.Titles)
            {
                foreach (var subtitle in title.Subtitles)
                {
                    dashboard.TotalQuestions += subtitle.Questions.Count;

                    foreach (var question in subtitle.Questions)
                    {
                        if (question.FindingId.HasValue)
                        {
                            answered++;
                            switch (question.FindingId.Value)
                            {
                                case FindingType.Compliant: compliant++; break;
                                case FindingType.NonCompliant: nonCompliant++; break;
                                case FindingType.NotApplicable: notApplicable++; break;
                                case FindingType.NotAudited: notAudited++; break;
                            }
                        }

                        if (question.NonConformity != null)
                        {
                            switch (question.NonConformity.Status)
                            {
                                case NcStatus.Open: openNc++; break;
                                case NcStatus.InProgress: inProgressNc++; break;
                                case NcStatus.Closed: closedNc++; break;
                            }

                            if (question.NonConformity.ExternalAccess != null &&
                                question.NonConformity.Status != NcStatus.Closed)
                            {
                                pendingExternal++;
                            }

                            pendingEvidence += question.NonConformity.Files?.Count(f => f.Status == FileEvidenceStatus.Pending) ?? 0;
                        }
                    }
                }
            }

            dashboard.CompliantCount = compliant;
            dashboard.NonCompliantCount = nonCompliant;
            dashboard.NotApplicableCount = notApplicable;
            dashboard.NotAuditedCount = notAudited;
            dashboard.AnsweredCount = answered;

            dashboard.OpenNcCount = openNc;
            dashboard.InProgressNcCount = inProgressNc;
            dashboard.ClosedNcCount = closedNc;

            dashboard.PendingExternalCount = pendingExternal;
            dashboard.PendingEvidenceReviewCount = pendingEvidence;

            // Calculate rates
            if (dashboard.TotalQuestions > 0)
            {
                dashboard.ProgressRate = Math.Round((decimal)answered / dashboard.TotalQuestions * 100, 1);
                var applicableQuestions = compliant + nonCompliant;
                if (applicableQuestions > 0)
                {
                    dashboard.ComplianceRate = Math.Round((decimal)compliant / applicableQuestions * 100, 1);
                }
            }

            return dashboard;
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<AuditTrailListDto> GetAuditTrail(int inspectionId, string ncId = null)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var data = ParseJsonData(inspection.JsonData);
            var entries = data.AuditTrail ?? new List<AuditTrailEntryDto>();

            if (!string.IsNullOrEmpty(ncId))
            {
                entries = entries.Where(e => e.NcId == ncId).ToList();
            }

            return new AuditTrailListDto
            {
                InspectionId = inspectionId,
                NcId = ncId,
                Entries = entries.OrderByDescending(e => e.Timestamp).ToList()
            };
        }

        #endregion

        #region External Access

        public async Task<ExternalAccessOutput> ValidateExternalAccess(string accessToken)
        {
            // Search all inspections for the access token
            var inspections = await _inspectionRepository.GetAllListAsync();

            foreach (var inspection in inspections)
            {
                // 1. Search NC-level external access (existing flow)
                var data = ParseJsonData(inspection.JsonData);

                foreach (var title in data.Titles)
                {
                    foreach (var subtitle in title.Subtitles)
                    {
                        foreach (var question in subtitle.Questions)
                        {
                            if (question.NonConformity?.ExternalAccess?.AccessToken == accessToken)
                            {
                                var nc = question.NonConformity;
                                var isExpired = nc.ExternalAccess.ExpiresAt < DateTime.UtcNow;

                                return new ExternalAccessOutput
                                {
                                    IsValid = !isExpired,
                                    IsExpired = isExpired,
                                    ErrorMessage = isExpired ? L("AccessTokenExpired") : null,
                                    InspectionId = inspection.Id,
                                    InspectionTitle = inspection.Title,
                                    NcId = nc.NcId,
                                    NonConformity = nc,
                                    RequiresRootCause = nc.RootCause?.Status == RootCauseStatus.Pending,
                                    VendorName = nc.ExternalAccess.VendorName,
                                    ExpiresAt = nc.ExternalAccess.ExpiresAt,
                                    IsQuestionLevel = false
                                };
                            }
                        }
                    }
                }

                // 2. Search question-level external accesses (new multi-vendor flow)
                var jsonData = Newtonsoft.Json.Linq.JObject.Parse(inspection.JsonData ?? "{}");
                var questionResult = SearchQuestionExternalAccess(jsonData, accessToken);
                if (questionResult != null)
                {
                    var expiresAtStr = questionResult.Item2["expiresAt"]?.ToString();
                    var expiresAt = !string.IsNullOrEmpty(expiresAtStr) ? DateTime.Parse(expiresAtStr) : (DateTime?)null;
                    var isExpired = expiresAt.HasValue && expiresAt.Value < DateTime.UtcNow;

                    return new ExternalAccessOutput
                    {
                        IsValid = !isExpired,
                        IsExpired = isExpired,
                        ErrorMessage = isExpired ? L("AccessTokenExpired") : null,
                        InspectionId = inspection.Id,
                        InspectionTitle = inspection.Title,
                        VendorName = questionResult.Item2["vendorName"]?.ToString(),
                        VendorId = questionResult.Item2["vendorId"]?.ToObject<int?>(),
                        ExpiresAt = expiresAt,
                        IsQuestionLevel = true,
                        QuestionId = questionResult.Item1["id"]?.ToString(),
                        QuestionText = questionResult.Item1["question"]?.ToString() ?? questionResult.Item1["text"]?.ToString(),
                        Message = questionResult.Item2["message"]?.ToString()
                    };
                }
            }

            return new ExternalAccessOutput
            {
                IsValid = false,
                ErrorMessage = L("InvalidAccessToken")
            };
        }

        /// <summary>
        /// Searches question-level externalAccesses arrays for a matching access token.
        /// Returns (questionToken, accessEntry) tuple or null.
        /// </summary>
        private Tuple<Newtonsoft.Json.Linq.JToken, Newtonsoft.Json.Linq.JToken> SearchQuestionExternalAccess(
            Newtonsoft.Json.Linq.JObject data, string accessToken)
        {
            var titles = data["titles"] as Newtonsoft.Json.Linq.JArray;
            if (titles == null) return null;

            foreach (var title in titles)
            {
                var subtitles = title["subtitles"] as Newtonsoft.Json.Linq.JArray;
                if (subtitles != null)
                {
                    foreach (var subtitle in subtitles)
                    {
                        var questions = subtitle["questions"] as Newtonsoft.Json.Linq.JArray;
                        if (questions != null)
                        {
                            foreach (var q in questions)
                            {
                                var accesses = q["externalAccesses"] as Newtonsoft.Json.Linq.JArray;
                                if (accesses != null)
                                {
                                    foreach (var access in accesses)
                                    {
                                        if (access["accessToken"]?.ToString() == accessToken)
                                            return Tuple.Create(q, access);
                                    }
                                }
                            }
                        }
                    }
                }

                var items = title["items"] as Newtonsoft.Json.Linq.JArray;
                if (items != null)
                {
                    foreach (var item in items)
                    {
                        var questions = item["questions"] as Newtonsoft.Json.Linq.JArray;
                        if (questions != null)
                        {
                            foreach (var q in questions)
                            {
                                var accesses = q["externalAccesses"] as Newtonsoft.Json.Linq.JArray;
                                if (accesses != null)
                                {
                                    foreach (var access in accesses)
                                    {
                                        if (access["accessToken"]?.ToString() == accessToken)
                                            return Tuple.Create(q, access);
                                    }
                                }
                            }
                        }
                        // Standalone question
                        var itemAccesses = item["externalAccesses"] as Newtonsoft.Json.Linq.JArray;
                        if (itemAccesses != null)
                        {
                            foreach (var access in itemAccesses)
                            {
                                if (access["accessToken"]?.ToString() == accessToken)
                                    return Tuple.Create(item, access);
                            }
                        }
                    }
                }
            }

            return null;
        }

        public async Task RecordExternalAccess(string accessToken, string ipAddress, string userAgent)
        {
            var accessResult = await ValidateExternalAccess(accessToken);
            if (!accessResult.IsValid) return;

            var inspection = await _inspectionRepository.FirstOrDefaultAsync(accessResult.InspectionId);
            if (inspection == null) return;

            var data = ParseJsonData(inspection.JsonData);
            var (question, nc) = FindNonConformity(data, accessResult.NcId);

            if (nc?.ExternalAccess != null)
            {
                nc.ExternalAccess.LastAccessedAt = DateTime.UtcNow;

                AddAuditTrailEntry(data, AuditTrailActions.EXTERNAL_ACCESS_OPENED, accessResult.NcId, question?.Id, null,
                    "External user accessed the link",
                    isExternal: true, externalUserName: nc.ExternalAccess.VendorName,
                    metadata: new Dictionary<string, object>
                    {
                        { "ipAddress", ipAddress },
                        { "userAgent", userAgent }
                    });

                inspection.JsonData = SerializeJsonData(data);
                await _inspectionRepository.UpdateAsync(inspection);
            }
        }

        #endregion

        #region Inspection Files (General)

        /// <summary>
        /// Uploads a general file to inspection (stored in Azure Blob)
        /// Path: Inspections/Inspection_{InspectionId}/General/{fileName}
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<InspectionFileDto> UploadInspectionFile(UploadInspectionFileInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            // Upload to Azure Blob
            var container = await _blobMethods.SetUpContainer();
            var blobPath = $"Inspections/Inspection_{input.InspectionId}/General/{input.FileName}";

            var blob = await _blobMethods.UploadFromByteArray(input.FileContent, blobPath, input.FileType);

            return new InspectionFileDto
            {
                FileName = input.FileName,
                BlobUrl = blob.Uri.AbsoluteUri,
                FileExtension = System.IO.Path.GetExtension(input.FileName),
                FileSize = input.FileContent.Length
            };
        }

        /// <summary>
        /// Gets all general files for an inspection from Azure Blob
        /// Lists blobs in folder: Inspections/Inspection_{InspectionId}/General/
        /// </summary>
        public async Task<List<InspectionFileDto>> GetInspectionFiles(int inspectionId)
        {
            var files = new List<InspectionFileDto>();
            var folderPath = $"Inspections/Inspection_{inspectionId}/General";

            try
            {
                var blobs = await _blobMethods.GetFilesInSubfolder(folderPath);

                foreach (var blobItem in blobs)
                {
                    if (blobItem is Microsoft.WindowsAzure.Storage.Blob.CloudBlockBlob blockBlob)
                    {
                        await blockBlob.FetchAttributesAsync();
                        var fileName = System.IO.Path.GetFileName(blockBlob.Name);

                        files.Add(new InspectionFileDto
                        {
                            FileName = fileName,
                            BlobUrl = blockBlob.Uri.AbsoluteUri,
                            FileExtension = System.IO.Path.GetExtension(fileName),
                            FileSize = blockBlob.Properties.Length
                        });
                    }
                }
            }
            catch
            {
                // Folder doesn't exist yet, return empty list
            }

            return files;
        }

        /// <summary>
        /// Deletes a general file from inspection (removes from Azure Blob)
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task DeleteInspectionFile(DeleteInspectionFileInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var container = await _blobMethods.SetUpContainer();
            var blobPath = $"Inspections/Inspection_{input.InspectionId}/General/{input.FileName}";

            await _blobMethods.DeleteBlob(container, blobPath, input.FileName);
        }

        #endregion

        #region Checklist Question Pagination (Audit-style)

        /// <summary>
        /// Gets a single checklist question for edit with pagination info
        /// Supports filtering by TitleIndex and SubtitleIndex for tab-based navigation
        /// </summary>
        public async Task<GetChecklistQuestionForEditOutput> GetChecklistQuestionForEdit(GetChecklistQuestionInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            if (string.IsNullOrEmpty(inspection.JsonData))
            {
                throw new UserFriendlyException(L("NoChecklistDataAvailable"));
            }

            var checklistData = Newtonsoft.Json.JsonConvert.DeserializeObject<InspectionChecklistJsonDto>(inspection.JsonData);
            if (checklistData?.Titles == null || !checklistData.Titles.Any())
            {
                throw new UserFriendlyException(L("NoChecklistDataAvailable"));
            }

            // Validate TitleIndex and SubtitleIndex
            var titleIndex = Math.Max(0, Math.Min(input.TitleIndex, checklistData.Titles.Count - 1));
            var title = checklistData.Titles[titleIndex];

            if (title.Subtitles == null || !title.Subtitles.Any())
            {
                throw new UserFriendlyException(L("NoSubtitlesInTitle"));
            }

            var subtitleIndex = Math.Max(0, Math.Min(input.SubtitleIndex, title.Subtitles.Count - 1));
            var subtitle = title.Subtitles[subtitleIndex];

            if (subtitle.Questions == null || !subtitle.Questions.Any())
            {
                throw new UserFriendlyException(L("NoQuestionsInSubtitle"));
            }

            // Get questions for this specific subtitle
            var subtitleQuestions = new List<(InspectionQuestionDto Question, int QuestionIndex)>();
            for (int qi = 0; qi < subtitle.Questions.Count; qi++)
            {
                subtitleQuestions.Add((subtitle.Questions[qi], qi));
            }

            var totalQuestions = subtitleQuestions.Count;

            // Validate page number
            var pageNumber = Math.Max(1, Math.Min(input.PageNumber, totalQuestions));
            var currentQuestion = subtitleQuestions[pageNumber - 1];

            // Get lookup data for inspection
            var inspectionType = inspection.InspectionTypeId.HasValue
                ? await _lookup_inspectionTypeRepository.FirstOrDefaultAsync(inspection.InspectionTypeId.Value)
                : null;
            var inspectionLocation = inspection.InspectionLocationId.HasValue
                ? await _lookup_inspectionLocationRepository.FirstOrDefaultAsync(inspection.InspectionLocationId.Value)
                : null;
            var department = inspection.OrganizationUnitId.HasValue
                ? await _lookup_organizationUnitRepository.FirstOrDefaultAsync(inspection.OrganizationUnitId.Value)
                : null;

            // Get checklist name from ChecklistDetail
            string checklistName = null;
            if (inspection.ChecklistId.HasValue)
            {
                var checklist = await _checklistDetailRepository.FirstOrDefaultAsync(inspection.ChecklistId.Value);
                checklistName = checklist?.ChecklistName;
            }

            // Calculate answered count for this subtitle
            var answeredCount = subtitleQuestions.Count(q => q.Question.FindingId.HasValue && q.Question.FindingId.Value > 0);

            // Get answered pages status for this subtitle
            var answeredPagesStatus = GetAnsweredPagesStatusFromSubtitleData(subtitleQuestions);

            return new GetChecklistQuestionForEditOutput
            {
                InspectionId = inspection.Id,
                InspectionTitle = inspection.Title,
                InspectionDate = inspection.Date,
                InspectionType = inspectionType?.Title,
                InspectionLocation = inspectionLocation?.Title,
                Department = department?.DisplayName,
                ChecklistName = checklistName,

                QuestionId = currentQuestion.Question.Id,
                QuestionGuid = currentQuestion.Question.Id,
                Question = currentQuestion.Question.Question,
                TitleName = title.Title,
                SubtitleName = subtitle.Subtitle,
                TitleIndex = titleIndex,
                SubtitleIndex = subtitleIndex,
                QuestionIndex = currentQuestion.QuestionIndex,

                FindingId = currentQuestion.Question.FindingId,
                Description = currentQuestion.Question.Description,
                ReportFinding = currentQuestion.Question.NonConformity != null,
                NcId = currentQuestion.Question.NonConformity?.NcId,

                CurrentPage = pageNumber,
                TotalPages = totalQuestions,
                HasPrevious = pageNumber > 1,
                HasNext = pageNumber < totalQuestions,

                AnsweredCount = answeredCount,
                TotalQuestions = totalQuestions,
                CompletionPercent = totalQuestions > 0 ? Math.Round((decimal)answeredCount / totalQuestions * 100, 0) : 0,

                AnsweredPagesStatus = answeredPagesStatus
            };
        }

        /// <summary>
        /// Helper to get answered pages status from subtitle questions
        /// </summary>
        private AnsweredPagesStatusDto GetAnsweredPagesStatusFromSubtitleData(
            List<(InspectionQuestionDto Question, int QuestionIndex)> questions)
        {
            var status = new AnsweredPagesStatusDto();

            for (int i = 0; i < questions.Count; i++)
            {
                var pageNumber = i + 1;
                var findingId = questions[i].Question.FindingId;

                if (findingId.HasValue)
                {
                    switch (findingId.Value)
                    {
                        case 1: // Compliant - Green
                            status.CompliantPages.Add(pageNumber);
                            break;
                        case 2: // Non-Compliant - Red
                            status.NonCompliantPages.Add(pageNumber);
                            break;
                        case 3: // Not Audited - Yellow
                            status.NotAuditedPages.Add(pageNumber);
                            break;
                        case 4: // Not Applicable - Blue
                            status.NotApplicablePages.Add(pageNumber);
                            break;
                    }
                }
                // Unanswered pages are not added to any list (Gray)
            }

            return status;
        }

        /// <summary>
        /// Helper to get answered pages status from flattened questions
        /// </summary>
        private AnsweredPagesStatusDto GetAnsweredPagesStatusFromData(
            List<(InspectionQuestionDto Question, string TitleName, string SubtitleName, int TitleIndex, int SubtitleIndex, int QuestionIndex)> allQuestions)
        {
            var status = new AnsweredPagesStatusDto();

            for (int i = 0; i < allQuestions.Count; i++)
            {
                var pageNumber = i + 1;
                var findingId = allQuestions[i].Question.FindingId;

                if (findingId.HasValue)
                {
                    switch (findingId.Value)
                    {
                        case 1: // Compliant - Green
                            status.CompliantPages.Add(pageNumber);
                            break;
                        case 2: // Non-Compliant - Red
                            status.NonCompliantPages.Add(pageNumber);
                            break;
                        case 3: // Not Audited - Yellow
                            status.NotAuditedPages.Add(pageNumber);
                            break;
                        case 4: // Not Applicable - Blue
                            status.NotApplicablePages.Add(pageNumber);
                            break;
                    }
                }
                // Unanswered pages are not added to any list (Gray)
            }

            return status;
        }

        /// <summary>
        /// Saves checklist answer (auto-save on navigation/selection)
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<SaveChecklistAnswerOutput> SaveChecklistAnswer(SaveChecklistAnswerInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            if (string.IsNullOrEmpty(inspection.JsonData))
            {
                throw new UserFriendlyException(L("NoChecklistDataAvailable"));
            }

            var checklistData = Newtonsoft.Json.JsonConvert.DeserializeObject<InspectionChecklistJsonDto>(inspection.JsonData);
            var result = new SaveChecklistAnswerOutput { Success = false };

            // Find and update the question
            bool questionFound = false;
            foreach (var title in checklistData.Titles)
            {
                if (title.Subtitles == null) continue;
                foreach (var subtitle in title.Subtitles)
                {
                    if (subtitle.Questions == null) continue;
                    foreach (var question in subtitle.Questions)
                    {
                        if (question.Id == input.QuestionId)
                        {
                            // Update finding
                            question.FindingId = input.FindingId;
                            question.Description = input.Description;
                            question.InspectedBy = (await GetCurrentUserAsync())?.FullName;
                            question.InspectedAt = Clock.Now;

                            // Handle NC creation/removal
                            if (input.FindingId == 2 && input.ReportFinding)
                            {
                                // Create NC if doesn't exist
                                if (question.NonConformity == null)
                                {
                                    question.NonConformity = new NonConformityDto
                                    {
                                        NcId = Guid.NewGuid().ToString(),
                                        Title = $"NC - {question.Question.Substring(0, Math.Min(50, question.Question.Length))}...",
                                        Description = input.Description,
                                        ReportedAt = Clock.Now,
                                        ReportedBy = (await GetCurrentUserAsync())?.FullName,
                                        ReportedByUserId = AbpSession.UserId,
                                        Status = NcStatus.Open
                                    };
                                    result.NcCreated = true;
                                    result.NcId = question.NonConformity.NcId;
                                }
                                else
                                {
                                    result.NcId = question.NonConformity.NcId;
                                }
                            }
                            else if (input.FindingId != 2 || !input.ReportFinding)
                            {
                                // Remove NC if finding changed from Non-Compliant
                                // Note: We keep the NC if it has communications/files
                                if (question.NonConformity != null &&
                                    (question.NonConformity.Communications == null || question.NonConformity.Communications.Count == 0) &&
                                    (question.NonConformity.Files == null || question.NonConformity.Files.Count == 0))
                                {
                                    question.NonConformity = null;
                                }
                            }

                            questionFound = true;
                            break;
                        }
                    }
                    if (questionFound) break;
                }
                if (questionFound) break;
            }

            if (!questionFound)
            {
                throw new UserFriendlyException(L("QuestionNotFound"));
            }

            // Save updated JSON
            inspection.JsonData = Newtonsoft.Json.JsonConvert.SerializeObject(checklistData);
            await _inspectionRepository.UpdateAsync(inspection);

            result.Success = true;
            result.Message = L("AnswerSavedSuccessfully");

            return result;
        }

        /// <summary>
        /// Gets answered pages grouped by finding status for color-coded pagination
        /// </summary>
        public async Task<AnsweredPagesStatusDto> GetAnsweredPagesByFindingStatus(int inspectionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null || string.IsNullOrEmpty(inspection.JsonData))
            {
                return new AnsweredPagesStatusDto();
            }

            var checklistData = Newtonsoft.Json.JsonConvert.DeserializeObject<InspectionChecklistJsonDto>(inspection.JsonData);

            // Flatten questions
            var allQuestions = new List<(InspectionQuestionDto Question, string TitleName, string SubtitleName, int TitleIndex, int SubtitleIndex, int QuestionIndex)>();
            for (int ti = 0; ti < checklistData.Titles.Count; ti++)
            {
                var title = checklistData.Titles[ti];
                if (title.Subtitles != null)
                {
                    for (int si = 0; si < title.Subtitles.Count; si++)
                    {
                        var subtitle = title.Subtitles[si];
                        if (subtitle.Questions != null)
                        {
                            for (int qi = 0; qi < subtitle.Questions.Count; qi++)
                            {
                                allQuestions.Add((subtitle.Questions[qi], title.Title, subtitle.Subtitle, ti, si, qi));
                            }
                        }
                    }
                }
            }

            return GetAnsweredPagesStatusFromData(allQuestions);
        }

        /// <summary>
        /// Gets answered pages by finding status for a specific subtitle (used for tab-based navigation)
        /// </summary>
        public async Task<AnsweredPagesStatusDto> GetAnsweredPagesByFindingStatusForSubtitle(GetChecklistQuestionInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null || string.IsNullOrEmpty(inspection.JsonData))
            {
                return new AnsweredPagesStatusDto();
            }

            var checklistData = Newtonsoft.Json.JsonConvert.DeserializeObject<InspectionChecklistJsonDto>(inspection.JsonData);
            if (checklistData?.Titles == null || !checklistData.Titles.Any())
            {
                return new AnsweredPagesStatusDto();
            }

            // Validate TitleIndex and SubtitleIndex
            var titleIndex = Math.Max(0, Math.Min(input.TitleIndex, checklistData.Titles.Count - 1));
            var title = checklistData.Titles[titleIndex];

            if (title.Subtitles == null || !title.Subtitles.Any())
            {
                return new AnsweredPagesStatusDto();
            }

            var subtitleIndex = Math.Max(0, Math.Min(input.SubtitleIndex, title.Subtitles.Count - 1));
            var subtitle = title.Subtitles[subtitleIndex];

            if (subtitle.Questions == null || !subtitle.Questions.Any())
            {
                return new AnsweredPagesStatusDto();
            }

            // Get questions for this specific subtitle
            var subtitleQuestions = new List<(InspectionQuestionDto Question, int QuestionIndex)>();
            for (int qi = 0; qi < subtitle.Questions.Count; qi++)
            {
                subtitleQuestions.Add((subtitle.Questions[qi], qi));
            }

            return GetAnsweredPagesStatusFromSubtitleData(subtitleQuestions);
        }

        /// <summary>
        /// Gets completion status for inspection (total, answered, unanswered)
        /// </summary>
        public async Task<InspectionCompletionStatusDto> GetCompletionStatus(int inspectionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var result = new InspectionCompletionStatusDto
            {
                InspectionId = inspectionId,
                TotalQuestions = 0,
                AnsweredQuestions = 0,
                UnansweredQuestions = 0,
                CanComplete = true
            };

            if (string.IsNullOrEmpty(inspection.JsonData))
            {
                result.Message = L("NoChecklistDataAvailable");
                return result;
            }

            var checklistData = Newtonsoft.Json.JsonConvert.DeserializeObject<InspectionChecklistJsonDto>(inspection.JsonData);

            // Count questions
            foreach (var title in checklistData.Titles ?? new List<InspectionTitleDto>())
            {
                foreach (var subtitle in title.Subtitles ?? new List<InspectionSubtitleDto>())
                {
                    foreach (var question in subtitle.Questions ?? new List<InspectionQuestionDto>())
                    {
                        result.TotalQuestions++;
                        if (question.FindingId.HasValue && question.FindingId.Value > 0)
                        {
                            result.AnsweredQuestions++;
                        }
                    }
                }
            }

            result.UnansweredQuestions = result.TotalQuestions - result.AnsweredQuestions;
            result.CanComplete = true; // Allow completion even with unanswered

            if (result.UnansweredQuestions > 0)
            {
                result.Message = string.Format(L("XOutOfYQuestionsNotAnswered"), result.UnansweredQuestions, result.TotalQuestions);
            }
            else
            {
                result.Message = L("AllQuestionsAnswered");
            }

            return result;
        }

        /// <summary>
        /// Completes the inspection and updates status
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<CompleteInspectionOutput> CompleteInspection(CompleteInspectionInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            // Get completion status
            var completionStatus = await GetCompletionStatus(input.InspectionId);

            // Check if can complete
            if (completionStatus.UnansweredQuestions > 0 && !input.ForceComplete)
            {
                return new CompleteInspectionOutput
                {
                    Success = false,
                    Message = completionStatus.Message
                };
            }

            // Update status to Completed (3)
            inspection.Status = 3;
            await _inspectionRepository.UpdateAsync(inspection);

            return new CompleteInspectionOutput
            {
                Success = true,
                Message = L("InspectionCompletedSuccessfully"),
                NewStatus = 3
            };
        }

        #endregion

        #region Report Settings

        /// <summary>
        /// Saves report settings for an inspection
        /// </summary>
        public async Task SaveReportSettings(SaveReportSettingsInput input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.InspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            inspection.ReportSettings = input.ReportSettings;
            await _inspectionRepository.UpdateAsync(inspection);
        }

        /// <summary>
        /// Gets report settings for an inspection (falls back to checklist defaults if not set)
        /// </summary>
        public async Task<ReportSettingsDto> GetReportSettings(int inspectionId)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(inspectionId);
            if (inspection == null)
            {
                throw new UserFriendlyException(L("InspectionNotFound"));
            }

            var result = new ReportSettingsDto
            {
                InspectionId = inspectionId
            };

            // Check if inspection has its own settings
            if (!string.IsNullOrEmpty(inspection.ReportSettings))
            {
                result.ReportSettings = inspection.ReportSettings;
                result.IsDefault = false;
            }
            // Fall back to checklist default settings
            else if (inspection.ChecklistId.HasValue)
            {
                var checklist = await _checklistDetailRepository.FirstOrDefaultAsync(inspection.ChecklistId.Value);
                if (checklist != null && !string.IsNullOrEmpty(checklist.ReportSettings))
                {
                    result.ReportSettings = checklist.ReportSettings;
                    result.IsDefault = true;
                }
            }

            // If still no settings, use default (all sections enabled)
            if (string.IsNullOrEmpty(result.ReportSettings))
            {
                result.ReportSettings = "{\"header\":true,\"details\":true,\"summary\":true,\"questions\":true,\"notes\":true,\"media\":true,\"actions\":true,\"signatures\":true,\"footer\":true}";
                result.IsDefault = true;
            }

            // Parse the JSON to set individual flags
            try
            {
                var settings = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(result.ReportSettings);
                result.Header = settings?.header ?? true;
                result.Details = settings?.details ?? true;
                result.Summary = settings?.summary ?? true;
                result.Questions = settings?.questions ?? true;
                result.Notes = settings?.notes ?? true;
                result.Media = settings?.media ?? true;
                result.Actions = settings?.actions ?? true;
                result.Signatures = settings?.signatures ?? true;
                result.Footer = settings?.footer ?? true;
            }
            catch
            {
                // If JSON parsing fails, use defaults
            }

            return result;
        }

        #endregion

    }
}