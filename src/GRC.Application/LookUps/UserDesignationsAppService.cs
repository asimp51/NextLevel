using GRC.LookUps;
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
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_UserDesignations)]
    public class UserDesignationsAppService : GRCAppServiceBase, IUserDesignationsAppService
    {
		 private readonly IRepository<UserDesignation> _userDesignationRepository;
		 private readonly IUserDesignationsExcelExporter _userDesignationsExcelExporter;
		 private readonly IRepository<LTDesignation,int> _lookup_ltDesignationRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public UserDesignationsAppService(IRepository<UserDesignation> userDesignationRepository, IUserDesignationsExcelExporter userDesignationsExcelExporter , IRepository<LTDesignation, int> lookup_ltDesignationRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_userDesignationRepository = userDesignationRepository;
			_userDesignationsExcelExporter = userDesignationsExcelExporter;
			_lookup_ltDesignationRepository = lookup_ltDesignationRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetUserDesignationForViewDto>> GetAll(GetAllUserDesignationsInput input)
         {
			
			var filteredUserDesignations = _userDesignationRepository.GetAll()
						.Include( e => e.DesignationFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.DesignationFk != null && e.DesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredUserDesignations = filteredUserDesignations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var userDesignations = from o in pagedAndFilteredUserDesignations
                         join o1 in _lookup_ltDesignationRepository.GetAll() on o.DesignationId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetUserDesignationForViewDto() {
							UserDesignation = new UserDesignationDto
							{
                                Id = o.Id
							},
                         	LTDesignationDesignationTitle = s1 == null || s1.DesignationTitle == null ? "" : s1.DesignationTitle.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredUserDesignations.CountAsync();

            return new PagedResultDto<GetUserDesignationForViewDto>(
                totalCount,
                await userDesignations.ToListAsync()
            );
         }
		 
		 public async Task<GetUserDesignationForViewDto> GetUserDesignationForView(int id)
         {
            var userDesignation = await _userDesignationRepository.GetAsync(id);

            var output = new GetUserDesignationForViewDto { UserDesignation = ObjectMapper.Map<UserDesignationDto>(userDesignation) };

		    if (output.UserDesignation.DesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.UserDesignation.DesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }

		    if (output.UserDesignation.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.UserDesignation.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_UserDesignations_Edit)]
		 public async Task<GetUserDesignationForEditOutput> GetUserDesignationForEdit(EntityDto input)
         {
            var userDesignation = await _userDesignationRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetUserDesignationForEditOutput {UserDesignation = ObjectMapper.Map<CreateOrEditUserDesignationDto>(userDesignation)};

		    if (output.UserDesignation.DesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.UserDesignation.DesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }

		    if (output.UserDesignation.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.UserDesignation.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditUserDesignationDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_UserDesignations_Create)]
		 protected virtual async Task Create(CreateOrEditUserDesignationDto input)
         {
            var userDesignation = ObjectMapper.Map<UserDesignation>(input);

			
			if (AbpSession.TenantId != null)
			{
				userDesignation.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _userDesignationRepository.InsertAsync(userDesignation);
         }

		 [AbpAuthorize(AppPermissions.Pages_UserDesignations_Edit)]
		 protected virtual async Task Update(CreateOrEditUserDesignationDto input)
         {
            var userDesignation = await _userDesignationRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, userDesignation);
         }

		 [AbpAuthorize(AppPermissions.Pages_UserDesignations_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _userDesignationRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetUserDesignationsToExcel(GetAllUserDesignationsForExcelInput input)
         {
			
			var filteredUserDesignations = _userDesignationRepository.GetAll()
						.Include( e => e.DesignationFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.DesignationFk != null && e.DesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredUserDesignations
                         join o1 in _lookup_ltDesignationRepository.GetAll() on o.DesignationId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetUserDesignationForViewDto() { 
							UserDesignation = new UserDesignationDto
							{
                                Id = o.Id
							},
                         	LTDesignationDesignationTitle = s1 == null || s1.DesignationTitle == null ? "" : s1.DesignationTitle.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var userDesignationListDtos = await query.ToListAsync();

            return _userDesignationsExcelExporter.ExportToFile(userDesignationListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_UserDesignations)]
			public async Task<List<UserDesignationLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown()
			{
				return await _lookup_ltDesignationRepository.GetAll()
					.Select(ltDesignation => new UserDesignationLTDesignationLookupTableDto
					{
						Id = ltDesignation.Id,
						DisplayName = ltDesignation == null || ltDesignation.DesignationTitle == null ? "" : ltDesignation.DesignationTitle.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_UserDesignations)]
			public async Task<List<UserDesignationUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new UserDesignationUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}