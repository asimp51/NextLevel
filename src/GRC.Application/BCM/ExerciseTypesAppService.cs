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

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_ExerciseTypes)]
    public class ExerciseTypesAppService : GRCAppServiceBase, IExerciseTypesAppService
    {
        private readonly IRepository<ExerciseType> _exerciseTypeRepository;

        public ExerciseTypesAppService(IRepository<ExerciseType> exerciseTypeRepository)
        {
            _exerciseTypeRepository = exerciseTypeRepository;

        }

        public async Task<PagedResultDto<GetExerciseTypeForViewDto>> GetAll(GetAllExerciseTypesInput input)
        {

            var filteredExerciseTypes = _exerciseTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredExerciseTypes = filteredExerciseTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var exerciseTypes = from o in pagedAndFilteredExerciseTypes
                                select new
                                {

                                    o.Title,
                                    o.Description,
                                    Id = o.Id
                                };

            var totalCount = await filteredExerciseTypes.CountAsync();

            var dbList = await exerciseTypes.ToListAsync();
            var results = new List<GetExerciseTypeForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetExerciseTypeForViewDto()
                {
                    ExerciseType = new ExerciseTypeDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetExerciseTypeForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_ExerciseTypes_Edit)]
        public async Task<GetExerciseTypeForEditOutput> GetExerciseTypeForEdit(EntityDto input)
        {
            var exerciseType = await _exerciseTypeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetExerciseTypeForEditOutput { ExerciseType = ObjectMapper.Map<CreateOrEditExerciseTypeDto>(exerciseType) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditExerciseTypeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ExerciseTypes_Create)]
        protected virtual async Task Create(CreateOrEditExerciseTypeDto input)
        {
            var exerciseType = ObjectMapper.Map<ExerciseType>(input);

            if (AbpSession.TenantId != null)
            {
                exerciseType.TenantId = (int?)AbpSession.TenantId;
            }

            await _exerciseTypeRepository.InsertAsync(exerciseType);

        }

        [AbpAuthorize(AppPermissions.Pages_ExerciseTypes_Edit)]
        protected virtual async Task Update(CreateOrEditExerciseTypeDto input)
        {
            var exerciseType = await _exerciseTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, exerciseType);

        }

        [AbpAuthorize(AppPermissions.Pages_ExerciseTypes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _exerciseTypeRepository.DeleteAsync(input.Id);
        }

    }
}