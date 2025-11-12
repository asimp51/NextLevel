using GRC.LookUps;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.LookUps
{
    [AbpAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates)]
    public class AutidTypeTranslatesAppService : GRCAppServiceBase, IAutidTypeTranslatesAppService
    {
        private readonly IRepository<AutidTypeTranslate> _autidTypeTranslateRepository;
        private readonly IAutidTypeTranslatesExcelExporter _autidTypeTranslatesExcelExporter;
        private readonly IRepository<LTAuditType, int> _lookup_ltAuditTypeRepository;

        public AutidTypeTranslatesAppService(IRepository<AutidTypeTranslate> autidTypeTranslateRepository, IAutidTypeTranslatesExcelExporter autidTypeTranslatesExcelExporter, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository)
        {
            _autidTypeTranslateRepository = autidTypeTranslateRepository;
            _autidTypeTranslatesExcelExporter = autidTypeTranslatesExcelExporter;
            _lookup_ltAuditTypeRepository = lookup_ltAuditTypeRepository;

        }

        public async Task<PagedResultDto<GetAutidTypeTranslateForViewDto>> GetAll(GetAllAutidTypeTranslatesInput input)
        {

            var filteredAutidTypeTranslates = _autidTypeTranslateRepository.GetAll()
                        .Include(e => e.AuditTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.AuditTypeName.Contains(input.Filter) || e.LanguageCode.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AuditTypeNameFilter), e => e.AuditTypeName == input.AuditTypeNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LanguageCodeFilter), e => e.LanguageCode == input.LanguageCodeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LTAuditTypeAuditTypeNameFilter), e => e.AuditTypeFk != null && e.AuditTypeFk.AuditTypeName == input.LTAuditTypeAuditTypeNameFilter);

            var pagedAndFilteredAutidTypeTranslates = filteredAutidTypeTranslates
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var autidTypeTranslates = from o in pagedAndFilteredAutidTypeTranslates
                                      join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.AuditTypeId equals o1.Id into j1
                                      from s1 in j1.DefaultIfEmpty()

                                      select new
                                      {

                                          o.AuditTypeName,
                                          o.LanguageCode,
                                          o.Description,
                                          Id = o.Id,
                                          LTAuditTypeAuditTypeName = s1 == null || s1.AuditTypeName == null ? "" : s1.AuditTypeName.ToString()
                                      };

            var totalCount = await filteredAutidTypeTranslates.CountAsync();

            var dbList = await autidTypeTranslates.ToListAsync();
            var results = new List<GetAutidTypeTranslateForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetAutidTypeTranslateForViewDto()
                {
                    AutidTypeTranslate = new AutidTypeTranslateDto
                    {

                        AuditTypeName = o.AuditTypeName,
                        LanguageCode = o.LanguageCode,
                        Description = o.Description,
                        Id = o.Id,
                    },
                    LTAuditTypeAuditTypeName = o.LTAuditTypeAuditTypeName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetAutidTypeTranslateForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetAutidTypeTranslateForViewDto> GetAutidTypeTranslateForView(int id)
        {
            var autidTypeTranslate = await _autidTypeTranslateRepository.GetAsync(id);

            var output = new GetAutidTypeTranslateForViewDto { AutidTypeTranslate = ObjectMapper.Map<AutidTypeTranslateDto>(autidTypeTranslate) };

            if (output.AutidTypeTranslate.AuditTypeId != null)
            {
                var _lookupLTAuditType = await _lookup_ltAuditTypeRepository.FirstOrDefaultAsync((int)output.AutidTypeTranslate.AuditTypeId);
                output.LTAuditTypeAuditTypeName = _lookupLTAuditType?.AuditTypeName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates_Edit)]
        public async Task<GetAutidTypeTranslateForEditOutput> GetAutidTypeTranslateForEdit(EntityDto input)
        {
            var autidTypeTranslate = await _autidTypeTranslateRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetAutidTypeTranslateForEditOutput { AutidTypeTranslate = ObjectMapper.Map<CreateOrEditAutidTypeTranslateDto>(autidTypeTranslate) };

            if (output.AutidTypeTranslate.AuditTypeId != null)
            {
                var _lookupLTAuditType = await _lookup_ltAuditTypeRepository.FirstOrDefaultAsync((int)output.AutidTypeTranslate.AuditTypeId);
                output.LTAuditTypeAuditTypeName = _lookupLTAuditType?.AuditTypeName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditAutidTypeTranslateDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates_Create)]
        protected virtual async Task Create(CreateOrEditAutidTypeTranslateDto input)
        {
            var autidTypeTranslate = ObjectMapper.Map<AutidTypeTranslate>(input);

            await _autidTypeTranslateRepository.InsertAsync(autidTypeTranslate);

        }

        [AbpAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates_Edit)]
        protected virtual async Task Update(CreateOrEditAutidTypeTranslateDto input)
        {
            var autidTypeTranslate = await _autidTypeTranslateRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, autidTypeTranslate);

        }

        [AbpAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _autidTypeTranslateRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetAutidTypeTranslatesToExcel(GetAllAutidTypeTranslatesForExcelInput input)
        {

            var filteredAutidTypeTranslates = _autidTypeTranslateRepository.GetAll()
                        .Include(e => e.AuditTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.AuditTypeName.Contains(input.Filter) || e.LanguageCode.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AuditTypeNameFilter), e => e.AuditTypeName == input.AuditTypeNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LanguageCodeFilter), e => e.LanguageCode == input.LanguageCodeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LTAuditTypeAuditTypeNameFilter), e => e.AuditTypeFk != null && e.AuditTypeFk.AuditTypeName == input.LTAuditTypeAuditTypeNameFilter);

            var query = (from o in filteredAutidTypeTranslates
                         join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.AuditTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetAutidTypeTranslateForViewDto()
                         {
                             AutidTypeTranslate = new AutidTypeTranslateDto
                             {
                                 AuditTypeName = o.AuditTypeName,
                                 LanguageCode = o.LanguageCode,
                                 Description = o.Description,
                                 Id = o.Id
                             },
                             LTAuditTypeAuditTypeName = s1 == null || s1.AuditTypeName == null ? "" : s1.AuditTypeName.ToString()
                         });

            var autidTypeTranslateListDtos = await query.ToListAsync();

            return _autidTypeTranslatesExcelExporter.ExportToFile(autidTypeTranslateListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_AutidTypeTranslates)]
        public async Task<List<AutidTypeTranslateLTAuditTypeLookupTableDto>> GetAllLTAuditTypeForTableDropdown()
        {
            return await _lookup_ltAuditTypeRepository.GetAll()
                .Select(ltAuditType => new AutidTypeTranslateLTAuditTypeLookupTableDto
                {
                    Id = ltAuditType.Id,
                    DisplayName = ltAuditType == null || ltAuditType.AuditTypeName == null ? "" : ltAuditType.AuditTypeName.ToString()
                }).ToListAsync();
        }

    }
}