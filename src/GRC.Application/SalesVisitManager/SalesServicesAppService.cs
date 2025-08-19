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
    [AbpAuthorize(AppPermissions.Pages_SalesServices)]
    public class SalesServicesAppService : GRCAppServiceBase, ISalesServicesAppService
    {
        private readonly IRepository<SalesService> _salesServiceRepository;

        public SalesServicesAppService(IRepository<SalesService> salesServiceRepository)
        {
            _salesServiceRepository = salesServiceRepository;

        }

        public async Task<PagedResultDto<GetSalesServiceForViewDto>> GetAll(GetAllSalesServicesInput input)
        {

            var filteredSalesServices = _salesServiceRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Category.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CategoryFilter), e => e.Category == input.CategoryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var pagedAndFilteredSalesServices = filteredSalesServices
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesServices = from o in pagedAndFilteredSalesServices
                                select new
                                {

                                    o.Name,
                                    o.Category,
                                    o.Description,
                                    o.IsActive,
                                    Id = o.Id
                                };

            var totalCount = await filteredSalesServices.CountAsync();

            var dbList = await salesServices.ToListAsync();
            var results = new List<GetSalesServiceForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesServiceForViewDto()
                {
                    SalesService = new SalesServiceDto
                    {

                        Name = o.Name,
                        Category = o.Category,
                        Description = o.Description,
                        IsActive = o.IsActive,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesServiceForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesServices_Edit)]
        public async Task<GetSalesServiceForEditOutput> GetSalesServiceForEdit(EntityDto input)
        {
            var salesService = await _salesServiceRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesServiceForEditOutput { SalesService = ObjectMapper.Map<CreateOrEditSalesServiceDto>(salesService) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesServiceDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesServices_Create)]
        protected virtual async Task Create(CreateOrEditSalesServiceDto input)
        {
            var salesService = ObjectMapper.Map<SalesService>(input);

            if (AbpSession.TenantId != null)
            {
                salesService.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesServiceRepository.InsertAsync(salesService);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesServices_Edit)]
        protected virtual async Task Update(CreateOrEditSalesServiceDto input)
        {
            var salesService = await _salesServiceRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesService);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesServices_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesServiceRepository.DeleteAsync(input.Id);
        }

    }
}