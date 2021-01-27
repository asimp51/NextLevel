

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
	[AbpAuthorize(AppPermissions.Pages_ChecklistMasters)]
    public class ChecklistMastersAppService : GRCAppServiceBase, IChecklistMastersAppService
    {
		 private readonly IRepository<ChecklistMaster> _checklistMasterRepository;
		 private readonly IChecklistMastersExcelExporter _checklistMastersExcelExporter;
		 

		  public ChecklistMastersAppService(IRepository<ChecklistMaster> checklistMasterRepository, IChecklistMastersExcelExporter checklistMastersExcelExporter ) 
		  {
			_checklistMasterRepository = checklistMasterRepository;
			_checklistMastersExcelExporter = checklistMastersExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetChecklistMasterForViewDto>> GetAll(GetAllChecklistMastersInput input)
         {
			
			var filteredChecklistMasters = _checklistMasterRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MainClauseTitle.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MainClauseTitleFilter),  e => e.MainClauseTitle == input.MainClauseTitleFilter)
						.WhereIf(input.MinManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId >= input.MinManagementSystemTypeIdFilter)
						.WhereIf(input.MaxManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId <= input.MaxManagementSystemTypeIdFilter)
						.WhereIf(input.MinChecklistDetailIdFilter != null, e => e.ChecklistDetailId >= input.MinChecklistDetailIdFilter)
						.WhereIf(input.MaxChecklistDetailIdFilter != null, e => e.ChecklistDetailId <= input.MaxChecklistDetailIdFilter);

			var pagedAndFilteredChecklistMasters = filteredChecklistMasters
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistMasters = from o in pagedAndFilteredChecklistMasters
                         select new GetChecklistMasterForViewDto() {
							ChecklistMaster = new ChecklistMasterDto
							{
                                MainClauseTitle = o.MainClauseTitle,
                                ManagementSystemTypeId = o.ManagementSystemTypeId,
                                ChecklistDetailId = o.ChecklistDetailId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredChecklistMasters.CountAsync();

            return new PagedResultDto<GetChecklistMasterForViewDto>(
                totalCount,
                await checklistMasters.ToListAsync()
            );
         }
		 
		 public async Task<GetChecklistMasterForViewDto> GetChecklistMasterForView(int id)
         {
            var checklistMaster = await _checklistMasterRepository.GetAsync(id);

            var output = new GetChecklistMasterForViewDto { ChecklistMaster = ObjectMapper.Map<ChecklistMasterDto>(checklistMaster) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Edit)]
		 public async Task<GetChecklistMasterForEditOutput> GetChecklistMasterForEdit(EntityDto input)
         {
            var checklistMaster = await _checklistMasterRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetChecklistMasterForEditOutput {ChecklistMaster = ObjectMapper.Map<CreateOrEditChecklistMasterDto>(checklistMaster)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditChecklistMasterDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistMasterDto input)
         {
            var checklistMaster = ObjectMapper.Map<ChecklistMaster>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistMaster.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistMasterRepository.InsertAsync(checklistMaster);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistMasterDto input)
         {
            var checklistMaster = await _checklistMasterRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistMaster);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _checklistMasterRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetChecklistMastersToExcel(GetAllChecklistMastersForExcelInput input)
         {
			
			var filteredChecklistMasters = _checklistMasterRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MainClauseTitle.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MainClauseTitleFilter),  e => e.MainClauseTitle == input.MainClauseTitleFilter)
						.WhereIf(input.MinManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId >= input.MinManagementSystemTypeIdFilter)
						.WhereIf(input.MaxManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId <= input.MaxManagementSystemTypeIdFilter)
						.WhereIf(input.MinChecklistDetailIdFilter != null, e => e.ChecklistDetailId >= input.MinChecklistDetailIdFilter)
						.WhereIf(input.MaxChecklistDetailIdFilter != null, e => e.ChecklistDetailId <= input.MaxChecklistDetailIdFilter);

			var query = (from o in filteredChecklistMasters
                         select new GetChecklistMasterForViewDto() { 
							ChecklistMaster = new ChecklistMasterDto
							{
                                MainClauseTitle = o.MainClauseTitle,
                                ManagementSystemTypeId = o.ManagementSystemTypeId,
                                ChecklistDetailId = o.ChecklistDetailId,
                                Id = o.Id
							}
						 });


            var checklistMasterListDtos = await query.ToListAsync();

            return _checklistMastersExcelExporter.ExportToFile(checklistMasterListDtos);
         }


    }
}