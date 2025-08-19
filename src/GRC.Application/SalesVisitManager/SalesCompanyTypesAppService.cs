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
    [AbpAuthorize(AppPermissions.Pages_SalesCompanyTypes)]
    public class SalesCompanyTypesAppService : GRCAppServiceBase, ISalesCompanyTypesAppService
    {
        private readonly IRepository<SalesCompanyType> _salesCompanyTypeRepository;

        public SalesCompanyTypesAppService(IRepository<SalesCompanyType> salesCompanyTypeRepository)
        {
            _salesCompanyTypeRepository = salesCompanyTypeRepository;

        }

        public async Task<PagedResultDto<GetSalesCompanyTypeForViewDto>> GetAll(GetAllSalesCompanyTypesInput input)
        {

            var filteredSalesCompanyTypes = _salesCompanyTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var pagedAndFilteredSalesCompanyTypes = filteredSalesCompanyTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);
            var companyTypes = await pagedAndFilteredCompanyTypes
              .Select(o => new
              {
                  o.Id,
                  o.Name,
                  o.Description,
                  o.IsActive
              }).ToListAsync();
            //var companyTypes = from o in pagedAndFilteredCompanyTypes
            //                  select new SalesCompanyTypeDto
            //                  {
            //                      Id = o.Id,
            //                      Name = o.Name,
            //                      Description = o.Description,
            //                      IsActive = o.IsActive,
            //                      CompanyCount = _salesCompanyRepository.Count(c => c.SalesCompanyTypeId == o.Id)
            //                  };

            var salesCompanyTypes = from o in pagedAndFilteredSalesCompanyTypes
                                    select new
                                    {

                                        o.Name,
                                        o.Description,
                                        o.IsActive,
                                        Id = o.Id
                                    };

            var totalCount = await filteredSalesCompanyTypes.CountAsync();

            var dbList = await salesCompanyTypes.ToListAsync();
            var results = new List<GetSalesCompanyTypeForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesCompanyTypeForViewDto()
                {
                    SalesCompanyType = new SalesCompanyTypeDto
                    {

                        Name = o.Name,
                        Description = o.Description,
                        IsActive = o.IsActive,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesCompanyTypeForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanyTypes_Edit)]
        public async Task<GetSalesCompanyTypeForEditOutput> GetSalesCompanyTypeForEdit(EntityDto input)
        {
            var salesCompanyType = await _salesCompanyTypeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesCompanyTypeForEditOutput { SalesCompanyType = ObjectMapper.Map<CreateOrEditSalesCompanyTypeDto>(salesCompanyType) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesCompanyTypeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesCompanyTypes_Create)]
        protected virtual async Task Create(CreateOrEditSalesCompanyTypeDto input)
        {
            var salesCompanyType = ObjectMapper.Map<SalesCompanyType>(input);

            if (AbpSession.TenantId != null)
            {
                salesCompanyType.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesCompanyTypeRepository.InsertAsync(salesCompanyType);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanyTypes_Edit)]
        protected virtual async Task Update(CreateOrEditSalesCompanyTypeDto input)
        {
            var salesCompanyType = await _salesCompanyTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesCompanyType);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesCompanyTypes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesCompanyTypeRepository.DeleteAsync(input.Id);
        }

    }
}