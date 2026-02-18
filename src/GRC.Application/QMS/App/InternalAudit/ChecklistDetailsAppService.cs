

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.App.InternalAudit.Exporting;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.InternalAudit;
using Abp.Domain.Uow;
using Abp.UI;
using Abp.Zero.EntityFrameworkCore;
using GRC.EntityFrameworkCore;
using GRC.RiskManagement;
using NPOI.SS.Formula.Functions;
using Newtonsoft.Json;
using Abp.Timing;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using GRC.WorkManagement;
using Abp.Organizations;
using GRC.BCM;

namespace GRC.QMS.App.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_ChecklistDetails)]
    public class ChecklistDetailsAppService : GRCAppServiceBase, IChecklistDetailsAppService
    {
		 private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
		 private readonly IChecklistDetailsExcelExporter _checklistDetailsExcelExporter;
		private readonly IRepository<ChecklistMaster> _checklistMasterRepository;
		private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
		private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
		private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
		private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
		private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IBlobMethods _blobMethods;
		private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
		private readonly IRepository<BIProcess> _biProcessRepository;

        public ChecklistDetailsAppService(IBlobMethods blobMethods,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<OrganizationProcess> organizationProcessRepository,IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMasterRepository, IRepository<ChecklistDetail> checklistDetailRepository, IChecklistDetailsExcelExporter checklistDetailsExcelExporter, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<BIProcess> biProcessRepository)
		  {
            _blobMethods = blobMethods;
            _checklistDetailRepository = checklistDetailRepository;
            _checklistDetailsExcelExporter = checklistDetailsExcelExporter;
			_checklistMasterRepository = checklistMasterRepository;
			_checklistSubClauseRepository = checklistSubClauseRepository;
			_checklistQuestionRepository = checklistQuestionRepository;
			_checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
			_organizationProcessRepository = organizationProcessRepository;
			_unitOfWorkManager = unitOfWorkManager;
			_internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
			_organizationUnitRepository = organizationUnitRepository;
			_biProcessRepository = biProcessRepository;
		}

		 public async Task<PagedResultDto<GetChecklistDetailForViewDto>> GetAll(GetAllChecklistDetailsInput input)
         {
			IQueryable<ChecklistDetail> filteredChecklistDetails = null ;
			if (input.Filter == "1")
			{
				filteredChecklistDetails = (from cld in _checklistDetailRepository.GetAll()
											where cld.IsClause == true
											select cld).AsQueryable();
						
			}
			else if(input.Filter == "2")

			{
				filteredChecklistDetails = (from cld in _checklistDetailRepository.GetAll()
											where cld.IsProcess == true
											select cld).AsQueryable();
			}
            else
            {
				filteredChecklistDetails = _checklistDetailRepository.GetAll();

			}
			var pagedAndFilteredChecklistDetails = filteredChecklistDetails
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistDetails = from o in pagedAndFilteredChecklistDetails
                         select new GetChecklistDetailForViewDto() {
							ChecklistDetail = new ChecklistDetailDto
							{
                                ChecklistName = o.ChecklistName,
                                Description = o.Description,
                                Id = o.Id,
								CreationTime=o.CreationTime,
								JsonData=o.JsonData,
								// Check if this ChecklistDetail has any ChecklistMasters
								HasChecklistMasters = _checklistMasterRepository.GetAll().Any(cm => cm.ChecklistDetailId == o.Id),
								// Check if this ChecklistDetail is attached to any AuditPlan
								IsAttachedToAuditPlan = _internalAuditPlanChecklistRepository.GetAll().Any(iapc => iapc.ChecklistId == o.Id)
							}
						};

            var totalCount = await filteredChecklistDetails.CountAsync();

            return new PagedResultDto<GetChecklistDetailForViewDto>(
                totalCount,
                await checklistDetails.ToListAsync()
            );
         }

        /// <summary>
        /// Get all Inspection Checklists (where IsProcess = false AND IsClause = false)
        /// These are checklists that are NOT Internal Audit checklists
        /// </summary>
        public async Task<PagedResultDto<GetChecklistDetailForViewDto>> GetAllInspectionChecklists(GetAllChecklistDetailsInput input)
        {
            var filteredChecklistDetails = _checklistDetailRepository.GetAll()
                .Where(c => !c.IsProcess && !c.IsClause)
                .WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistNameFilter), c => c.ChecklistName.Contains(input.ChecklistNameFilter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), c => c.Description.Contains(input.DescriptionFilter));

            var pagedAndFilteredChecklistDetails = filteredChecklistDetails
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input);

            var checklistDetails = from o in pagedAndFilteredChecklistDetails
                                   select new GetChecklistDetailForViewDto()
                                   {
                                       ChecklistDetail = new ChecklistDetailDto
                                       {
                                           ChecklistName = o.ChecklistName,
                                           Description = o.Description,
                                           Id = o.Id,
                                           CreationTime = o.CreationTime,
                                           JsonData = o.JsonData
                                       }
                                   };

            var totalCount = await filteredChecklistDetails.CountAsync();

            return new PagedResultDto<GetChecklistDetailForViewDto>(
                totalCount,
                await checklistDetails.ToListAsync()
            );
        }

		 public async Task<GetChecklistDetailForViewDto> GetChecklistDetailForView(int id)
         {
            var checklistDetail = await _checklistDetailRepository.GetAsync(id);

            var output = new GetChecklistDetailForViewDto { ChecklistDetail = ObjectMapper.Map<ChecklistDetailDto>(checklistDetail) };
			
            return output;
         }

        public async Task<string> UploadDocument(IFormFile files, string documentFolder)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            if (files.Length > 0)
            {
                //process file
                using (var ms = new MemoryStream())
                {
                    var FileName = files.FileName;
                    //take out the timestamp
                    //  var Timestamp = FindTextBetween(FileName, "[", "]");
                    //   FileName = FileName.Replace("[" + Timestamp + "]", "");

                    var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    var Extension = Path.GetExtension(FileName);
                    //put the timestamp back in
                    //   FileName = documentFolder + "/" + FileNameWithoutExtension + "[" + GetTimestamp() + "]" + Extension;

                    FileName = documentFolder + "/" + FileNameWithoutExtension + Extension;

                    var DisplayString = L("DocumentUploadedBy", UserManager.GetUserById((long)AbpSession.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));
                    var MediaType = files.ContentType;

                    files.CopyTo(ms);
                    var fileBytes = ms.ToArray();

                    // post to BlobStorage
                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", MediaType);
                    metaData.Add("TenantId", AbpSession.TenantId.ToString());
                    metaData.Add("UserId", AbpSession.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", documentFolder);

                    var blob = await _blobMethods.UploadFromByteArray(fileBytes, FileName, MediaType, metaData, "no-cache");

                    // Get a reference to a blob  
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(files.FileName);
                    URL = blob.Uri.ToString();
                }
            }
            return URL;
        }

        /// <summary>
        /// Upload a template image (logo or template image) to Azure Blob Storage.
        /// Accepts base64 image data and returns the blob URL.
        /// </summary>
        public async Task<string> UploadTemplateImage(string base64Data, int? checklistId, string imageType)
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
                // Extract content type from "data:image/png;base64"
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

            // Build storage path
            var folder = "checklist-templates";
            var fileName = imageType ?? "template-image"; // "template-image" or "report-logo"
            var blobPath = $"{folder}/{AbpSession.TenantId}/{checklistId ?? 0}/{fileName}{extension}";

            // Upload to blob storage
            var container = await _blobMethods.SetUpContainer();

            var metaData = new Dictionary<string, string>
            {
                { "MediaType", contentType },
                { "TenantId", AbpSession.TenantId.ToString() },
                { "UserId", AbpSession.UserId.ToString() },
                { "ImageType", imageType ?? "template-image" },
                { "DocumentFolder", folder }
            };

            var blob = await _blobMethods.UploadFromByteArray(fileBytes, blobPath, contentType, metaData, "no-cache");
            return blob.Uri.ToString();
        }

        [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Edit)]
		 public async Task<GetChecklistDetailForEditOutput> GetChecklistDetailForEdit(EntityDto input)
         {
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync(input.Id);

		    var output = new GetChecklistDetailForEditOutput {ChecklistDetail = ObjectMapper.Map<CreateOrEditChecklistDetailDto>(checklistDetail)};

            // Only download file from blob storage if FilePath exists (OLD functionality)
            // For NEW functionality (JsonData), we don't need to download any file
            if (!string.IsNullOrEmpty(checklistDetail.FilePath))
            {
                var container = await _blobMethods.SetUpContainer();
                output.ChecklistDetail.Bytes = await _blobMethods.DownloadToByteArray(container, "Checklists/", checklistDetail.FilePath);
            }

            return output;
        }
        [UnitOfWork]
        public async Task CreateOrEdit(CreateOrEditChecklistDetailDto input)
        {
            ChecklistDetail checklistDetail;

            if (input.Id.HasValue)
            {
                // Update existing
                checklistDetail = await _checklistDetailRepository.GetAsync(input.Id.Value);
                checklistDetail.ChecklistName = input.ChecklistName;
                checklistDetail.Description = input.Description;
                checklistDetail.IsClause = input.IsClause;
                checklistDetail.IsProcess = input.IsProcess;
                checklistDetail.JsonData = input.JsonData;

                await _checklistDetailRepository.UpdateAsync(checklistDetail);
            }
            else
            {
                // Create new
                checklistDetail = new ChecklistDetail
                {
                    TenantId = AbpSession.TenantId,
                    ChecklistName = input.ChecklistName,
                    Description = input.Description,
                    IsClause = input.IsClause,
                    IsProcess = input.IsProcess,
                    JsonData = input.JsonData
                };

                await _checklistDetailRepository.InsertAsync(checklistDetail);
            }

            // OLD CODE BELOW - Keep for backward compatibility with existing checklists
            // This handles Excel upload functionality (input.ChecklistMasters will be populated)
            if (input.ChecklistMasters != null && input.ChecklistMasters.Count > 0)
            {
                int cldId = checklistDetail.Id;
                int clmId = 0;
                int cIsd = 0;
                int cIq = 0;

                try
                {
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {

                //    var ChecklistMaster = new List<ChecklistMaster>();


                    foreach (var clm in input.ChecklistMasters)
					{
						if (clm.ChecklistSubClauses.Any(c => c.ChecklistQuestions != null))
                        {
                            
                            var checklistmaster = new ChecklistMaster
                            {
                                TenantId = (int?)AbpSession.TenantId,
                                ChecklistDetailId = cldId,
                                MainClauseTitle = clm.MainClauseTitle,

                            };
                            //	ChecklistMaster.Add(checklistmaster);
                            clmId = await _checklistMasterRepository.InsertOrUpdateAndGetIdAsync(checklistmaster);


                            checklistmaster.ChecklistSubClauses = new List<ChecklistSubClause>();
                            foreach (var cls in clm.ChecklistSubClauses)
							{

                                if (cls.ChecklistQuestions!= null)
                                {
                                    var checklistSub = new ChecklistSubClause
                                    {
                                        TenantId = (int?)AbpSession.TenantId,
                                        ChecklistMasterId = checklistmaster.Id,
                                        SubClause = cls.SubClause,

                                    };
                                    //    checklistmaster.ChecklistSubClauses.Add(checklistSub);

                                    cIsd = await _checklistSubClauseRepository.InsertOrUpdateAndGetIdAsync(checklistSub);

                                    //     checklistSub.ChecklistQuestions = new List<ChecklistQuestion>();

                                    foreach (var clq in cls.ChecklistQuestions)
									{

                                        var checklistQue = new ChecklistQuestion
                                        {
                                            TenantId = (int?)AbpSession.TenantId,
                                            ChecklistSubClauseId = checklistSub.Id,
                                            Question = clq.Question,
											IsClauseQuestion = clq.IsClauseQuestion,

                                        };
                                        //      checklistSub.ChecklistQuestions.Add(checklistQue);
                                        cIq = await _checklistQuestionRepository.InsertOrUpdateAndGetIdAsync(checklistQue);

                                        //      checklistQue.ChecklistQuestionOrganizationProcesses = new List<ChecklistQuestionOrganizationProcess>();


                                        if (clq.ChecklistQuestionOrganizationProcesses != null)
										{
											foreach(var clqo in clq.ChecklistQuestionOrganizationProcesses)
											{
                                                var checklistOr = new ChecklistQuestionOrganizationProcess
                                                {
                                                    TenantId = (int?)AbpSession.TenantId,
                                                    ChecklistQuestionId = checklistQue.Id,
                                                    OrganizationProcessId = clqo.OrganizationProcessId,

                                                };
                                                //    checklistSub.ChecklistQuestions.Add(checklistQue);
                                                await _checklistQuestionOrganizationProcessRepository.InsertOrUpdateAndGetIdAsync(checklistOr);


                                                //    var SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<ChecklistQuestionOrganizationProcess>(clqo);
                                                //	SelectedChecklistQuestionOrganizationProcess.ChecklistQuestionId = cIq;


                                                //	await _checklistQuestionOrganizationProcessRepository.InsertOrUpdateAndGetIdAsync(SelectedChecklistQuestionOrganizationProcess);
                                                //	await CurrentUnitOfWork.SaveChangesAsync();

                                            }
                                        }
									}
							    }
						    }

                        }
                        await CurrentUnitOfWork.SaveChangesAsync();
                    }

                        unitOfWork.Complete();

                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
		[AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistDetailDto input)
         {
            var checklistDetail = ObjectMapper.Map<ChecklistDetail>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistDetail.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistDetailRepository.InsertAsync(checklistDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistDetailDto input)
         {
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Delete)]
         public async Task Delete(EntityDto input)
         {
			var ACK = (from ck in _internalAuditPlanChecklistRepository.GetAll()
					   where ck.ChecklistId == input.Id
					   select ck).FirstOrDefault();
			if(ACK==null)
            await _checklistDetailRepository.DeleteAsync(input.Id);
			else
             throw new UserFriendlyException(L("ThisChecklistisLinkedWithSomeAudit"));

		}

		[AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Create)]
		public async Task<int> CloneChecklistDetail(EntityDto input)
		{
			using (var unitOfWork = _unitOfWorkManager.Begin())
			{
				// Get the original ChecklistDetail
				var originalDetail = await _checklistDetailRepository.GetAsync(input.Id);

				// Create new ChecklistDetail with ParentId = original Id
				var clonedDetail = new ChecklistDetail
				{
					TenantId = originalDetail.TenantId,
					ParentId = originalDetail.Id,
					ChecklistName = originalDetail.ChecklistName + " (Copy)",
					Description = originalDetail.Description,
					IsProcess = originalDetail.IsProcess,
					IsClause = originalDetail.IsClause,
					FilePath = originalDetail.FilePath
				};

				var clonedDetailId = await _checklistDetailRepository.InsertAndGetIdAsync(clonedDetail);
				await CurrentUnitOfWork.SaveChangesAsync();

				// Clone all ChecklistMasters
				var checklistMasters = await _checklistMasterRepository.GetAll()
					.Where(cm => cm.ChecklistDetailId == originalDetail.Id)
					.ToListAsync();

				foreach (var master in checklistMasters)
				{
					var clonedMaster = new ChecklistMaster
					{
						TenantId = master.TenantId,
						ChecklistDetailId = clonedDetailId,
						MainClauseTitle = master.MainClauseTitle
					};

					var clonedMasterId = await _checklistMasterRepository.InsertAndGetIdAsync(clonedMaster);
					await CurrentUnitOfWork.SaveChangesAsync();

					// Clone all ChecklistSubClauses for this master
					var subClauses = await _checklistSubClauseRepository.GetAll()
						.Where(sc => sc.ChecklistMasterId == master.Id)
						.ToListAsync();

					foreach (var subClause in subClauses)
					{
						var clonedSubClause = new ChecklistSubClause
						{
							TenantId = subClause.TenantId,
							ChecklistMasterId = clonedMasterId,
							SubClause = subClause.SubClause
						};

						var clonedSubClauseId = await _checklistSubClauseRepository.InsertAndGetIdAsync(clonedSubClause);
						await CurrentUnitOfWork.SaveChangesAsync();

						// Clone all ChecklistQuestions for this subclause
						var questions = await _checklistQuestionRepository.GetAll()
							.Where(q => q.ChecklistSubClauseId == subClause.Id)
							.ToListAsync();

						foreach (var question in questions)
						{
							var clonedQuestion = new ChecklistQuestion
							{
								TenantId = question.TenantId,
								ChecklistSubClauseId = clonedSubClauseId,
								Question = question.Question,
								IsClauseQuestion = question.IsClauseQuestion
							};

							var clonedQuestionId = await _checklistQuestionRepository.InsertAndGetIdAsync(clonedQuestion);
							await CurrentUnitOfWork.SaveChangesAsync();

							// Clone all ChecklistQuestionOrganizationProcesses for this question
							var orgProcesses = await _checklistQuestionOrganizationProcessRepository.GetAll()
								.Where(qop => qop.ChecklistQuestionId == question.Id)
								.ToListAsync();

							foreach (var orgProcess in orgProcesses)
							{
								var clonedOrgProcess = new ChecklistQuestionOrganizationProcess
								{
									TenantId = orgProcess.TenantId,
									ChecklistQuestionId = clonedQuestionId,
									OrganizationProcessId = orgProcess.OrganizationProcessId
								};

								await _checklistQuestionOrganizationProcessRepository.InsertAsync(clonedOrgProcess);
							}
						}
					}
				}

				await CurrentUnitOfWork.SaveChangesAsync();
				await unitOfWork.CompleteAsync();

				return clonedDetailId;
			}
		}

		public async Task<FileDto> GetChecklistDetailsToExcel(GetAllChecklistDetailsForExcelInput input)
         {

			var filteredChecklistDetails = _checklistDetailRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChecklistName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistNameFilter),  e => e.ChecklistName == input.ChecklistNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredChecklistDetails
                         select new GetChecklistDetailForViewDto() {
							ChecklistDetail = new ChecklistDetailDto
							{
                                ChecklistName = o.ChecklistName,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var checklistDetailListDtos = await query.ToListAsync();

            return _checklistDetailsExcelExporter.ExportToFile(checklistDetailListDtos);
         }

		/// <summary>
		/// Get all departments (OrganizationUnits) with their parent department information
		/// Shows parent name only if parent is a department (not a company with ParentId = null)
		/// </summary>
		public async Task<List<DepartmentLookupDto>> GetAllDepartmentsForLookup()
		{
			var departments = await (from dept in _organizationUnitRepository.GetAll()
									 where dept.ParentId != null // Only departments, not companies
									 join parent in _organizationUnitRepository.GetAll()
										 on dept.ParentId equals parent.Id into parentJoin
									 from parent in parentJoin.DefaultIfEmpty()
									 select new DepartmentLookupDto
									 {
										 Id = dept.Id,
										 DepartmentName = dept.DisplayName,
										 CompanyName = parent != null && parent.ParentId != null ? parent.DisplayName : "",
										 // Only show parent name if parent is a department (not a company with ParentId = null)
										 DisplayText = parent != null && parent.ParentId != null
											 ? dept.DisplayName + " (" + parent.DisplayName + ")"
											 : dept.DisplayName
									 })
									 .ToListAsync();

			return departments;
		}

		/// <summary>
		/// Get all processes for a specific department
		/// </summary>
		public async Task<List<ProcessLookupDto>> GetProcessesByDepartment(long departmentId)
		{
			var processes = await _biProcessRepository.GetAll()
									 .Where(p => p.OrganizationUnitId == departmentId)
									 .Select(p => new ProcessLookupDto
									 {
										 Id = p.Id,
										 ProcessName = p.Title,
										 DepartmentId = p.OrganizationUnitId ?? 0
									 })
									 .ToListAsync();

			return processes;
		}


    }
}