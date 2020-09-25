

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
	[AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleDepartmentses)]
    public class InternalAuditScheduleDepartmentsesAppService : GRCAppServiceBase, IInternalAuditScheduleDepartmentsesAppService
    {
		 private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
		 private readonly IInternalAuditScheduleDepartmentsesExcelExporter _internalAuditScheduleDepartmentsesExcelExporter;
		 

		  public InternalAuditScheduleDepartmentsesAppService(IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IInternalAuditScheduleDepartmentsesExcelExporter internalAuditScheduleDepartmentsesExcelExporter ) 
		  {
			_internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
			_internalAuditScheduleDepartmentsesExcelExporter = internalAuditScheduleDepartmentsesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditScheduleDepartmentsForViewDto>> GetAll(GetAllInternalAuditScheduleDepartmentsesInput input)
         {
			
			var filteredInternalAuditScheduleDepartmentses = _internalAuditScheduleDepartmentsRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter)
						.WhereIf(input.MinOrganizationUnitIdFilter != null, e => e.OrganizationUnitId >= input.MinOrganizationUnitIdFilter)
						.WhereIf(input.MaxOrganizationUnitIdFilter != null, e => e.OrganizationUnitId <= input.MaxOrganizationUnitIdFilter);

			var pagedAndFilteredInternalAuditScheduleDepartmentses = filteredInternalAuditScheduleDepartmentses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditScheduleDepartmentses = from o in pagedAndFilteredInternalAuditScheduleDepartmentses
                         select new GetInternalAuditScheduleDepartmentsForViewDto() {
							InternalAuditScheduleDepartments = new InternalAuditScheduleDepartmentsDto
							{
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                OrganizationUnitId = o.OrganizationUnitId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditScheduleDepartmentses.CountAsync();

            return new PagedResultDto<GetInternalAuditScheduleDepartmentsForViewDto>(
                totalCount,
                await internalAuditScheduleDepartmentses.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditScheduleDepartmentsForViewDto> GetInternalAuditScheduleDepartmentsForView(int id)
         {
            var internalAuditScheduleDepartments = await _internalAuditScheduleDepartmentsRepository.GetAsync(id);

            var output = new GetInternalAuditScheduleDepartmentsForViewDto { InternalAuditScheduleDepartments = ObjectMapper.Map<InternalAuditScheduleDepartmentsDto>(internalAuditScheduleDepartments) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Edit)]
		 public async Task<GetInternalAuditScheduleDepartmentsForEditOutput> GetInternalAuditScheduleDepartmentsForEdit(EntityDto input)
         {
            var internalAuditScheduleDepartments = await _internalAuditScheduleDepartmentsRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditScheduleDepartmentsForEditOutput {InternalAuditScheduleDepartments = ObjectMapper.Map<CreateOrEditInternalAuditScheduleDepartmentsDto>(internalAuditScheduleDepartments)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditScheduleDepartmentsDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditScheduleDepartmentsDto input)
         {
            var internalAuditScheduleDepartments = ObjectMapper.Map<InternalAuditScheduleDepartments>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditScheduleDepartments.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditScheduleDepartmentsRepository.InsertAsync(internalAuditScheduleDepartments);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditScheduleDepartmentsDto input)
         {
            var internalAuditScheduleDepartments = await _internalAuditScheduleDepartmentsRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditScheduleDepartments);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditScheduleDepartmentses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditScheduleDepartmentsRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditScheduleDepartmentsesToExcel(GetAllInternalAuditScheduleDepartmentsesForExcelInput input)
         {
			
			var filteredInternalAuditScheduleDepartmentses = _internalAuditScheduleDepartmentsRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter)
						.WhereIf(input.MinOrganizationUnitIdFilter != null, e => e.OrganizationUnitId >= input.MinOrganizationUnitIdFilter)
						.WhereIf(input.MaxOrganizationUnitIdFilter != null, e => e.OrganizationUnitId <= input.MaxOrganizationUnitIdFilter);

			var query = (from o in filteredInternalAuditScheduleDepartmentses
                         select new GetInternalAuditScheduleDepartmentsForViewDto() { 
							InternalAuditScheduleDepartments = new InternalAuditScheduleDepartmentsDto
							{
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                OrganizationUnitId = o.OrganizationUnitId,
                                Id = o.Id
							}
						 });


            var internalAuditScheduleDepartmentsListDtos = await query.ToListAsync();

            return _internalAuditScheduleDepartmentsesExcelExporter.ExportToFile(internalAuditScheduleDepartmentsListDtos);
         }


    }
}