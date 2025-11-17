using GRC.LookUps;
					using System.Collections.Generic;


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
	[AbpAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias)]
    public class LTAuditCriteriasAppService : GRCAppServiceBase, ILTAuditCriteriasAppService
    {
		 private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
		 private readonly ILTAuditCriteriasExcelExporter _ltAuditCriteriasExcelExporter;
		 private readonly IRepository<LTAuditType,int> _lookup_ltAuditTypeRepository;
		 private readonly IRepository<AutidTypeTranslate> _auditTypeTranslateRepository;


		  public LTAuditCriteriasAppService(IRepository<LTAuditCriteria> ltAuditCriteriaRepository, ILTAuditCriteriasExcelExporter ltAuditCriteriasExcelExporter , IRepository<LTAuditType, int> lookup_ltAuditTypeRepository, IRepository<AutidTypeTranslate> auditTypeTranslateRepository)
		  {
			_ltAuditCriteriaRepository = ltAuditCriteriaRepository;
			_ltAuditCriteriasExcelExporter = ltAuditCriteriasExcelExporter;
			_lookup_ltAuditTypeRepository = lookup_ltAuditTypeRepository;
			_auditTypeTranslateRepository = auditTypeTranslateRepository;

		  }

		 public async Task<PagedResultDto<GetLTAuditCriteriaForViewDto>> GetAll(GetAllLTAuditCriteriasInput input)
         {
			var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

			var filteredLTAuditCriterias = _ltAuditCriteriaRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.AuditCriteriaName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditCriteriaNameFilter), e => e.AuditCriteriaName == input.AuditCriteriaNameFilter)
						.WhereIf(input.MinLTAuditTypeIdFilter != null, e => e.LTAuditTypeId >= input.MinLTAuditTypeIdFilter)
						.WhereIf(input.MaxLTAuditTypeIdFilter != null, e => e.LTAuditTypeId <= input.MaxLTAuditTypeIdFilter);

			var pagedAndFilteredLTAuditCriterias = await filteredLTAuditCriterias
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input)
                .ToListAsync();

			var auditTypes = await _lookup_ltAuditTypeRepository.GetAll().ToListAsync();
			var translations = await _auditTypeTranslateRepository.GetAll().ToListAsync();

			var ltAuditCriterias = from o in pagedAndFilteredLTAuditCriterias.AsEnumerable()
								   join auditType in auditTypes on o.LTAuditTypeId equals auditType.Id into auditTypeJoin
								   from auditType in auditTypeJoin.DefaultIfEmpty()
								   join translation in translations on auditType?.Id equals translation.CoreId into translationJoin
								   from translation in translationJoin.Where(t => t.Language == currentLanguage).DefaultIfEmpty()
                         select new GetLTAuditCriteriaForViewDto() {
							LTAuditCriteria = new LTAuditCriteriaDto
							{
                                AuditCriteriaName = o.AuditCriteriaName,
                                LTAuditTypeId = o.LTAuditTypeId,
                                Id = o.Id
							},
							LTAuditTypeAuditTypeName = translation != null ? translation.AuditTypeName : (auditType != null ? auditType.DefaultAuditTypeName : "")
						};

            var totalCount = await filteredLTAuditCriterias.CountAsync();

            return new PagedResultDto<GetLTAuditCriteriaForViewDto>(
                totalCount,
                ltAuditCriterias.ToList()
            );
         }
		 
		 public async Task<GetLTAuditCriteriaForViewDto> GetLTAuditCriteriaForView(int id)
         {
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var ltAuditCriteria = await _ltAuditCriteriaRepository.GetAsync(id);

            var output = new GetLTAuditCriteriaForViewDto { LTAuditCriteria = ObjectMapper.Map<LTAuditCriteriaDto>(ltAuditCriteria) };

		    if (output.LTAuditCriteria.LTAuditTypeId != null)
            {
                var _lookupLTAuditType = await _lookup_ltAuditTypeRepository.FirstOrDefaultAsync((int)output.LTAuditCriteria.LTAuditTypeId);

                // Try to get translated name first, fallback to default name
                var translation = await _auditTypeTranslateRepository.FirstOrDefaultAsync(t => t.CoreId == _lookupLTAuditType.Id && t.Language == currentLanguage);
                output.LTAuditTypeAuditTypeName = translation != null ? translation.AuditTypeName : _lookupLTAuditType?.DefaultAuditTypeName;
            }

            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias_Edit)]
		 public async Task<GetLTAuditCriteriaForEditOutput> GetLTAuditCriteriaForEdit(EntityDto input)
         {
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var ltAuditCriteria = await _ltAuditCriteriaRepository.FirstOrDefaultAsync(input.Id);

		    var output = new GetLTAuditCriteriaForEditOutput {LTAuditCriteria = ObjectMapper.Map<CreateOrEditLTAuditCriteriaDto>(ltAuditCriteria)};

		    if (output.LTAuditCriteria.LTAuditTypeId != null)
            {
                var _lookupLTAuditType = await _lookup_ltAuditTypeRepository.FirstOrDefaultAsync((int)output.LTAuditCriteria.LTAuditTypeId);

                // Try to get translated name first, fallback to default name
                var translation = await _auditTypeTranslateRepository.FirstOrDefaultAsync(t => t.CoreId == _lookupLTAuditType.Id && t.Language == currentLanguage);
                output.LTAuditTypeAuditTypeName = translation != null ? translation.AuditTypeName : _lookupLTAuditType?.DefaultAuditTypeName;
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLTAuditCriteriaDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias_Create)]
		 protected virtual async Task Create(CreateOrEditLTAuditCriteriaDto input)
         {
            var ltAuditCriteria = ObjectMapper.Map<LTAuditCriteria>(input);

			
			if (AbpSession.TenantId != null)
			{
				ltAuditCriteria.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _ltAuditCriteriaRepository.InsertAsync(ltAuditCriteria);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias_Edit)]
		 protected virtual async Task Update(CreateOrEditLTAuditCriteriaDto input)
         {
            var ltAuditCriteria = await _ltAuditCriteriaRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, ltAuditCriteria);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _ltAuditCriteriaRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLTAuditCriteriasToExcel(GetAllLTAuditCriteriasForExcelInput input)
         {
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var filteredLTAuditCriterias = _ltAuditCriteriaRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.AuditCriteriaName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditCriteriaNameFilter), e => e.AuditCriteriaName == input.AuditCriteriaNameFilter)
						.WhereIf(input.MinLTAuditTypeIdFilter != null, e => e.LTAuditTypeId >= input.MinLTAuditTypeIdFilter)
						.WhereIf(input.MaxLTAuditTypeIdFilter != null, e => e.LTAuditTypeId <= input.MaxLTAuditTypeIdFilter);

			var pagedAndFilteredResults = await filteredLTAuditCriterias.ToListAsync();
			var auditTypes = await _lookup_ltAuditTypeRepository.GetAll().ToListAsync();
			var translations = await _auditTypeTranslateRepository.GetAll().ToListAsync();

			var query = (from o in pagedAndFilteredResults.AsEnumerable()
						 join auditType in auditTypes on o.LTAuditTypeId equals auditType.Id into auditTypeJoin
						 from auditType in auditTypeJoin.DefaultIfEmpty()
						 join translation in translations on auditType?.Id equals translation.CoreId into translationJoin
						 from translation in translationJoin.Where(t => t.Language == currentLanguage).DefaultIfEmpty()
                         select new GetLTAuditCriteriaForViewDto() {
							LTAuditCriteria = new LTAuditCriteriaDto
							{
                                AuditCriteriaName = o.AuditCriteriaName,
                                LTAuditTypeId = o.LTAuditTypeId,
                                Id = o.Id
							},
							LTAuditTypeAuditTypeName = translation != null ? translation.AuditTypeName : (auditType != null ? auditType.DefaultAuditTypeName : "")
						 });

            var ltAuditCriteriaListDtos = query.ToList();

            return _ltAuditCriteriasExcelExporter.ExportToFile(ltAuditCriteriaListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias)]
			public async Task<List<LTAuditCriteriaLTAuditTypeLookupTableDto>> GetAllLTAuditTypeForTableDropdown()
			{
				return await _lookup_ltAuditTypeRepository.GetAll()
					.Select(ltAuditType => new LTAuditCriteriaLTAuditTypeLookupTableDto
					{
						Id = ltAuditType.Id,
						DisplayName = ltAuditType == null || ltAuditType.DefaultAuditTypeName == null ? "" : ltAuditType.DefaultAuditTypeName.ToString()
					}).ToListAsync();
			}
							
    }
}