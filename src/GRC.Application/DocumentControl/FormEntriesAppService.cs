using GRC.DocumentControl;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.DocumentControl.Exporting;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.Authorization.Users;

namespace GRC.DocumentControl
{
    public class FormEntriesAppService : GRCAppServiceBase, IFormEntriesAppService
    {
        private readonly IRepository<FormEntry> _formEntryRepository;
        private readonly IFormEntriesExcelExporter _formEntriesExcelExporter;
        private readonly IRepository<FormBuilder, int> _lookup_formBuilderRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IRepository<FormFile> _formFileRepository;

		public FormEntriesAppService(IRepository<FormFile> formFileRepository,IRepository<User, long> lookup_userRepository,IRepository<FormEntry> formEntryRepository, IFormEntriesExcelExporter formEntriesExcelExporter, IRepository<FormBuilder, int> lookup_formBuilderRepository)
        {
            _formEntryRepository = formEntryRepository;
            _formEntriesExcelExporter = formEntriesExcelExporter;
            _lookup_formBuilderRepository = lookup_formBuilderRepository;
            _lookup_userRepository = lookup_userRepository;
            _formFileRepository = formFileRepository;

		}

        public async Task<PagedResultDto<GetFormEntryForViewDto>> GetAll(GetAllFormEntriesInput input)
        {

            var filteredFormEntries = _formEntryRepository.GetAll()
                        .Include(e => e.FormBuilderFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.JsonData.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.JsonDataFilter), e => e.JsonData == input.JsonDataFilter)
                        .Where(e =>  e.FormBuilderFk.Id == input.FormBuilderId);

            var pagedAndFilteredFormEntries = filteredFormEntries
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var formEntries = from o in pagedAndFilteredFormEntries
                              join o1 in _lookup_formBuilderRepository.GetAll() on o.FormBuilderId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()

                              join o3 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o3.Id into j3
                              from s3 in j3.DefaultIfEmpty()

                              select new
                              {

                                  o.JsonData,
                                  o.CreatorUserId,
                                  o.CreationTime,
                                  Id = o.Id,
                                  o.IsApproved,
                                  o.FormName,
                                  o.FormBuilderId,
                                  FormBuilderFormName = s1 == null || s1.FormName == null ? "" : s1.FormName.ToString(),
                                  UserName = s3 == null || s3.FullName == null ? "" : s3.FullName.ToString(),

                              };

            var totalCount = await filteredFormEntries.CountAsync();

            var dbList = await formEntries.ToListAsync();
            var results = new List<GetFormEntryForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetFormEntryForViewDto()
                {
                    FormEntry = new FormEntryDto
                    {

                        JsonData = o.JsonData,
                        Id = o.Id,
                        CreationTime=o.CreationTime,
                        CreatorUserId = o.CreatorUserId,
                        FormName=o.FormName,
                        IsApproved=o.IsApproved,
                        FormBuilderId=o.FormBuilderId,
                    },
                    FormBuilderFormName = o.FormBuilderFormName,
                    UserName=o.UserName,
                    
                };

                results.Add(res);
            }

            return new PagedResultDto<GetFormEntryForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetFormEntryForViewDto> GetFormEntryForView(int id)
        {
            var formEntry = await _formEntryRepository.GetAsync(id);

            var output = new GetFormEntryForViewDto { FormEntry = ObjectMapper.Map<FormEntryDto>(formEntry) };

            if (output.FormEntry.FormBuilderId != null)
            {
                var _lookupFormBuilder = await _lookup_formBuilderRepository.FirstOrDefaultAsync((int)output.FormEntry.FormBuilderId);
                output.FormBuilderFormName = _lookupFormBuilder?.FormName?.ToString();
            }

            return output;
        }

        public async Task<GetFormEntryForEditOutput> GetFormEntryForEdit(EntityDto input)
        {
            var formEntry = await _formEntryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetFormEntryForEditOutput { FormEntry = ObjectMapper.Map<CreateOrEditFormEntryDto>(formEntry) };

            if (output.FormEntry.FormBuilderId != null)
            {
                var _lookupFormBuilder = await _lookup_formBuilderRepository.FirstOrDefaultAsync((int)output.FormEntry.FormBuilderId);
                output.FormBuilderFormName = _lookupFormBuilder?.FormName?.ToString();
                output.FormBuilderFormJson = _lookupFormBuilder?.JsonData?.ToString();

            }

            return output;
        }

        public async Task<int> CreateOrEdit(CreateOrEditFormEntryDto1 input)
        {
            if (input.Id == null)
            {
              return await Create(input);
            }
            else
            {
                await Update(input);
                return input.Id.Value;
            }
        }

        protected virtual async Task<int> Create(CreateOrEditFormEntryDto1 input)
        {
            var formEntry = ObjectMapper.Map<FormEntry>(input);

            if (AbpSession.TenantId != null)
            {
                formEntry.TenantId = (int?)AbpSession.TenantId;
            }

          return  await _formEntryRepository.InsertAndGetIdAsync(formEntry);

        }

        protected virtual async Task Update(CreateOrEditFormEntryDto1 input)
        {
            var formEntry = await _formEntryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, formEntry);

        }

        public async Task Delete(EntityDto input)
        {
			await _formFileRepository.DeleteAsync(c=>c.FormEntryId==input.Id);

			await _formEntryRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetFormEntriesToExcel(GetAllFormEntriesForExcelInput input)
        {

            var filteredFormEntries = _formEntryRepository.GetAll()
                        .Include(e => e.FormBuilderFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.JsonData.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.JsonDataFilter), e => e.JsonData == input.JsonDataFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FormBuilderFormNameFilter), e => e.FormBuilderFk != null && e.FormBuilderFk.FormName == input.FormBuilderFormNameFilter);

            var query = (from o in filteredFormEntries
                         join o1 in _lookup_formBuilderRepository.GetAll() on o.FormBuilderId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetFormEntryForViewDto()
                         {
                             FormEntry = new FormEntryDto
                             {
                                 JsonData = o.JsonData,
                                 Id = o.Id
                             },
                             FormBuilderFormName = s1 == null || s1.FormName == null ? "" : s1.FormName.ToString()
                         });

            var formEntryListDtos = await query.ToListAsync();

            return _formEntriesExcelExporter.ExportToFile(formEntryListDtos);
        }

        public async Task<List<FormEntryFormBuilderLookupTableDto>> GetAllFormBuilderForTableDropdown()
        {
            return await _lookup_formBuilderRepository.GetAll()
                .Select(formBuilder => new FormEntryFormBuilderLookupTableDto
                {
                    Id = formBuilder.Id,
                    DisplayName = formBuilder == null || formBuilder.FormName == null ? "" : formBuilder.FormName.ToString()
                }).ToListAsync();
        }

		public async Task<List<FormFileDto>> GetAllFormFiles(int? id)
		{
            return ObjectMapper.Map<List<FormFileDto>>(await _formFileRepository.GetAll().Where(c => c.FormEntryId == id).ToListAsync());
				
		}

	}
}