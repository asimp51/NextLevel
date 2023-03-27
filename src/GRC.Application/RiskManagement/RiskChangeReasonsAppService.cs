

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Exporting;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.RiskManagement
{
    [AbpAuthorize(AppPermissions.Pages_RiskChangeReasons)]
    public class RiskChangeReasonsAppService : GRCAppServiceBase, IRiskChangeReasonsAppService
    {
        private readonly IRepository<RiskChangeReason> _riskChangeReasonRepository;
        private readonly IRiskChangeReasonsExcelExporter _riskChangeReasonsExcelExporter;


        public RiskChangeReasonsAppService(IRepository<RiskChangeReason> riskChangeReasonRepository, IRiskChangeReasonsExcelExporter riskChangeReasonsExcelExporter)
        {
            _riskChangeReasonRepository = riskChangeReasonRepository;
            _riskChangeReasonsExcelExporter = riskChangeReasonsExcelExporter;

        }

        public async Task<PagedResultDto<GetRiskChangeReasonForViewDto>> GetAll(GetAllRiskChangeReasonsInput input)
        {

            var filteredRiskChangeReasons = _riskChangeReasonRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredRiskChangeReasons = filteredRiskChangeReasons
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskChangeReasons = from o in pagedAndFilteredRiskChangeReasons
                                    select new GetRiskChangeReasonForViewDto()
                                    {
                                        RiskChangeReason = new RiskChangeReasonDto
                                        {
                                            Title = o.Title,
                                            Description = o.Description,
                                            Id = o.Id
                                        }
                                    };

            var totalCount = await filteredRiskChangeReasons.CountAsync();

            return new PagedResultDto<GetRiskChangeReasonForViewDto>(
                totalCount,
                await riskChangeReasons.ToListAsync()
            );
        }

        public async Task<GetRiskChangeReasonForViewDto> GetRiskChangeReasonForView(int id)
        {
            var riskChangeReason = await _riskChangeReasonRepository.GetAsync(id);

            var output = new GetRiskChangeReasonForViewDto { RiskChangeReason = ObjectMapper.Map<RiskChangeReasonDto>(riskChangeReason) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_RiskChangeReasons_Edit)]
        public async Task<GetRiskChangeReasonForEditOutput> GetRiskChangeReasonForEdit(EntityDto input)
        {
            var riskChangeReason = await _riskChangeReasonRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskChangeReasonForEditOutput { RiskChangeReason = ObjectMapper.Map<CreateOrEditRiskChangeReasonDto>(riskChangeReason) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskChangeReasonDto input)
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

        [AbpAuthorize(AppPermissions.Pages_RiskChangeReasons_Create)]
        protected virtual async Task Create(CreateOrEditRiskChangeReasonDto input)
        {
            var riskChangeReason = ObjectMapper.Map<RiskChangeReason>(input);


            if (AbpSession.TenantId != null)
            {
                riskChangeReason.TenantId = (int?)AbpSession.TenantId;
            }


            await _riskChangeReasonRepository.InsertAsync(riskChangeReason);
        }

        [AbpAuthorize(AppPermissions.Pages_RiskChangeReasons_Edit)]
        protected virtual async Task Update(CreateOrEditRiskChangeReasonDto input)
        {
            var riskChangeReason = await _riskChangeReasonRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskChangeReason);
        }

        [AbpAuthorize(AppPermissions.Pages_RiskChangeReasons_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _riskChangeReasonRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskChangeReasonsToExcel(GetAllRiskChangeReasonsForExcelInput input)
        {

            var filteredRiskChangeReasons = _riskChangeReasonRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredRiskChangeReasons
                         select new GetRiskChangeReasonForViewDto()
                         {
                             RiskChangeReason = new RiskChangeReasonDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });


            var riskChangeReasonListDtos = await query.ToListAsync();

            return _riskChangeReasonsExcelExporter.ExportToFile(riskChangeReasonListDtos);
        }


    }
}