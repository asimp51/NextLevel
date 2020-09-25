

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
	[AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditors)]
    public class InternalAuditPlanAuditorsAppService : GRCAppServiceBase, IInternalAuditPlanAuditorsAppService
    {
		 private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
		 private readonly IInternalAuditPlanAuditorsExcelExporter _internalAuditPlanAuditorsExcelExporter;
		 

		  public InternalAuditPlanAuditorsAppService(IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IInternalAuditPlanAuditorsExcelExporter internalAuditPlanAuditorsExcelExporter ) 
		  {
			_internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
			_internalAuditPlanAuditorsExcelExporter = internalAuditPlanAuditorsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditPlanAuditorForViewDto>> GetAll(GetAllInternalAuditPlanAuditorsInput input)
         {
			
			var filteredInternalAuditPlanAuditors = _internalAuditPlanAuditorRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
						.WhereIf(input.MinAuditorIdFilter != null, e => e.AuditorId >= input.MinAuditorIdFilter)
						.WhereIf(input.MaxAuditorIdFilter != null, e => e.AuditorId <= input.MaxAuditorIdFilter);

			var pagedAndFilteredInternalAuditPlanAuditors = filteredInternalAuditPlanAuditors
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditPlanAuditors = from o in pagedAndFilteredInternalAuditPlanAuditors
                         select new GetInternalAuditPlanAuditorForViewDto() {
							InternalAuditPlanAuditor = new InternalAuditPlanAuditorDto
							{
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                AuditorId = o.AuditorId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditPlanAuditors.CountAsync();

            return new PagedResultDto<GetInternalAuditPlanAuditorForViewDto>(
                totalCount,
                await internalAuditPlanAuditors.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditPlanAuditorForViewDto> GetInternalAuditPlanAuditorForView(int id)
         {
            var internalAuditPlanAuditor = await _internalAuditPlanAuditorRepository.GetAsync(id);

            var output = new GetInternalAuditPlanAuditorForViewDto { InternalAuditPlanAuditor = ObjectMapper.Map<InternalAuditPlanAuditorDto>(internalAuditPlanAuditor) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditors_Edit)]
		 public async Task<GetInternalAuditPlanAuditorForEditOutput> GetInternalAuditPlanAuditorForEdit(EntityDto input)
         {
            var internalAuditPlanAuditor = await _internalAuditPlanAuditorRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditPlanAuditorForEditOutput {InternalAuditPlanAuditor = ObjectMapper.Map<CreateOrEditInternalAuditPlanAuditorDto>(internalAuditPlanAuditor)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditPlanAuditorDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditors_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditPlanAuditorDto input)
         {
            var internalAuditPlanAuditor = ObjectMapper.Map<InternalAuditPlanAuditor>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditPlanAuditor.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditPlanAuditorRepository.InsertAsync(internalAuditPlanAuditor);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditors_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditPlanAuditorDto input)
         {
            var internalAuditPlanAuditor = await _internalAuditPlanAuditorRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditPlanAuditor);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditors_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditPlanAuditorRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditPlanAuditorsToExcel(GetAllInternalAuditPlanAuditorsForExcelInput input)
         {
			
			var filteredInternalAuditPlanAuditors = _internalAuditPlanAuditorRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
						.WhereIf(input.MinAuditorIdFilter != null, e => e.AuditorId >= input.MinAuditorIdFilter)
						.WhereIf(input.MaxAuditorIdFilter != null, e => e.AuditorId <= input.MaxAuditorIdFilter);

			var query = (from o in filteredInternalAuditPlanAuditors
                         select new GetInternalAuditPlanAuditorForViewDto() { 
							InternalAuditPlanAuditor = new InternalAuditPlanAuditorDto
							{
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                AuditorId = o.AuditorId,
                                Id = o.Id
							}
						 });


            var internalAuditPlanAuditorListDtos = await query.ToListAsync();

            return _internalAuditPlanAuditorsExcelExporter.ExportToFile(internalAuditPlanAuditorListDtos);
         }


    }
}