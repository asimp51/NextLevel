using GRC.TrainingManagement;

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
using GRC.RiskManagement.Dtos;

namespace GRC.TrainingManagement
{
    public class SkillSetTrainingsAppService : GRCAppServiceBase, ISkillSetTrainingsAppService
    {
        private readonly IRepository<SkillSetTraining> _skillSetTrainingRepository;
        private readonly ISkillSetTrainingsExcelExporter _skillSetTrainingsExcelExporter;
        private readonly IRepository<SkillSet, int> _lookup_skillSetRepository;
        private readonly IRepository<Training, int> _lookup_trainingRepository;

        public SkillSetTrainingsAppService(IRepository<SkillSetTraining> skillSetTrainingRepository, ISkillSetTrainingsExcelExporter skillSetTrainingsExcelExporter, IRepository<SkillSet, int> lookup_skillSetRepository, IRepository<Training, int> lookup_trainingRepository)
        {
            _skillSetTrainingRepository = skillSetTrainingRepository;
            _skillSetTrainingsExcelExporter = skillSetTrainingsExcelExporter;
            _lookup_skillSetRepository = lookup_skillSetRepository;
            _lookup_trainingRepository = lookup_trainingRepository;

        }

        public async Task<PagedResultDto<GetSkillSetTrainingForViewDto>> GetAll(GetAllSkillSetTrainingsInput input)
        {

            var filteredSkillSetTrainings = _skillSetTrainingRepository.GetAll()
                        .Include(e => e.SkillSetFk)
                        .Include(e => e.TrainingFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                       // .WhereIf(input.IsRequiredFilter.HasValue && input.IsRequiredFilter > -1, e => (input.IsRequiredFilter == 1 && e.IsRequired) || (input.IsRequiredFilter == 0 && !e.IsRequired))
                        .WhereIf(input.MinExpiryDateFilter != null, e => e.ExpiryDate >= input.MinExpiryDateFilter)
                        .WhereIf(input.MaxExpiryDateFilter != null, e => e.ExpiryDate <= input.MaxExpiryDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SkillSetTitleFilter), e => e.SkillSetFk != null && e.SkillSetFk.Title == input.SkillSetTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingTitleFilter), e => e.TrainingFk != null && e.TrainingFk.Title == input.TrainingTitleFilter);

            var pagedAndFilteredSkillSetTrainings = filteredSkillSetTrainings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillSetTrainings = from o in pagedAndFilteredSkillSetTrainings
                                    join o1 in _lookup_skillSetRepository.GetAll() on o.SkillSetId equals o1.Id into j1
                                    from s1 in j1.DefaultIfEmpty()

                                    join o2 in _lookup_trainingRepository.GetAll() on o.TrainingId equals o2.Id into j2
                                    from s2 in j2.DefaultIfEmpty()

                                    select new
                                    {

                                        o.IsRequired,
                                        o.ExpiryDate,
                                        Id = o.Id,
                                        SkillSetTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                        TrainingTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
                                    };

            var totalCount = await filteredSkillSetTrainings.CountAsync();

