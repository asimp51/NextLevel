using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.TrainingManagement.Exporting;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.StoreProcedure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Abp.Timing;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using System.Reflection.Metadata;
using System.Security.Policy;
using PayPalCheckoutSdk.Orders;
using Stripe;
using NPOI.POIFS.FileSystem;
using NPOI.HPSF;
using GRC.ObjectiveManagement;
using GRC.MRM.Dtos;

namespace GRC.TrainingManagement
{
    public class SkillSetResultsAppService : GRCAppServiceBase, ISkillSetResultsAppService
    {
        private readonly IRepository<SkillSetResult> _skillSetResultRepository;
        private readonly ISkillSetResultsExcelExporter _skillSetResultsExcelExporter;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IBlobMethods _blobMethods;
        private readonly IRepository<TrainingRequired> _trainingRequiredRepository;

        public SkillSetResultsAppService(IRepository<TrainingRequired> trainingRequiredRepository,IBlobMethods blobMethods,IStoreProcedureRepository storeProcedureRepository,IRepository<SkillSetResult> skillSetResultRepository, ISkillSetResultsExcelExporter skillSetResultsExcelExporter)
        {
            _skillSetResultRepository = skillSetResultRepository;
            _skillSetResultsExcelExporter = skillSetResultsExcelExporter;
            _storeProcedureRepository = storeProcedureRepository;
            _blobMethods = blobMethods;
			_trainingRequiredRepository = trainingRequiredRepository;


        }

