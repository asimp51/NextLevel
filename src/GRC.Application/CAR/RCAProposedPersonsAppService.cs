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
	[AbpAuthorize(AppPermissions.Pages_RCAProposedPersons)]
    public class RCAProposedPersonsAppService : GRCAppServiceBase, IRCAProposedPersonsAppService
    {
		 private readonly IRepository<RCAProposedPerson> _rcaProposedPersonRepository;
		 private readonly IRCAProposedPersonsExcelExporter _rcaProposedPersonsExcelExporter;
		 private readonly IRepository<CorrectiveAction,int> _lookup_correctiveActionRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public RCAProposedPersonsAppService(IRepository<RCAProposedPerson> rcaProposedPersonRepository, IRCAProposedPersonsExcelExporter rcaProposedPersonsExcelExporter , IRepository<CorrectiveAction, int> lookup_correctiveActionRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_rcaProposedPersonRepository = rcaProposedPersonRepository;
			_rcaProposedPersonsExcelExporter = rcaProposedPersonsExcelExporter;
			_lookup_correctiveActionRepository = lookup_correctiveActionRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetRCAProposedPersonForViewDto>> GetAll(GetAllRCAProposedPersonsInput input)
         {
			
			var filteredRCAProposedPersons = _rcaProposedPersonRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredRCAProposedPersons = filteredRCAProposedPersons
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var rcaProposedPersons = from o in pagedAndFilteredRCAProposedPersons
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRCAProposedPersonForViewDto() {
							RCAProposedPerson = new RCAProposedPersonDto
							{
                                Id = o.Id
							},
                         	CorrectiveActionNCDescription = s1 == null || s1.NCDescription == null ? "" : s1.NCDescription.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredRCAProposedPersons.CountAsync();

            return new PagedResultDto<GetRCAProposedPersonForViewDto>(
                totalCount,
                await rcaProposedPersons.ToListAsync()
            );
         }
		 
		 public async Task<GetRCAProposedPersonForViewDto> GetRCAProposedPersonForView(int id)
         {
            var rcaProposedPerson = await _rcaProposedPersonRepository.GetAsync(id);

            var output = new GetRCAProposedPersonForViewDto { RCAProposedPerson = ObjectMapper.Map<RCAProposedPersonDto>(rcaProposedPerson) };

		    if (output.RCAProposedPerson.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.RCAProposedPerson.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }

		    if (output.RCAProposedPerson.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RCAProposedPerson.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RCAProposedPersons_Edit)]
		 public async Task<GetRCAProposedPersonForEditOutput> GetRCAProposedPersonForEdit(EntityDto input)
         {
            var rcaProposedPerson = await _rcaProposedPersonRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRCAProposedPersonForEditOutput {RCAProposedPerson = ObjectMapper.Map<CreateOrEditRCAProposedPersonDto>(rcaProposedPerson)};

		    if (output.RCAProposedPerson.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.RCAProposedPerson.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }

		    if (output.RCAProposedPerson.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RCAProposedPerson.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRCAProposedPersonDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RCAProposedPersons_Create)]
		 protected virtual async Task Create(CreateOrEditRCAProposedPersonDto input)
         {
            var rcaProposedPerson = ObjectMapper.Map<RCAProposedPerson>(input);

			
			if (AbpSession.TenantId != null)
			{
				rcaProposedPerson.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _rcaProposedPersonRepository.InsertAsync(rcaProposedPerson);
         }

		 [AbpAuthorize(AppPermissions.Pages_RCAProposedPersons_Edit)]
		 protected virtual async Task Update(CreateOrEditRCAProposedPersonDto input)
         {
            var rcaProposedPerson = await _rcaProposedPersonRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, rcaProposedPerson);
         }

		 [AbpAuthorize(AppPermissions.Pages_RCAProposedPersons_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _rcaProposedPersonRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRCAProposedPersonsToExcel(GetAllRCAProposedPersonsForExcelInput input)
         {
			
			var filteredRCAProposedPersons = _rcaProposedPersonRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredRCAProposedPersons
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRCAProposedPersonForViewDto() { 
							RCAProposedPerson = new RCAProposedPersonDto
							{
                                Id = o.Id
							},
                         	CorrectiveActionNCDescription = s1 == null || s1.NCDescription == null ? "" : s1.NCDescription.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var rcaProposedPersonListDtos = await query.ToListAsync();

            return _rcaProposedPersonsExcelExporter.ExportToFile(rcaProposedPersonListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_RCAProposedPersons)]
			public async Task<List<RCAProposedPersonCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown()
			{
				return await _lookup_correctiveActionRepository.GetAll()
					.Select(correctiveAction => new RCAProposedPersonCorrectiveActionLookupTableDto
					{
						Id = correctiveAction.Id,
						DisplayName = correctiveAction == null || correctiveAction.NCDescription == null ? "" : correctiveAction.NCDescription.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_RCAProposedPersons)]
			public async Task<List<RCAProposedPersonUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new RCAProposedPersonUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}