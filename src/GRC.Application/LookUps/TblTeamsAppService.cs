

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_TblTeams)]
    public class TblTeamsAppService : GRCAppServiceBase, ITblTeamsAppService
    {
		 private readonly IRepository<TblTeam> _tblTeamRepository;
		 private readonly ITblTeamsExcelExporter _tblTeamsExcelExporter;
		 

		  public TblTeamsAppService(IRepository<TblTeam> tblTeamRepository, ITblTeamsExcelExporter tblTeamsExcelExporter ) 
		  {
			_tblTeamRepository = tblTeamRepository;
			_tblTeamsExcelExporter = tblTeamsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblTeamForViewDto>> GetAll(GetAllTblTeamsInput input)
         {
			
			var filteredTblTeams = _tblTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TeamName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TeamNameFilter),  e => e.TeamName == input.TeamNameFilter);

			var pagedAndFilteredTblTeams = filteredTblTeams
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblTeams = from o in pagedAndFilteredTblTeams
                         select new GetTblTeamForViewDto() {
							TblTeam = new TblTeamDto
							{
                                TeamName = o.TeamName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblTeams.CountAsync();

            return new PagedResultDto<GetTblTeamForViewDto>(
                totalCount,
                await tblTeams.ToListAsync()
            );
         }
		 
		 public async Task<GetTblTeamForViewDto> GetTblTeamForView(int id)
         {
            var tblTeam = await _tblTeamRepository.GetAsync(id);

            var output = new GetTblTeamForViewDto { TblTeam = ObjectMapper.Map<TblTeamDto>(tblTeam) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblTeams_Edit)]
		 public async Task<GetTblTeamForEditOutput> GetTblTeamForEdit(EntityDto input)
         {
            var tblTeam = await _tblTeamRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblTeamForEditOutput {TblTeam = ObjectMapper.Map<CreateOrEditTblTeamDto>(tblTeam)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblTeamDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblTeams_Create)]
		 protected virtual async Task Create(CreateOrEditTblTeamDto input)
         {
            var tblTeam = ObjectMapper.Map<TblTeam>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblTeam.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblTeamRepository.InsertAsync(tblTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblTeams_Edit)]
		 protected virtual async Task Update(CreateOrEditTblTeamDto input)
         {
            var tblTeam = await _tblTeamRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblTeams_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblTeamRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblTeamsToExcel(GetAllTblTeamsForExcelInput input)
         {
			
			var filteredTblTeams = _tblTeamRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TeamName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TeamNameFilter),  e => e.TeamName == input.TeamNameFilter);

			var query = (from o in filteredTblTeams
                         select new GetTblTeamForViewDto() { 
							TblTeam = new TblTeamDto
							{
                                TeamName = o.TeamName,
                                Id = o.Id
							}
						 });


            var tblTeamListDtos = await query.ToListAsync();

            return _tblTeamsExcelExporter.ExportToFile(tblTeamListDtos);
         }


    }
}