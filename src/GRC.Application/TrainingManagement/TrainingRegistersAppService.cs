using GRC.TrainingManagement;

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
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using Abp.Timing;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using PayPalCheckoutSdk.Orders;
using System.Globalization;

namespace GRC.TrainingManagement
{
    public class TrainingRegistersAppService : GRCAppServiceBase, ITrainingRegistersAppService
    {
        private readonly IRepository<TrainingRegister> _trainingRegisterRepository;
        private readonly ITrainingRegistersExcelExporter _trainingRegistersExcelExporter;
        private readonly IRepository<Training, int> _lookup_trainingRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IBlobMethods _blobMethods;

		public TrainingRegistersAppService(IBlobMethods blobMethods,IStoreProcedureRepository storeProcedureRepository,IRepository<TrainingRegister> trainingRegisterRepository, ITrainingRegistersExcelExporter trainingRegistersExcelExporter, IRepository<Training, int> lookup_trainingRepository)
        {
            _trainingRegisterRepository = trainingRegisterRepository;
            _trainingRegistersExcelExporter = trainingRegistersExcelExporter;
            _lookup_trainingRepository = lookup_trainingRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _blobMethods = blobMethods;

		}

        public async Task<PagedResultDto<GetTrainingRegisterForViewDto>> GetAll(GetAllTrainingRegistersInput input)
        {

            var filteredTrainingRegisters = _trainingRegisterRepository.GetAll()
                        .Include(e => e.TrainingFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.TrainerInfo.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.RenewalFrequency.Contains(input.Filter) || e.Notes.Contains(input.Filter) || e.TrainingProvider.Contains(input.Filter))
                        .WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
                        .WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainerInfoFilter), e => e.TrainerInfo == input.TrainerInfoFilter)
                        .WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
                        .WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
                        .WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
                        .WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
                        .WhereIf(input.MinExpiryFilter != null, e => e.Expiry >= input.MinExpiryFilter)
                        .WhereIf(input.MaxExpiryFilter != null, e => e.Expiry <= input.MaxExpiryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RenewalFrequencyFilter), e => e.RenewalFrequency == input.RenewalFrequencyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(input.MinBookingDateFilter != null, e => e.BookingDate >= input.MinBookingDateFilter)
                        .WhereIf(input.MaxBookingDateFilter != null, e => e.BookingDate <= input.MaxBookingDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingProviderFilter), e => e.TrainingProvider == input.TrainingProviderFilter)

                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingTitleFilter), e => e.TrainingFk != null && e.TrainingFk.Title == input.TrainingTitleFilter);

            var pagedAndFilteredTrainingRegisters = filteredTrainingRegisters
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainingRegisters = from o in pagedAndFilteredTrainingRegisters
                                    join o1 in _lookup_trainingRepository.GetAll() on o.TrainingId equals o1.Id into j1
                                    from s1 in j1.DefaultIfEmpty()

                                    select new
                                    {

                                        o.Type,
                                        o.TrainerInfo,
                                        o.StartDate,
                                        o.EndDate,
                                        o.Location,
                                        o.Expiry,
                                        o.RenewalFrequency,
                                        o.Notes,
                                        o.BookingDate,
                                        o.TrainingProvider,
                                    
                                        Id = o.Id,
                                        TrainingTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                                    };

            var totalCount = await filteredTrainingRegisters.CountAsync();

            var dbList = await trainingRegisters.ToListAsync();
            var results = new List<GetTrainingRegisterForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingRegisterForViewDto()
                {
                    TrainingRegister = new TrainingRegisterDto
                    {

                        Type = o.Type,
                        TrainerInfo = o.TrainerInfo,
                        StartDate = o.StartDate,
                        EndDate = o.EndDate,
                        Location = o.Location,
                        Expiry = o.Expiry,
                        RenewalFrequency = o.RenewalFrequency,
                        Notes = o.Notes,
                        BookingDate = o.BookingDate,
                        TrainingProvider = o.TrainingProvider,
                        
                        Id = o.Id,
                    },
                    TrainingTitle = o.TrainingTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingRegisterForViewDto>(
                totalCount,
                results
            );

        }
		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
			var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
			var selectListGroups = data
					.Select(i => i.Department)
					.Distinct()
					.ToDictionary(i => i,
						i => new SelectListGroup
						{
							Name = i
						});
			return data
					   .Select(user => new SelectListItem
					   {
						   Value = user.Id.ToString(),
						   Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
						   Group = selectListGroups[user.Department],
						   Disabled = !user.ActivateLogin
					   });

		}

		public async Task<GetTrainingRegisterForViewDto> GetTrainingRegisterForView(int id)
        {
            var trainingRegister = await _trainingRegisterRepository.GetAsync(id);

            var output = new GetTrainingRegisterForViewDto { TrainingRegister = ObjectMapper.Map<TrainingRegisterDto>(trainingRegister) };

            if (output.TrainingRegister.TrainingId != null)
            {
                var _lookupTraining = await _lookup_trainingRepository.FirstOrDefaultAsync((int)output.TrainingRegister.TrainingId);
                output.TrainingTitle = _lookupTraining?.Title?.ToString();
            }

            return output;
        }

        public async Task<GetTrainingRegisterForEditOutput> GetTrainingRegisterForEdit(EntityDto input)
        {
            var trainingRegister = await _trainingRegisterRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTrainingRegisterForEditOutput { TrainingRegister = ObjectMapper.Map<CreateOrEditTrainingRegisterDto>(trainingRegister) };

            if (output.TrainingRegister.TrainingId != null)
            {
                var _lookupTraining = await _lookup_trainingRepository.FirstOrDefaultAsync((int)output.TrainingRegister.TrainingId);
                output.TrainingTitle = _lookupTraining?.Title?.ToString();
            }
			output.MyFiles = await GetFilesInSubfolder("Training/" + input.Id);

			return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditTrainingRegisterDto input)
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

        protected virtual async Task<int> Create(CreateOrEditTrainingRegisterDto input)
        {
			if (input.StartDateS != "" && input.EndDateS != "")
			{
				input.StartDate = DateTime.ParseExact(input.StartDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				input.EndDate = DateTime.ParseExact(input.EndDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);


			}
			var trainingRegister = ObjectMapper.Map<TrainingRegister>(input);

            if (AbpSession.TenantId != null)
            {
                trainingRegister.TenantId = (int?)AbpSession.TenantId;
            }

            var Id=await _trainingRegisterRepository.InsertAndGetIdAsync(trainingRegister);
			if (input.MyUrls.Count > 0)
			{
				foreach (var url in input.MyUrls)
				{
					if (!await BlobExists(url))
						await CopyDeleteDocument("Training/" + Id , "Training", url);
				}
			}
			return Id;

		}

		protected virtual async Task<int> Update(CreateOrEditTrainingRegisterDto input)
        {
			if (input.StartDateS != "" && input.EndDateS != "")
			{
				input.StartDate = DateTime.ParseExact(input.StartDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				input.EndDate = DateTime.ParseExact(input.EndDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);


			}
			var trainingRegister = await _trainingRegisterRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, trainingRegister);
			if (input.MyUrls.Count > 0)
			{
				foreach (var url in input.MyUrls)
				{
					if (!await BlobExists(url))
						await CopyDeleteDocument("Training/" + input.Id.Value, "Training", url);
				}
			}
			return input.Id.Value;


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

		public async Task CopyDeleteDocument(string destinationDirectoryName, string sourceDirectoryName, string Url)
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

		public async Task<List<TrainingRegisterDto>> GetFilesInSubfolder(string directoryName)
		{

			//https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
			// Connect to Azure
			var container = await _blobMethods.SetUpContainer();

			var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
			var model = new List<TrainingRegisterDto>();

			foreach (IListBlobItem blobItem in blobs)
			{
				CloudBlockBlob blob = (CloudBlockBlob)blobItem;
				await blob.FetchAttributesAsync();
				var obj = new TrainingRegisterDto();

				obj.URL = blob.Uri.ToString();
				obj.FileName = Path.GetFileNameWithoutExtension(blob.Name);
				obj.FileExtension = Path.GetExtension(blob.Name);
				model.Add(obj);

			}

			return model;
		}
		public async Task Delete(EntityDto input)
        {
            await _trainingRegisterRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTrainingRegistersToExcel(GetAllTrainingRegistersForExcelInput input)
        {

            var filteredTrainingRegisters = _trainingRegisterRepository.GetAll()
                        .Include(e => e.TrainingFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.TrainerInfo.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.RenewalFrequency.Contains(input.Filter) || e.Notes.Contains(input.Filter) || e.TrainingProvider.Contains(input.Filter))
                        .WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
                        .WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainerInfoFilter), e => e.TrainerInfo == input.TrainerInfoFilter)
                        .WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
                        .WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
                        .WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
                        .WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
                        .WhereIf(input.MinExpiryFilter != null, e => e.Expiry >= input.MinExpiryFilter)
                        .WhereIf(input.MaxExpiryFilter != null, e => e.Expiry <= input.MaxExpiryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RenewalFrequencyFilter), e => e.RenewalFrequency == input.RenewalFrequencyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(input.MinBookingDateFilter != null, e => e.BookingDate >= input.MinBookingDateFilter)
                        .WhereIf(input.MaxBookingDateFilter != null, e => e.BookingDate <= input.MaxBookingDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingProviderFilter), e => e.TrainingProvider == input.TrainingProviderFilter)
          
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingTitleFilter), e => e.TrainingFk != null && e.TrainingFk.Title == input.TrainingTitleFilter);

            var query = (from o in filteredTrainingRegisters
                         join o1 in _lookup_trainingRepository.GetAll() on o.TrainingId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetTrainingRegisterForViewDto()
                         {
                             TrainingRegister = new TrainingRegisterDto
                             {
                                 Type = o.Type,
                                 TrainerInfo = o.TrainerInfo,
                                 StartDate = o.StartDate,
                                 EndDate = o.EndDate,
                                 Location = o.Location,
                                 Expiry = o.Expiry,
                                 RenewalFrequency = o.RenewalFrequency,
                                 Notes = o.Notes,
                                 BookingDate = o.BookingDate,
                                 TrainingProvider = o.TrainingProvider,
                              
                                 Id = o.Id
                             },
                             TrainingTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                         });

            var trainingRegisterListDtos = await query.ToListAsync();

            return _trainingRegistersExcelExporter.ExportToFile(trainingRegisterListDtos);
        }

        public async Task<List<TrainingRegisterTrainingLookupTableDto>> GetAllTrainingForTableDropdown()
        {
            return await _lookup_trainingRepository.GetAll()
                .Select(training => new TrainingRegisterTrainingLookupTableDto
                {
                    Id = training.Id,
                    DisplayName = training == null || training.Title == null ? "" : training.Title.ToString()
                }).ToListAsync();
        }

    }
}