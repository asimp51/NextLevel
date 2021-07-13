//using GRC.ObjectiveManagement;
//					using System.Collections.Generic;
//using GRC.Authorization.Users;
//					using System.Collections.Generic;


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
//	[AbpAuthorize(AppPermissions.Pages_KeyResults)]
//    public class KeyResultsAppService : GRCAppServiceBase, IKeyResultsAppService
//    {
//		 private readonly IRepository<KeyResult> _keyResultRepository;
//		 private readonly IKeyResultsExcelExporter _keyResultsExcelExporter;
//		 private readonly IRepository<Objective,int> _lookup_objectiveRepository;
//		 private readonly IRepository<User,long> _lookup_userRepository;
		 

//		  public KeyResultsAppService(IRepository<KeyResult> keyResultRepository, IKeyResultsExcelExporter keyResultsExcelExporter , IRepository<Objective, int> lookup_objectiveRepository, IRepository<User, long> lookup_userRepository) 
//		  {
//			_keyResultRepository = keyResultRepository;
//			_keyResultsExcelExporter = keyResultsExcelExporter;
//			_lookup_objectiveRepository = lookup_objectiveRepository;
//		_lookup_userRepository = lookup_userRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetKeyResultForViewDto>> GetAll(GetAllKeyResultsInput input)
//         {
			
//			var filteredKeyResults = _keyResultRepository.GetAll()
//						.Include( e => e.ObjectiveFk)
//						.Include( e => e.UserFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Score.Contains(input.Filter) || e.ResultTypeName.Contains(input.Filter) || e.StartValue.Contains(input.Filter) || e.TargetValue.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
//						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
//						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter),  e => e.Score == input.ScoreFilter)
//						.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
//						.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
//						.WhereIf(input.MinResultTypeFilter != null, e => e.ResultType >= input.MinResultTypeFilter)
//						.WhereIf(input.MaxResultTypeFilter != null, e => e.ResultType <= input.MaxResultTypeFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ResultTypeNameFilter),  e => e.ResultTypeName == input.ResultTypeNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.StartValueFilter),  e => e.StartValue == input.StartValueFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TargetValueFilter),  e => e.TargetValue == input.TargetValueFilter)
//						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
//						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

//			var pagedAndFilteredKeyResults = filteredKeyResults
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var keyResults = from o in pagedAndFilteredKeyResults
//                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetKeyResultForViewDto() {
//							KeyResult = new KeyResultDto
//							{
//                                Title = o.Title,
//                                Status = o.Status,
//                                Score = o.Score,
//                                DueDate = o.DueDate,
//                                ResultType = o.ResultType,
//                                ResultTypeName = o.ResultTypeName,
//                                StartValue = o.StartValue,
//                                TargetValue = o.TargetValue,
//                                Progress = o.Progress,
//                                Id = o.Id
//							},
//                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
//                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
//						};

//            var totalCount = await filteredKeyResults.CountAsync();

//            return new PagedResultDto<GetKeyResultForViewDto>(
//                totalCount,
//                await keyResults.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetKeyResultForViewDto> GetKeyResultForView(int id)
//         {
//            var keyResult = await _keyResultRepository.GetAsync(id);

//            var output = new GetKeyResultForViewDto { KeyResult = ObjectMapper.Map<KeyResultDto>(keyResult) };

//		    if (output.KeyResult.ObjectiveId != null)
//            {
//                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.KeyResult.ObjectiveId);
//                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
//            }

//		    if (output.KeyResult.UserId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.KeyResult.UserId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_KeyResults_Edit)]
//		 public async Task<GetKeyResultForEditOutput> GetKeyResultForEdit(EntityDto input)
//         {
//            var keyResult = await _keyResultRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetKeyResultForEditOutput {KeyResult = ObjectMapper.Map<CreateOrEditKeyResultDto>(keyResult)};

//		    if (output.KeyResult.ObjectiveId != null)
//            {
//                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.KeyResult.ObjectiveId);
//                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
//            }

//		    if (output.KeyResult.UserId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.KeyResult.UserId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditKeyResultDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_KeyResults_Create)]
//		 protected virtual async Task Create(CreateOrEditKeyResultDto input)
//         {
//            var keyResult = ObjectMapper.Map<KeyResult>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				keyResult.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _keyResultRepository.InsertAsync(keyResult);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_KeyResults_Edit)]
//		 protected virtual async Task Update(CreateOrEditKeyResultDto input)
//         {
//            var keyResult = await _keyResultRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, keyResult);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_KeyResults_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _keyResultRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetKeyResultsToExcel(GetAllKeyResultsForExcelInput input)
//         {
			
//			var filteredKeyResults = _keyResultRepository.GetAll()
//						.Include( e => e.ObjectiveFk)
//						.Include( e => e.UserFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Score.Contains(input.Filter) || e.ResultTypeName.Contains(input.Filter) || e.StartValue.Contains(input.Filter) || e.TargetValue.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
//						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
//						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter),  e => e.Score == input.ScoreFilter)
//						.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
//						.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
//						.WhereIf(input.MinResultTypeFilter != null, e => e.ResultType >= input.MinResultTypeFilter)
//						.WhereIf(input.MaxResultTypeFilter != null, e => e.ResultType <= input.MaxResultTypeFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ResultTypeNameFilter),  e => e.ResultTypeName == input.ResultTypeNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.StartValueFilter),  e => e.StartValue == input.StartValueFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TargetValueFilter),  e => e.TargetValue == input.TargetValueFilter)
//						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
//						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

//			var query = (from o in filteredKeyResults
//                         join o1 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetKeyResultForViewDto() { 
//							KeyResult = new KeyResultDto
//							{
//                                Title = o.Title,
//                                Status = o.Status,
//                                Score = o.Score,
//                                DueDate = o.DueDate,
//                                ResultType = o.ResultType,
//                                ResultTypeName = o.ResultTypeName,
//                                StartValue = o.StartValue,
//                                TargetValue = o.TargetValue,
//                                Progress = o.Progress,
//                                Id = o.Id
//							},
//                         	ObjectiveDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
//                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
//						 });


//            var keyResultListDtos = await query.ToListAsync();

//            return _keyResultsExcelExporter.ExportToFile(keyResultListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_KeyResults)]
//			public async Task<List<KeyResultObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown()
//			{
//				return await _lookup_objectiveRepository.GetAll()
//					.Select(objective => new KeyResultObjectiveLookupTableDto
//					{
//						Id = objective.Id,
//						DisplayName = objective == null || objective.Description == null ? "" : objective.Description.ToString()
//					}).ToListAsync();
//			}
							
//			[AbpAuthorize(AppPermissions.Pages_KeyResults)]
//			public async Task<List<KeyResultUserLookupTableDto>> GetAllUserForTableDropdown()
//			{
//				return await _lookup_userRepository.GetAll()
//					.Select(user => new KeyResultUserLookupTableDto
//					{
//						Id = user.Id,
//						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
//					}).ToListAsync();
//			}
							
//    }
//}