            var dbList = await skillSetTrainings.ToListAsync();
            var results = new List<GetSkillSetTrainingForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSkillSetTrainingForViewDto()
                {
                    SkillSetTraining = new SkillSetTrainingDto
                    {

                        IsRequired = o.IsRequired,
                        ExpiryDate = o.ExpiryDate,
                        Id = o.Id,
                    },
                    SkillSetTitle = o.SkillSetTitle,
                    TrainingTitle = o.TrainingTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSkillSetTrainingForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSkillSetTrainingForViewDto> GetSkillSetTrainingForView(int id)
        {
            var skillSetTraining = await _skillSetTrainingRepository.GetAsync(id);

            var output = new GetSkillSetTrainingForViewDto { SkillSetTraining = ObjectMapper.Map<SkillSetTrainingDto>(skillSetTraining) };

            if (output.SkillSetTraining.SkillSetId != null)
            {
                var _lookupSkillSet = await _lookup_skillSetRepository.FirstOrDefaultAsync((int)output.SkillSetTraining.SkillSetId);
                output.SkillSetTitle = _lookupSkillSet?.Title?.ToString();
            }

            if (output.SkillSetTraining.TrainingId != null)
            {
                var _lookupTraining = await _lookup_trainingRepository.FirstOrDefaultAsync((int)output.SkillSetTraining.TrainingId);
                output.TrainingTitle = _lookupTraining?.Title?.ToString();
            }

            return output;
        }

        public async Task<GetSkillSetTrainingForEditOutput> GetSkillSetTrainingForEdit(EntityDto input)
        {
            var skillSetTraining = await _skillSetTrainingRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSkillSetTrainingForEditOutput { SkillSetTraining = ObjectMapper.Map<CreateOrEditSkillSetTrainingDto>(skillSetTraining) };

            if (output.SkillSetTraining.SkillSetId != null)
            {
                var _lookupSkillSet = await _lookup_skillSetRepository.FirstOrDefaultAsync((int)output.SkillSetTraining.SkillSetId);
                output.SkillSetTitle = _lookupSkillSet?.Title?.ToString();
            }

            if (output.SkillSetTraining.TrainingId != null)
            {
                var _lookupTraining = await _lookup_trainingRepository.FirstOrDefaultAsync((int)output.SkillSetTraining.TrainingId);
                output.TrainingTitle = _lookupTraining?.Title?.ToString();
            }

            return output;
        }

        public async Task<GetSkillSetTrainingForViewDto> GetSkillSetTraining(int? id)
        {
            var filteredRiskActivities = _skillSetTrainingRepository.GetAll()
                .Where(e => e.SkillSetId == id);
            //filteredRiskActivities= filteredRiskActivities.GroupBy(c => c.TrainingId).i;

            var output = new GetSkillSetTrainingForViewDto { SkillSetTrainings = ObjectMapper.Map<List<SkillSetTrainingDto>>(filteredRiskActivities) };
            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSkillSetTrainingDto input)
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

        protected virtual async Task Create(CreateOrEditSkillSetTrainingDto input)
        {
            var skillSetTraining = ObjectMapper.Map<SkillSetTraining>(input);

            if (AbpSession.TenantId != null)
            {
                skillSetTraining.TenantId = (int?)AbpSession.TenantId;
            }

            await _skillSetTrainingRepository.InsertAsync(skillSetTraining);

        }

        protected virtual async Task Update(CreateOrEditSkillSetTrainingDto input)
        {
            var skillSetTraining = await _skillSetTrainingRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, skillSetTraining);

        }

        public async Task Delete(EntityDto input)
        {
            await _skillSetTrainingRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSkillSetTrainingsToExcel(GetAllSkillSetTrainingsForExcelInput input)
        {

            var filteredSkillSetTrainings = _skillSetTrainingRepository.GetAll()
                        .Include(e => e.SkillSetFk)
                        .Include(e => e.TrainingFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                       // .WhereIf(input.IsRequiredFilter.HasValue && input.IsRequiredFilter > -1, e => (input.IsRequiredFilter == 1 && e.IsRequired) || (input.IsRequiredFilter == 0 && !e.IsRequired))
                        .WhereIf(input.MinExpiryDateFilter != null, e => e.ExpiryDate >= input.MinExpiryDateFilter)
                        .WhereIf(input.MaxExpiryDateFilter != null, e => e.ExpiryDate <= input.MaxExpiryDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SkillSetTitleFilter), e => e.SkillSetFk != null && e.SkillSetFk.Title == input.SkillSetTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingTitleFilter), e => e.TrainingFk != null && e.TrainingFk.Title == input.TrainingTitleFilter);

            var query = (from o in filteredSkillSetTrainings
                         join o1 in _lookup_skillSetRepository.GetAll() on o.SkillSetId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_trainingRepository.GetAll() on o.TrainingId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetSkillSetTrainingForViewDto()
                         {
                             SkillSetTraining = new SkillSetTrainingDto
                             {
                                 IsRequired = o.IsRequired,
                                 ExpiryDate = o.ExpiryDate,
                                 Id = o.Id
                             },
                             SkillSetTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                             TrainingTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
                         });

            var skillSetTrainingListDtos = await query.ToListAsync();

            return _skillSetTrainingsExcelExporter.ExportToFile(skillSetTrainingListDtos);
        }

        public async Task<List<SkillSetTrainingSkillSetLookupTableDto>> GetAllSkillSetForTableDropdown()
        {
            return await _lookup_skillSetRepository.GetAll()
                .Select(skillSet => new SkillSetTrainingSkillSetLookupTableDto
                {
                    Id = skillSet.Id,
                    DisplayName = skillSet == null || skillSet.Title == null ? "" : skillSet.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<SkillSetTrainingTrainingLookupTableDto>> GetAllTrainingForTableDropdown()
        {
            return await _lookup_trainingRepository.GetAll()
                .Select(training => new SkillSetTrainingTrainingLookupTableDto
                {
                    Id = training.Id,
                    DisplayName = training == null || training.Title == null ? "" : training.Title.ToString()
                }).ToListAsync();
        }

    }
}