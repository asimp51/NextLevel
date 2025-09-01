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
    [AbpAuthorize(AppPermissions.Pages_BCRevoveryStrategies)]
    public class BCRevoveryStrategiesAppService : GRCAppServiceBase, IBCRevoveryStrategiesAppService
    {
        private readonly IRepository<BCRevoveryStrategy> _bcRevoveryStrategyRepository;

        public BCRevoveryStrategiesAppService(IRepository<BCRevoveryStrategy> bcRevoveryStrategyRepository)
        {
            _bcRevoveryStrategyRepository = bcRevoveryStrategyRepository;

        }

        public async Task<PagedResultDto<GetBCRevoveryStrategyForViewDto>> GetAll(GetAllBCRevoveryStrategiesInput input)
        {

            var filteredBCRevoveryStrategies = _bcRevoveryStrategyRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredBCRevoveryStrategies = filteredBCRevoveryStrategies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcRevoveryStrategies = from o in pagedAndFilteredBCRevoveryStrategies
                                       select new
                                       {

                                           o.Title,
                                           o.Description,
                                           o.Category,
                                           Id = o.Id
                                       };

            var totalCount = await filteredBCRevoveryStrategies.CountAsync();

            var dbList = await bcRevoveryStrategies.ToListAsync();
            var results = new List<GetBCRevoveryStrategyForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCRevoveryStrategyForViewDto()
                {
                    BCRevoveryStrategy = new BCRevoveryStrategyDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Category= o.Category,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCRevoveryStrategyForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCRevoveryStrategies_Edit)]
        public async Task<GetBCRevoveryStrategyForEditOutput> GetBCRevoveryStrategyForEdit(EntityDto input)
        {
            var bcRevoveryStrategy = await _bcRevoveryStrategyRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCRevoveryStrategyForEditOutput { BCRevoveryStrategy = ObjectMapper.Map<CreateOrEditBCRevoveryStrategyDto>(bcRevoveryStrategy) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCRevoveryStrategyDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BCRevoveryStrategies_Create)]
        protected virtual async Task Create(CreateOrEditBCRevoveryStrategyDto input)
        {
            var bcRevoveryStrategy = ObjectMapper.Map<BCRevoveryStrategy>(input);

            if (AbpSession.TenantId != null)
            {
                bcRevoveryStrategy.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcRevoveryStrategyRepository.InsertAsync(bcRevoveryStrategy);

        }

        [AbpAuthorize(AppPermissions.Pages_BCRevoveryStrategies_Edit)]
        protected virtual async Task Update(CreateOrEditBCRevoveryStrategyDto input)
        {
            var bcRevoveryStrategy = await _bcRevoveryStrategyRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcRevoveryStrategy);

        }

        [AbpAuthorize(AppPermissions.Pages_BCRevoveryStrategies_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcRevoveryStrategyRepository.DeleteAsync(input.Id);
        }

    }
}