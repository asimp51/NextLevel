using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MOC.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.MOC
{
    [AbpAuthorize(AppPermissions.Pages_MOCCategories)]
    public class MOCCategoriesAppService : GRCAppServiceBase, IMOCCategoriesAppService
    {
        private readonly IRepository<MOCCategory> _mocCategoryRepository;

        public MOCCategoriesAppService(IRepository<MOCCategory> mocCategoryRepository)
        {
            _mocCategoryRepository = mocCategoryRepository;

        }

        public async Task<PagedResultDto<GetMOCCategoryForViewDto>> GetAll(GetAllMOCCategoriesInput input)
        {

            var filteredMOCCategories = _mocCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredMOCCategories = filteredMOCCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var mocCategories = from o in pagedAndFilteredMOCCategories
                                select new
                                {

                                    o.Title,
                                    o.Description,
                                    Id = o.Id
                                };

            var totalCount = await filteredMOCCategories.CountAsync();

            var dbList = await mocCategories.ToListAsync();
            var results = new List<GetMOCCategoryForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetMOCCategoryForViewDto()
                {
                    MOCCategory = new MOCCategoryDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetMOCCategoryForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_MOCCategories_Edit)]
        public async Task<GetMOCCategoryForEditOutput> GetMOCCategoryForEdit(EntityDto input)
        {
            var mocCategory = await _mocCategoryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetMOCCategoryForEditOutput { MOCCategory = ObjectMapper.Map<CreateOrEditMOCCategoryDto>(mocCategory) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditMOCCategoryDto input)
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

        [AbpAuthorize(AppPermissions.Pages_MOCCategories_Create)]
        protected virtual async Task Create(CreateOrEditMOCCategoryDto input)
        {
            var mocCategory = ObjectMapper.Map<MOCCategory>(input);

            if (AbpSession.TenantId != null)
            {
                mocCategory.TenantId = (int?)AbpSession.TenantId;
            }

            await _mocCategoryRepository.InsertAsync(mocCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_MOCCategories_Edit)]
        protected virtual async Task Update(CreateOrEditMOCCategoryDto input)
        {
            var mocCategory = await _mocCategoryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, mocCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_MOCCategories_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _mocCategoryRepository.DeleteAsync(input.Id);
        }

    }
}