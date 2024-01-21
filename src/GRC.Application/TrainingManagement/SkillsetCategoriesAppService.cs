using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.TrainingManagement.Exporting;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.TrainingManagement
{
    [AbpAuthorize(AppPermissions.Pages_SkillsetCategories)]
    public class SkillsetCategoriesAppService : GRCAppServiceBase, ISkillsetCategoriesAppService
    {
        private readonly IRepository<SkillsetCategory> _skillsetCategoryRepository;
        private readonly ISkillsetCategoriesExcelExporter _skillsetCategoriesExcelExporter;

        public SkillsetCategoriesAppService(IRepository<SkillsetCategory> skillsetCategoryRepository, ISkillsetCategoriesExcelExporter skillsetCategoriesExcelExporter)
        {
            _skillsetCategoryRepository = skillsetCategoryRepository;
            _skillsetCategoriesExcelExporter = skillsetCategoriesExcelExporter;

        }

        public async Task<PagedResultDto<GetSkillsetCategoryForViewDto>> GetAll(GetAllSkillsetCategoriesInput input)
        {

            var filteredSkillsetCategories = _skillsetCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredSkillsetCategories = filteredSkillsetCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillsetCategories = from o in pagedAndFilteredSkillsetCategories
                                     select new
                                     {

                                         o.Title,
                                         o.Description,
                                         Id = o.Id
                                     };

            var totalCount = await filteredSkillsetCategories.CountAsync();

            var dbList = await skillsetCategories.ToListAsync();
            var results = new List<GetSkillsetCategoryForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSkillsetCategoryForViewDto()
                {
                    SkillsetCategory = new SkillsetCategoryDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSkillsetCategoryForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSkillsetCategoryForViewDto> GetSkillsetCategoryForView(int id)
        {
            var skillsetCategory = await _skillsetCategoryRepository.GetAsync(id);

            var output = new GetSkillsetCategoryForViewDto { SkillsetCategory = ObjectMapper.Map<SkillsetCategoryDto>(skillsetCategory) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_SkillsetCategories_Edit)]
        public async Task<GetSkillsetCategoryForEditOutput> GetSkillsetCategoryForEdit(EntityDto input)
        {
            var skillsetCategory = await _skillsetCategoryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSkillsetCategoryForEditOutput { SkillsetCategory = ObjectMapper.Map<CreateOrEditSkillsetCategoryDto>(skillsetCategory) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSkillsetCategoryDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SkillsetCategories_Create)]
        protected virtual async Task Create(CreateOrEditSkillsetCategoryDto input)
        {
            var skillsetCategory = ObjectMapper.Map<SkillsetCategory>(input);

            if (AbpSession.TenantId != null)
            {
                skillsetCategory.TenantId = (int?)AbpSession.TenantId;
            }

            await _skillsetCategoryRepository.InsertAsync(skillsetCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_SkillsetCategories_Edit)]
        protected virtual async Task Update(CreateOrEditSkillsetCategoryDto input)
        {
            var skillsetCategory = await _skillsetCategoryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, skillsetCategory);

        }

        [AbpAuthorize(AppPermissions.Pages_SkillsetCategories_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _skillsetCategoryRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSkillsetCategoriesToExcel(GetAllSkillsetCategoriesForExcelInput input)
        {

            var filteredSkillsetCategories = _skillsetCategoryRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredSkillsetCategories
                         select new GetSkillsetCategoryForViewDto()
                         {
                             SkillsetCategory = new SkillsetCategoryDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var skillsetCategoryListDtos = await query.ToListAsync();

            return _skillsetCategoriesExcelExporter.ExportToFile(skillsetCategoryListDtos);
        }

    }
}