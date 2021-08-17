using GRC.RiskManagement;
					using System.Collections.Generic;
using GRC.Authorization.Users;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Exporting;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.RiskManagement
{
	[AbpAuthorize(AppPermissions.Pages_HazardResponsibilities)]
    public class HazardResponsibilitiesAppService : GRCAppServiceBase, IHazardResponsibilitiesAppService
    {
		 private readonly IRepository<HazardResponsibility> _hazardResponsibilityRepository;
		 private readonly IHazardResponsibilitiesExcelExporter _hazardResponsibilitiesExcelExporter;
		 private readonly IRepository<RiskHazard,int> _lookup_riskHazardRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public HazardResponsibilitiesAppService(IRepository<HazardResponsibility> hazardResponsibilityRepository, IHazardResponsibilitiesExcelExporter hazardResponsibilitiesExcelExporter , IRepository<RiskHazard, int> lookup_riskHazardRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_hazardResponsibilityRepository = hazardResponsibilityRepository;
			_hazardResponsibilitiesExcelExporter = hazardResponsibilitiesExcelExporter;
			_lookup_riskHazardRepository = lookup_riskHazardRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetHazardResponsibilityForViewDto>> GetAll(GetAllHazardResponsibilitiesInput input)
         {
			
			var filteredHazardResponsibilities = _hazardResponsibilityRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredHazardResponsibilities = filteredHazardResponsibilities
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var hazardResponsibilities = from o in pagedAndFilteredHazardResponsibilities
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetHazardResponsibilityForViewDto() {
							HazardResponsibility = new HazardResponsibilityDto
							{
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredHazardResponsibilities.CountAsync();

            return new PagedResultDto<GetHazardResponsibilityForViewDto>(
                totalCount,
                await hazardResponsibilities.ToListAsync()
            );
         }
		 
		 public async Task<GetHazardResponsibilityForViewDto> GetHazardResponsibilityForView(int id)
         {
            var hazardResponsibility = await _hazardResponsibilityRepository.GetAsync(id);

            var output = new GetHazardResponsibilityForViewDto { HazardResponsibility = ObjectMapper.Map<HazardResponsibilityDto>(hazardResponsibility) };

		    if (output.HazardResponsibility.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.HazardResponsibility.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

		    if (output.HazardResponsibility.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.HazardResponsibility.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_HazardResponsibilities_Edit)]
		 public async Task<GetHazardResponsibilityForEditOutput> GetHazardResponsibilityForEdit(EntityDto input)
         {
            var hazardResponsibility = await _hazardResponsibilityRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetHazardResponsibilityForEditOutput {HazardResponsibility = ObjectMapper.Map<CreateOrEditHazardResponsibilityDto>(hazardResponsibility)};

		    if (output.HazardResponsibility.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.HazardResponsibility.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

		    if (output.HazardResponsibility.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.HazardResponsibility.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditHazardResponsibilityDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_HazardResponsibilities_Create)]
		 protected virtual async Task Create(CreateOrEditHazardResponsibilityDto input)
         {
            var hazardResponsibility = ObjectMapper.Map<HazardResponsibility>(input);

			
			if (AbpSession.TenantId != null)
			{
				hazardResponsibility.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _hazardResponsibilityRepository.InsertAsync(hazardResponsibility);
         }

		 [AbpAuthorize(AppPermissions.Pages_HazardResponsibilities_Edit)]
		 protected virtual async Task Update(CreateOrEditHazardResponsibilityDto input)
         {
            var hazardResponsibility = await _hazardResponsibilityRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, hazardResponsibility);
         }

		 [AbpAuthorize(AppPermissions.Pages_HazardResponsibilities_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _hazardResponsibilityRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetHazardResponsibilitiesToExcel(GetAllHazardResponsibilitiesForExcelInput input)
         {
			
			var filteredHazardResponsibilities = _hazardResponsibilityRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredHazardResponsibilities
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetHazardResponsibilityForViewDto() { 
							HazardResponsibility = new HazardResponsibilityDto
							{
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var hazardResponsibilityListDtos = await query.ToListAsync();

            return _hazardResponsibilitiesExcelExporter.ExportToFile(hazardResponsibilityListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_HazardResponsibilities)]
			public async Task<List<HazardResponsibilityRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown()
			{
				return await _lookup_riskHazardRepository.GetAll()
					.Select(riskHazard => new HazardResponsibilityRiskHazardLookupTableDto
					{
						Id = riskHazard.Id,
						DisplayName = riskHazard == null || riskHazard.Description == null ? "" : riskHazard.Description.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_HazardResponsibilities)]
			public async Task<List<HazardResponsibilityUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new HazardResponsibilityUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}