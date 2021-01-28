

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.App.InternalAudit.Exporting;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.App.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_InternalAuditPlanChecklists)]
    public class InternalAuditPlanChecklistsAppService : GRCAppServiceBase, IInternalAuditPlanChecklistsAppService
    {
		 private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
		 private readonly IInternalAuditPlanChecklistsExcelExporter _internalAuditPlanChecklistsExcelExporter;
		 

		  public InternalAuditPlanChecklistsAppService(IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IInternalAuditPlanChecklistsExcelExporter internalAuditPlanChecklistsExcelExporter ) 
		  {
			_internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
			_internalAuditPlanChecklistsExcelExporter = internalAuditPlanChecklistsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditPlanChecklistForViewDto>> GetAll(GetAllInternalAuditPlanChecklistsInput input)
         {
			
			var filteredInternalAuditPlanChecklists = _internalAuditPlanChecklistRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChecklistId.Contains(input.Filter))
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistIdFilter),  e => e.ChecklistId == input.ChecklistIdFilter);

			var pagedAndFilteredInternalAuditPlanChecklists = filteredInternalAuditPlanChecklists
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditPlanChecklists = from o in pagedAndFilteredInternalAuditPlanChecklists
                         select new GetInternalAuditPlanChecklistForViewDto() {
							InternalAuditPlanChecklist = new InternalAuditPlanChecklistDto
							{
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                ChecklistId = o.ChecklistId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditPlanChecklists.CountAsync();

            return new PagedResultDto<GetInternalAuditPlanChecklistForViewDto>(
                totalCount,
                await internalAuditPlanChecklists.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditPlanChecklistForViewDto> GetInternalAuditPlanChecklistForView(int id)
         {
            var internalAuditPlanChecklist = await _internalAuditPlanChecklistRepository.GetAsync(id);

            var output = new GetInternalAuditPlanChecklistForViewDto { InternalAuditPlanChecklist = ObjectMapper.Map<InternalAuditPlanChecklistDto>(internalAuditPlanChecklist) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanChecklists_Edit)]
		 public async Task<GetInternalAuditPlanChecklistForEditOutput> GetInternalAuditPlanChecklistForEdit(EntityDto input)
         {
            var internalAuditPlanChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditPlanChecklistForEditOutput {InternalAuditPlanChecklist = ObjectMapper.Map<CreateOrEditInternalAuditPlanChecklistDto>(internalAuditPlanChecklist)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditPlanChecklistDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanChecklists_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditPlanChecklistDto input)
         {
            var internalAuditPlanChecklist = ObjectMapper.Map<InternalAuditPlanChecklist>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditPlanChecklist.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditPlanChecklistRepository.InsertAsync(internalAuditPlanChecklist);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanChecklists_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditPlanChecklistDto input)
         {
            var internalAuditPlanChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditPlanChecklist);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanChecklists_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditPlanChecklistRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditPlanChecklistsToExcel(GetAllInternalAuditPlanChecklistsForExcelInput input)
         {
			
			var filteredInternalAuditPlanChecklists = _internalAuditPlanChecklistRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChecklistId.Contains(input.Filter))
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistIdFilter),  e => e.ChecklistId == input.ChecklistIdFilter);

			var query = (from o in filteredInternalAuditPlanChecklists
                         select new GetInternalAuditPlanChecklistForViewDto() { 
							InternalAuditPlanChecklist = new InternalAuditPlanChecklistDto
							{
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                ChecklistId = o.ChecklistId,
                                Id = o.Id
							}
						 });


            var internalAuditPlanChecklistListDtos = await query.ToListAsync();

            return _internalAuditPlanChecklistsExcelExporter.ExportToFile(internalAuditPlanChecklistListDtos);
         }


    }
}