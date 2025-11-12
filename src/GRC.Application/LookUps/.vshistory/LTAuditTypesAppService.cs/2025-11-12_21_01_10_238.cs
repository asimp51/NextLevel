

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
            var query = _ltAuditTypeRepository.GetAll()
               .Include(x => x.Translations);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(input.Sorting)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<LTAuditTypeListDto>(
                totalCount,
                ObjectMapper.Map<List<LTAuditTypeListDto>>(items)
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

        public async Task Delete(EntityDto<int> input)
        {
            await _ltAuditTypeRepository.DeleteAsync(input.Id);
        }


    }
}