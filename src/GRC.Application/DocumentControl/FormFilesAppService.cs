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

namespace GRC.DocumentControl
{
    [AbpAuthorize(AppPermissions.Pages_FormFiles)]
    public class FormFilesAppService : GRCAppServiceBase, IFormFilesAppService
    {
        private readonly IRepository<FormFile> _formFileRepository;
        private readonly IFormFilesExcelExporter _formFilesExcelExporter;
        private readonly IRepository<FormEntry, int> _lookup_formEntryRepository;

        public FormFilesAppService(IRepository<FormFile> formFileRepository, IFormFilesExcelExporter formFilesExcelExporter, IRepository<FormEntry, int> lookup_formEntryRepository)
        {
            _formFileRepository = formFileRepository;
            _formFilesExcelExporter = formFilesExcelExporter;
            _lookup_formEntryRepository = lookup_formEntryRepository;

        }

        public async Task<PagedResultDto<GetFormFileForViewDto>> GetAll(GetAllFormFilesInput input)
        {

            var filteredFormFiles = _formFileRepository.GetAll()
                        .Include(e => e.FormEntryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.ContentType.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
                        .WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
                        .WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter)
                     //   .WhereIf(input.MinBytesFilter != null, e => e.Bytes >= input.MinBytesFilter)
                      //  .WhereIf(input.MaxBytesFilter != null, e => e.Bytes <= input.MaxBytesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ContentTypeFilter), e => e.ContentType == input.ContentTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FormEntryFormNameFilter), e => e.FormEntryFk != null && e.FormEntryFk.FormName == input.FormEntryFormNameFilter);

            var pagedAndFilteredFormFiles = filteredFormFiles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var formFiles = from o in pagedAndFilteredFormFiles
                            join o1 in _lookup_formEntryRepository.GetAll() on o.FormEntryId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            select new
                            {

                                o.FileExtension,
                                o.FileName,
                                o.FileSize,
                                o.Bytes,
                                o.ContentType,
                                Id = o.Id,
                                FormEntryFormName = s1 == null || s1.FormName == null ? "" : s1.FormName.ToString()
                            };

            var totalCount = await filteredFormFiles.CountAsync();

            var dbList = await formFiles.ToListAsync();
            var results = new List<GetFormFileForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetFormFileForViewDto()
                {
                    FormFile = new FormFileDto
                    {

                        FileExtension = o.FileExtension,
                        FileName = o.FileName,
                        FileSize = o.FileSize,
                        Bytes = o.Bytes,
                        ContentType = o.ContentType,
                        Id = o.Id,
                    },
                    FormEntryFormName = o.FormEntryFormName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetFormFileForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetFormFileForViewDto> GetFormFileForView(int id)
        {
            var formFile = await _formFileRepository.GetAsync(id);

            var output = new GetFormFileForViewDto { FormFile = ObjectMapper.Map<FormFileDto>(formFile) };

            if (output.FormFile.FormEntryId != null)
            {
                var _lookupFormEntry = await _lookup_formEntryRepository.FirstOrDefaultAsync((int)output.FormFile.FormEntryId);
                output.FormEntryFormName = _lookupFormEntry?.FormName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_FormFiles_Edit)]
        public async Task<GetFormFileForEditOutput> GetFormFileForEdit(EntityDto input)
        {
            var formFile = await _formFileRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetFormFileForEditOutput { FormFile = ObjectMapper.Map<CreateOrEditFormFileDto>(formFile) };

            if (output.FormFile.FormEntryId != null)
            {
                var _lookupFormEntry = await _lookup_formEntryRepository.FirstOrDefaultAsync((int)output.FormFile.FormEntryId);
                output.FormEntryFormName = _lookupFormEntry?.FormName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditFormFileDto input)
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

        [AbpAuthorize(AppPermissions.Pages_FormFiles_Create)]
        protected virtual async Task Create(CreateOrEditFormFileDto input)
        {
            var formFile = ObjectMapper.Map<FormFile>(input);

            if (AbpSession.TenantId != null)
            {
                formFile.TenantId = (int?)AbpSession.TenantId;
            }

            await _formFileRepository.InsertAsync(formFile);

        }

        [AbpAuthorize(AppPermissions.Pages_FormFiles_Edit)]
        protected virtual async Task Update(CreateOrEditFormFileDto input)
        {
            var formFile = await _formFileRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, formFile);

        }

        [AbpAuthorize(AppPermissions.Pages_FormFiles_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _formFileRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetFormFilesToExcel(GetAllFormFilesForExcelInput input)
        {

            var filteredFormFiles = _formFileRepository.GetAll()
                        .Include(e => e.FormEntryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.ContentType.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
                        .WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
                        .WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter)
                       // .WhereIf(input.MinBytesFilter != null, e => e.Bytes >= input.MinBytesFilter)
                       // .WhereIf(input.MaxBytesFilter != null, e => e.Bytes <= input.MaxBytesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ContentTypeFilter), e => e.ContentType == input.ContentTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FormEntryFormNameFilter), e => e.FormEntryFk != null && e.FormEntryFk.FormName == input.FormEntryFormNameFilter);

            var query = (from o in filteredFormFiles
                         join o1 in _lookup_formEntryRepository.GetAll() on o.FormEntryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetFormFileForViewDto()
                         {
                             FormFile = new FormFileDto
                             {
                                 FileExtension = o.FileExtension,
                                 FileName = o.FileName,
                                 FileSize = o.FileSize,
                                 Bytes = o.Bytes,
                                 ContentType = o.ContentType,
                                 Id = o.Id
                             },
                             FormEntryFormName = s1 == null || s1.FormName == null ? "" : s1.FormName.ToString()
                         });

            var formFileListDtos = await query.ToListAsync();

            return _formFilesExcelExporter.ExportToFile(formFileListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_FormFiles)]
        public async Task<List<FormFileFormEntryLookupTableDto>> GetAllFormEntryForTableDropdown()
        {
            return await _lookup_formEntryRepository.GetAll()
                .Select(formEntry => new FormFileFormEntryLookupTableDto
                {
                    Id = formEntry.Id,
                    DisplayName = formEntry == null || formEntry.FormName == null ? "" : formEntry.FormName.ToString()
                }).ToListAsync();
        }

    }
}