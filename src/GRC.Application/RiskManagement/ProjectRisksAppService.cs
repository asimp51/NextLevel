using GRC.Improvement;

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
using Abp.UI;
using GRC.Storage;
using Abp.Domain.Uow;

namespace GRC.RiskManagement
{
    public class ProjectRisksAppService : GRCAppServiceBase, IProjectRisksAppService
    {
        private readonly IRepository<ProjectRisk> _projectRiskRepository;
        private readonly IProjectRisksExcelExporter _projectRisksExcelExporter;
        private readonly IRepository<ProjectSubType, int> _lookup_projectSubTypeRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public ProjectRisksAppService(IUnitOfWorkManager unitOfWorkManager,IRepository<ProjectRisk> projectRiskRepository, IProjectRisksExcelExporter projectRisksExcelExporter, IRepository<ProjectSubType, int> lookup_projectSubTypeRepository)
        {
            _projectRiskRepository = projectRiskRepository;
            _projectRisksExcelExporter = projectRisksExcelExporter;
            _lookup_projectSubTypeRepository = lookup_projectSubTypeRepository;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task<PagedResultDto<GetProjectRiskForViewDto>> GetAll(GetAllProjectRisksInput input)
        {

            var filteredProjectRisks = _projectRiskRepository.GetAll()
                        .Include(e => e.ProjectSubTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectSubTypeTitleFilter), e => e.ProjectSubTypeFk != null && e.ProjectSubTypeFk.Title == input.ProjectSubTypeTitleFilter);

            var pagedAndFilteredProjectRisks = filteredProjectRisks
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var projectRisks = from o in pagedAndFilteredProjectRisks
                               join o1 in _lookup_projectSubTypeRepository.GetAll() on o.ProjectSubTypeId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()

                               select new
                               {

                                   o.Title,
                                   o.Description,
                                   Id = o.Id,
                                   ProjectSubTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                               };

            var totalCount = await filteredProjectRisks.CountAsync();

            var dbList = await projectRisks.ToListAsync();
            var results = new List<GetProjectRiskForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetProjectRiskForViewDto()
                {
                    ProjectRisk = new ProjectRiskDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    },
                    ProjectSubTypeTitle = o.ProjectSubTypeTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetProjectRiskForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskHazardForEditOutput> GetProjectRiskForView(string activity)
        {
            using (_unitOfWorkManager.Current.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                var projectSubType = await _lookup_projectSubTypeRepository.FirstOrDefaultAsync(c => c.Title.Equals(activity.Trim()));
                var projectRisk = await _projectRiskRepository.GetAllListAsync(c => c.ProjectSubTypeId == projectSubType.Id);

                var output = new GetRiskHazardForEditOutput { ProjectRisk = ObjectMapper.Map<List<ProjectRiskDto>>(projectRisk) };
                return output;

            }
            //if (output.ProjectRisk.ProjectSubTypeId != null)
            //{
            //    var _lookupProjectSubType = await _lookup_projectSubTypeRepository.FirstOrDefaultAsync((int)output.ProjectRisk.ProjectSubTypeId);
            //    output.ProjectSubTypeTitle = _lookupProjectSubType?.Title?.ToString();
            //}

        }

        public async Task<GetProjectRiskForEditOutput> GetProjectRiskForEdit(EntityDto input)
        {
            var projectRisk = await _projectRiskRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetProjectRiskForEditOutput { ProjectRisk = ObjectMapper.Map<CreateOrEditProjectRiskDto>(projectRisk) };

            if (output.ProjectRisk.ProjectSubTypeId != null)
            {
                var _lookupProjectSubType = await _lookup_projectSubTypeRepository.FirstOrDefaultAsync((int)output.ProjectRisk.ProjectSubTypeId);
                output.ProjectSubTypeTitle = _lookupProjectSubType?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditProjectRiskDto input)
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

        protected virtual async Task Create(CreateOrEditProjectRiskDto input)
        {
            var projectRisk = ObjectMapper.Map<ProjectRisk>(input);

            if (AbpSession.TenantId != null)
            {
                projectRisk.TenantId = (int?)AbpSession.TenantId;
            }

            await _projectRiskRepository.InsertAsync(projectRisk);

        }

        protected virtual async Task Update(CreateOrEditProjectRiskDto input)
        {
            var projectRisk = await _projectRiskRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, projectRisk);

        }

        public async Task Delete(EntityDto input)
        {
            await _projectRiskRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetProjectRisksToExcel(GetAllProjectRisksForExcelInput input)
        {

            var filteredProjectRisks = _projectRiskRepository.GetAll()
                        .Include(e => e.ProjectSubTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectSubTypeTitleFilter), e => e.ProjectSubTypeFk != null && e.ProjectSubTypeFk.Title == input.ProjectSubTypeTitleFilter);

            var query = (from o in filteredProjectRisks
                         join o1 in _lookup_projectSubTypeRepository.GetAll() on o.ProjectSubTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetProjectRiskForViewDto()
                         {
                             ProjectRisk = new ProjectRiskDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             },
                             ProjectSubTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                         });

            var projectRiskListDtos = await query.ToListAsync();

            return _projectRisksExcelExporter.ExportToFile(projectRiskListDtos);
        }

        public async Task<List<ProjectRiskProjectSubTypeLookupTableDto>> GetAllProjectSubTypeForTableDropdown()
        {
            return await _lookup_projectSubTypeRepository.GetAll()
                .Select(projectSubType => new ProjectRiskProjectSubTypeLookupTableDto
                {
                    Id = projectSubType.Id,
                    DisplayName = projectSubType == null || projectSubType.Title == null ? "" : projectSubType.Title.ToString()
                }).ToListAsync();
        }

    }
}