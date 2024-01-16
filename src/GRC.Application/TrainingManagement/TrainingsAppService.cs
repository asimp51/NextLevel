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

namespace GRC.TrainingManagement
{
    [AbpAuthorize(AppPermissions.Pages_Trainings)]
    public class TrainingsAppService : GRCAppServiceBase, ITrainingsAppService
    {
        private readonly IRepository<Training> _trainingRepository;
        private readonly ITrainingsExcelExporter _trainingsExcelExporter;

        public TrainingsAppService(IRepository<Training> trainingRepository, ITrainingsExcelExporter trainingsExcelExporter)
        {
            _trainingRepository = trainingRepository;
            _trainingsExcelExporter = trainingsExcelExporter;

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
                                Id = o.Id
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
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingForViewDto>(
                totalCount,
                results
            );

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