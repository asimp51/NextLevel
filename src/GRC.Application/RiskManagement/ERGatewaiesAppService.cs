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
                        .WhereIf(input.IsPublishFilter.HasValue && input.IsPublishFilter > -1, e => (input.IsPublishFilter == 1 && e.IsPublish) || (input.IsPublishFilter == 0 && !e.IsPublish))
                        .WhereIf(input.OrganizationUnitId.HasValue, e => e.OrganizationUnitId == input.OrganizationUnitId);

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

        protected virtual async Task Create(CreateOrEditERGatewayDto input)
        {
            var erGateway = ObjectMapper.Map<ERGateway>(input);

            if (AbpSession.TenantId != null)
            {
                erGateway.TenantId = (int?)AbpSession.TenantId;
            }

            await _erGatewayRepository.InsertAsync(erGateway);

        }

        protected virtual async Task Update(CreateOrEditERGatewayDto input)
        {
            var erGateway = await _erGatewayRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, erGateway);

        }

        public async Task Delete(EntityDto input)
        {
            await _erGatewayRepository.DeleteAsync(input.Id);
        }

        public async Task<List<ERGatewayDto>> GetByOrganizationUnitId(long organizationUnitId)
        {
            var erGateways = await _erGatewayRepository.GetAll()
                .Where(e => e.OrganizationUnitId == organizationUnitId)
                .OrderBy(e => e.Id)
                .ToListAsync();

            return ObjectMapper.Map<List<ERGatewayDto>>(erGateways);
        }

        public async Task SaveBulk(SaveERGatewayBulkInput input)
        {
            // Delete existing records for this organization
            var existingRecords = await _erGatewayRepository.GetAll()
                .Where(e => e.OrganizationUnitId == input.OrganizationUnitId)
                .ToListAsync();

            foreach (var record in existingRecords)
            {
                await _erGatewayRepository.DeleteAsync(record.Id);
            }

            // Insert new records
            foreach (var dto in input.ERGateways)
            {
                var erGateway = ObjectMapper.Map<ERGateway>(dto);
                erGateway.OrganizationUnitId = input.OrganizationUnitId;

                if (AbpSession.TenantId != null)
                {
                    erGateway.TenantId = (int?)AbpSession.TenantId;
                }

                await _erGatewayRepository.InsertAsync(erGateway);
            }
        }

        public async Task InitializeTemplateIfNeeded(long organizationUnitId)
        {
            var existingCount = await _erGatewayRepository.GetAll()
                .Where(e => e.OrganizationUnitId == organizationUnitId)
                .CountAsync();

            if (existingCount == 0)
            {
                // Create 3 template categories
                var templates = GetDefaultTemplates();

                foreach (var template in templates)
                {
                    var erGateway = new ERGateway
                    {
                        Category = template.Category,
                        JsonQuestions = template.JsonQuestions,
                        IsPublish = false,
                        OrganizationUnitId = organizationUnitId,
                        TenantId = AbpSession.TenantId
                    };

                    await _erGatewayRepository.InsertAsync(erGateway);
                }
            }
        }

        private List<CreateOrEditERGatewayDto> GetDefaultTemplates()
        {
            return new List<CreateOrEditERGatewayDto>
            {
                new CreateOrEditERGatewayDto
                {
                    Category = "IMPACT (Impact Severity)",
                    JsonQuestions = "[\"Fatality/safety incident\",\"Financial loss > $X\",\"Environmental damage\",\"Critical halt > 24h\",\"Major reputational damage\"]",
                    IsPublish = false
                },
                new CreateOrEditERGatewayDto
                {
                    Category = "REACH (Organizational Reach)",
                    JsonQuestions = "[\"Multiple departments\",\"Multiple locations/countries\",\"Third parties at scale\",\"Strategic goals affected\"]",
                    IsPublish = false
                },
                new CreateOrEditERGatewayDto
                {
                    Category = "ATTENTION (Regulatory & Leadership)",
                    JsonQuestions = "[\"Mandatory reporting\",\"Board notification required\",\"Legal/license implications\",\"Executive review needed\"]",
                    IsPublish = false
                }
            };
        }

    }
}