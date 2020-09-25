

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases)]
    public class InternalAuditScheduleAuditCriteriasesAppService : GRCAppServiceBase, IInternalAuditScheduleAuditCriteriasesAppService
    {
		 private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
		 private readonly IInternalAuditScheduleAuditCriteriasesExcelExporter _internalAuditScheduleAuditCriteriasesExcelExporter;
		 

		  public InternalAuditScheduleAuditCriteriasesAppService(IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IInternalAuditScheduleAuditCriteriasesExcelExporter internalAuditScheduleAuditCriteriasesExcelExporter ) 
		  {
			_internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
			_internalAuditScheduleAuditCriteriasesExcelExporter = internalAuditScheduleAuditCriteriasesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditScheduleAuditCriteriasForViewDto>> GetAll(GetAllInternalAuditScheduleAuditCriteriasesInput input)
         {
			
			var filteredInternalAuditScheduleAuditCriteriases = _internalAuditScheduleAuditCriteriasRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinLTAuditCriteriaIdFilter != null, e => e.LTAuditCriteriaId >= input.MinLTAuditCriteriaIdFilter)
						.WhereIf(input.MaxLTAuditCriteriaIdFilter != null, e => e.LTAuditCriteriaId <= input.MaxLTAuditCriteriaIdFilter)
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter);

			var pagedAndFilteredInternalAuditScheduleAuditCriteriases = filteredInternalAuditScheduleAuditCriteriases
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditScheduleAuditCriteriases = from o in pagedAndFilteredInternalAuditScheduleAuditCriteriases
                         select new GetInternalAuditScheduleAuditCriteriasForViewDto() {
							InternalAuditScheduleAuditCriterias = new InternalAuditScheduleAuditCriteriasDto
							{
                                LTAuditCriteriaId = o.LTAuditCriteriaId,
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditScheduleAuditCriteriases.CountAsync();

            return new PagedResultDto<GetInternalAuditScheduleAuditCriteriasForViewDto>(
                totalCount,
                await internalAuditScheduleAuditCriteriases.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditScheduleAuditCriteriasForViewDto> GetInternalAuditScheduleAuditCriteriasForView(int id)
         {
            var internalAuditScheduleAuditCriterias = await _internalAuditScheduleAuditCriteriasRepository.GetAsync(id);

            var output = new GetInternalAuditScheduleAuditCriteriasForViewDto { InternalAuditScheduleAuditCriterias = ObjectMapper.Map<InternalAuditScheduleAuditCriteriasDto>(internalAuditScheduleAuditCriterias) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Edit)]
		 public async Task<GetInternalAuditScheduleAuditCriteriasForEditOutput> GetInternalAuditScheduleAuditCriteriasForEdit(EntityDto input)
         {
            var internalAuditScheduleAuditCriterias = await _internalAuditScheduleAuditCriteriasRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditScheduleAuditCriteriasForEditOutput {InternalAuditScheduleAuditCriterias = ObjectMapper.Map<CreateOrEditInternalAuditScheduleAuditCriteriasDto>(internalAuditScheduleAuditCriterias)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditScheduleAuditCriteriasDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditScheduleAuditCriteriasDto input)
         {
            var internalAuditScheduleAuditCriterias = ObjectMapper.Map<InternalAuditScheduleAuditCriterias>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditScheduleAuditCriterias.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditScheduleAuditCriteriasRepository.InsertAsync(internalAuditScheduleAuditCriterias);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditScheduleAuditCriteriasDto input)
         {
            var internalAuditScheduleAuditCriterias = await _internalAuditScheduleAuditCriteriasRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditScheduleAuditCriterias);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleAuditCriteriases_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditScheduleAuditCriteriasRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditScheduleAuditCriteriasesToExcel(GetAllInternalAuditScheduleAuditCriteriasesForExcelInput input)
         {
			
			var filteredInternalAuditScheduleAuditCriteriases = _internalAuditScheduleAuditCriteriasRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinLTAuditCriteriaIdFilter != null, e => e.LTAuditCriteriaId >= input.MinLTAuditCriteriaIdFilter)
						.WhereIf(input.MaxLTAuditCriteriaIdFilter != null, e => e.LTAuditCriteriaId <= input.MaxLTAuditCriteriaIdFilter)
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter);

			var query = (from o in filteredInternalAuditScheduleAuditCriteriases
                         select new GetInternalAuditScheduleAuditCriteriasForViewDto() { 
							InternalAuditScheduleAuditCriterias = new InternalAuditScheduleAuditCriteriasDto
							{
                                LTAuditCriteriaId = o.LTAuditCriteriaId,
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                Id = o.Id
							}
						 });


            var internalAuditScheduleAuditCriteriasListDtos = await query.ToListAsync();

            return _internalAuditScheduleAuditCriteriasesExcelExporter.ExportToFile(internalAuditScheduleAuditCriteriasListDtos);
         }


    }
}