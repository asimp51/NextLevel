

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
	[AbpAuthorize(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses)]
    public class ChecklistQuestionOrganizationProcessesAppService : GRCAppServiceBase, IChecklistQuestionOrganizationProcessesAppService
    {
		 private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
		 private readonly IChecklistQuestionOrganizationProcessesExcelExporter _checklistQuestionOrganizationProcessesExcelExporter;
		 

		  public ChecklistQuestionOrganizationProcessesAppService(IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IChecklistQuestionOrganizationProcessesExcelExporter checklistQuestionOrganizationProcessesExcelExporter ) 
		  {
			_checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
			_checklistQuestionOrganizationProcessesExcelExporter = checklistQuestionOrganizationProcessesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetChecklistQuestionOrganizationProcessForViewDto>> GetAll(GetAllChecklistQuestionOrganizationProcessesInput input)
         {
			
			var filteredChecklistQuestionOrganizationProcesses = _checklistQuestionOrganizationProcessRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinChecklistQuestionIdFilter != null, e => e.ChecklistQuestionId >= input.MinChecklistQuestionIdFilter)
						.WhereIf(input.MaxChecklistQuestionIdFilter != null, e => e.ChecklistQuestionId <= input.MaxChecklistQuestionIdFilter)
						.WhereIf(input.MinOrganizationProcessIdFilter != null, e => e.OrganizationProcessId >= input.MinOrganizationProcessIdFilter)
						.WhereIf(input.MaxOrganizationProcessIdFilter != null, e => e.OrganizationProcessId <= input.MaxOrganizationProcessIdFilter);

			var pagedAndFilteredChecklistQuestionOrganizationProcesses = filteredChecklistQuestionOrganizationProcesses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistQuestionOrganizationProcesses = from o in pagedAndFilteredChecklistQuestionOrganizationProcesses
                         select new GetChecklistQuestionOrganizationProcessForViewDto() {
							ChecklistQuestionOrganizationProcess = new ChecklistQuestionOrganizationProcessDto
							{
                                ChecklistQuestionId = o.ChecklistQuestionId,
                                OrganizationProcessId = o.OrganizationProcessId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredChecklistQuestionOrganizationProcesses.CountAsync();

            return new PagedResultDto<GetChecklistQuestionOrganizationProcessForViewDto>(
                totalCount,
                await checklistQuestionOrganizationProcesses.ToListAsync()
            );
         }
		 
		 public async Task<GetChecklistQuestionOrganizationProcessForViewDto> GetChecklistQuestionOrganizationProcessForView(int id)
         {
            var checklistQuestionOrganizationProcess = await _checklistQuestionOrganizationProcessRepository.GetAsync(id);

            var output = new GetChecklistQuestionOrganizationProcessForViewDto { ChecklistQuestionOrganizationProcess = ObjectMapper.Map<ChecklistQuestionOrganizationProcessDto>(checklistQuestionOrganizationProcess) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Edit)]
		 public async Task<GetChecklistQuestionOrganizationProcessForEditOutput> GetChecklistQuestionOrganizationProcessForEdit(EntityDto input)
         {
            var checklistQuestionOrganizationProcess = await _checklistQuestionOrganizationProcessRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetChecklistQuestionOrganizationProcessForEditOutput {ChecklistQuestionOrganizationProcess = ObjectMapper.Map<CreateOrEditChecklistQuestionOrganizationProcessDto>(checklistQuestionOrganizationProcess)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditChecklistQuestionOrganizationProcessDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistQuestionOrganizationProcessDto input)
         {
            var checklistQuestionOrganizationProcess = ObjectMapper.Map<ChecklistQuestionOrganizationProcess>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistQuestionOrganizationProcess.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistQuestionOrganizationProcessRepository.InsertAsync(checklistQuestionOrganizationProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistQuestionOrganizationProcessDto input)
         {
            var checklistQuestionOrganizationProcess = await _checklistQuestionOrganizationProcessRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistQuestionOrganizationProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestionOrganizationProcesses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _checklistQuestionOrganizationProcessRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetChecklistQuestionOrganizationProcessesToExcel(GetAllChecklistQuestionOrganizationProcessesForExcelInput input)
         {
			
			var filteredChecklistQuestionOrganizationProcesses = _checklistQuestionOrganizationProcessRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinChecklistQuestionIdFilter != null, e => e.ChecklistQuestionId >= input.MinChecklistQuestionIdFilter)
						.WhereIf(input.MaxChecklistQuestionIdFilter != null, e => e.ChecklistQuestionId <= input.MaxChecklistQuestionIdFilter)
						.WhereIf(input.MinOrganizationProcessIdFilter != null, e => e.OrganizationProcessId >= input.MinOrganizationProcessIdFilter)
						.WhereIf(input.MaxOrganizationProcessIdFilter != null, e => e.OrganizationProcessId <= input.MaxOrganizationProcessIdFilter);

			var query = (from o in filteredChecklistQuestionOrganizationProcesses
                         select new GetChecklistQuestionOrganizationProcessForViewDto() { 
							ChecklistQuestionOrganizationProcess = new ChecklistQuestionOrganizationProcessDto
							{
                                ChecklistQuestionId = o.ChecklistQuestionId,
                                OrganizationProcessId = o.OrganizationProcessId,
                                Id = o.Id
							}
						 });


            var checklistQuestionOrganizationProcessListDtos = await query.ToListAsync();

            return _checklistQuestionOrganizationProcessesExcelExporter.ExportToFile(checklistQuestionOrganizationProcessListDtos);
         }


    }
}