using GRC.LookUps;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Lookups.Exporting;
using GRC.Lookups.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Lookups
{
	[AbpAuthorize(AppPermissions.Pages_TblTeamMembers)]
    public class TblTeamMembersAppService : GRCAppServiceBase, ITblTeamMembersAppService
    {
		 private readonly IRepository<TblTeamMember> _tblTeamMemberRepository;
		 private readonly ITblTeamMembersExcelExporter _tblTeamMembersExcelExporter;
		 private readonly IRepository<TblTeam,int> _lookup_tblTeamRepository;
		 

		  public TblTeamMembersAppService(IRepository<TblTeamMember> tblTeamMemberRepository, ITblTeamMembersExcelExporter tblTeamMembersExcelExporter , IRepository<TblTeam, int> lookup_tblTeamRepository) 
		  {
			_tblTeamMemberRepository = tblTeamMemberRepository;
			_tblTeamMembersExcelExporter = tblTeamMembersExcelExporter;
			_lookup_tblTeamRepository = lookup_tblTeamRepository;
		
		  }

		 public async Task<PagedResultDto<GetTblTeamMemberForViewDto>> GetAll(GetAllTblTeamMembersInput input)
         {
			
			var filteredTblTeamMembers = _tblTeamMemberRepository.GetAll()
						.Include( e => e.TblTeamFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinUserIdFilter != null, e => e.UserId >= input.MinUserIdFilter)
						.WhereIf(input.MaxUserIdFilter != null, e => e.UserId <= input.MaxUserIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TblTeamFk != null && e.TblTeamFk.TeamName == input.TblTeamTeamNameFilter);

			var pagedAndFilteredTblTeamMembers = filteredTblTeamMembers
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblTeamMembers = from o in pagedAndFilteredTblTeamMembers
                         join o1 in _lookup_tblTeamRepository.GetAll() on o.TblTeamId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblTeamMemberForViewDto() {
							TblTeamMember = new TblTeamMemberDto
							{
                                UserId = o.UserId,
                                Id = o.Id
							},
                         	TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString()
						};

            var totalCount = await filteredTblTeamMembers.CountAsync();

            return new PagedResultDto<GetTblTeamMemberForViewDto>(
                totalCount,
                await tblTeamMembers.ToListAsync()
            );
         }
		 
		 public async Task<GetTblTeamMemberForViewDto> GetTblTeamMemberForView(int id)
         {
            var tblTeamMember = await _tblTeamMemberRepository.GetAsync(id);

            var output = new GetTblTeamMemberForViewDto { TblTeamMember = ObjectMapper.Map<TblTeamMemberDto>(tblTeamMember) };

		    if (output.TblTeamMember.TblTeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.TblTeamMember.TblTeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblTeamMembers_Edit)]
		 public async Task<GetTblTeamMemberForEditOutput> GetTblTeamMemberForEdit(EntityDto input)
         {
            var tblTeamMember = await _tblTeamMemberRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblTeamMemberForEditOutput {TblTeamMember = ObjectMapper.Map<CreateOrEditTblTeamMemberDto>(tblTeamMember)};

		    if (output.TblTeamMember.TblTeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.TblTeamMember.TblTeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblTeamMemberDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblTeamMembers_Create)]
		 protected virtual async Task Create(CreateOrEditTblTeamMemberDto input)
         {
            var tblTeamMember = ObjectMapper.Map<TblTeamMember>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblTeamMember.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblTeamMemberRepository.InsertAsync(tblTeamMember);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblTeamMembers_Edit)]
		 protected virtual async Task Update(CreateOrEditTblTeamMemberDto input)
         {
            var tblTeamMember = await _tblTeamMemberRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblTeamMember);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblTeamMembers_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblTeamMemberRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblTeamMembersToExcel(GetAllTblTeamMembersForExcelInput input)
         {
			
			var filteredTblTeamMembers = _tblTeamMemberRepository.GetAll()
						.Include( e => e.TblTeamFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinUserIdFilter != null, e => e.UserId >= input.MinUserIdFilter)
						.WhereIf(input.MaxUserIdFilter != null, e => e.UserId <= input.MaxUserIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TblTeamFk != null && e.TblTeamFk.TeamName == input.TblTeamTeamNameFilter);

			var query = (from o in filteredTblTeamMembers
                         join o1 in _lookup_tblTeamRepository.GetAll() on o.TblTeamId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblTeamMemberForViewDto() { 
							TblTeamMember = new TblTeamMemberDto
							{
                                UserId = o.UserId,
                                Id = o.Id
							},
                         	TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString()
						 });


            var tblTeamMemberListDtos = await query.ToListAsync();

            return _tblTeamMembersExcelExporter.ExportToFile(tblTeamMemberListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TblTeamMembers)]
			public async Task<List<TblTeamMemberTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown()
			{
				return await _lookup_tblTeamRepository.GetAll()
					.Select(tblTeam => new TblTeamMemberTblTeamLookupTableDto
					{
						Id = tblTeam.Id,
						DisplayName = tblTeam == null || tblTeam.TeamName == null ? "" : tblTeam.TeamName.ToString()
					}).ToListAsync();
			}


        public async Task<object> GetAllTeam(int? TeamId)
        {
			var filteredTblTeamMembers = _tblTeamMemberRepository.GetAll();
						
			var query = (from o in filteredTblTeamMembers
						 join o1 in _lookup_tblTeamRepository.GetAll() on o.TblTeamId equals o1.Id into j1
						 from s1 in j1.DefaultIfEmpty()

						 select new GetTblTeamMemberForViewDto()
						 {
							 TblTeamMember = new TblTeamMemberDto
							 {
								 UserId = o.UserId,
								 Id = o.Id
							 },
							 TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString()
						 });
                              
            return query;

        }


    }
}