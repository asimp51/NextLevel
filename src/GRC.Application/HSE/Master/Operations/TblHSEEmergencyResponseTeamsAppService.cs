using GRC.HSE.Master.Operations;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Operations.Exporting;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams)]
    public class TblHSEEmergencyResponseTeamsAppService : GRCAppServiceBase, ITblHSEEmergencyResponseTeamsAppService
    {
		 private readonly IRepository<TblHSEEmergencyResponseTeam> _tblHSEEmergencyResponseTeamRepository;
		 private readonly ITblHSEEmergencyResponseTeamsExcelExporter _tblHSEEmergencyResponseTeamsExcelExporter;
		 private readonly IRepository<TblHSEEmergencyType,int> _lookup_tblHSEEmergencyTypeRepository;
		 

		  public TblHSEEmergencyResponseTeamsAppService(IRepository<TblHSEEmergencyResponseTeam> tblHSEEmergencyResponseTeamRepository, ITblHSEEmergencyResponseTeamsExcelExporter tblHSEEmergencyResponseTeamsExcelExporter , IRepository<TblHSEEmergencyType, int> lookup_tblHSEEmergencyTypeRepository) 
		  {
			_tblHSEEmergencyResponseTeamRepository = tblHSEEmergencyResponseTeamRepository;
			_tblHSEEmergencyResponseTeamsExcelExporter = tblHSEEmergencyResponseTeamsExcelExporter;
			_lookup_tblHSEEmergencyTypeRepository = lookup_tblHSEEmergencyTypeRepository;
		
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyResponseTeamForViewDto>> GetAll(GetAllTblHSEEmergencyResponseTeamsInput input)
         {
			
			var filteredTblHSEEmergencyResponseTeams = _tblHSEEmergencyResponseTeamRepository.GetAll()
						.Include( e => e.EmergencyTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.ContactNumber.Contains(input.Filter) || e.AssignedResponsibilities.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContactNumberFilter),  e => e.ContactNumber == input.ContactNumberFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssignedResponsibilitiesFilter),  e => e.AssignedResponsibilities == input.AssignedResponsibilitiesFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEEmergencyTypeEmergencyTypeNameFilter), e => e.EmergencyTypeFk != null && e.EmergencyTypeFk.EmergencyTypeName == input.TblHSEEmergencyTypeEmergencyTypeNameFilter);

			var pagedAndFilteredTblHSEEmergencyResponseTeams = filteredTblHSEEmergencyResponseTeams
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyResponseTeams = from o in pagedAndFilteredTblHSEEmergencyResponseTeams
                         join o1 in _lookup_tblHSEEmergencyTypeRepository.GetAll() on o.EmergencyTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblHSEEmergencyResponseTeamForViewDto() {
							TblHSEEmergencyResponseTeam = new TblHSEEmergencyResponseTeamDto
							{
                                Name = o.Name,
                                ContactNumber = o.ContactNumber,
                                AssignedResponsibilities = o.AssignedResponsibilities,
                                Id = o.Id
							},
                         	TblHSEEmergencyTypeEmergencyTypeName = s1 == null || s1.EmergencyTypeName == null ? "" : s1.EmergencyTypeName.ToString()
						};

            var totalCount = await filteredTblHSEEmergencyResponseTeams.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyResponseTeamForViewDto>(
                totalCount,
                await tblHSEEmergencyResponseTeams.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyResponseTeamForViewDto> GetTblHSEEmergencyResponseTeamForView(int id)
         {
            var tblHSEEmergencyResponseTeam = await _tblHSEEmergencyResponseTeamRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyResponseTeamForViewDto { TblHSEEmergencyResponseTeam = ObjectMapper.Map<TblHSEEmergencyResponseTeamDto>(tblHSEEmergencyResponseTeam) };

		    if (output.TblHSEEmergencyResponseTeam.EmergencyTypeId != null)
            {
                var _lookupTblHSEEmergencyType = await _lookup_tblHSEEmergencyTypeRepository.FirstOrDefaultAsync((int)output.TblHSEEmergencyResponseTeam.EmergencyTypeId);
                output.TblHSEEmergencyTypeEmergencyTypeName = _lookupTblHSEEmergencyType?.EmergencyTypeName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Edit)]
		 public async Task<GetTblHSEEmergencyResponseTeamForEditOutput> GetTblHSEEmergencyResponseTeamForEdit(EntityDto input)
         {
            var tblHSEEmergencyResponseTeam = await _tblHSEEmergencyResponseTeamRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyResponseTeamForEditOutput {TblHSEEmergencyResponseTeam = ObjectMapper.Map<CreateOrEditTblHSEEmergencyResponseTeamDto>(tblHSEEmergencyResponseTeam)};

		    if (output.TblHSEEmergencyResponseTeam.EmergencyTypeId != null)
            {
                var _lookupTblHSEEmergencyType = await _lookup_tblHSEEmergencyTypeRepository.FirstOrDefaultAsync((int)output.TblHSEEmergencyResponseTeam.EmergencyTypeId);
                output.TblHSEEmergencyTypeEmergencyTypeName = _lookupTblHSEEmergencyType?.EmergencyTypeName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyResponseTeamDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyResponseTeamDto input)
         {
            var tblHSEEmergencyResponseTeam = ObjectMapper.Map<TblHSEEmergencyResponseTeam>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyResponseTeam.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyResponseTeamRepository.InsertAsync(tblHSEEmergencyResponseTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyResponseTeamDto input)
         {
            var tblHSEEmergencyResponseTeam = await _tblHSEEmergencyResponseTeamRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyResponseTeam);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyResponseTeamRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyResponseTeamsToExcel(GetAllTblHSEEmergencyResponseTeamsForExcelInput input)
         {
			
			var filteredTblHSEEmergencyResponseTeams = _tblHSEEmergencyResponseTeamRepository.GetAll()
						.Include( e => e.EmergencyTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.ContactNumber.Contains(input.Filter) || e.AssignedResponsibilities.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContactNumberFilter),  e => e.ContactNumber == input.ContactNumberFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AssignedResponsibilitiesFilter),  e => e.AssignedResponsibilities == input.AssignedResponsibilitiesFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEEmergencyTypeEmergencyTypeNameFilter), e => e.EmergencyTypeFk != null && e.EmergencyTypeFk.EmergencyTypeName == input.TblHSEEmergencyTypeEmergencyTypeNameFilter);

			var query = (from o in filteredTblHSEEmergencyResponseTeams
                         join o1 in _lookup_tblHSEEmergencyTypeRepository.GetAll() on o.EmergencyTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTblHSEEmergencyResponseTeamForViewDto() { 
							TblHSEEmergencyResponseTeam = new TblHSEEmergencyResponseTeamDto
							{
                                Name = o.Name,
                                ContactNumber = o.ContactNumber,
                                AssignedResponsibilities = o.AssignedResponsibilities,
                                Id = o.Id
							},
                         	TblHSEEmergencyTypeEmergencyTypeName = s1 == null || s1.EmergencyTypeName == null ? "" : s1.EmergencyTypeName.ToString()
						 });


            var tblHSEEmergencyResponseTeamListDtos = await query.ToListAsync();

            return _tblHSEEmergencyResponseTeamsExcelExporter.ExportToFile(tblHSEEmergencyResponseTeamListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyResponseTeams)]
			public async Task<List<TblHSEEmergencyResponseTeamTblHSEEmergencyTypeLookupTableDto>> GetAllTblHSEEmergencyTypeForTableDropdown()
			{
				return await _lookup_tblHSEEmergencyTypeRepository.GetAll()
					.Select(tblHSEEmergencyType => new TblHSEEmergencyResponseTeamTblHSEEmergencyTypeLookupTableDto
					{
						Id = tblHSEEmergencyType.Id,
						DisplayName = tblHSEEmergencyType == null || tblHSEEmergencyType.EmergencyTypeName == null ? "" : tblHSEEmergencyType.EmergencyTypeName.ToString()
					}).ToListAsync();
			}
							
    }
}