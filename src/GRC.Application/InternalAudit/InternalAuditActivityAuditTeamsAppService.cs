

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
	[AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditTeams)]
    public class InternalAuditActivityAuditTeamsAppService : GRCAppServiceBase, IInternalAuditActivityAuditTeamsAppService
    {
		 private readonly IRepository<InternalAuditActivityAuditTeam> _internalAuditActivityAuditTeamRepository;
		 private readonly IInternalAuditActivityAuditTeamsExcelExporter _internalAuditActivityAuditTeamsExcelExporter;
		 

		  public InternalAuditActivityAuditTeamsAppService(IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository, IInternalAuditActivityAuditTeamsExcelExporter internalAuditActivityAuditTeamsExcelExporter ) 
		  {
			_internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
			_internalAuditActivityAuditTeamsExcelExporter = internalAuditActivityAuditTeamsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditActivityAuditTeamForViewDto>> GetAll(GetAllInternalAuditActivityAuditTeamsInput input)
         {
			
			var filteredInternalAuditActivityAuditTeams = _internalAuditActivityAuditTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId >= input.MinInternalAuditActivityIdFilter)
						.WhereIf(input.MaxInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId <= input.MaxInternalAuditActivityIdFilter)
						.WhereIf(input.MinAuditTeamIdFilter != null, e => e.AuditTeamId >= input.MinAuditTeamIdFilter)
						.WhereIf(input.MaxAuditTeamIdFilter != null, e => e.AuditTeamId <= input.MaxAuditTeamIdFilter);

			var pagedAndFilteredInternalAuditActivityAuditTeams = filteredInternalAuditActivityAuditTeams
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditActivityAuditTeams = from o in pagedAndFilteredInternalAuditActivityAuditTeams
                         select new GetInternalAuditActivityAuditTeamForViewDto() {
							InternalAuditActivityAuditTeam = new InternalAuditActivityAuditTeamDto
							{
                                InternalAuditActivityId = o.InternalAuditActivityId,
                                AuditTeamId = o.AuditTeamId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditActivityAuditTeams.CountAsync();

            return new PagedResultDto<GetInternalAuditActivityAuditTeamForViewDto>(
                totalCount,
                await internalAuditActivityAuditTeams.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditActivityAuditTeamForViewDto> GetInternalAuditActivityAuditTeamForView(int id)
         {
            var internalAuditActivityAuditTeam = await _internalAuditActivityAuditTeamRepository.GetAsync(id);

            var output = new GetInternalAuditActivityAuditTeamForViewDto { InternalAuditActivityAuditTeam = ObjectMapper.Map<InternalAuditActivityAuditTeamDto>(internalAuditActivityAuditTeam) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditTeams_Edit)]
		 public async Task<GetInternalAuditActivityAuditTeamForEditOutput> GetInternalAuditActivityAuditTeamForEdit(EntityDto input)
         {
            var internalAuditActivityAuditTeam = await _internalAuditActivityAuditTeamRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditActivityAuditTeamForEditOutput {InternalAuditActivityAuditTeam = ObjectMapper.Map<CreateOrEditInternalAuditActivityAuditTeamDto>(internalAuditActivityAuditTeam)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditActivityAuditTeamDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditTeams_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditActivityAuditTeamDto input)
         {
            var internalAuditActivityAuditTeam = ObjectMapper.Map<InternalAuditActivityAuditTeam>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditActivityAuditTeam.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditActivityAuditTeamRepository.InsertAsync(internalAuditActivityAuditTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditTeams_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditActivityAuditTeamDto input)
         {
            var internalAuditActivityAuditTeam = await _internalAuditActivityAuditTeamRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditActivityAuditTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivityAuditTeams_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditActivityAuditTeamRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditActivityAuditTeamsToExcel(GetAllInternalAuditActivityAuditTeamsForExcelInput input)
         {
			
			var filteredInternalAuditActivityAuditTeams = _internalAuditActivityAuditTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId >= input.MinInternalAuditActivityIdFilter)
						.WhereIf(input.MaxInternalAuditActivityIdFilter != null, e => e.InternalAuditActivityId <= input.MaxInternalAuditActivityIdFilter)
						.WhereIf(input.MinAuditTeamIdFilter != null, e => e.AuditTeamId >= input.MinAuditTeamIdFilter)
						.WhereIf(input.MaxAuditTeamIdFilter != null, e => e.AuditTeamId <= input.MaxAuditTeamIdFilter);

			var query = (from o in filteredInternalAuditActivityAuditTeams
                         select new GetInternalAuditActivityAuditTeamForViewDto() { 
							InternalAuditActivityAuditTeam = new InternalAuditActivityAuditTeamDto
							{
                                InternalAuditActivityId = o.InternalAuditActivityId,
                                AuditTeamId = o.AuditTeamId,
                                Id = o.Id
							}
						 });


            var internalAuditActivityAuditTeamListDtos = await query.ToListAsync();

            return _internalAuditActivityAuditTeamsExcelExporter.ExportToFile(internalAuditActivityAuditTeamListDtos);
         }


    }
}