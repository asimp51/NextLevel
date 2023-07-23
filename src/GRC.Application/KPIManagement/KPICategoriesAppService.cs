using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.KPIManagement.Exporting;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.KPIManagement
{
    [AbpAuthorize(AppPermissions.Pages_KPICategories)]
    public class KPICategoriesAppService : GRCAppServiceBase, IKPICategoriesAppService
    {
        private readonly IRepository<KPICategory> _kpiCategoryRepository;
        private readonly IKPICategoriesExcelExporter _kpiCategoriesExcelExporter;

        public KPICategoriesAppService(IRepository<KPICategory> kpiCategoryRepository, IKPICategoriesExcelExporter kpiCategoriesExcelExporter)
        {
            _kpiCategoryRepository = kpiCategoryRepository;
            _kpiCategoriesExcelExporter = kpiCategoriesExcelExporter;

        }

        public async Task<PagedResultDto<GetKPICategoryForViewDto>> GetAll(GetAllKPICategoriesInput input)
        {

            var filteredKPICategories = _kpiCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredKPICategories = filteredKPICategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var kpiCategories = from o in pagedAndFilteredKPICategories
                                select new
                                {

                                    o.Name,
                                    o.Description,
                                    Id = o.Id
                                };

            var totalCount = await filteredKPICategories.CountAsync();

            var dbList = await kpiCategories.ToListAsync();
            var results = new List<GetKPICategoryForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetKPICategoryForViewDto()
                {
                    KPICategory = new KPICategoryDto
                    {

                        Name = o.Name,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetKPICategoryForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetKPICategoryForViewDto> GetKPICategoryForView(int id)
        {
            var kpiCategory = await _kpiCategoryRepository.GetAsync(id);

            var output = new GetKPICategoryForViewDto { KPICategory = ObjectMapper.Map<KPICategoryDto>(kpiCategory) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_KPICategories_Edit)]
        public async Task<GetKPICategoryForEditOutput> GetKPICategoryForEdit(EntityDto input)
        {
            var kpiCategory = await _kpiCategoryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetKPICategoryForEditOutput { KPICategory = ObjectMapper.Map<CreateOrEditKPICategoryDto>(kpiCategory) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditKPICategoryDto input)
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

        [AbpAuthorize(AppPermissions.Pages_KPICategories_Create)]
        protected virtual async Task Create(CreateOrEditKPICategoryDto input)
        {
            var kpiCategory = ObjectMapper.Map<KPICategory>(input);

            if (AbpSession.TenantId != null)
            {
                kpiCategory.TenantId = (int?)AbpSession.TenantId;
            }

            await _kpiCategoryRepository.InsertAsync(kpiCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_KPICategories_Edit)]
        protected virtual async Task Update(CreateOrEditKPICategoryDto input)
        {
            var kpiCategory = await _kpiCategoryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, kpiCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_KPICategories_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _kpiCategoryRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetKPICategoriesToExcel(GetAllKPICategoriesForExcelInput input)
        {

            var filteredKPICategories = _kpiCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredKPICategories
                         select new GetKPICategoryForViewDto()
                         {
                             KPICategory = new KPICategoryDto
                             {
                                 Name = o.Name,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var kpiCategoryListDtos = await query.ToListAsync();

            return _kpiCategoriesExcelExporter.ExportToFile(kpiCategoryListDtos);
        }

    }
}