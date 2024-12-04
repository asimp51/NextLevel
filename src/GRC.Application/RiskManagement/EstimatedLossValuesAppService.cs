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
    [AbpAuthorize(AppPermissions.Pages_EstimatedLossValues)]
    public class EstimatedLossValuesAppService : GRCAppServiceBase, IEstimatedLossValuesAppService
    {
        private readonly IRepository<EstimatedLossValue> _estimatedLossValueRepository;

        public EstimatedLossValuesAppService(IRepository<EstimatedLossValue> estimatedLossValueRepository)
        {
            _estimatedLossValueRepository = estimatedLossValueRepository;

        }

        public async Task<PagedResultDto<GetEstimatedLossValueForViewDto>> GetAll(GetAllEstimatedLossValuesInput input)
        {

            var filteredEstimatedLossValues = _estimatedLossValueRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.MinAmountFilter != null, e => e.Amount >= input.MinAmountFilter)
                        .WhereIf(input.MaxAmountFilter != null, e => e.Amount <= input.MaxAmountFilter);

            var pagedAndFilteredEstimatedLossValues = filteredEstimatedLossValues
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var estimatedLossValues = from o in pagedAndFilteredEstimatedLossValues
                                      select new
                                      {

                                          o.Title,
                                          o.Description,
                                          o.Amount,
                                          Id = o.Id
                                      };

            var totalCount = await filteredEstimatedLossValues.CountAsync();

            var dbList = await estimatedLossValues.ToListAsync();
            var results = new List<GetEstimatedLossValueForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetEstimatedLossValueForViewDto()
                {
                    EstimatedLossValue = new EstimatedLossValueDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Amount = o.Amount,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetEstimatedLossValueForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetEstimatedLossValueForViewDto> GetEstimatedLossValueForView(int id)
        {
            var estimatedLossValue = await _estimatedLossValueRepository.GetAsync(id);

            var output = new GetEstimatedLossValueForViewDto { EstimatedLossValue = ObjectMapper.Map<EstimatedLossValueDto>(estimatedLossValue) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_EstimatedLossValues_Edit)]
        public async Task<GetEstimatedLossValueForEditOutput> GetEstimatedLossValueForEdit(EntityDto input)
        {
            var estimatedLossValue = await _estimatedLossValueRepository.FirstOrDefaultAsync(input.Id);
            var Tenant = await TenantManager.GetByIdAsync((int)AbpSession.TenantId);
            var output = new GetEstimatedLossValueForEditOutput { EstimatedLossValue = ObjectMapper.Map<CreateOrEditEstimatedLossValueDto>(estimatedLossValue) };
            output.EstimatedLossValue.Currency= output.EstimatedLossValue.Currencies.FirstOrDefault(c => c.Value == Tenant.Currency.ToString())?.Text;
            return output;
        }

        public async Task CreateOrEdit(CreateOrEditEstimatedLossValueDto input)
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

        [AbpAuthorize(AppPermissions.Pages_EstimatedLossValues_Create)]
        protected virtual async Task Create(CreateOrEditEstimatedLossValueDto input)
        {
            var estimatedLossValue = ObjectMapper.Map<EstimatedLossValue>(input);

            if (AbpSession.TenantId != null)
            {
                estimatedLossValue.TenantId = (int?)AbpSession.TenantId;
            }

            await _estimatedLossValueRepository.InsertAsync(estimatedLossValue);

        }

        [AbpAuthorize(AppPermissions.Pages_EstimatedLossValues_Edit)]
        protected virtual async Task Update(CreateOrEditEstimatedLossValueDto input)
        {
            var estimatedLossValue = await _estimatedLossValueRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, estimatedLossValue);

        }

        [AbpAuthorize(AppPermissions.Pages_EstimatedLossValues_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _estimatedLossValueRepository.DeleteAsync(input.Id);
        }

    }
}