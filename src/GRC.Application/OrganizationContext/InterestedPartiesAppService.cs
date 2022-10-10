

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.OrganizationContext.Exporting;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.RiskManagement.Dtos;
using Abp.Organizations;

namespace GRC.OrganizationContext
{
	[AbpAuthorize(AppPermissions.Pages_InterestedParties)]
    public class InterestedPartiesAppService : GRCAppServiceBase, IInterestedPartiesAppService
    {
		 private readonly IRepository<InterestedParty> _interestedPartyRepository;
		 private readonly IInterestedPartiesExcelExporter _interestedPartiesExcelExporter;
		private readonly IRepository<InterestedPartyIssue> _interestedPartyIssueRepository;
		private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;

		public InterestedPartiesAppService(IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,IRepository<InterestedPartyIssue> interestedPartyIssueRepository,IRepository<InterestedParty> interestedPartyRepository, IInterestedPartiesExcelExporter interestedPartiesExcelExporter ) 
		  {
			_interestedPartyRepository = interestedPartyRepository;
			_interestedPartiesExcelExporter = interestedPartiesExcelExporter;
			_interestedPartyIssueRepository = interestedPartyIssueRepository;
			_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		  }

		 public async Task<PagedResultDto<GetInterestedPartyForViewDto>> GetAll(GetAllInterestedPartiesInput input)
         {
			
			var filteredInterestedParties = _interestedPartyRepository.GetAll()
				.Include(c=>c.OrganizationUnitFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.InterestedPartyName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.InterestedPartyNameFilter),  e => e.InterestedPartyName == input.InterestedPartyNameFilter);

			var pagedAndFilteredInterestedParties = filteredInterestedParties
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var interestedParties = from o in pagedAndFilteredInterestedParties
                         select new GetInterestedPartyForViewDto() {
							InterestedParty = new InterestedPartyDto
							{
                                InterestedPartyName = o.InterestedPartyName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInterestedParties.CountAsync();

            return new PagedResultDto<GetInterestedPartyForViewDto>(
                totalCount,
                await interestedParties.ToListAsync()
            );
         }
		 
		 public async Task<GetInterestedPartyForViewDto> GetInterestedPartyForView(int id)
         {
            var interestedParty = await _interestedPartyRepository.GetAsync(id);

            var output = new GetInterestedPartyForViewDto { InterestedParty = ObjectMapper.Map<InterestedPartyDto>(interestedParty) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InterestedParties_Edit)]
		 public async Task<GetInterestedPartyForEditOutput> GetInterestedPartyForEdit(EntityDto input)
         {
            var interestedParty = await _interestedPartyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInterestedPartyForEditOutput {InterestedParty = ObjectMapper.Map<CreateOrEditInterestedPartyDto>(interestedParty)};
			
            return output;
         }
		public async Task<List<InterestedPartyIssueDto>> GetAllInterestedPartiesIssues(int id)
		{
			return ObjectMapper.Map<List<InterestedPartyIssueDto>>(from o in _interestedPartyIssueRepository.GetAll()
																   where o.InterestedPartyId == id

															select o).ToList();
		}
		public async Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
		{
			return await _lookup_organizationUnitRepository.GetAll()
				.Select(organizationUnit => new RiskOrganizationUnitLookupTableDto
				{
					Id = organizationUnit.Id,
					DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
				}).ToListAsync();
		}
		public async Task CreateOrEdit(CreateOrEditInterestedPartyDto input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}

			int clmId;

			for (int i = 0; i < input.InterestedPartyList.Count; i++)
			{
				var InterestedPartyList = ObjectMapper.Map<InterestedParty>(input.InterestedPartyList[i]);


				if (AbpSession.TenantId != null)
				{
					InterestedPartyList.TenantId = (int?)AbpSession.TenantId;
				}


				clmId = await _interestedPartyRepository.InsertOrUpdateAndGetIdAsync(InterestedPartyList);
				for (int j = 0; j < input.InterestedPartyList[i].InterestedPartyIssueList.Count; j++)
				{


					var InterestedPartyIssueList = ObjectMapper.Map<InterestedPartyIssue>(input.InterestedPartyList[i].InterestedPartyIssueList[j]);
					InterestedPartyIssueList.InterestedPartyId = clmId;
					if (AbpSession.TenantId != null)
					{
						InterestedPartyIssueList.TenantId = (int?)AbpSession.TenantId;
					}

					await _interestedPartyIssueRepository.InsertOrUpdateAsync(InterestedPartyIssueList);

				}
			}
		}

		 [AbpAuthorize(AppPermissions.Pages_InterestedParties_Create)]
		 protected virtual async Task Create(CreateOrEditInterestedPartyDto input)
         {
            var interestedParty = ObjectMapper.Map<InterestedParty>(input);

			
			if (AbpSession.TenantId != null)
			{
				interestedParty.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _interestedPartyRepository.InsertAsync(interestedParty);
         }

		 [AbpAuthorize(AppPermissions.Pages_InterestedParties_Edit)]
		 protected virtual async Task Update(CreateOrEditInterestedPartyDto input)
         {
            var interestedParty = await _interestedPartyRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, interestedParty);
         }

		 [AbpAuthorize(AppPermissions.Pages_InterestedParties_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _interestedPartyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInterestedPartiesToExcel(GetAllInterestedPartiesForExcelInput input)
         {
			
			var filteredInterestedParties = _interestedPartyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.InterestedPartyName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.InterestedPartyNameFilter),  e => e.InterestedPartyName == input.InterestedPartyNameFilter);

			var query = (from o in filteredInterestedParties
                         select new GetInterestedPartyForViewDto() { 
							InterestedParty = new InterestedPartyDto
							{
                                InterestedPartyName = o.InterestedPartyName,
                                Id = o.Id
							}
						 });


            var interestedPartyListDtos = await query.ToListAsync();

            return _interestedPartiesExcelExporter.ExportToFile(interestedPartyListDtos);
         }


    }
}