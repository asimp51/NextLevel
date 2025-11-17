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
using System.Text.RegularExpressions;

namespace GRC.LookUps
{
    [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes)]
    public class LTAuditTypesAppService : GRCAppServiceBase, ILTAuditTypesAppService
    {
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
     //   private readonly ILTAuditTypesExcelExporter _ltAuditTypesExcelExporter;

        private readonly IRepository<AutidTypeTranslate, int> _translationRepository;

        public LTAuditTypesAppService(IRepository<AutidTypeTranslate, int> translationRepository, IRepository<LTAuditType> ltAuditTypeRepository/*, ILTAuditTypesExcelExporter ltAuditTypesExcelExporter*/)
        {
            _ltAuditTypeRepository = ltAuditTypeRepository;
         //   _ltAuditTypesExcelExporter = ltAuditTypesExcelExporter;
            _translationRepository = translationRepository;

        }

        public async Task<PagedResultDto<LTAuditTypeListDto>> GetAll(GetAllLTAuditTypesInput input)
        {
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            // Base filtered query (no include)
            var query = _ltAuditTypeRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), x => x.DefaultAuditTypeName.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.AuditTypeNameFilter), x => x.DefaultAuditTypeName == input.AuditTypeNameFilter);

            var totalCount = await query.CountAsync();

            // Determine requested sorting
            var rawSorting = string.IsNullOrWhiteSpace(input.Sorting) ? "Id asc" : input.Sorting.Trim();

            // If sorting targets translation-based fields (Name/Description), we must resolve translation before sorting.
            var needsTranslationSort = rawSorting.IndexOf("name", StringComparison.OrdinalIgnoreCase) >= 0
                                     || rawSorting.IndexOf("description", StringComparison.OrdinalIgnoreCase) >= 0;

            List<LTAuditType> items;
            if (needsTranslationSort)
            {
                // Load all filtered items and translations into memory, then sort by translated fields.
                items = await query.ToListAsync();

                var itemIds = items.Select(i => i.Id).ToList();
                var translations = await _translationRepository.GetAll()
                    .Where(t => itemIds.Contains(t.CoreId))
                    .ToListAsync();

                // Build DTOs with chosen translation
                var allDtos = items.Select(item =>
                {
                    var translation = translations.FirstOrDefault(t => t.CoreId == item.Id && t.Language == currentLanguage);
                    return new LTAuditTypeListDto
                    {
                        Id = item.Id,
                        Name = translation != null ? translation.AuditTypeName : item.DefaultAuditTypeName,
                        Description = translation != null ? translation.Description : item.DefaultAuditTypeName
                    };
                });

                // Apply sorting in-memory using requested sort string (supports multi-column like "Name desc, Id asc")
                var ordered = ApplyInMemorySorting(allDtos, rawSorting);

                // Apply paging in-memory
                var paged = ordered.Skip(input.SkipCount).Take(input.MaxResultCount).ToList();

                return new PagedResultDto<LTAuditTypeListDto>(totalCount, paged);
            }
            else
            {
                // Map known virtual sort names to actual DB columns before sending to EF
                // Replace standalone 'name' or 'description' tokens with DefaultAuditTypeName (DB field)
                var safeSorting = Regex.Replace(rawSorting, @"\bname\b", "DefaultAuditTypeName", RegexOptions.IgnoreCase);
                safeSorting = Regex.Replace(safeSorting, @"\bdescription\b", "DefaultAuditTypeName", RegexOptions.IgnoreCase);

                // Sorting uses DB fields — safe to apply in database and page on DB
                items = await query
                    .OrderBy(safeSorting)
                    .PageBy(input)
                    .ToListAsync();

                // Load translations only for paged items
                var itemIds = items.Select(i => i.Id).ToList();
                var translations = await _translationRepository.GetAll()
                    .Where(t => itemIds.Contains(t.CoreId))
                    .ToListAsync();

                var resultDtos = items.Select(item =>
                {
                    var translation = translations.FirstOrDefault(t => t.CoreId == item.Id && t.Language == currentLanguage);
                    return new LTAuditTypeListDto
                    {
                        Id = item.Id,
                        Name = translation != null ? translation.AuditTypeName : item.DefaultAuditTypeName,
                        Description = translation != null ? translation.Description : item.DefaultAuditTypeName
                    };
                }).ToList();

                return new PagedResultDto<LTAuditTypeListDto>(totalCount, resultDtos);
            }
        }

        // Helper to apply in-memory sorting based on a Dynamic-LINQ-like sort string (supports Name/Description/Id)
        private static IEnumerable<LTAuditTypeListDto> ApplyInMemorySorting(IEnumerable<LTAuditTypeListDto> source, string sortString)
        {
            if (string.IsNullOrWhiteSpace(sortString)) return source;

            // Support comma-separated multiple sorts
            IOrderedEnumerable<LTAuditTypeListDto> ordered = null;
            var parts = sortString.Split(',');
            foreach (var rawPart in parts)
            {
                var part = rawPart.Trim();
                if (string.IsNullOrEmpty(part)) continue;

                var tokens = part.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                var col = tokens[0];
                var desc = tokens.Length > 1 && tokens[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

                Func<LTAuditTypeListDto, object> keySelector = col.Equals("name", StringComparison.OrdinalIgnoreCase)
                    ? new Func<LTAuditTypeListDto, object>(d => d.Name ?? "")
                    : col.Equals("description", StringComparison.OrdinalIgnoreCase)
                        ? new Func<LTAuditTypeListDto, object>(d => d.Description ?? "")
                        : new Func<LTAuditTypeListDto, object>(d => d.Id);

                if (ordered == null)
                {
                    ordered = desc ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);
                }
                else
                {
                    ordered = desc ? ordered.ThenByDescending(keySelector) : ordered.ThenBy(keySelector);
                }
            }

            return ordered ?? source;
        }

        public async Task<GetLTAuditTypeForViewDto> GetLTAuditTypeForView(int id)
        {
            var ltAuditType = await _ltAuditTypeRepository.GetAsync(id);

            var output = new GetLTAuditTypeForViewDto { LTAuditType = ObjectMapper.Map<LTAuditTypeDto>(ltAuditType) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes_Edit)]
        public async Task<LTAuditTypeDto> GetForEdit(EntityDto<int> input)
        {
            var auditType = await _ltAuditTypeRepository.GetAll()
                .Include(x => x.Translations)
                .FirstOrDefaultAsync(x => x.Id == input.Id);

            return ObjectMapper.Map<LTAuditTypeDto>(auditType);
        }

        public async Task CreateOrUpdate(LTAuditTypeDto input)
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

        protected virtual async Task Create(LTAuditTypeDto input)
        {
            var auditType = ObjectMapper.Map<LTAuditType>(input);
            auditType.TenantId = AbpSession.TenantId;

            // Set TenantId for translations as well
            if (auditType.Translations != null)
            {
                foreach (var translation in auditType.Translations)
                {
                    translation.TenantId = AbpSession.TenantId;
                }
            }

            await _ltAuditTypeRepository.InsertAsync(auditType);
            await CurrentUnitOfWork.SaveChangesAsync(); // Save to get the ID
        }

        protected virtual async Task Update(LTAuditTypeDto input)
        {
            var auditType = await _ltAuditTypeRepository.GetAll()
                .Include(x => x.Translations)
                .FirstOrDefaultAsync(x => x.Id == input.Id.Value);



            // Remove existing translations
            foreach (var existingTranslation in auditType.Translations.ToList())
            {
                await _translationRepository.DeleteAsync(existingTranslation.Id);
            }

            // Add new translations
            foreach (var translationDto in input.Translations)
            {
                var newTranslation = new AutidTypeTranslate
                {
                    AuditTypeName = translationDto.AuditTypeName,
                    Description = translationDto.Description,
                    Language = translationDto.Language,
                    CoreId = auditType.Id,
                    TenantId = AbpSession.TenantId
                };
                await _translationRepository.InsertAsync(newTranslation);
            }

            await _ltAuditTypeRepository.UpdateAsync(auditType);
        }

        public async Task Delete(EntityDto input)
        {
            await _ltAuditTypeRepository.DeleteAsync(input.Id);
        }


    }
}