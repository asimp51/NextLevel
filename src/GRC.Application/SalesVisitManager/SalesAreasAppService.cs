using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.SalesVisitManager
{
    [AbpAuthorize(AppPermissions.Pages_SalesAreas)]
    public class SalesAreasAppService : GRCAppServiceBase, ISalesAreasAppService
    {
        private readonly IRepository<SalesArea> _salesAreaRepository;

        public SalesAreasAppService(IRepository<SalesArea> salesAreaRepository)
        {
            _salesAreaRepository = salesAreaRepository;

        }

        public async Task<PagedResultDto<GetSalesAreaForViewDto>> GetAll(GetAllSalesAreasInput input)
        {

            var filteredSalesAreas = _salesAreaRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var pagedAndFilteredSalesAreas = filteredSalesAreas
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);
            //var salesAreas = await pagedAndFilteredSalesAreas
            //    .Select(o => new
            //    {
            //     o.Id,
            //     o.Name,
            //     o.Description,
            //     o.IsActive
            //    }).ToListAsync();
            //var salesAreas = from o in pagedAndFilteredSalesAreas
            //               select new SalesAreaDto
            //               {
            //                   Id = o.Id,
            //                   Name = o.Name,
            //                   Description = o.Description,
            //                   IsActive = o.IsActive,
            //                   CompanyCount = _salesCompanyRepository.Count(c => c.SalesAreaId == o.Id)
            //               };

            var salesAreas = from o in pagedAndFilteredSalesAreas
                             select new
                             {

                                 o.Name,
                                 o.Description,
                                 o.IsActive,
                                 Id = o.Id
                             };

            var totalCount = await filteredSalesAreas.CountAsync();

            var dbList = await salesAreas.ToListAsync();
            var results = new List<GetSalesAreaForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesAreaForViewDto()
                {
                    SalesArea = new SalesAreaDto
                    {

                        Name = o.Name,
                        Description = o.Description,
                        IsActive = o.IsActive,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesAreaForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesAreas_Edit)]
        public async Task<GetSalesAreaForEditOutput> GetSalesAreaForEdit(EntityDto input)
        {
            var salesArea = await _salesAreaRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesAreaForEditOutput { SalesArea = ObjectMapper.Map<CreateOrEditSalesAreaDto>(salesArea) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesAreaDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesAreas_Create)]
        protected virtual async Task Create(CreateOrEditSalesAreaDto input)
        {
            var salesArea = ObjectMapper.Map<SalesArea>(input);

            if (AbpSession.TenantId != null)
            {
                salesArea.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesAreaRepository.InsertAsync(salesArea);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesAreas_Edit)]
        protected virtual async Task Update(CreateOrEditSalesAreaDto input)
        {
            var salesArea = await _salesAreaRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesArea);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesAreas_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesAreaRepository.DeleteAsync(input.Id);
        }

    }
}