        public async Task<PagedResultDto<GetSkillSetResultForViewDto>> GetAll(GetAllSkillSetResultsInput input)
        {

            var filteredSkillSetResults = _skillSetResultRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.SelfNotes.Contains(input.Filter) || e.ManagerNotes.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SelfNotesFilter), e => e.SelfNotes == input.SelfNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagerNotesFilter), e => e.ManagerNotes == input.ManagerNotesFilter)
                        .WhereIf(input.MinSelfAssessmentIdFilter != null, e => e.SelfAssessmentId >= input.MinSelfAssessmentIdFilter)
                        .WhereIf(input.MaxSelfAssessmentIdFilter != null, e => e.SelfAssessmentId <= input.MaxSelfAssessmentIdFilter)
                        .WhereIf(input.MinManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId >= input.MinManagerAssessmentIdFilter)
                        .WhereIf(input.MaxManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId <= input.MaxManagerAssessmentIdFilter);

            var pagedAndFilteredSkillSetResults = filteredSkillSetResults
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillSetResults = from o in pagedAndFilteredSkillSetResults
                                  select new
                                  {

                                      o.SelfNotes,
                                      o.ManagerNotes,
                                      o.SelfAssessmentId,
                                      o.ManagerAssessmentId,
                                      Id = o.Id
                                  };

            var totalCount = await filteredSkillSetResults.CountAsync();

            var dbList = await skillSetResults.ToListAsync();
            var results = new List<GetSkillSetResultForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSkillSetResultForViewDto()
                {
                    SkillSetResult = new SkillSetResultDto
                    {

                        SelfNotes = o.SelfNotes,
                        ManagerNotes = o.ManagerNotes,
                        SelfAssessmentId = o.SelfAssessmentId,
                        ManagerAssessmentId = o.ManagerAssessmentId,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSkillSetResultForViewDto>(
                totalCount,
                results
            );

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

		public async Task CopyDeleteDocument(string destinationDirectoryName, string sourceDirectoryName,string Url)
		{
			
			var container = await _blobMethods.SetUpContainer();
         	await _blobMethods.CopyDeleteBlob(destinationDirectoryName, sourceDirectoryName, Url);

		}
		public async Task<bool> BlobExists(string Url)
		{

			var container = await _blobMethods.SetUpContainer();
			return await _blobMethods.BlobExists(container, Url);

		}

		public async Task<Tuple<Byte[], string>> DownloadDocument(string url)
		{

			//https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
			// Connect to Azure
			var container = await _blobMethods.SetUpContainer();

	        var blob = await _blobMethods.DownloadToByteArray(container, url);

			
			return blob;
		}

		public async Task<bool> DeleteDocument(string url)
		{

			//https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
			// Connect to Azure
			var container = await _blobMethods.SetUpContainer();

			var blob = await _blobMethods.DeleteBlob(container, url);


			return blob;
		}

		public async Task<List<SkillSetResultDto>> GetFilesInSubfolder(string directoryName)
		{

			//https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
			// Connect to Azure
			var container = await _blobMethods.SetUpContainer();

			var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
			var model = new List<SkillSetResultDto>();

			foreach (IListBlobItem blobItem in blobs)
			{
				CloudBlockBlob blob = (CloudBlockBlob)blobItem;
				await blob.FetchAttributesAsync();
				var obj = new SkillSetResultDto();
				
				obj.URL = blob.Uri.ToString();
				obj.FileName = Path.GetFileNameWithoutExtension(blob.Name);
				obj.FileExtension = Path.GetExtension(blob.Name);
				model.Add(obj);

			}

			return model;
		}


		public async Task<GetSkillSetResultForViewDto> GetSkillSetResultForView(int id)
        {
            var skillSetResult = await _skillSetResultRepository.GetAsync(id);

            var output = new GetSkillSetResultForViewDto { SkillSetResult = ObjectMapper.Map<SkillSetResultDto>(skillSetResult) };

            return output;
        }

		public async Task<IEnumerable<Employee>> UserListWithDepartment()
		{
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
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

		public async Task<long?> GetUserManagerId(long userId)
		{
			var UserData = await UserManager.FindByIdAsync(userId.ToString());


			return UserData.ManagerId;
		}
		public async Task<GetSkillSetResultForEditOutput> GetSkillSetResultForEdit(EntityDto input)
        {
            var skillSetResult = await _skillSetResultRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSkillSetResultForEditOutput { SkillSetResult = ObjectMapper.Map<CreateOrEditSkillSetResultDto>(skillSetResult) };

			output.MyFiles =await GetFilesInSubfolder("SkillSetResult/" +input.Id+"/MyEvidence");
			output.ManagerFiles =await GetFilesInSubfolder("SkillSetResult/" +input.Id+"/ManagerEvidence");

			return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditSkillSetResultDto input)
        {
            if (input.Id == null)
            {
               return await Create(input);
            }
            else
            {
               return await Update(input);
            }
        }

        protected virtual async Task<int> Create(CreateOrEditSkillSetResultDto input)
        {
            var skillSetResult = ObjectMapper.Map<SkillSetResult>(input);

            if (AbpSession.TenantId != null)
            {
                skillSetResult.TenantId = (int?)AbpSession.TenantId;
			}
			if(AbpSession.UserId== input.UserId)
			{
				skillSetResult.SelfValidateDate = DateTime.Now;
			}

			if (AbpSession.UserId == input.ManagerId)
			{
				skillSetResult.ManagerValidateDate = DateTime.Now;
			}

			var Id = await _skillSetResultRepository.InsertAndGetIdAsync(skillSetResult);
			if (input.MyUrls.Count > 0)
			{
				foreach (var url in input.MyUrls) {
					if(!await BlobExists(url))
				await CopyDeleteDocument("SkillSetResult/"+Id+"/MyEvidence", "SkillSetResult/MyEvidence", url);
						}
			}
			if (input.ManagerUrls.Count > 0)
			{
				foreach (var url in input.ManagerUrls)
				{
					if (!await BlobExists(url))
						await CopyDeleteDocument("SkillSetResult/"+Id+"/ManagerEvidence", "SkillSetResult/ManagerEvidence", url);
				}
			}
			if (input.TrainingRequired.Count > 0)
			{
                foreach (var item in input.TrainingRequired)
                {

                    var trainingRequired = new TrainingRequired();


                    if (AbpSession.TenantId != null)
                    {
                        trainingRequired.TenantId = (int?)AbpSession.TenantId;
                    }
                    trainingRequired.SkillSetId = Id;
                    trainingRequired.UserId = item.UserId;
					trainingRequired.Title = item.Title;

                    await _trainingRequiredRepository.InsertAsync(trainingRequired);
                }
            }
			return Id;
		}


        protected virtual async Task<int> Update(CreateOrEditSkillSetResultDto input)
        {
            var skillSetResult = await _skillSetResultRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, skillSetResult);

			if (input.MyUrls.Count > 0)
			{
				foreach (var url in input.MyUrls)
				{
					if (!await BlobExists(url))
						await CopyDeleteDocument("SkillSetResult/" + input.Id+"/MyEvidence", "SkillSetResult/MyEvidence", url);
				}
			}
			if (input.ManagerUrls.Count > 0)
			{
				foreach (var url in input.ManagerUrls)
				{
					if (!await BlobExists(url))
						await CopyDeleteDocument("SkillSetResult/" + input.Id+"/ManagerEvidence", "SkillSetResult/ManagerEvidence", url);
				}
			}
            if (input.TrainingRequired.Count > 0)
            {
				await _trainingRequiredRepository.DeleteAsync(c => c.SkillSetId == input.SkillSetId);

				foreach (var item in input.TrainingRequired)
                {

                    var trainingRequired = new TrainingRequired();


                    if (AbpSession.TenantId != null)
                    {
                        trainingRequired.TenantId = (int?)AbpSession.TenantId;
                    }
                    trainingRequired.SkillSetId = item.SkillSetId;
                    trainingRequired.UserId = item.UserId;
                    trainingRequired.Title = item.Title;

                    await _trainingRequiredRepository.InsertAsync(trainingRequired);
                }
            }

            return input.Id.Value;
        }



		public async Task<GetSkillSetResultForViewDto> GetSkillSetResult(int? id)
		{
			var filteredRiskActivities = _skillSetResultRepository.GetAll()
				.Where(e => e.SkillSetId == id);
			//filteredRiskActivities= filteredRiskActivities.GroupBy(c => c.TrainingId).i;

			var output = new GetSkillSetResultForViewDto { SkillSetResults = ObjectMapper.Map<List<SkillSetResultDto>>(filteredRiskActivities) };
			return output;
		}


		public async Task Delete(EntityDto input)
        {
            await _skillSetResultRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSkillSetResultsToExcel(GetAllSkillSetResultsForExcelInput input)
        {

            var filteredSkillSetResults = _skillSetResultRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.SelfNotes.Contains(input.Filter) || e.ManagerNotes.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SelfNotesFilter), e => e.SelfNotes == input.SelfNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagerNotesFilter), e => e.ManagerNotes == input.ManagerNotesFilter)
                        .WhereIf(input.MinSelfAssessmentIdFilter != null, e => e.SelfAssessmentId >= input.MinSelfAssessmentIdFilter)
                        .WhereIf(input.MaxSelfAssessmentIdFilter != null, e => e.SelfAssessmentId <= input.MaxSelfAssessmentIdFilter)
                        .WhereIf(input.MinManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId >= input.MinManagerAssessmentIdFilter)
                        .WhereIf(input.MaxManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId <= input.MaxManagerAssessmentIdFilter);

            var query = (from o in filteredSkillSetResults
                         select new GetSkillSetResultForViewDto()
                         {
                             SkillSetResult = new SkillSetResultDto
                             {
                                 SelfNotes = o.SelfNotes,
                                 ManagerNotes = o.ManagerNotes,
                                 SelfAssessmentId = o.SelfAssessmentId,
                                 ManagerAssessmentId = o.ManagerAssessmentId,
                                 Id = o.Id
                             }
                         });

            var skillSetResultListDtos = await query.ToListAsync();

            return _skillSetResultsExcelExporter.ExportToFile(skillSetResultListDtos);
        }

    }
}