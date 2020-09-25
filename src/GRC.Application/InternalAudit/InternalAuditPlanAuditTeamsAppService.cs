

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
	[AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditTeams)]
    public class InternalAuditPlanAuditTeamsAppService : GRCAppServiceBase, IInternalAuditPlanAuditTeamsAppService
    {
		 private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
		 private readonly IInternalAuditPlanAuditTeamsExcelExporter _internalAuditPlanAuditTeamsExcelExporter;
		 

		  public InternalAuditPlanAuditTeamsAppService(IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IInternalAuditPlanAuditTeamsExcelExporter internalAuditPlanAuditTeamsExcelExporter ) 
		  {
			_internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
			_internalAuditPlanAuditTeamsExcelExporter = internalAuditPlanAuditTeamsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditPlanAuditTeamForViewDto>> GetAll(GetAllInternalAuditPlanAuditTeamsInput input)
         {
			
			var filteredInternalAuditPlanAuditTeams = _internalAuditPlanAuditTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
						.WhereIf(input.MinAuditTeamIdFilter != null, e => e.AuditTeamId >= input.MinAuditTeamIdFilter)
						.WhereIf(input.MaxAuditTeamIdFilter != null, e => e.AuditTeamId <= input.MaxAuditTeamIdFilter);

			var pagedAndFilteredInternalAuditPlanAuditTeams = filteredInternalAuditPlanAuditTeams
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditPlanAuditTeams = from o in pagedAndFilteredInternalAuditPlanAuditTeams
                         select new GetInternalAuditPlanAuditTeamForViewDto() {
							InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeamDto
							{
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                AuditTeamId = o.AuditTeamId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditPlanAuditTeams.CountAsync();

            return new PagedResultDto<GetInternalAuditPlanAuditTeamForViewDto>(
                totalCount,
                await internalAuditPlanAuditTeams.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditPlanAuditTeamForViewDto> GetInternalAuditPlanAuditTeamForView(int id)
         {
            var internalAuditPlanAuditTeam = await _internalAuditPlanAuditTeamRepository.GetAsync(id);

            var output = new GetInternalAuditPlanAuditTeamForViewDto { InternalAuditPlanAuditTeam = ObjectMapper.Map<InternalAuditPlanAuditTeamDto>(internalAuditPlanAuditTeam) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditTeams_Edit)]
		 public async Task<GetInternalAuditPlanAuditTeamForEditOutput> GetInternalAuditPlanAuditTeamForEdit(EntityDto input)
         {
            var internalAuditPlanAuditTeam = await _internalAuditPlanAuditTeamRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditPlanAuditTeamForEditOutput {InternalAuditPlanAuditTeam = ObjectMapper.Map<CreateOrEditInternalAuditPlanAuditTeamDto>(internalAuditPlanAuditTeam)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditPlanAuditTeamDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditTeams_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditPlanAuditTeamDto input)
         {
            var internalAuditPlanAuditTeam = ObjectMapper.Map<InternalAuditPlanAuditTeam>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditPlanAuditTeam.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditPlanAuditTeamRepository.InsertAsync(internalAuditPlanAuditTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditTeams_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditPlanAuditTeamDto input)
         {
            var internalAuditPlanAuditTeam = await _internalAuditPlanAuditTeamRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditPlanAuditTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlanAuditTeams_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditPlanAuditTeamRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditPlanAuditTeamsToExcel(GetAllInternalAuditPlanAuditTeamsForExcelInput input)
         {
			
			var filteredInternalAuditPlanAuditTeams = _internalAuditPlanAuditTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
						.WhereIf(input.MinAuditTeamIdFilter != null, e => e.AuditTeamId >= input.MinAuditTeamIdFilter)
						.WhereIf(input.MaxAuditTeamIdFilter != null, e => e.AuditTeamId <= input.MaxAuditTeamIdFilter);

			var query = (from o in filteredInternalAuditPlanAuditTeams
                         select new GetInternalAuditPlanAuditTeamForViewDto() { 
							InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeamDto
							{
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                AuditTeamId = o.AuditTeamId,
                                Id = o.Id
							}
						 });


            var internalAuditPlanAuditTeamListDtos = await query.ToListAsync();

            return _internalAuditPlanAuditTeamsExcelExporter.ExportToFile(internalAuditPlanAuditTeamListDtos);
         }


    }
}