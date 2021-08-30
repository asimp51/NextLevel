using GRC.Authorization.Users;
					using System.Collections.Generic;
using GRC.CAR;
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
	[AbpAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates)]
    public class CorrectiveActionCommunicatesAppService : GRCAppServiceBase, ICorrectiveActionCommunicatesAppService
    {
		 private readonly IRepository<CorrectiveActionCommunicate> _correctiveActionCommunicateRepository;
		 private readonly ICorrectiveActionCommunicatesExcelExporter _correctiveActionCommunicatesExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<CorrectiveAction,int> _lookup_correctiveActionRepository;
		 

		  public CorrectiveActionCommunicatesAppService(IRepository<CorrectiveActionCommunicate> correctiveActionCommunicateRepository, ICorrectiveActionCommunicatesExcelExporter correctiveActionCommunicatesExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<CorrectiveAction, int> lookup_correctiveActionRepository) 
		  {
			_correctiveActionCommunicateRepository = correctiveActionCommunicateRepository;
			_correctiveActionCommunicatesExcelExporter = correctiveActionCommunicatesExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_correctiveActionRepository = lookup_correctiveActionRepository;
		
		  }

		 public async Task<PagedResultDto<GetCorrectiveActionCommunicateForViewDto>> GetAll(GetAllCorrectiveActionCommunicatesInput input)
         {
			
			var filteredCorrectiveActionCommunicates = _correctiveActionCommunicateRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.CorrectiveActionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter);

			var pagedAndFilteredCorrectiveActionCommunicates = filteredCorrectiveActionCommunicates
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var correctiveActionCommunicates = from o in pagedAndFilteredCorrectiveActionCommunicates
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetCorrectiveActionCommunicateForViewDto() {
							CorrectiveActionCommunicate = new CorrectiveActionCommunicateDto
							{
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	CorrectiveActionNCDescription = s2 == null || s2.NCDescription == null ? "" : s2.NCDescription.ToString()
						};

            var totalCount = await filteredCorrectiveActionCommunicates.CountAsync();

            return new PagedResultDto<GetCorrectiveActionCommunicateForViewDto>(
                totalCount,
                await correctiveActionCommunicates.ToListAsync()
            );
         }
		 
		 public async Task<GetCorrectiveActionCommunicateForViewDto> GetCorrectiveActionCommunicateForView(int id)
         {
            var correctiveActionCommunicate = await _correctiveActionCommunicateRepository.GetAsync(id);

            var output = new GetCorrectiveActionCommunicateForViewDto { CorrectiveActionCommunicate = ObjectMapper.Map<CorrectiveActionCommunicateDto>(correctiveActionCommunicate) };

		    if (output.CorrectiveActionCommunicate.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveActionCommunicate.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveActionCommunicate.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.CorrectiveActionCommunicate.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates_Edit)]
		 public async Task<GetCorrectiveActionCommunicateForEditOutput> GetCorrectiveActionCommunicateForEdit(EntityDto input)
         {
            var correctiveActionCommunicate = await _correctiveActionCommunicateRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetCorrectiveActionCommunicateForEditOutput {CorrectiveActionCommunicate = ObjectMapper.Map<CreateOrEditCorrectiveActionCommunicateDto>(correctiveActionCommunicate)};

		    if (output.CorrectiveActionCommunicate.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.CorrectiveActionCommunicate.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.CorrectiveActionCommunicate.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.CorrectiveActionCommunicate.CorrectiveActionId);
                output.CorrectiveActionNCDescription = _lookupCorrectiveAction?.NCDescription?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditCorrectiveActionCommunicateDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates_Create)]
		 protected virtual async Task Create(CreateOrEditCorrectiveActionCommunicateDto input)
         {
            var correctiveActionCommunicate = ObjectMapper.Map<CorrectiveActionCommunicate>(input);

			
			if (AbpSession.TenantId != null)
			{
				correctiveActionCommunicate.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _correctiveActionCommunicateRepository.InsertAsync(correctiveActionCommunicate);
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates_Edit)]
		 protected virtual async Task Update(CreateOrEditCorrectiveActionCommunicateDto input)
         {
            var correctiveActionCommunicate = await _correctiveActionCommunicateRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, correctiveActionCommunicate);
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _correctiveActionCommunicateRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetCorrectiveActionCommunicatesToExcel(GetAllCorrectiveActionCommunicatesForExcelInput input)
         {
			
			var filteredCorrectiveActionCommunicates = _correctiveActionCommunicateRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.CorrectiveActionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCDescriptionFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCDescription == input.CorrectiveActionNCDescriptionFilter);

			var query = (from o in filteredCorrectiveActionCommunicates
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetCorrectiveActionCommunicateForViewDto() { 
							CorrectiveActionCommunicate = new CorrectiveActionCommunicateDto
							{
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	CorrectiveActionNCDescription = s2 == null || s2.NCDescription == null ? "" : s2.NCDescription.ToString()
						 });


            var correctiveActionCommunicateListDtos = await query.ToListAsync();

            return _correctiveActionCommunicatesExcelExporter.ExportToFile(correctiveActionCommunicateListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates)]
			public async Task<List<CorrectiveActionCommunicateUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new CorrectiveActionCommunicateUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_CorrectiveActionCommunicates)]
			public async Task<List<CorrectiveActionCommunicateCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown()
			{
				return await _lookup_correctiveActionRepository.GetAll()
					.Select(correctiveAction => new CorrectiveActionCommunicateCorrectiveActionLookupTableDto
					{
						Id = correctiveAction.Id,
						DisplayName = correctiveAction == null || correctiveAction.NCDescription == null ? "" : correctiveAction.NCDescription.ToString()
					}).ToListAsync();
			}
							
    }
}