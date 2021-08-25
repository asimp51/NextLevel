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
	[AbpAuthorize(AppPermissions.Pages_RiskHazardResponsibilties)]
    public class RiskHazardResponsibiltiesAppService : GRCAppServiceBase, IRiskHazardResponsibiltiesAppService
    {
		 private readonly IRepository<RiskHazardResponsibilty> _riskHazardResponsibiltyRepository;
		 private readonly IRiskHazardResponsibiltiesExcelExporter _riskHazardResponsibiltiesExcelExporter;
		 private readonly IRepository<RiskHazard,int> _lookup_riskHazardRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public RiskHazardResponsibiltiesAppService(IRepository<RiskHazardResponsibilty> riskHazardResponsibiltyRepository, IRiskHazardResponsibiltiesExcelExporter riskHazardResponsibiltiesExcelExporter , IRepository<RiskHazard, int> lookup_riskHazardRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_riskHazardResponsibiltyRepository = riskHazardResponsibiltyRepository;
			_riskHazardResponsibiltiesExcelExporter = riskHazardResponsibiltiesExcelExporter;
			_lookup_riskHazardRepository = lookup_riskHazardRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetRiskHazardResponsibiltyForViewDto>> GetAll(GetAllRiskHazardResponsibiltiesInput input)
         {
			
			var filteredRiskHazardResponsibilties = _riskHazardResponsibiltyRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredRiskHazardResponsibilties = filteredRiskHazardResponsibilties
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskHazardResponsibilties = from o in pagedAndFilteredRiskHazardResponsibilties
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRiskHazardResponsibiltyForViewDto() {
							RiskHazardResponsibilty = new RiskHazardResponsibiltyDto
							{
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredRiskHazardResponsibilties.CountAsync();

            return new PagedResultDto<GetRiskHazardResponsibiltyForViewDto>(
                totalCount,
                await riskHazardResponsibilties.ToListAsync()
            );
         }
		 
		 public async Task<GetRiskHazardResponsibiltyForViewDto> GetRiskHazardResponsibiltyForView(int id)
         {
            var riskHazardResponsibilty = await _riskHazardResponsibiltyRepository.GetAsync(id);

            var output = new GetRiskHazardResponsibiltyForViewDto { RiskHazardResponsibilty = ObjectMapper.Map<RiskHazardResponsibiltyDto>(riskHazardResponsibilty) };

		    if (output.RiskHazardResponsibilty.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskHazardResponsibilty.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

		    if (output.RiskHazardResponsibilty.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RiskHazardResponsibilty.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RiskHazardResponsibilties_Edit)]
		 public async Task<GetRiskHazardResponsibiltyForEditOutput> GetRiskHazardResponsibiltyForEdit(EntityDto input)
         {
            var riskHazardResponsibilty = await _riskHazardResponsibiltyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskHazardResponsibiltyForEditOutput {RiskHazardResponsibilty = ObjectMapper.Map<CreateOrEditRiskHazardResponsibiltyDto>(riskHazardResponsibilty)};

		    if (output.RiskHazardResponsibilty.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskHazardResponsibilty.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

		    if (output.RiskHazardResponsibilty.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RiskHazardResponsibilty.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskHazardResponsibiltyDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskHazardResponsibilties_Create)]
		 protected virtual async Task Create(CreateOrEditRiskHazardResponsibiltyDto input)
         {
            var riskHazardResponsibilty = ObjectMapper.Map<RiskHazardResponsibilty>(input);

			
			if (AbpSession.TenantId != null)
			{
				riskHazardResponsibilty.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _riskHazardResponsibiltyRepository.InsertAsync(riskHazardResponsibilty);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskHazardResponsibilties_Edit)]
		 protected virtual async Task Update(CreateOrEditRiskHazardResponsibiltyDto input)
         {
            var riskHazardResponsibilty = await _riskHazardResponsibiltyRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskHazardResponsibilty);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskHazardResponsibilties_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _riskHazardResponsibiltyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRiskHazardResponsibiltiesToExcel(GetAllRiskHazardResponsibiltiesForExcelInput input)
         {
			
			var filteredRiskHazardResponsibilties = _riskHazardResponsibiltyRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredRiskHazardResponsibilties
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRiskHazardResponsibiltyForViewDto() { 
							RiskHazardResponsibilty = new RiskHazardResponsibiltyDto
							{
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var riskHazardResponsibiltyListDtos = await query.ToListAsync();

            return _riskHazardResponsibiltiesExcelExporter.ExportToFile(riskHazardResponsibiltyListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_RiskHazardResponsibilties)]
			public async Task<List<RiskHazardResponsibiltyRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown()
			{
				return await _lookup_riskHazardRepository.GetAll()
					.Select(riskHazard => new RiskHazardResponsibiltyRiskHazardLookupTableDto
					{
						Id = riskHazard.Id,
						DisplayName = riskHazard == null || riskHazard.Description == null ? "" : riskHazard.Description.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_RiskHazardResponsibilties)]
			public async Task<List<RiskHazardResponsibiltyUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new RiskHazardResponsibiltyUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}