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
    [AbpAuthorize(AppPermissions.Pages_BCDependencies)]
    public class BCDependenciesAppService : GRCAppServiceBase, IBCDependenciesAppService
    {
        private readonly IRepository<BCDependency> _bcDependencyRepository;

        public BCDependenciesAppService(IRepository<BCDependency> bcDependencyRepository)
        {
            _bcDependencyRepository = bcDependencyRepository;

        }

        public async Task<PagedResultDto<GetBCDependencyForViewDto>> GetAll(GetAllBCDependenciesInput input)
        {

            var filteredBCDependencies = _bcDependencyRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DependencyType.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DependencyTypeFilter), e => e.DependencyType == input.DependencyTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredBCDependencies = filteredBCDependencies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcDependencies = from o in pagedAndFilteredBCDependencies
                                 select new
                                 {

                                     o.DependencyType,
                                     o.Description,
                                     Id = o.Id
                                 };

            var totalCount = await filteredBCDependencies.CountAsync();

            var dbList = await bcDependencies.ToListAsync();
            var results = new List<GetBCDependencyForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCDependencyForViewDto()
                {
                    BCDependency = new BCDependencyDto
                    {

                        DependencyType = o.DependencyType,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCDependencyForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Edit)]
        public async Task<GetBCDependencyForEditOutput> GetBCDependencyForEdit(EntityDto input)
        {
            var bcDependency = await _bcDependencyRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCDependencyForEditOutput { BCDependency = ObjectMapper.Map<CreateOrEditBCDependencyDto>(bcDependency) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCDependencyDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Create)]
        protected virtual async Task Create(CreateOrEditBCDependencyDto input)
        {
            var bcDependency = ObjectMapper.Map<BCDependency>(input);

            if (AbpSession.TenantId != null)
            {
                bcDependency.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcDependencyRepository.InsertAsync(bcDependency);

        }

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Edit)]
        protected virtual async Task Update(CreateOrEditBCDependencyDto input)
        {
            var bcDependency = await _bcDependencyRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcDependency);

        }

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcDependencyRepository.DeleteAsync(input.Id);
        }

    }
}