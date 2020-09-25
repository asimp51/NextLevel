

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
	[AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditors)]
    public class InternalAuditActivityAuditorsAppService : GRCAppServiceBase, IInternalAuditActivityAuditorsAppService
    {
		 private readonly IRepository<InternalAuditActivityAuditor> _internalAuditActivityAuditorRepository;
		 private readonly IInternalAuditActivityAuditorsExcelExporter _internalAuditActivityAuditorsExcelExporter;
		 

		  public InternalAuditActivityAuditorsAppService(IRepository<InternalAuditActivityAuditor> internalAuditActivityAuditorRepository, IInternalAuditActivityAuditorsExcelExporter internalAuditActivityAuditorsExcelExporter ) 
		  {
			_internalAuditActivityAuditorRepository = internalAuditActivityAuditorRepository;
			_internalAuditActivityAuditorsExcelExporter = internalAuditActivityAuditorsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditActivityAuditorForViewDto>> GetAll(GetAllInternalAuditActivityAuditorsInput input)
         {
			
			var filteredInternalAuditActivityAuditors = _internalAuditActivityAuditorRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId >= input.MinInternalAuditActivityIdFilter)
						.WhereIf(input.MaxInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId <= input.MaxInternalAuditActivityIdFilter)
						.WhereIf(input.MinAuditorIdFilter != null, e => e.AuditorId >= input.MinAuditorIdFilter)
						.WhereIf(input.MaxAuditorIdFilter != null, e => e.AuditorId <= input.MaxAuditorIdFilter);

			var pagedAndFilteredInternalAuditActivityAuditors = filteredInternalAuditActivityAuditors
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditActivityAuditors = from o in pagedAndFilteredInternalAuditActivityAuditors
                         select new GetInternalAuditActivityAuditorForViewDto() {
							InternalAuditActivityAuditor = new InternalAuditActivityAuditorDto
							{
                                InternalAuditActivityId = o.InternalAuditActivityId,
                                AuditorId = o.AuditorId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditActivityAuditors.CountAsync();

            return new PagedResultDto<GetInternalAuditActivityAuditorForViewDto>(
                totalCount,
                await internalAuditActivityAuditors.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditActivityAuditorForViewDto> GetInternalAuditActivityAuditorForView(int id)
         {
            var internalAuditActivityAuditor = await _internalAuditActivityAuditorRepository.GetAsync(id);

            var output = new GetInternalAuditActivityAuditorForViewDto { InternalAuditActivityAuditor = ObjectMapper.Map<InternalAuditActivityAuditorDto>(internalAuditActivityAuditor) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditors_Edit)]
		 public async Task<GetInternalAuditActivityAuditorForEditOutput> GetInternalAuditActivityAuditorForEdit(EntityDto input)
         {
            var internalAuditActivityAuditor = await _internalAuditActivityAuditorRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditActivityAuditorForEditOutput {InternalAuditActivityAuditor = ObjectMapper.Map<CreateOrEditInternalAuditActivityAuditorDto>(internalAuditActivityAuditor)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditActivityAuditorDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditors_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditActivityAuditorDto input)
         {
            var internalAuditActivityAuditor = ObjectMapper.Map<InternalAuditActivityAuditor>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditActivityAuditor.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditActivityAuditorRepository.InsertAsync(internalAuditActivityAuditor);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditors_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditActivityAuditorDto input)
         {
            var internalAuditActivityAuditor = await _internalAuditActivityAuditorRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditActivityAuditor);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditors_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditActivityAuditorRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditActivityAuditorsToExcel(GetAllInternalAuditActivityAuditorsForExcelInput input)
         {
			
			var filteredInternalAuditActivityAuditors = _internalAuditActivityAuditorRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId >= input.MinInternalAuditActivityIdFilter)
						.WhereIf(input.MaxInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId <= input.MaxInternalAuditActivityIdFilter)
						.WhereIf(input.MinAuditorIdFilter != null, e => e.AuditorId >= input.MinAuditorIdFilter)
						.WhereIf(input.MaxAuditorIdFilter != null, e => e.AuditorId <= input.MaxAuditorIdFilter);

			var query = (from o in filteredInternalAuditActivityAuditors
                         select new GetInternalAuditActivityAuditorForViewDto() { 
							InternalAuditActivityAuditor = new InternalAuditActivityAuditorDto
							{
                                InternalAuditActivityId = o.InternalAuditActivityId,
                                AuditorId = o.AuditorId,
                                Id = o.Id
							}
						 });


            var internalAuditActivityAuditorListDtos = await query.ToListAsync();

            return _internalAuditActivityAuditorsExcelExporter.ExportToFile(internalAuditActivityAuditorListDtos);
         }


    }
}