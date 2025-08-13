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
    public class BCCriticalitiesAppService : GRCAppServiceBase, IBCCriticalitiesAppService
    {
        private readonly IRepository<BCCriticality> _bcCriticalityRepository;

        public BCCriticalitiesAppService(IRepository<BCCriticality> bcCriticalityRepository)
        {
            _bcCriticalityRepository = bcCriticalityRepository;

        }

        public async Task<PagedResultDto<GetBCCriticalityForViewDto>> GetAll(GetAllBCCriticalitiesInput input)
        {

            var filteredBCCriticalities = _bcCriticalityRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter))
                        .WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
                        .WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.PrioritizeFilter != null, e => e.Prioritize == input.PrioritizeFilter);

            var pagedAndFilteredBCCriticalities = filteredBCCriticalities
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcCriticalities = from o in pagedAndFilteredBCCriticalities
                                  select new
                                  {

                                      o.Priority,
                                      o.Description,
                                      o.Prioritize,
                                      Id = o.Id
                                  };

            var totalCount = await filteredBCCriticalities.CountAsync();

            var dbList = await bcCriticalities.ToListAsync();
            var results = new List<GetBCCriticalityForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCCriticalityForViewDto()
                {
                    BCCriticality = new BCCriticalityDto
                    {

                        Priority = o.Priority,
                        Description = o.Description,
                        Prioritize = o.Prioritize,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCCriticalityForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetBCCriticalityForEditOutput> GetAllBCCriticality()
        {
            var bcCriticality = await _bcCriticalityRepository.GetAllListAsync();

            var output = new GetBCCriticalityForEditOutput { BCCriticalities = ObjectMapper.Map<List<CreateOrEditBCCriticalityDto>>(bcCriticality) };

            return output;
        }

        public async Task<GetBCCriticalityForEditOutput> GetBCCriticalityForEdit(EntityDto input)
        {
            var bcCriticality = await _bcCriticalityRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCCriticalityForEditOutput { BCCriticality = ObjectMapper.Map<CreateOrEditBCCriticalityDto>(bcCriticality) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCCriticalityDto input)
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

        protected virtual async Task Create(CreateOrEditBCCriticalityDto input)
        {
            var bcCriticality = ObjectMapper.Map<BCCriticality>(input);

            if (AbpSession.TenantId != null)
            {
                bcCriticality.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcCriticalityRepository.InsertAsync(bcCriticality);

        }

        protected virtual async Task Update(CreateOrEditBCCriticalityDto input)
        {
            var bcCriticality = await _bcCriticalityRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcCriticality);

        }


        public virtual async Task UpdateCriticality(List<UpdateBCCriticalityDto> input)
        {
            foreach(var itm in input)
            {
                if(itm.DivId=="RTO")
                {
                    var bcCriticality = await _bcCriticalityRepository.FirstOrDefaultAsync((int)itm.Id);
                    bcCriticality.RTONumber = itm.Number;
                    bcCriticality.RTOSign = itm.Sign;
                    bcCriticality.RRORange = itm.Range;
                   await _bcCriticalityRepository.UpdateAsync(bcCriticality);

                }
                else
                {
                    var bcCriticality = await _bcCriticalityRepository.FirstOrDefaultAsync((int)itm.Id);
                    bcCriticality.MTPDNumber = itm.Number;
                    bcCriticality.MTPDSign = itm.Sign;
                    bcCriticality.MTPDRange = itm.Range;
                    await _bcCriticalityRepository.UpdateAsync(bcCriticality);
                }
            }


        }

        public async Task Delete(EntityDto input)
        {
            await _bcCriticalityRepository.DeleteAsync(input.Id);
        }

        public async Task UpdatePrioritize(UpdatePrioritizeDto input)
        {
            var bcCriticality = await _bcCriticalityRepository.GetAsync(input.Id);
            bcCriticality.Prioritize = input.Prioritize;
            await _bcCriticalityRepository.UpdateAsync(bcCriticality);
        }

        public async Task SwapPriorities(SwapPrioritiesDto input)
        {
            var bcCriticality1 = await _bcCriticalityRepository.GetAsync(input.Id1);
            var bcCriticality2 = await _bcCriticalityRepository.GetAsync(input.Id2);
            
            bcCriticality1.Priority = input.Priority1;
            bcCriticality2.Priority = input.Priority2;
            
            await _bcCriticalityRepository.UpdateAsync(bcCriticality1);
            await _bcCriticalityRepository.UpdateAsync(bcCriticality2);
        }

    }
}