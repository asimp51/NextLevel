using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.BCN.Dtos;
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
    [AbpAuthorize(AppPermissions.Pages_DifficultyTypes)]
    public class DifficultyTypesAppService : GRCAppServiceBase, IDifficultyTypesAppService
    {
        private readonly IRepository<DifficultyType> _difficultyTypeRepository;

        public DifficultyTypesAppService(IRepository<DifficultyType> difficultyTypeRepository)
        {
            _difficultyTypeRepository = difficultyTypeRepository;

        }

        public async Task<PagedResultDto<GetDifficultyTypeForViewDto>> GetAll(GetAllDifficultyTypesInput input)
        {

            var filteredDifficultyTypes = _difficultyTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredDifficultyTypes = filteredDifficultyTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var difficultyTypes = from o in pagedAndFilteredDifficultyTypes
                                  select new
                                  {

                                      o.Title,
                                      o.Description,
                                      Id = o.Id
                                  };

            var totalCount = await filteredDifficultyTypes.CountAsync();

            var dbList = await difficultyTypes.ToListAsync();
            var results = new List<GetDifficultyTypeForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetDifficultyTypeForViewDto()
                {
                    DifficultyType = new DifficultyTypeDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetDifficultyTypeForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_DifficultyTypes_Edit)]
        public async Task<GetDifficultyTypeForEditOutput> GetDifficultyTypeForEdit(EntityDto input)
        {
            var difficultyType = await _difficultyTypeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetDifficultyTypeForEditOutput { DifficultyType = ObjectMapper.Map<CreateOrEditDifficultyTypeDto>(difficultyType) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditDifficultyTypeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_DifficultyTypes_Create)]
        protected virtual async Task Create(CreateOrEditDifficultyTypeDto input)
        {
            var difficultyType = ObjectMapper.Map<DifficultyType>(input);

            if (AbpSession.TenantId != null)
            {
                difficultyType.TenantId = (int?)AbpSession.TenantId;
            }

            await _difficultyTypeRepository.InsertAsync(difficultyType);

        }

        [AbpAuthorize(AppPermissions.Pages_DifficultyTypes_Edit)]
        protected virtual async Task Update(CreateOrEditDifficultyTypeDto input)
        {
            var difficultyType = await _difficultyTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, difficultyType);

        }

        [AbpAuthorize(AppPermissions.Pages_DifficultyTypes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _difficultyTypeRepository.DeleteAsync(input.Id);
        }

    }
}