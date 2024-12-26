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
    [AbpAuthorize(AppPermissions.Pages_BusinessImpacts)]
    public class BusinessImpactsAppService : GRCAppServiceBase, IBusinessImpactsAppService
    {
        private readonly IRepository<BusinessImpact> _businessImpactRepository;

        public BusinessImpactsAppService(IRepository<BusinessImpact> businessImpactRepository)
        {
            _businessImpactRepository = businessImpactRepository;

        }

        public async Task<PagedResultDto<GetBusinessImpactForViewDto>> GetAll(GetAllBusinessImpactsInput input)
        {

            var filteredBusinessImpacts = _businessImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Methodology.Contains(input.Filter) || e.Purpose.Contains(input.Filter) || e.Steps.Contains(input.Filter) || e.OrganizationUnits.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinNextReviewDateFilter != null, e => e.NextReviewDate >= input.MinNextReviewDateFilter)
                        .WhereIf(input.MaxNextReviewDateFilter != null, e => e.NextReviewDate <= input.MaxNextReviewDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.MethodologyFilter), e => e.Methodology == input.MethodologyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PurposeFilter), e => e.Purpose == input.PurposeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.StepsFilter), e => e.Steps == input.StepsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitsFilter), e => e.OrganizationUnits == input.OrganizationUnitsFilter);

            var pagedAndFilteredBusinessImpacts = filteredBusinessImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var businessImpacts = from o in pagedAndFilteredBusinessImpacts
                                  select new
                                  {

                                      o.Title,
                                      o.NextReviewDate,
                                      o.Methodology,
                                      o.Purpose,
                                      o.Steps,
                                      o.OrganizationUnits,
                                      Id = o.Id
                                  };

            var totalCount = await filteredBusinessImpacts.CountAsync();

            var dbList = await businessImpacts.ToListAsync();
            var results = new List<GetBusinessImpactForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBusinessImpactForViewDto()
                {
                    BusinessImpact = new BusinessImpactDto
                    {

                        Title = o.Title,
                        NextReviewDate = o.NextReviewDate,
                        Methodology = o.Methodology,
                        Purpose = o.Purpose,
                        Steps = o.Steps,
                        OrganizationUnits = o.OrganizationUnits,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBusinessImpactForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Edit)]
        public async Task<GetBusinessImpactForEditOutput> GetBusinessImpactForEdit(EntityDto input)
        {
            var businessImpact = await _businessImpactRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBusinessImpactForEditOutput { BusinessImpact = ObjectMapper.Map<CreateOrEditBusinessImpactDto>(businessImpact) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBusinessImpactDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Create)]
        protected virtual async Task Create(CreateOrEditBusinessImpactDto input)
        {
            var businessImpact = ObjectMapper.Map<BusinessImpact>(input);

            if (AbpSession.TenantId != null)
            {
                businessImpact.TenantId = (int?)AbpSession.TenantId;
            }

            await _businessImpactRepository.InsertAsync(businessImpact);

        }

        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Edit)]
        protected virtual async Task Update(CreateOrEditBusinessImpactDto input)
        {
            var businessImpact = await _businessImpactRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, businessImpact);

        }

        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _businessImpactRepository.DeleteAsync(input.Id);
        }

    }
}