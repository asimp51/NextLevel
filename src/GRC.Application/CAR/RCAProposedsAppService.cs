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
	[AbpAuthorize(AppPermissions.Pages_RCAProposeds)]
    public class RCAProposedsAppService : GRCAppServiceBase, IRCAProposedsAppService
    {
		 private readonly IRepository<RCAProposed> _rcaProposedRepository;
		 private readonly IRCAProposedsExcelExporter _rcaProposedsExcelExporter;
		 private readonly IRepository<CorrectiveAction,int> _lookup_correctiveActionRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public RCAProposedsAppService(IRepository<RCAProposed> rcaProposedRepository, IRCAProposedsExcelExporter rcaProposedsExcelExporter , IRepository<CorrectiveAction, int> lookup_correctiveActionRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_rcaProposedRepository = rcaProposedRepository;
			_rcaProposedsExcelExporter = rcaProposedsExcelExporter;
			_lookup_correctiveActionRepository = lookup_correctiveActionRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetRCAProposedForViewDto>> GetAll(GetAllRCAProposedsInput input)
         {
			
			var filteredRCAProposeds = _rcaProposedRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredRCAProposeds = filteredRCAProposeds
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var rcaProposeds = from o in pagedAndFilteredRCAProposeds
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRCAProposedForViewDto() {
							RCAProposed = new RCAProposedDto
							{
                                Id = o.Id
							},
                         	CorrectiveActionNCDescription = s1 == null || s1.NCDescription == null ? "" : s1.NCDescription.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredRCAProposeds.CountAsync();

            return new PagedResultDto<GetRCAProposedForViewDto>(
                totalCount,
                await rcaProposeds.ToListAsync()
            );
         }
		 
		 public async Task<GetRCAProposedForViewDto> GetRCAProposedForView(int id)
         {
            var rcaProposed = await _rcaProposedRepository.GetAsync(id);

            var output = new GetRCAProposedForViewDto { RCAProposed = ObjectMapper.Map<RCAProposedDto>(rcaProposed) };

		    if (output.RCAProposed.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.RCAProposed.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }

		    if (output.RCAProposed.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RCAProposed.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RCAProposeds_Edit)]
		 public async Task<GetRCAProposedForEditOutput> GetRCAProposedForEdit(EntityDto input)
         {
            var rcaProposed = await _rcaProposedRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRCAProposedForEditOutput {RCAProposed = ObjectMapper.Map<CreateOrEditRCAProposedDto>(rcaProposed)};

		    if (output.RCAProposed.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.RCAProposed.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }

		    if (output.RCAProposed.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RCAProposed.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRCAProposedDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RCAProposeds_Create)]
		 protected virtual async Task Create(CreateOrEditRCAProposedDto input)
         {
            var rcaProposed = ObjectMapper.Map<RCAProposed>(input);

			
			if (AbpSession.TenantId != null)
			{
				rcaProposed.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _rcaProposedRepository.InsertAsync(rcaProposed);
         }

		 [AbpAuthorize(AppPermissions.Pages_RCAProposeds_Edit)]
		 protected virtual async Task Update(CreateOrEditRCAProposedDto input)
         {
            var rcaProposed = await _rcaProposedRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, rcaProposed);
         }

		 [AbpAuthorize(AppPermissions.Pages_RCAProposeds_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _rcaProposedRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRCAProposedsToExcel(GetAllRCAProposedsForExcelInput input)
         {
			
			var filteredRCAProposeds = _rcaProposedRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredRCAProposeds
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRCAProposedForViewDto() { 
							RCAProposed = new RCAProposedDto
							{
                                Id = o.Id
							},
                         	CorrectiveActionNCDescription = s1 == null || s1.NCDescription == null ? "" : s1.NCDescription.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var rcaProposedListDtos = await query.ToListAsync();

            return _rcaProposedsExcelExporter.ExportToFile(rcaProposedListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_RCAProposeds)]
			public async Task<List<RCAProposedCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown()
			{
				return await _lookup_correctiveActionRepository.GetAll()
					.Select(correctiveAction => new RCAProposedCorrectiveActionLookupTableDto
					{
						Id = correctiveAction.Id,
						DisplayName = correctiveAction == null || correctiveAction.NCDescription == null ? "" : correctiveAction.NCDescription.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_RCAProposeds)]
			public async Task<List<RCAProposedUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new RCAProposedUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}