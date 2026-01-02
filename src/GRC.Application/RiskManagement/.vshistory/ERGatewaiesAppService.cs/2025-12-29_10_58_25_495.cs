using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.RiskManagement
{
    [AbpAuthorize(AppPermissions.Pages_ERGatewaies)]
    public class ERGatewaiesAppService : GRCAppServiceBase, IERGatewaiesAppService
    {
        private readonly IRepository<ERGateway> _erGatewayRepository;

        public ERGatewaiesAppService(IRepository<ERGateway> erGatewayRepository)
        {
            _erGatewayRepository = erGatewayRepository;

        }

        public async Task<PagedResultDto<GetERGatewayForViewDto>> GetAll(GetAllERGatewaiesInput input)
        {

            var filteredERGatewaies = _erGatewayRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Category.Contains(input.Filter) || e.JsonQuestions.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CategoryFilter), e => e.Category == input.CategoryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.JsonQuestionsFilter), e => e.JsonQuestions == input.JsonQuestionsFilter)
                        .WhereIf(input.IsPublishFilter.HasValue && input.IsPublishFilter > -1, e => (input.IsPublishFilter == 1 && e.IsPublish) || (input.IsPublishFilter == 0 && !e.IsPublish));

            var pagedAndFilteredERGatewaies = filteredERGatewaies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var erGatewaies = from o in pagedAndFilteredERGatewaies
                              select new
                              {

                                  o.Category,
                                  o.JsonQuestions,
                                  o.IsPublish,
                                  Id = o.Id
                              };

            var totalCount = await filteredERGatewaies.CountAsync();

            var dbList = await erGatewaies.ToListAsync();
            var results = new List<GetERGatewayForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetERGatewayForViewDto()
                {
                    ERGateway = new ERGatewayDto
                    {

                        Category = o.Category,
                        JsonQuestions = o.JsonQuestions,
                        IsPublish = o.IsPublish,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetERGatewayForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_ERGatewaies_Edit)]
        public async Task<GetERGatewayForEditOutput> GetERGatewayForEdit(EntityDto input)
        {
            var erGateway = await _erGatewayRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetERGatewayForEditOutput { ERGateway = ObjectMapper.Map<CreateOrEditERGatewayDto>(erGateway) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditERGatewayDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ERGatewaies_Create)]
        protected virtual async Task Create(CreateOrEditERGatewayDto input)
        {
            var erGateway = ObjectMapper.Map<ERGateway>(input);

            if (AbpSession.TenantId != null)
            {
                erGateway.TenantId = (int?)AbpSession.TenantId;
            }

            await _erGatewayRepository.InsertAsync(erGateway);

        }

        [AbpAuthorize(AppPermissions.Pages_ERGatewaies_Edit)]
        protected virtual async Task Update(CreateOrEditERGatewayDto input)
        {
            var erGateway = await _erGatewayRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, erGateway);

        }

        [AbpAuthorize(AppPermissions.Pages_ERGatewaies_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _erGatewayRepository.DeleteAsync(input.Id);
        }

    }
}