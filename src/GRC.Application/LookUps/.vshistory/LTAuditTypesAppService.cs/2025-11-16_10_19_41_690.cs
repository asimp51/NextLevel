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

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes)]
    public class LTAuditTypesAppService : GRCAppServiceBase, ILTAuditTypesAppService
    {
		 private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
		 private readonly ILTAuditTypesExcelExporter _ltAuditTypesExcelExporter;

        private readonly IRepository<AutidTypeTranslate, int> _translationRepository;

        public LTAuditTypesAppService(IRepository<AutidTypeTranslate, int> translationRepository,IRepository<LTAuditType> ltAuditTypeRepository, ILTAuditTypesExcelExporter ltAuditTypesExcelExporter ) 
		  {
			_ltAuditTypeRepository = ltAuditTypeRepository;
			_ltAuditTypesExcelExporter = ltAuditTypesExcelExporter;
            _translationRepository = translationRepository;

        }

        public async Task<PagedResultDto<LTAuditTypeListDto>> GetAll(GetAllLTAuditTypesInput input)
         {
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

       
            // Base query (no eager include to avoid EF translation / navigation expansion issues)
            var query = _ltAuditTypeRepository.GetAll();

            var totalCount = await query.CountAsync();

            // Ensure a safe default sorting for Dynamic LINQ
            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? "Id asc" : input.Sorting;

            // Materialize the page
            var items = await query
                .OrderBy(sorting)
                .PageBy(input)
                .ToListAsync();

            // Load translations for the items into memory to perform language selection in memory
            var itemIds = items.Select(i => i.Id).ToList();
            var translations = await _translationRepository.GetAll()
                .Where(t => itemIds.Contains(t.CoreId))
                .ToListAsync();

            // Map to DTOs selecting the appropriate translation per current language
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

            return new PagedResultDto<LTAuditTypeListDto>(
                totalCount,
                resultDtos
            );
          			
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
            if (input.Id==null)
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
                    CoreId = auditType.Id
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