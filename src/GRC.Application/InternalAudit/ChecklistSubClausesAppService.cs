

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
	[AbpAuthorize(AppPermissions.Pages_ChecklistSubClauses)]
    public class ChecklistSubClausesAppService : GRCAppServiceBase, IChecklistSubClausesAppService
    {
		 private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
		 private readonly IChecklistSubClausesExcelExporter _checklistSubClausesExcelExporter;
		 

		  public ChecklistSubClausesAppService(IRepository<ChecklistSubClause> checklistSubClauseRepository, IChecklistSubClausesExcelExporter checklistSubClausesExcelExporter ) 
		  {
			_checklistSubClauseRepository = checklistSubClauseRepository;
			_checklistSubClausesExcelExporter = checklistSubClausesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetChecklistSubClauseForViewDto>> GetAll(GetAllChecklistSubClausesInput input)
         {
			
			var filteredChecklistSubClauses = _checklistSubClauseRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SubClause.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SubClauseFilter),  e => e.SubClause == input.SubClauseFilter)
						.WhereIf(input.MinChecklistMasterIdFilter != null, e => e.ChecklistMasterId >= input.MinChecklistMasterIdFilter)
						.WhereIf(input.MaxChecklistMasterIdFilter != null, e => e.ChecklistMasterId <= input.MaxChecklistMasterIdFilter);

			var pagedAndFilteredChecklistSubClauses = filteredChecklistSubClauses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistSubClauses = from o in pagedAndFilteredChecklistSubClauses
                         select new GetChecklistSubClauseForViewDto() {
							ChecklistSubClause = new ChecklistSubClauseDto
							{
                                SubClause = o.SubClause,
                                ChecklistMasterId = o.ChecklistMasterId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredChecklistSubClauses.CountAsync();

            return new PagedResultDto<GetChecklistSubClauseForViewDto>(
                totalCount,
                await checklistSubClauses.ToListAsync()
            );
         }
		 
		 public async Task<GetChecklistSubClauseForViewDto> GetChecklistSubClauseForView(int id)
         {
            var checklistSubClause = await _checklistSubClauseRepository.GetAsync(id);

            var output = new GetChecklistSubClauseForViewDto { ChecklistSubClause = ObjectMapper.Map<ChecklistSubClauseDto>(checklistSubClause) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ChecklistSubClauses_Edit)]
		 public async Task<GetChecklistSubClauseForEditOutput> GetChecklistSubClauseForEdit(EntityDto input)
         {
            var checklistSubClause = await _checklistSubClauseRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetChecklistSubClauseForEditOutput {ChecklistSubClause = ObjectMapper.Map<CreateOrEditChecklistSubClauseDto>(checklistSubClause)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditChecklistSubClauseDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistSubClauses_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistSubClauseDto input)
         {
            var checklistSubClause = ObjectMapper.Map<ChecklistSubClause>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistSubClause.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistSubClauseRepository.InsertAsync(checklistSubClause);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistSubClauses_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistSubClauseDto input)
         {
            var checklistSubClause = await _checklistSubClauseRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistSubClause);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistSubClauses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _checklistSubClauseRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetChecklistSubClausesToExcel(GetAllChecklistSubClausesForExcelInput input)
         {
			
			var filteredChecklistSubClauses = _checklistSubClauseRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SubClause.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SubClauseFilter),  e => e.SubClause == input.SubClauseFilter)
						.WhereIf(input.MinChecklistMasterIdFilter != null, e => e.ChecklistMasterId >= input.MinChecklistMasterIdFilter)
						.WhereIf(input.MaxChecklistMasterIdFilter != null, e => e.ChecklistMasterId <= input.MaxChecklistMasterIdFilter);

			var query = (from o in filteredChecklistSubClauses
                         select new GetChecklistSubClauseForViewDto() { 
							ChecklistSubClause = new ChecklistSubClauseDto
							{
                                SubClause = o.SubClause,
                                ChecklistMasterId = o.ChecklistMasterId,
                                Id = o.Id
							}
						 });


            var checklistSubClauseListDtos = await query.ToListAsync();

            return _checklistSubClausesExcelExporter.ExportToFile(checklistSubClauseListDtos);
         }


    }
}