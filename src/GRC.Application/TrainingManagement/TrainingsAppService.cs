using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.TrainingManagement.Exporting;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.Authorization.Roles;
using NPOI.SS.Formula.Functions;
using GRC.LookUps;

namespace GRC.TrainingManagement
{
    [AbpAuthorize(AppPermissions.Pages_Trainings)]
    public class TrainingsAppService : GRCAppServiceBase, ITrainingsAppService
    {
        private readonly IRepository<Training> _trainingRepository;
        private readonly ITrainingsExcelExporter _trainingsExcelExporter;
        private readonly IRepository<SkillSetRole> _skillSetRoleRepository;
        private readonly IRepository<SkillSet> _skillSetRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<SkillSetTraining> _skillSetTrainingRepository;
        private readonly IRepository<LTDesignation> _ltDesignationRepository;

        public TrainingsAppService(IRepository<LTDesignation> ltDesignationRepository,IRepository<SkillSetTraining> skillSetTrainingRepository, IRepository<Role> roleRepository, IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<User, long> lookup_userRepository,IRepository<SkillSet> skillSetRepository,IRepository<SkillSetRole> skillSetRoleRepository,IRepository<Training> trainingRepository, ITrainingsExcelExporter trainingsExcelExporter)
        {
            _trainingRepository = trainingRepository;
            _trainingsExcelExporter = trainingsExcelExporter;
            _skillSetRoleRepository = skillSetRoleRepository;
            _skillSetRepository = skillSetRepository;
            _lookup_userRepository = lookup_userRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _roleRepository = roleRepository;
            _skillSetTrainingRepository = skillSetTrainingRepository;
            _ltDesignationRepository = ltDesignationRepository;
        }

        public async Task<PagedResultDto<GetTrainingForViewDto>> GetAll(GetAllTrainingsInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredTrainings = filteredTrainings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainings = from o in pagedAndFilteredTrainings
                            select new
                            {

                                o.Title,
                                o.Description,
                                Id = o.Id,
                                o.TrainingProvider,
                                o.ExpiryNo,
                                o.ExpiryFrequency
                            };

            var totalCount = await filteredTrainings.CountAsync();

            var dbList = await trainings.ToListAsync();
            var results = new List<GetTrainingForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingForViewDto()
                {
                    Training = new TrainingDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                        TrainingProvider = o.TrainingProvider,
                        ExpiryFrequency = o.ExpiryFrequency,
                        ExpiryNo= o.ExpiryNo,
                        RoleCount=10,
                        PersonnelCount=10,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<PagedResultDto<GetTrainingForViewDto>> GetAllPersonnel(GetAllTrainingsInput input)
        {

            var filteredSkillSets = _skillSetRepository.GetAll()
                            .Include(e => e.SkillSetRoles)
                            .Include(e => e.SkillSetTrainings);
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter))
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        //.WhereIf(input.MinTargetFilter != null, e => e.Target >= input.MinTargetFilter)
                        //.WhereIf(input.MaxTargetFilter != null, e => e.Target <= input.MaxTargetFilter)
                        //.WhereIf(input.MinTrainToFilter != null, e => e.TrainTo >= input.MinTrainToFilter)
                        //.WhereIf(input.MaxTrainToFilter != null, e => e.TrainTo <= input.MaxTrainToFilter);

            var pagedAndFilteredSkillSets = filteredSkillSets
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillSets = from o in pagedAndFilteredSkillSets
                            join o1 in _skillSetTrainingRepository.GetAll() on o.Id equals o1.SkillSetId into j1
                            from s1 in j1.DefaultIfEmpty()
                            join o2 in _skillSetRoleRepository.GetAll() on o.Id equals o2.SkillSetId into j2
                            from s2 in j2.DefaultIfEmpty()
                            join o3 in _lookup_userRepository.GetAll() on s2.UserId equals o3.Id into j3
                            from s3 in j3.DefaultIfEmpty()
                            join o4 in _roleRepository.GetAll() on s2.RoleId equals o4.Id into j4
                            from s4 in j4.DefaultIfEmpty()
                            join o5 in _trainingRepository.GetAll() on s1.TrainingId equals o5.Id into j5
                            from s5 in j5.DefaultIfEmpty()
                            //join o6 in _organizationUnitRepository.GetAll() on s2.o equals o6.Id into j6
                            //from s6 in j6.DefaultIfEmpty()
                            join o7 in _ltDesignationRepository.GetAll() on s2.LTDesignationId equals o7.Id into j7
                            from s7 in j7.DefaultIfEmpty()
                            select new
                            {

                                s3.FullName,
                                s4.DisplayName,
                                s5.Title,
                                s7.DesignationTitle,
                                Id = o.Id,
                                o.CompetencyMatrixId,
                            //    CategoryName = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                TrainingCount = o.SkillSetTrainings.Count,
                                o.CreationTime,
                                o.CreatorUserId,
                                o.LastModificationTime,
                                o.LastModifierUserId,
                                CreatorName = s3 == null || s3.FullName == null ? "" : s3.FullName.ToString(),
                           //     ModifierName = s4 == null || s4.FullName == null ? "" : s4.FullName.ToString(),


                            };

            var totalCount = await filteredSkillSets.CountAsync();

            var dbList = await skillSets.ToListAsync();
            var results = new List<GetSkillSetForViewDto>();

            return null;
            //foreach (var o in dbList)
            //{
            //    var res = new GetSkillSetForViewDto()
            //    {
            //        SkillSet = new SkillSetDto
            //        {

            //            Title = o.Title,
            //            Target = o.Target,
            //            TrainTo = o.TrainTo,
            //            Id = o.Id,
            //            TrainingCount = o.TrainingCount,
                      
            //    };

            //    results.Add(res);
            //}

            //return new PagedResultDto<GetSkillSetForViewDto>(
            //    totalCount,
            //    results
            //);

        }

        public async Task<GetTrainingForViewDto> GetTrainingForView(int id)
        {
            var training = await _trainingRepository.GetAsync(id);

            var output = new GetTrainingForViewDto { Training = ObjectMapper.Map<TrainingDto>(training) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Trainings_Edit)]
        public async Task<GetTrainingForEditOutput> GetTrainingForEdit(EntityDto input)
        {
            var training = await _trainingRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTrainingForEditOutput { Training = ObjectMapper.Map<CreateOrEditTrainingDto>(training) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditTrainingDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Trainings_Create)]
        protected virtual async Task Create(CreateOrEditTrainingDto input)
        {
            var training = ObjectMapper.Map<Training>(input);

            if (AbpSession.TenantId != null)
            {
                training.TenantId = (int?)AbpSession.TenantId;
            }

            await _trainingRepository.InsertAsync(training);

        }

        [AbpAuthorize(AppPermissions.Pages_Trainings_Edit)]
        protected virtual async Task Update(CreateOrEditTrainingDto input)
        {
            var training = await _trainingRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, training);

        }

        [AbpAuthorize(AppPermissions.Pages_Trainings_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _trainingRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTrainingsToExcel(GetAllTrainingsForExcelInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredTrainings
                         select new GetTrainingForViewDto()
                         {
                             Training = new TrainingDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var trainingListDtos = await query.ToListAsync();

            return _trainingsExcelExporter.ExportToFile(trainingListDtos);
        }

    }
}