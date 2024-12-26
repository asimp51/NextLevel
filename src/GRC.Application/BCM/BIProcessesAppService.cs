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
    [AbpAuthorize(AppPermissions.Pages_BIProcesses)]
    public class BIProcessesAppService : GRCAppServiceBase, IBIProcessesAppService
    {
        private readonly IRepository<BIProcess> _biProcessRepository;

        public BIProcessesAppService(IRepository<BIProcess> biProcessRepository)
        {
            _biProcessRepository = biProcessRepository;

        }

        public async Task<PagedResultDto<GetBIProcessForViewDto>> GetAll(GetAllBIProcessesInput input)
        {

            var filteredBIProcesses = _biProcessRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredBIProcesses = filteredBIProcesses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biProcesses = from o in pagedAndFilteredBIProcesses
                              select new
                              {

                                  o.Title,
                                  o.Description,
                                  Id = o.Id
                              };

            var totalCount = await filteredBIProcesses.CountAsync();

            var dbList = await biProcesses.ToListAsync();
            var results = new List<GetBIProcessForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBIProcessForViewDto()
                {
                    BIProcess = new BIProcessDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBIProcessForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BIProcesses_Edit)]
        public async Task<GetBIProcessForEditOutput> GetBIProcessForEdit(EntityDto input)
        {
            var biProcess = await _biProcessRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBIProcessForEditOutput { BIProcess = ObjectMapper.Map<CreateOrEditBIProcessDto>(biProcess) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBIProcessDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BIProcesses_Create)]
        protected virtual async Task Create(CreateOrEditBIProcessDto input)
        {
            var biProcess = ObjectMapper.Map<BIProcess>(input);

            if (AbpSession.TenantId != null)
            {
                biProcess.TenantId = (int?)AbpSession.TenantId;
            }

            await _biProcessRepository.InsertAsync(biProcess);

        }

        [AbpAuthorize(AppPermissions.Pages_BIProcesses_Edit)]
        protected virtual async Task Update(CreateOrEditBIProcessDto input)
        {
            var biProcess = await _biProcessRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, biProcess);

        }

        [AbpAuthorize(AppPermissions.Pages_BIProcesses_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _biProcessRepository.DeleteAsync(input.Id);
        }

    }
}