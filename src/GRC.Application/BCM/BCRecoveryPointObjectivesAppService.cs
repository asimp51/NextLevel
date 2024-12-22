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
    [AbpAuthorize(AppPermissions.Pages_BCRecoveryPointObjectives)]
    public class BCRecoveryPointObjectivesAppService : GRCAppServiceBase, IBCRecoveryPointObjectivesAppService
    {
        private readonly IRepository<BCRecoveryPointObjective> _bcRecoveryPointObjectiveRepository;

        public BCRecoveryPointObjectivesAppService(IRepository<BCRecoveryPointObjective> bcRecoveryPointObjectiveRepository)
        {
            _bcRecoveryPointObjectiveRepository = bcRecoveryPointObjectiveRepository;

        }

        public async Task<PagedResultDto<GetBCRecoveryPointObjectiveForViewDto>> GetAll(GetAllBCRecoveryPointObjectivesInput input)
        {

            var filteredBCRecoveryPointObjectives = _bcRecoveryPointObjectiveRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.MinRPONumberFilter != null, e => e.RPONumber >= input.MinRPONumberFilter)
                        .WhereIf(input.MaxRPONumberFilter != null, e => e.RPONumber <= input.MaxRPONumberFilter)
                        .WhereIf(input.MinRPOSignFilter != null, e => e.RPOSign >= input.MinRPOSignFilter)
                        .WhereIf(input.MaxRPOSignFilter != null, e => e.RPOSign <= input.MaxRPOSignFilter)
                        .WhereIf(input.MinRPORangeFilter != null, e => e.RPORange >= input.MinRPORangeFilter)
                        .WhereIf(input.MaxRPORangeFilter != null, e => e.RPORange <= input.MaxRPORangeFilter);

            var pagedAndFilteredBCRecoveryPointObjectives = filteredBCRecoveryPointObjectives
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcRecoveryPointObjectives = from o in pagedAndFilteredBCRecoveryPointObjectives
                                            select new
                                            {

                                                o.Title,
                                                o.Description,
                                                o.RPONumber,
                                                o.RPOSign,
                                                o.RPORange,
                                                Id = o.Id
                                            };

            var totalCount = await filteredBCRecoveryPointObjectives.CountAsync();

            var dbList = await bcRecoveryPointObjectives.ToListAsync();
            var results = new List<GetBCRecoveryPointObjectiveForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCRecoveryPointObjectiveForViewDto()
                {
                    BCRecoveryPointObjective = new BCRecoveryPointObjectiveDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        RPONumber = o.RPONumber,
                        RPOSign = o.RPOSign,
                        RPORange = o.RPORange,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCRecoveryPointObjectiveForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCRecoveryPointObjectives_Edit)]
        public async Task<GetBCRecoveryPointObjectiveForEditOutput> GetBCRecoveryPointObjectiveForEdit(EntityDto input)
        {
            var bcRecoveryPointObjective = await _bcRecoveryPointObjectiveRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCRecoveryPointObjectiveForEditOutput { BCRecoveryPointObjective = ObjectMapper.Map<CreateOrEditBCRecoveryPointObjectiveDto>(bcRecoveryPointObjective) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCRecoveryPointObjectiveDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BCRecoveryPointObjectives_Create)]
        protected virtual async Task Create(CreateOrEditBCRecoveryPointObjectiveDto input)
        {
            var bcRecoveryPointObjective = ObjectMapper.Map<BCRecoveryPointObjective>(input);

            if (AbpSession.TenantId != null)
            {
                bcRecoveryPointObjective.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcRecoveryPointObjectiveRepository.InsertAsync(bcRecoveryPointObjective);

        }

        [AbpAuthorize(AppPermissions.Pages_BCRecoveryPointObjectives_Edit)]
        protected virtual async Task Update(CreateOrEditBCRecoveryPointObjectiveDto input)
        {
            var bcRecoveryPointObjective = await _bcRecoveryPointObjectiveRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcRecoveryPointObjective);

        }

        [AbpAuthorize(AppPermissions.Pages_BCRecoveryPointObjectives_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcRecoveryPointObjectiveRepository.DeleteAsync(input.Id);
        }

    }
}