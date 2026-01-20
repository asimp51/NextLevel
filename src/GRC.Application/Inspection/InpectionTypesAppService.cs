using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.Inspection
{
    [AbpAuthorize(AppPermissions.Pages_InpectionTypes)]
    public class InpectionTypesAppService : GRCAppServiceBase, IInpectionTypesAppService
    {
        private readonly IRepository<InpectionType> _inpectionTypeRepository;

        public InpectionTypesAppService(IRepository<InpectionType> inpectionTypeRepository)
        {
            _inpectionTypeRepository = inpectionTypeRepository;

        }

        public async Task<PagedResultDto<GetInpectionTypeForViewDto>> GetAll(GetAllInpectionTypesInput input)
        {

            var filteredInpectionTypes = _inpectionTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredInpectionTypes = filteredInpectionTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var inpectionTypes = from o in pagedAndFilteredInpectionTypes
                                 select new
                                 {

                                     o.Title,
                                     o.Description,
                                     Id = o.Id
                                 };

            var totalCount = await filteredInpectionTypes.CountAsync();

            var dbList = await inpectionTypes.ToListAsync();
            var results = new List<GetInpectionTypeForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetInpectionTypeForViewDto()
                {
                    InpectionType = new InpectionTypeDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetInpectionTypeForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_InpectionTypes_Edit)]
        public async Task<GetInpectionTypeForEditOutput> GetInpectionTypeForEdit(EntityDto input)
        {
            var inpectionType = await _inpectionTypeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetInpectionTypeForEditOutput { InpectionType = ObjectMapper.Map<CreateOrEditInpectionTypeDto>(inpectionType) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditInpectionTypeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_InpectionTypes_Create)]
        protected virtual async Task Create(CreateOrEditInpectionTypeDto input)
        {
            var inpectionType = ObjectMapper.Map<InpectionType>(input);

            if (AbpSession.TenantId != null)
            {
                inpectionType.TenantId = (int?)AbpSession.TenantId;
            }

            await _inpectionTypeRepository.InsertAsync(inpectionType);

        }

        [AbpAuthorize(AppPermissions.Pages_InpectionTypes_Edit)]
        protected virtual async Task Update(CreateOrEditInpectionTypeDto input)
        {
            var inpectionType = await _inpectionTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, inpectionType);

        }

        [AbpAuthorize(AppPermissions.Pages_InpectionTypes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _inpectionTypeRepository.DeleteAsync(input.Id);
        }

    }
}