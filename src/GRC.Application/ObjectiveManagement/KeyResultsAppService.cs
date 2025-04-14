using GRC.Authorization.Users;
					using System.Collections.Generic;
using GRC.ObjectiveManagement;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.Domain.Uow;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using System.Security.AccessControl;

namespace GRC.ObjectiveManagement
{
    public class KeyResultsAppService : GRCAppServiceBase, IKeyResultsAppService
    {
		 private readonly IRepository<KeyResult> _keyResultRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<Objective,int> _lookup_objectiveRepository;
		private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly IRepository<Objective> _objectiveRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;


		public KeyResultsAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<Objective> objectiveRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<KeyResult> keyResultRepository , IRepository<User, long> lookup_userRepository, IRepository<Objective, int> lookup_objectiveRepository) 
		  {
			_keyResultRepository = keyResultRepository;
			_lookup_userRepository = lookup_userRepository;
		_lookup_objectiveRepository = lookup_objectiveRepository;
			_unitOfWorkManager = unitOfWorkManager;
			_objectiveRepository = objectiveRepository;
			_storeProcedureRepository = storeProcedureRepository;
		  }

		 public async Task<PagedResultDto<GetKeyResultForViewDto>> GetAll(GetAllKeyResultsInput input)
         {
			
			var filteredKeyResults = _keyResultRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.ObjectiveFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.ResultTypeName.Contains(input.Filter) || e.StartValue.Contains(input.Filter) || e.TargetValue.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(input.MinResultTypeFilter != null, e => e.ResultType >= input.MinResultTypeFilter)
						.WhereIf(input.MaxResultTypeFilter != null, e => e.ResultType <= input.MaxResultTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResultTypeNameFilter),  e => e.ResultTypeName == input.ResultTypeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.StartValueFilter),  e => e.StartValue == input.StartValueFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TargetValueFilter),  e => e.TargetValue == input.TargetValueFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveDescriptionFilter), e => e.ObjectiveFk != null && e.ObjectiveFk.Description == input.ObjectiveDescriptionFilter);

			var pagedAndFilteredKeyResults = filteredKeyResults
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var keyResults = from o in pagedAndFilteredKeyResults
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_objectiveRepository.GetAll() on o.ObjectiveId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetKeyResultForViewDto() {
							KeyResult = new KeyResultDto
							{
                                Title = o.Title,
                                ResultType = o.ResultType,
                                ResultTypeName = o.ResultTypeName,
                                StartValue = o.StartValue,
                                TargetValue = o.TargetValue,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	ObjectiveDescription = s2 == null || s2.Description == null ? "" : s2.Description.ToString()
						};

            var totalCount = await filteredKeyResults.CountAsync();

            return new PagedResultDto<GetKeyResultForViewDto>(
                totalCount,
                await keyResults.ToListAsync()
            );
         }
		 
		 public async Task<GetKeyResultForViewDto> GetKeyResultForView(int id)
         {
            var keyResult = await _keyResultRepository.GetAsync(id);

            var output = new GetKeyResultForViewDto { KeyResult = ObjectMapper.Map<KeyResultDto>(keyResult) };

		    if (output.KeyResult.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.KeyResult.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.KeyResult.ObjectiveId != null)
            {
                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.KeyResult.ObjectiveId);
                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
            }
			
            return output;
         }
		 
		 public async Task<GetKeyResultForEditOutput> GetKeyResultForEdit(EntityDto input)
         {
            var keyResult = await _keyResultRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetKeyResultForEditOutput {KeyResult = ObjectMapper.Map<CreateOrEditKeyResultDto>(keyResult)};

		    if (output.KeyResult.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.KeyResult.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.KeyResult.ObjectiveId != null)
            {
                var _lookupObjective = await _lookup_objectiveRepository.FirstOrDefaultAsync((int)output.KeyResult.ObjectiveId);
                output.ObjectiveDescription = _lookupObjective?.Description?.ToString();
            }
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditObjectiveDto input)
         {
			int Id=0;
            if(input.Id == null){
				Id=await Create(input);
			}
			else{
				input.IsEdit = true;
				await UpdateProgress(input);
				Id = input.Id.Value;
			}
			return Id;
         }

		 protected virtual async Task<int> Create(CreateOrEditObjectiveDto input)
         {
            var keyResult = ObjectMapper.Map<Objective>(input);

			
			if (AbpSession.TenantId != null)
			{
				keyResult.TenantId = (int?) AbpSession.TenantId;
			}
			keyResult.Type = (int?)GRC.Status.ModuleStatusNames.ObjectiveType.KeyResult;

           return await _objectiveRepository.InsertAndGetIdAsync(keyResult);
         }

        protected virtual async Task Update(CreateOrEditObjectiveDto input)
        {
            var keyResult = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, keyResult);
        }

        public async Task<IEnumerable<Employee>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = true,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
       

            }
            return result;
  

        }
        //public async Task<object> Update(CreateOrEditKeyResultDto input)
        //{
        //	var keyResult = await _keyResultRepository.FirstOrDefaultAsync((int)input.Id);
        //	//if(input.ModuleId==1)
        //	//         {
        //	ObjectMapper.Map(input, keyResult);
        //	return keyResult;
        //	//}
        //	//         else
        //	//         {

        //	//	}


        //}
        public async Task<object> UpdateProgress(CreateOrEditObjectiveDto input)
		{
			var keyResult = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
			if(input.IsEdit)
			{
                using (var unitOfWork = _unitOfWorkManager.Begin())
                {
					if(input.Progress!= keyResult.Progress)
                    input.Progress = ((input.Progress - Convert.ToInt32(input.StartValue)) * 100) / (Convert.ToInt32(input.TargetValue) - Convert.ToInt32(input.StartValue));
                    ObjectMapper.Map(input, keyResult);
                    await _unitOfWorkManager.Current.SaveChangesAsync();

                    unitOfWork.Complete();
                }
            }
			else if (input.Progress != 0)
			{

				using (var unitOfWork = _unitOfWorkManager.Begin())
				{
					var result = ((input.Progress - Convert.ToInt32(keyResult.StartValue)) * 100) / (Convert.ToInt32(keyResult.TargetValue) - Convert.ToInt32(keyResult.StartValue));
					keyResult.Progress = result;                
                    await _objectiveRepository.InsertOrUpdateAsync(keyResult);
					await _unitOfWorkManager.Current.SaveChangesAsync();

					unitOfWork.Complete();
                }
               
            }
            //         else
            //{
            //             using (var unitOfWork = _unitOfWorkManager.Begin())
            //             {
            //                 keyResult.Progress = 0;
            //                 await _objectiveRepository.InsertOrUpdateAsync(keyResult);
            //                 await _unitOfWorkManager.Current.SaveChangesAsync();

            //                 unitOfWork.Complete();
            //             }
            //         }
            var objective = await _objectiveRepository.FirstOrDefaultAsync((int)keyResult.ParentId);
			double totalProgress = 0;
            using (var unitOfWork = _unitOfWorkManager.Begin())
			{
				var totalRecord = (from a in _objectiveRepository.GetAll()
								   where a.ParentId == keyResult.ParentId
								   select a.Progress).ToList();
				 totalProgress = Math.Round(totalRecord.Average().Value);
				objective.Progress = (int)totalProgress;
				await _objectiveRepository.UpdateAsync(objective);
                await _unitOfWorkManager.Current.SaveChangesAsync();
                unitOfWork.Complete();
            }
		
			if (objective.ParentId != null)
			{
                using (var unitOfWork = _unitOfWorkManager.Begin())
                {
                    var totalRecord1 = (from a in _objectiveRepository.GetAll()
                                   where a.ParentId == objective.ParentId
                                   select a.Progress).ToList();
                var totalProgress1 = Math.Round(totalRecord1.Average().Value);
                var Strategicobjective = await _objectiveRepository.FirstOrDefaultAsync((int)objective.ParentId);
                Strategicobjective.Progress = (int)totalProgress1;
                await _objectiveRepository.UpdateAsync(Strategicobjective);
                    await _unitOfWorkManager.Current.SaveChangesAsync();
                    unitOfWork.Complete();
                }
            }

            return totalProgress;


		}
         public async Task<object> Delete(EntityDto input)
         {
			var keyResult = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
			var Id = keyResult.ParentId;
			using (var unitOfWork = _unitOfWorkManager.Begin())
			{
				await _objectiveRepository.DeleteAsync(input.Id);
				await _unitOfWorkManager.Current.SaveChangesAsync();

				unitOfWork.Complete();
			}

            double totalProgress = 0;
            double totalProgress1 = 0;
            int lvl3 = 0;
            var Objective = await _objectiveRepository.FirstOrDefaultAsync((int)keyResult.ParentId);

            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
                var totalRecord = (from a in _objectiveRepository.GetAll()
                                   where a.ParentId == keyResult.ParentId
                                   select a.Progress).ToList();
                totalProgress = Math.Round(totalRecord.Average().Value);
                Objective.Progress = (int)totalProgress;
                await _objectiveRepository.UpdateAsync(Objective);
                await _unitOfWorkManager.Current.SaveChangesAsync();
                unitOfWork.Complete();
            }

            if (Objective.ParentId != null)
            {
                using (var unitOfWork = _unitOfWorkManager.Begin())
                {
                    var totalRecord1 = (from a in _objectiveRepository.GetAll()
                                        where a.ParentId == Objective.ParentId
                                        select a.Progress).ToList();
                     totalProgress1 = Math.Round(totalRecord1.Average().Value);
                    var Strategicobjective = await _objectiveRepository.FirstOrDefaultAsync((int)Objective.ParentId);
                    lvl3 = (int)Objective.ParentId;
                    Strategicobjective.Progress = (int)totalProgress1;
                    await _objectiveRepository.UpdateAsync(Strategicobjective);
                    await _unitOfWorkManager.Current.SaveChangesAsync();
                    unitOfWork.Complete();
                }
            }

         //   var totalRecord = (from a in _objectiveRepository.GetAll()
							  //where a.ParentId == keyResult.ParentId
         //                      select a.Progress).ToList();
           
            
                //var totalProgress = Math.Round(totalRecord.Average().Value);
                //var Objective = await _objectiveRepository.FirstOrDefaultAsync((int)keyResult.ParentId);
                //Objective.Progress = (int)totalProgress;
                //await _objectiveRepository.UpdateAsync(Objective);
                return new { totalProgress, totalProgress1, lvl3 };
           

              
		} 
			public async Task<List<KeyResultUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new KeyResultUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
					}).ToListAsync();
			}
							
			public async Task<List<KeyResultObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown()
			{
				return await _lookup_objectiveRepository.GetAll()
					.Select(objective => new KeyResultObjectiveLookupTableDto
					{
						Id = objective.Id,
						DisplayName = objective == null || objective.Description == null ? "" : objective.Description.ToString()
					}).ToListAsync();
			}
							
    }
}