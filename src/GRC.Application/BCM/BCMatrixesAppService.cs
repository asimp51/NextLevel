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
    [AbpAuthorize(AppPermissions.Pages_BCMatrixes)]
    public class BCMatrixesAppService : GRCAppServiceBase, IBCMatrixesAppService
    {
        private readonly IRepository<BCMatrix> _bcMatrixRepository;

        public BCMatrixesAppService(IRepository<BCMatrix> bcMatrixRepository)
        {
            _bcMatrixRepository = bcMatrixRepository;

        }

        public async Task<PagedResultDto<GetBCMatrixForViewDto>> GetAll(GetAllBCMatrixesInput input)
        {

            var filteredBCMatrixes = _bcMatrixRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.JsonData.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.JsonDataFilter), e => e.JsonData == input.JsonDataFilter);

            var pagedAndFilteredBCMatrixes = filteredBCMatrixes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcMatrixes = from o in pagedAndFilteredBCMatrixes
                             select new
                             {

                                 o.Title,
                                 o.JsonData,
                                 Id = o.Id
                             };

            var totalCount = await filteredBCMatrixes.CountAsync();

            var dbList = await bcMatrixes.ToListAsync();
            var results = new List<GetBCMatrixForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCMatrixForViewDto()
                {
                    BCMatrix = new BCMatrixDto
                    {

                        Title = o.Title,
                        JsonData = o.JsonData,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCMatrixForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCMatrixes_Edit)]
        public async Task<GetBCMatrixForEditOutput> GetBCMatrixForEdit(EntityDto input)
        {
            var bcMatrix = await _bcMatrixRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCMatrixForEditOutput { BCMatrix = ObjectMapper.Map<CreateOrEditBCMatrixDto>(bcMatrix) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCMatrixDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BCMatrixes_Create)]
        protected virtual async Task Create(CreateOrEditBCMatrixDto input)
        {
            var bcMatrix = ObjectMapper.Map<BCMatrix>(input);

            if (AbpSession.TenantId != null)
            {
                bcMatrix.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcMatrixRepository.InsertAsync(bcMatrix);

        }

        [AbpAuthorize(AppPermissions.Pages_BCMatrixes_Edit)]
        protected virtual async Task Update(CreateOrEditBCMatrixDto input)
        {
            var bcMatrix = await _bcMatrixRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcMatrix);

        }

        [AbpAuthorize(AppPermissions.Pages_BCMatrixes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcMatrixRepository.DeleteAsync(input.Id);
        }

    }
}