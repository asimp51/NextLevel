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
    [AbpAuthorize(AppPermissions.Pages_BCMSTerms)]
    public class BCMSTermsAppService : GRCAppServiceBase, IBCMSTermsAppService
    {
        private readonly IRepository<BCMSTerm> _bcmsTermRepository;

        public BCMSTermsAppService(IRepository<BCMSTerm> bcmsTermRepository)
        {
            _bcmsTermRepository = bcmsTermRepository;

        }

        public async Task<PagedResultDto<GetBCMSTermForViewDto>> GetAll(GetAllBCMSTermsInput input)
        {

            var filteredBCMSTerms = _bcmsTermRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Term.Contains(input.Filter) || e.Abbreviation.Contains(input.Filter) || e.Explanation.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TermFilter), e => e.Term == input.TermFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AbbreviationFilter), e => e.Abbreviation == input.AbbreviationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ExplanationFilter), e => e.Explanation == input.ExplanationFilter);

            var pagedAndFilteredBCMSTerms = filteredBCMSTerms
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcmsTerms = from o in pagedAndFilteredBCMSTerms
                            select new
                            {

                                o.Term,
                                o.Abbreviation,
                                o.Explanation,
                                Id = o.Id
                            };

            var totalCount = await filteredBCMSTerms.CountAsync();

            var dbList = await bcmsTerms.ToListAsync();
            var results = new List<GetBCMSTermForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCMSTermForViewDto()
                {
                    BCMSTerm = new BCMSTermDto
                    {

                        Term = o.Term,
                        Abbreviation = o.Abbreviation,
                        Explanation = o.Explanation,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCMSTermForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCMSTerms_Edit)]
        public async Task<GetBCMSTermForEditOutput> GetBCMSTermForEdit(EntityDto input)
        {
            var bcmsTerm = await _bcmsTermRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCMSTermForEditOutput { BCMSTerm = ObjectMapper.Map<CreateOrEditBCMSTermDto>(bcmsTerm) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCMSTermDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BCMSTerms_Create)]
        protected virtual async Task Create(CreateOrEditBCMSTermDto input)
        {
            var bcmsTerm = ObjectMapper.Map<BCMSTerm>(input);

            if (AbpSession.TenantId != null)
            {
                bcmsTerm.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcmsTermRepository.InsertAsync(bcmsTerm);

        }

        [AbpAuthorize(AppPermissions.Pages_BCMSTerms_Edit)]
        protected virtual async Task Update(CreateOrEditBCMSTermDto input)
        {
            var bcmsTerm = await _bcmsTermRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcmsTerm);

        }

        [AbpAuthorize(AppPermissions.Pages_BCMSTerms_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcmsTermRepository.DeleteAsync(input.Id);
        }

    }
}