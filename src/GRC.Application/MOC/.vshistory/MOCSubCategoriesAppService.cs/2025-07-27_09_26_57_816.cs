using GRC.MOC;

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
    [AbpAuthorize(AppPermissions.Pages_MOCSubCategories)]
    public class MOCSubCategoriesAppService : GRCAppServiceBase, IMOCSubCategoriesAppService
    {
        private readonly IRepository<MOCSubCategory> _mocSubCategoryRepository;
        private readonly IRepository<MOCCategory, int> _lookup_mocCategoryRepository;

        public MOCSubCategoriesAppService(IRepository<MOCSubCategory> mocSubCategoryRepository, IRepository<MOCCategory, int> lookup_mocCategoryRepository)
        {
            _mocSubCategoryRepository = mocSubCategoryRepository;
            _lookup_mocCategoryRepository = lookup_mocCategoryRepository;

        }

        public async Task<PagedResultDto<GetMOCSubCategoryForViewDto>> GetAll(GetAllMOCSubCategoriesInput input)
        {

            var filteredMOCSubCategories = _mocSubCategoryRepository.GetAll()
                        .Include(e => e.MOCCategoryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.MOCCategoryTitleFilter), e => e.MOCCategoryFk != null && e.MOCCategoryFk.Title == input.MOCCategoryTitleFilter);

            var pagedAndFilteredMOCSubCategories = filteredMOCSubCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var mocSubCategories = from o in pagedAndFilteredMOCSubCategories
                                   join o1 in _lookup_mocCategoryRepository.GetAll() on o.MOCCategoryId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   select new
                                   {

                                       o.Title,
                                       o.Description,
                                       Id = o.Id,
                                       MOCCategoryTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                                   };

            var totalCount = await filteredMOCSubCategories.CountAsync();

            var dbList = await mocSubCategories.ToListAsync();
            var results = new List<GetMOCSubCategoryForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetMOCSubCategoryForViewDto()
                {
                    MOCSubCategory = new MOCSubCategoryDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    },
                    MOCCategoryTitle = o.MOCCategoryTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetMOCSubCategoryForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_MOCSubCategories_Edit)]
        public async Task<GetMOCSubCategoryForEditOutput> GetMOCSubCategoryForEdit(EntityDto input)
        {
            var mocSubCategory = await _mocSubCategoryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetMOCSubCategoryForEditOutput { MOCSubCategory = ObjectMapper.Map<CreateOrEditMOCSubCategoryDto>(mocSubCategory) };

            if (output.MOCSubCategory.MOCCategoryId != null)
            {
                var _lookupMOCCategory = await _lookup_mocCategoryRepository.FirstOrDefaultAsync((int)output.MOCSubCategory.MOCCategoryId);
                output.MOCCategoryTitle = _lookupMOCCategory?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditMOCSubCategoryDto input)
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

        [AbpAuthorize(AppPermissions.Pages_MOCSubCategories_Create)]
        protected virtual async Task Create(CreateOrEditMOCSubCategoryDto input)
        {
            var mocSubCategory = ObjectMapper.Map<MOCSubCategory>(input);

            if (AbpSession.TenantId != null)
            {
                mocSubCategory.TenantId = (int?)AbpSession.TenantId;
            }

            await _mocSubCategoryRepository.InsertAsync(mocSubCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_MOCSubCategories_Edit)]
        protected virtual async Task Update(CreateOrEditMOCSubCategoryDto input)
        {
            var mocSubCategory = await _mocSubCategoryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, mocSubCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_MOCSubCategories_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _mocSubCategoryRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_MOCSubCategories)]
        public async Task<List<MOCSubCategoryMOCCategoryLookupTableDto>> GetAllMOCCategoryForTableDropdown()
        {
            return await _lookup_mocCategoryRepository.GetAll()
                .Select(mocCategory => new MOCSubCategoryMOCCategoryLookupTableDto
                {
                    Id = mocCategory.Id,
                    DisplayName = mocCategory == null || mocCategory.Title == null ? "" : mocCategory.Title.ToString()
                }).ToListAsync();
        }

    }
}