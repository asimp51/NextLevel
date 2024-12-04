//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.RiskManagement.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;
//using Abp.UI;
//using GRC.Storage;

//namespace GRC.RiskManagement
//{
//    [AbpAuthorize(AppPermissions.Pages_EstimatesLossValues)]
//    public class EstimatesLossValuesAppService : GRCAppServiceBase, IEstimatesLossValuesAppService
//    {
//        private readonly IRepository<EstimatesLossValue> _estimatesLossValueRepository;

//        public EstimatesLossValuesAppService(IRepository<EstimatesLossValue> estimatesLossValueRepository)
//        {
//            _estimatesLossValueRepository = estimatesLossValueRepository;

//        }

//        public async Task<PagedResultDto<GetEstimatesLossValueForViewDto>> GetAll(GetAllEstimatesLossValuesInput input)
//        {

//            var filteredEstimatesLossValues = _estimatesLossValueRepository.GetAll()
//                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
//                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
//                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
//                        .WhereIf(input.MinAmountFilter != null, e => e.Amount >= input.MinAmountFilter)
//                        .WhereIf(input.MaxAmountFilter != null, e => e.Amount <= input.MaxAmountFilter);

//            var pagedAndFilteredEstimatesLossValues = filteredEstimatesLossValues
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//            var estimatesLossValues = from o in pagedAndFilteredEstimatesLossValues
//                                      select new
//                                      {

//                                          o.Title,
//                                          o.Description,
//                                          o.Amount,
//                                          Id = o.Id
//                                      };

//            var totalCount = await filteredEstimatesLossValues.CountAsync();

//            var dbList = await estimatesLossValues.ToListAsync();
//            var results = new List<GetEstimatesLossValueForViewDto>();

//            foreach (var o in dbList)
//            {
//                var res = new GetEstimatesLossValueForViewDto()
//                {
//                    EstimatesLossValue = new EstimatesLossValueDto
//                    {

//                        Title = o.Title,
//                        Description = o.Description,
//                        Amount = o.Amount,
//                        Id = o.Id,
//                    }
//                };

//                results.Add(res);
//            }

//            return new PagedResultDto<GetEstimatesLossValueForViewDto>(
//                totalCount,
//                results
//            );

//        }

//        public async Task<GetEstimatesLossValueForViewDto> GetEstimatesLossValueForView(int id)
//        {
//            var estimatesLossValue = await _estimatesLossValueRepository.GetAsync(id);

//            var output = new GetEstimatesLossValueForViewDto { EstimatesLossValue = ObjectMapper.Map<EstimatesLossValueDto>(estimatesLossValue) };

//            return output;
//        }

//        [AbpAuthorize(AppPermissions.Pages_EstimatesLossValues_Edit)]
//        public async Task<GetEstimatesLossValueForEditOutput> GetEstimatesLossValueForEdit(EntityDto input)
//        {
//            var estimatesLossValue = await _estimatesLossValueRepository.FirstOrDefaultAsync(input.Id);

//            var output = new GetEstimatesLossValueForEditOutput { EstimatesLossValue = ObjectMapper.Map<CreateOrEditEstimatesLossValueDto>(estimatesLossValue) };

//            return output;
//        }

//        public async Task CreateOrEdit(CreateOrEditEstimatesLossValueDto input)
//        {
//            if (input.Id == null)
//            {
//                await Create(input);
//            }
//            else
//            {
//                await Update(input);
//            }
//        }

//        [AbpAuthorize(AppPermissions.Pages_EstimatesLossValues_Create)]
//        protected virtual async Task Create(CreateOrEditEstimatesLossValueDto input)
//        {
//            var estimatesLossValue = ObjectMapper.Map<EstimatesLossValue>(input);

//            if (AbpSession.TenantId != null)
//            {
//                estimatesLossValue.TenantId = (int?)AbpSession.TenantId;
//            }

//            await _estimatesLossValueRepository.InsertAsync(estimatesLossValue);

//        }

//        [AbpAuthorize(AppPermissions.Pages_EstimatesLossValues_Edit)]
//        protected virtual async Task Update(CreateOrEditEstimatesLossValueDto input)
//        {
//            var estimatesLossValue = await _estimatesLossValueRepository.FirstOrDefaultAsync((int)input.Id);
//            ObjectMapper.Map(input, estimatesLossValue);

//        }

//        [AbpAuthorize(AppPermissions.Pages_EstimatesLossValues_Delete)]
//        public async Task Delete(EntityDto input)
//        {
//            await _estimatesLossValueRepository.DeleteAsync(input.Id);
//        }

//    }
//}