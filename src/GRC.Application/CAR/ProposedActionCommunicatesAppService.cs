using GRC.CAR;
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
using GRC.CAR.Exporting;
using GRC.CAR.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.CAR
{
	[AbpAuthorize(AppPermissions.Pages_ProposedActionCommunicates)]
    public class ProposedActionCommunicatesAppService : GRCAppServiceBase, IProposedActionCommunicatesAppService
    {
		 private readonly IRepository<ProposedActionCommunicate> _proposedActionCommunicateRepository;
		 private readonly IProposedActionCommunicatesExcelExporter _proposedActionCommunicatesExcelExporter;
		 private readonly IRepository<CorrectiveAction,int> _lookup_correctiveActionRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public ProposedActionCommunicatesAppService(IRepository<ProposedActionCommunicate> proposedActionCommunicateRepository, IProposedActionCommunicatesExcelExporter proposedActionCommunicatesExcelExporter , IRepository<CorrectiveAction, int> lookup_correctiveActionRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_proposedActionCommunicateRepository = proposedActionCommunicateRepository;
			_proposedActionCommunicatesExcelExporter = proposedActionCommunicatesExcelExporter;
			_lookup_correctiveActionRepository = lookup_correctiveActionRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetProposedActionCommunicateForViewDto>> GetAll(GetAllProposedActionCommunicatesInput input)
         {
			
			var filteredProposedActionCommunicates = _proposedActionCommunicateRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredProposedActionCommunicates = filteredProposedActionCommunicates
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var proposedActionCommunicates = from o in pagedAndFilteredProposedActionCommunicates
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProposedActionCommunicateForViewDto() {
							ProposedActionCommunicate = new ProposedActionCommunicateDto
							{
                                Id = o.Id
							},
                         	CorrectiveActionNCDescription = s1 == null || s1.NCDescription == null ? "" : s1.NCDescription.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredProposedActionCommunicates.CountAsync();

            return new PagedResultDto<GetProposedActionCommunicateForViewDto>(
                totalCount,
                await proposedActionCommunicates.ToListAsync()
            );
         }
		 
		 public async Task<GetProposedActionCommunicateForViewDto> GetProposedActionCommunicateForView(int id)
         {
            var proposedActionCommunicate = await _proposedActionCommunicateRepository.GetAsync(id);

            var output = new GetProposedActionCommunicateForViewDto { ProposedActionCommunicate = ObjectMapper.Map<ProposedActionCommunicateDto>(proposedActionCommunicate) };

		    if (output.ProposedActionCommunicate.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.ProposedActionCommunicate.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }

		    if (output.ProposedActionCommunicate.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProposedActionCommunicate.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ProposedActionCommunicates_Edit)]
		 public async Task<GetProposedActionCommunicateForEditOutput> GetProposedActionCommunicateForEdit(EntityDto input)
         {
            var proposedActionCommunicate = await _proposedActionCommunicateRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProposedActionCommunicateForEditOutput {ProposedActionCommunicate = ObjectMapper.Map<CreateOrEditProposedActionCommunicateDto>(proposedActionCommunicate)};

		    if (output.ProposedActionCommunicate.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.ProposedActionCommunicate.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }

		    if (output.ProposedActionCommunicate.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProposedActionCommunicate.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProposedActionCommunicateDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ProposedActionCommunicates_Create)]
		 protected virtual async Task Create(CreateOrEditProposedActionCommunicateDto input)
         {
            var proposedActionCommunicate = ObjectMapper.Map<ProposedActionCommunicate>(input);

			
			if (AbpSession.TenantId != null)
			{
				proposedActionCommunicate.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _proposedActionCommunicateRepository.InsertAsync(proposedActionCommunicate);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProposedActionCommunicates_Edit)]
		 protected virtual async Task Update(CreateOrEditProposedActionCommunicateDto input)
         {
            var proposedActionCommunicate = await _proposedActionCommunicateRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, proposedActionCommunicate);
         }

		 [AbpAuthorize(AppPermissions.Pages_ProposedActionCommunicates_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _proposedActionCommunicateRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetProposedActionCommunicatesToExcel(GetAllProposedActionCommunicatesForExcelInput input)
         {
			
			var filteredProposedActionCommunicates = _proposedActionCommunicateRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredProposedActionCommunicates
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProposedActionCommunicateForViewDto() { 
							ProposedActionCommunicate = new ProposedActionCommunicateDto
							{
                                Id = o.Id
							},
                         	CorrectiveActionNCDescription = s1 == null || s1.NCDescription == null ? "" : s1.NCDescription.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var proposedActionCommunicateListDtos = await query.ToListAsync();

            return _proposedActionCommunicatesExcelExporter.ExportToFile(proposedActionCommunicateListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_ProposedActionCommunicates)]
			public async Task<List<ProposedActionCommunicateCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown()
			{
				return await _lookup_correctiveActionRepository.GetAll()
					.Select(correctiveAction => new ProposedActionCommunicateCorrectiveActionLookupTableDto
					{
						Id = correctiveAction.Id,
						DisplayName = correctiveAction == null || correctiveAction.NCDescription == null ? "" : correctiveAction.NCDescription.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_ProposedActionCommunicates)]
			public async Task<List<ProposedActionCommunicateUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new ProposedActionCommunicateUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}