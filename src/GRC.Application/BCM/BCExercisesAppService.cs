using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.BCM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using static GRC.MRM.TodolistsAppService;
using Microsoft.Data.SqlClient;
using GRC.Common;
using GRC.StoreProcedure;
using GRC.MRM.Dtos;

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BCExercises)]
    public class BCExercisesAppService : GRCAppServiceBase, IBCExercisesAppService
    {
        private readonly IRepository<BCExercise> _bcExerciseRepository;
        private readonly IRepository<ExerciseType, int> _lookup_exerciseTypeRepository;
        private readonly IRepository<DifficultyType, int> _lookup_difficultyTypeRepository;
        private readonly IRepository<BCPlan> _lookup_bcPlanRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public BCExercisesAppService(IRepository<BCExercise> bcExerciseRepository, IRepository<ExerciseType, int> lookup_exerciseTypeRepository, IRepository<DifficultyType, int> lookup_difficultyTypeRepository, IRepository<BCPlan> lookup_bcPlanRepository, IStoreProcedureRepository storeProcedureRepository)
        {
            _bcExerciseRepository = bcExerciseRepository;
            _lookup_exerciseTypeRepository = lookup_exerciseTypeRepository;
            _lookup_difficultyTypeRepository = lookup_difficultyTypeRepository;
            _lookup_bcPlanRepository = lookup_bcPlanRepository;
            _storeProcedureRepository = storeProcedureRepository;

        }

        public async Task<PagedResultDto<GetBCExerciseForViewDto>> GetAll(GetAllBCExercisesInput input)
        {

            var filteredBCExercises = _bcExerciseRepository.GetAll()
                        .Include(e => e.ExerciseTypeFk)
                        .Include(e => e.DifficultyTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Objectives.Contains(input.Filter) || e.Scope.Contains(input.Filter) || e.Scenario.Contains(input.Filter) || e.Criteria.Contains(input.Filter) || e.Participants.Contains(input.Filter) || e.Resources.Contains(input.Filter) || e.Notes.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.MinScheduledDateFilter != null, e => e.ScheduledDate >= input.MinScheduledDateFilter)
                        .WhereIf(input.MaxScheduledDateFilter != null, e => e.ScheduledDate <= input.MaxScheduledDateFilter)
                        .WhereIf(input.MinDurationFilter != null, e => e.Duration >= input.MinDurationFilter)
                        .WhereIf(input.MaxDurationFilter != null, e => e.Duration <= input.MaxDurationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObjectivesFilter), e => e.Objectives == input.ObjectivesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ScopeFilter), e => e.Scope == input.ScopeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ScenarioFilter), e => e.Scenario == input.ScenarioFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CriteriaFilter), e => e.Criteria == input.CriteriaFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ParticipantsFilter), e => e.Participants == input.ParticipantsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ResourcesFilter), e => e.Resources == input.ResourcesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ExerciseTypeTitleFilter), e => e.ExerciseTypeFk != null && e.ExerciseTypeFk.Title == input.ExerciseTypeTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DifficultyTypeTitleFilter), e => e.DifficultyTypeFk != null && e.DifficultyTypeFk.Title == input.DifficultyTypeTitleFilter);

            var pagedAndFilteredBCExercises = filteredBCExercises
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcExercises = from o in pagedAndFilteredBCExercises
                              join o1 in _lookup_exerciseTypeRepository.GetAll() on o.ExerciseTypeId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()

                              join o2 in _lookup_difficultyTypeRepository.GetAll() on o.DifficultyTypeId equals o2.Id into j2
                              from s2 in j2.DefaultIfEmpty()

                              select new
                              {

                                  o.Name,
                                  o.Description,
                                  o.ScheduledDate,
                                  o.Duration,
                                  o.Objectives,
                                  o.Scope,
                                  o.Scenario,
                                  o.Criteria,
                                  o.Participants,
                                  o.Resources,
                                  o.Notes,
                                  Id = o.Id,
                                  ExerciseTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                  DifficultyTypeTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
                              };

            var totalCount = await filteredBCExercises.CountAsync();

            var dbList = await bcExercises.ToListAsync();
            var results = new List<GetBCExerciseForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCExerciseForViewDto()
                {
                    BCExercise = new BCExerciseDto
                    {

                        Name = o.Name,
                        Description = o.Description,
                        ScheduledDate = o.ScheduledDate,
                        Duration = o.Duration,
                        Objectives = o.Objectives,
                        Scope = o.Scope,
                        Scenario = o.Scenario,
                        Criteria = o.Criteria,
                        Participants = o.Participants,
                        Resources = o.Resources,
                        Notes = o.Notes,
                        Id = o.Id,
                    },
                    ExerciseTypeTitle = o.ExerciseTypeTitle,
                    DifficultyTypeTitle = o.DifficultyTypeTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCExerciseForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCExercises_Edit)]
        public async Task<GetBCExerciseForEditOutput> GetBCExerciseForEdit(EntityDto input)
        {
            var bcExercise = await _bcExerciseRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCExerciseForEditOutput { BCExercise = ObjectMapper.Map<CreateOrEditBCExerciseDto>(bcExercise) };

            if (output.BCExercise.ExerciseTypeId != null)
            {
                var _lookupExerciseType = await _lookup_exerciseTypeRepository.FirstOrDefaultAsync((int)output.BCExercise.ExerciseTypeId);
                output.ExerciseTypeTitle = _lookupExerciseType?.Title?.ToString();
            }

            if (output.BCExercise.DifficultyTypeId != null)
            {
                var _lookupDifficultyType = await _lookup_difficultyTypeRepository.FirstOrDefaultAsync((int)output.BCExercise.DifficultyTypeId);
                output.DifficultyTypeTitle = _lookupDifficultyType?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCExerciseDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        public async Task<GetBCExerciseForEditOutput> GetExercise(EntityDto input)
        {
            var bcExercise = await _bcExerciseRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCExerciseForEditOutput { ExecuteExercise = ObjectMapper.Map<CreateOrEditBCExerciseDto1>(bcExercise) };

           

            return output;
        }

        public async Task ExecuteExercise(CreateOrEditBCExerciseDto1 input)
        {
            var bcExercise = await _bcExerciseRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcExercise);
        }



        [AbpAuthorize(AppPermissions.Pages_BCExercises_Create)]
        protected virtual async Task Create(CreateOrEditBCExerciseDto input)
        {
            var bcExercise = ObjectMapper.Map<BCExercise>(input);

            if (AbpSession.TenantId != null)
            {
                bcExercise.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcExerciseRepository.InsertAsync(bcExercise);

        }

        [AbpAuthorize(AppPermissions.Pages_BCExercises_Edit)]
        protected virtual async Task Update(CreateOrEditBCExerciseDto input)
        {
            var bcExercise = await _bcExerciseRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcExercise);

        }

        [AbpAuthorize(AppPermissions.Pages_BCExercises_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcExerciseRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BCExercises)]
        public async Task<List<BCExerciseExerciseTypeLookupTableDto>> GetAllExerciseTypeForTableDropdown()
        {
            return await _lookup_exerciseTypeRepository.GetAll()
                .Select(exerciseType => new BCExerciseExerciseTypeLookupTableDto
                {
                    Id = exerciseType.Id,
                    DisplayName = exerciseType == null || exerciseType.Title == null ? "" : exerciseType.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BCExercises)]
        public async Task<List<BCExerciseDifficultyTypeLookupTableDto>> GetAllDifficultyTypeForTableDropdown()
        {
            return await _lookup_difficultyTypeRepository.GetAll()
                .Select(difficultyType => new BCExerciseDifficultyTypeLookupTableDto
                {
                    Id = difficultyType.Id,
                    DisplayName = difficultyType == null || difficultyType.Title == null ? "" : difficultyType.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BCExercises)]
        public async Task<List<BCExerciseBCPlanLookupTableDto>> GetAllBCPlanForTableDropdown()
        {
            return await _lookup_bcPlanRepository.GetAll()
                .Select(bcPlan => new BCExerciseBCPlanLookupTableDto
                {
                    Id = bcPlan.Id,
                    DisplayName = bcPlan == null || bcPlan.Title == null ? "" : bcPlan.Title.ToString()
                }).ToListAsync();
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
                    Expanded = false,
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
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
                //var parentNode = new Employee
                //{
                //    Id = group.Key.Id,
                //    ParentId = group.Key.ParentId,
                //    Fullname = group.Key.DisplayName,
                //    Icon = "home",
                //    Expanded = true,
                //    HasTeam = true,
                //    selectable = false,
                //    ChildNodes = group.Select(item => new Employee
                //    {
                //        Id = item.Id,
                //        ParentId = item.ParentId == null ? item.Id : item.ParentId,
                //        UserId=item.UserId,
                //        Fullname = item.Fullname,
                //        DesignationTitle = item.DesignationTitle,
                //        Expanded = true,
                //        HasTeam = true,
                //        selectable = true,
                //    }).ToList()
                //};

            }
            return result;
            //var selectListGroups = data
            //      .Select(i => i.Department)
            //      .Distinct()
            //      .ToDictionary(i => i,
            //          i => new SelectListGroup
            //          {
            //              Name = i
            //          });
            //return data
            //           .Select(user => new SelectListItem
            //           {
            //               Value = user.Id.ToString(),
            //               Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
            //               Group = selectListGroups[user.Department],
            //               Disabled = !user.ActivateLogin
            //           });


        }

    }
}