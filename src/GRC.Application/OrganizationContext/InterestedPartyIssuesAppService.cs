using GRC.OrganizationContext;
					using System.Collections.Generic;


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

namespace GRC.OrganizationContext
{
	[AbpAuthorize(AppPermissions.Pages_InterestedPartyIssues)]
    public class InterestedPartyIssuesAppService : GRCAppServiceBase, IInterestedPartyIssuesAppService
    {
		 private readonly IRepository<InterestedPartyIssue> _interestedPartyIssueRepository;
		 private readonly IInterestedPartyIssuesExcelExporter _interestedPartyIssuesExcelExporter;
		 private readonly IRepository<InterestedParty,int> _lookup_interestedPartyRepository;
		 

		  public InterestedPartyIssuesAppService(IRepository<InterestedPartyIssue> interestedPartyIssueRepository, IInterestedPartyIssuesExcelExporter interestedPartyIssuesExcelExporter , IRepository<InterestedParty, int> lookup_interestedPartyRepository) 
		  {
			_interestedPartyIssueRepository = interestedPartyIssueRepository;
			_interestedPartyIssuesExcelExporter = interestedPartyIssuesExcelExporter;
			_lookup_interestedPartyRepository = lookup_interestedPartyRepository;
		
		  }

		 public async Task<PagedResultDto<GetInterestedPartyIssueForViewDto>> GetAll(GetAllInterestedPartyIssuesInput input)
         {
			
			var filteredInterestedPartyIssues = _interestedPartyIssueRepository.GetAll()
						.Include( e => e.InterestedPartyFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Needs.Contains(input.Filter) || e.Risk.Contains(input.Filter) || e.Opportunity.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NeedsFilter),  e => e.Needs == input.NeedsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskFilter),  e => e.Risk == input.RiskFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OpportunityFilter),  e => e.Opportunity == input.OpportunityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InterestedPartyInterestedPartyNameFilter), e => e.InterestedPartyFk != null && e.InterestedPartyFk.InterestedPartyName == input.InterestedPartyInterestedPartyNameFilter);

			var pagedAndFilteredInterestedPartyIssues = filteredInterestedPartyIssues
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var interestedPartyIssues = from o in pagedAndFilteredInterestedPartyIssues
                         join o1 in _lookup_interestedPartyRepository.GetAll() on o.InterestedPartyId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetInterestedPartyIssueForViewDto() {
							InterestedPartyIssue = new InterestedPartyIssueDto
							{
                                Needs = o.Needs,
                                Risk = o.Risk,
                                Opportunity = o.Opportunity,
                                Id = o.Id
							},
                         	InterestedPartyInterestedPartyName = s1 == null || s1.InterestedPartyName == null ? "" : s1.InterestedPartyName.ToString()
						};

            var totalCount = await filteredInterestedPartyIssues.CountAsync();

            return new PagedResultDto<GetInterestedPartyIssueForViewDto>(
                totalCount,
                await interestedPartyIssues.ToListAsync()
            );
         }
		 
		 public async Task<GetInterestedPartyIssueForViewDto> GetInterestedPartyIssueForView(int id)
         {
            var interestedPartyIssue = await _interestedPartyIssueRepository.GetAsync(id);

            var output = new GetInterestedPartyIssueForViewDto { InterestedPartyIssue = ObjectMapper.Map<InterestedPartyIssueDto>(interestedPartyIssue) };

		    if (output.InterestedPartyIssue.InterestedPartyId != null)
            {
                var _lookupInterestedParty = await _lookup_interestedPartyRepository.FirstOrDefaultAsync((int)output.InterestedPartyIssue.InterestedPartyId);
                output.InterestedPartyInterestedPartyName = _lookupInterestedParty?.InterestedPartyName?.ToString();
            }
			
            return output;
         }
		 
		 //[AbpAuthorize(AppPermissions.Pages_InterestedPartyIssues_Edit)]
		 //public async Task<GetInterestedPartyIssueForEditOutput> GetInterestedPartyIssueForEdit(EntityDto input)
   //      {
   //         var interestedPartyIssue = await _interestedPartyIssueRepository.FirstOrDefaultAsync(input.Id);
           
		 //   var output = new GetInterestedPartyIssueForEditOutput {InterestedPartyIssue = ObjectMapper.Map<CreateOrEditInterestedPartyIssueDto>(interestedPartyIssue)};

		 //   if (output.InterestedPartyIssue.InterestedPartyId != null)
   //         {
   //             var _lookupInterestedParty = await _lookup_interestedPartyRepository.FirstOrDefaultAsync((int)output.InterestedPartyIssue.InterestedPartyId);
   //             output.InterestedPartyInterestedPartyName = _lookupInterestedParty?.InterestedPartyName?.ToString();
   //         }
			
   //         return output;
   //      }

		 public async Task CreateOrEdit(List<CreateOrEditInterestedPartyIssueDto> input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			foreach (var itm in input)
			{
				var interestedPartyIssue = ObjectMapper.Map<InterestedPartyIssue>(itm);


				if (AbpSession.TenantId != null)
				{
					interestedPartyIssue.TenantId = (int?)AbpSession.TenantId;
				}


				await _interestedPartyIssueRepository.InsertOrUpdateAsync(interestedPartyIssue);
			}
		}

		 [AbpAuthorize(AppPermissions.Pages_InterestedPartyIssues_Create)]
		 protected virtual async Task Create(CreateOrEditInterestedPartyIssueDto input)
         {
            var interestedPartyIssue = ObjectMapper.Map<InterestedPartyIssue>(input);

			
			if (AbpSession.TenantId != null)
			{
				interestedPartyIssue.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _interestedPartyIssueRepository.InsertAsync(interestedPartyIssue);
         }

		 [AbpAuthorize(AppPermissions.Pages_InterestedPartyIssues_Edit)]
		 protected virtual async Task Update(CreateOrEditInterestedPartyIssueDto input)
         {
            var interestedPartyIssue = await _interestedPartyIssueRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, interestedPartyIssue);
         }

		 [AbpAuthorize(AppPermissions.Pages_InterestedPartyIssues_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _interestedPartyIssueRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInterestedPartyIssuesToExcel(GetAllInterestedPartyIssuesForExcelInput input)
         {
			
			var filteredInterestedPartyIssues = _interestedPartyIssueRepository.GetAll()
						.Include( e => e.InterestedPartyFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Needs.Contains(input.Filter) || e.Risk.Contains(input.Filter) || e.Opportunity.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NeedsFilter),  e => e.Needs == input.NeedsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskFilter),  e => e.Risk == input.RiskFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OpportunityFilter),  e => e.Opportunity == input.OpportunityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InterestedPartyInterestedPartyNameFilter), e => e.InterestedPartyFk != null && e.InterestedPartyFk.InterestedPartyName == input.InterestedPartyInterestedPartyNameFilter);

			var query = (from o in filteredInterestedPartyIssues
                         join o1 in _lookup_interestedPartyRepository.GetAll() on o.InterestedPartyId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetInterestedPartyIssueForViewDto() { 
							InterestedPartyIssue = new InterestedPartyIssueDto
							{
                                Needs = o.Needs,
                                Risk = o.Risk,
                                Opportunity = o.Opportunity,
                                Id = o.Id
							},
                         	InterestedPartyInterestedPartyName = s1 == null || s1.InterestedPartyName == null ? "" : s1.InterestedPartyName.ToString()
						 });


            var interestedPartyIssueListDtos = await query.ToListAsync();

            return _interestedPartyIssuesExcelExporter.ExportToFile(interestedPartyIssueListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_InterestedPartyIssues)]
			public async Task<List<InterestedPartyIssueInterestedPartyLookupTableDto>> GetAllInterestedPartyForTableDropdown()
			{
				return await _lookup_interestedPartyRepository.GetAll()
					.Select(interestedParty => new InterestedPartyIssueInterestedPartyLookupTableDto
					{
						Id = interestedParty.Id,
						DisplayName = interestedParty == null || interestedParty.InterestedPartyName == null ? "" : interestedParty.InterestedPartyName.ToString()
					}).ToListAsync();
			}
							
    }
}