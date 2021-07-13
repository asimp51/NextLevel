//using GRC.ObjectiveManagement;
//					using System.Collections.Generic;
//using GRC.Authorization.Users;


//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.ObjectiveManagement.Exporting;
//using GRC.ObjectiveManagement.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.ObjectiveManagement
//{
//	[AbpAuthorize(AppPermissions.Pages_ObjectiveResponsibilities)]
//    public class ObjectiveResponsibilitiesAppService : GRCAppServiceBase, IObjectiveResponsibilitiesAppService
//    {
//		 private readonly IRepository<ObjectiveResponsibility> _objectiveResponsibilityRepository;
//		 private readonly IObjectiveResponsibilitiesExcelExporter _objectiveResponsibilitiesExcelExporter;
//		 private readonly IRepository<Objective,int> _lookup_objectiveRepository;
//		 private readonly IRepository<User,long> _lookup_userRepository;
		 

//		  public ObjectiveResponsibilitiesAppService(IRepository<ObjectiveResponsibility> objectiveResponsibilityRepository, IObjectiveResponsibilitiesExcelExporter objectiveResponsibilitiesExcelExporter , IRepository<Objective, int> lookup_objectiveRepository, IRepository<User, long> lookup_userRepository) 
//		  {
//			_objectiveResponsibilityRepository = objectiveResponsibilityRepository;
//			_objectiveResponsibilitiesExcelExporter = objectiveResponsibilitiesExcelExporter;
//			_lookup_objectiveRepository = lookup_objectiveRepository;
//		_lookup_userRepository = lookup_userRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetObjectiveResponsibilityForViewDto>> GetAll(GetAllObjectiveResponsibilitiesInput input)
//         {
			
//			var filteredObjectiveResponsibilities = _objectiveResponsibilityRepository.GetAll()
//						.Include( e => e.ObjectiveFk)
//						.Include( e => e.UserFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

//			var pagedAndFilteredObjectiveResponsibilities = filteredObjectiveResponsibilities
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var objectiveResponsibilities = from o in pagedAndFilteredObjectiveResponsibilities
//                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetObjectiveResponsibilityForViewDto() {
//							ObjectiveResponsibility = new ObjectiveResponsibilityDto
//							{
//                                Id = o.Id
//							},
//                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
//                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
//						};

//            var totalCount = await filteredObjectiveResponsibilities.CountAsync();

//            return new PagedResultDto<GetObjectiveResponsibilityForViewDto>(
//                totalCount,
//                await objectiveResponsibilities.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetObjectiveResponsibilityForViewDto> GetObjectiveResponsibilityForView(int id)
//         {
//            var objectiveResponsibility = await _objectiveResponsibilityRepository.GetAsync(id);

//            var output = new GetObjectiveResponsibilityForViewDto { ObjectiveResponsibility = ObjectMapper.Map<ObjectiveResponsibilityDto>(objectiveResponsibility) };

//		    if (output.ObjectiveResponsibility.ObjectiveId != null)
//            {
//                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.ObjectiveResponsibility.ObjectiveId);
//                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
//            }

//		    if (output.ObjectiveResponsibility.UserId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ObjectiveResponsibility.UserId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveResponsibilities_Edit)]
//		 public async Task<GetObjectiveResponsibilityForEditOutput> GetObjectiveResponsibilityForEdit(EntityDto input)
//         {
//            var objectiveResponsibility = await _objectiveResponsibilityRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetObjectiveResponsibilityForEditOutput {ObjectiveResponsibility = ObjectMapper.Map<CreateOrEditObjectiveResponsibilityDto>(objectiveResponsibility)};

//		    if (output.ObjectiveResponsibility.ObjectiveId != null)
//            {
//                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.ObjectiveResponsibility.ObjectiveId);
//                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
//            }

//		    if (output.ObjectiveResponsibility.UserId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ObjectiveResponsibility.UserId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditObjectiveResponsibilityDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveResponsibilities_Create)]
//		 protected virtual async Task Create(CreateOrEditObjectiveResponsibilityDto input)
//         {
//            var objectiveResponsibility = ObjectMapper.Map<ObjectiveResponsibility>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				objectiveResponsibility.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _objectiveResponsibilityRepository.InsertAsync(objectiveResponsibility);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveResponsibilities_Edit)]
//		 protected virtual async Task Update(CreateOrEditObjectiveResponsibilityDto input)
//         {
//            var objectiveResponsibility = await _objectiveResponsibilityRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, objectiveResponsibility);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveResponsibilities_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _objectiveResponsibilityRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetObjectiveResponsibilitiesToExcel(GetAllObjectiveResponsibilitiesForExcelInput input)
//         {
			
//			var filteredObjectiveResponsibilities = _objectiveResponsibilityRepository.GetAll()
//						.Include( e => e.ObjectiveFk)
//						.Include( e => e.UserFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

//			var query = (from o in filteredObjectiveResponsibilities
//                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetObjectiveResponsibilityForViewDto() { 
//							ObjectiveResponsibility = new ObjectiveResponsibilityDto
//							{
//                                Id = o.Id
//							},
//                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
//                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
//						 });


//            var objectiveResponsibilityListDtos = await query.ToListAsync();

//            return _objectiveResponsibilitiesExcelExporter.ExportToFile(objectiveResponsibilityListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_ObjectiveResponsibilities)]
//			public async Task<List<ObjectiveResponsibilityObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown()
//			{
//				return await _lookup_objectiveRepository.GetAll()
//					.Select(objective => new ObjectiveResponsibilityObjectiveLookupTableDto
//					{
//						Id = objective.Id,
//						DisplayName = objective == null || objective.Description == null ? "" : objective.Description.ToString()
//					}).ToListAsync();
//			}
							

//		[AbpAuthorize(AppPermissions.Pages_ObjectiveResponsibilities)]
//         public async Task<PagedResultDto<ObjectiveResponsibilityUserLookupTableDto>> GetAllUserForLookupTable(GetAllForLookupTableInput input)
//         {
//             var query = _lookup_userRepository.GetAll().WhereIf(
//                    !string.IsNullOrWhiteSpace(input.Filter),
//                   e=> e.Name != null && e.Name.Contains(input.Filter)
//                );

//            var totalCount = await query.CountAsync();

//            var userList = await query
//                .PageBy(input)
//                .ToListAsync();

//			var lookupTableDtoList = new List<ObjectiveResponsibilityUserLookupTableDto>();
//			foreach(var user in userList){
//				lookupTableDtoList.Add(new ObjectiveResponsibilityUserLookupTableDto
//				{
//					Id = user.Id,
//					DisplayName = user.Name?.ToString()
//				});
//			}

//            return new PagedResultDto<ObjectiveResponsibilityUserLookupTableDto>(
//                totalCount,
//                lookupTableDtoList
//            );
//         }
//    }
//}