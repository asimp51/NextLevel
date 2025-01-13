using GRC.BCM;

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
    [AbpAuthorize(AppPermissions.Pages_BCDependencies)]
    public class BCDependenciesAppService : GRCAppServiceBase, IBCDependenciesAppService
    {
        private readonly IRepository<BCDependency> _bcDependencyRepository;
        private readonly IRepository<BIProcess, int> _lookup_biProcessRepository;

        public BCDependenciesAppService(IRepository<BCDependency> bcDependencyRepository, IRepository<BIProcess, int> lookup_biProcessRepository)
        {
            _bcDependencyRepository = bcDependencyRepository;
            _lookup_biProcessRepository = lookup_biProcessRepository;

        }

        public async Task<PagedResultDto<GetBCDependencyForViewDto>> GetAll(GetAllBCDependenciesInput input)
        {

            var filteredBCDependencies = _bcDependencyRepository.GetAll()
                        .Include(e => e.BIProcessFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DependencyType.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Comments.Contains(input.Filter) || e.Processes.Contains(input.Filter) || e.Activity.Contains(input.Filter) || e.Vendors.Contains(input.Filter) || e.UpDepartments.Contains(input.Filter) || e.DNDepartments.Contains(input.Filter) || e.EActivity.Contains(input.Filter) || e.UActivity.Contains(input.Filter) || e.DActivity.Contains(input.Filter) || e.EComments.Contains(input.Filter) || e.DComments.Contains(input.Filter) || e.UComments.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DependencyTypeFilter), e => e.DependencyType == input.DependencyTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter), e => e.Comments == input.CommentsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ProcessesFilter), e => e.Processes == input.ProcessesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ActivityFilter), e => e.Activity == input.ActivityFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.VendorsFilter), e => e.Vendors == input.VendorsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UpDepartmentsFilter), e => e.UpDepartments == input.UpDepartmentsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DNDepartmentsFilter), e => e.DNDepartments == input.DNDepartmentsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EActivityFilter), e => e.EActivity == input.EActivityFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UActivityFilter), e => e.UActivity == input.UActivityFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DActivityFilter), e => e.DActivity == input.DActivityFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ECommentsFilter), e => e.EComments == input.ECommentsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DCommentsFilter), e => e.DComments == input.DCommentsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UCommentsFilter), e => e.UComments == input.UCommentsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BIProcessTitleFilter), e => e.BIProcessFk != null && e.BIProcessFk.Title == input.BIProcessTitleFilter);

            var pagedAndFilteredBCDependencies = filteredBCDependencies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcDependencies = from o in pagedAndFilteredBCDependencies
                                 join o1 in _lookup_biProcessRepository.GetAll() on o.BIProcessId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()

                                 select new
                                 {

                                     o.DependencyType,
                                     o.Description,
                                     o.Comments,
                                     o.Processes,
                                     o.Activity,
                                     o.Vendors,
                                     o.UpDepartments,
                                     o.DNDepartments,
                                     o.EActivity,
                                     o.UActivity,
                                     o.DActivity,
                                     o.EComments,
                                     o.DComments,
                                     o.UComments,
                                     Id = o.Id,
                                     BIProcessTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                                 };

            var totalCount = await filteredBCDependencies.CountAsync();

            var dbList = await bcDependencies.ToListAsync();
            var results = new List<GetBCDependencyForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCDependencyForViewDto()
                {
                    BCDependency = new BCDependencyDto
                    {

                        DependencyType = o.DependencyType,
                        Description = o.Description,
                        Comments = o.Comments,
                        Processes = o.Processes,
                        Activity = o.Activity,
                        Vendors = o.Vendors,
                        UpDepartments = o.UpDepartments,
                        DNDepartments = o.DNDepartments,
                        EActivity = o.EActivity,
                        UActivity = o.UActivity,
                        DActivity = o.DActivity,
                        EComments = o.EComments,
                        DComments = o.DComments,
                        UComments = o.UComments,
                        Id = o.Id,
                    },
                    BIProcessTitle = o.BIProcessTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCDependencyForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Edit)]
        public async Task<GetBCDependencyForEditOutput> GetBCDependencyForEdit(EntityDto input)
        {
            var bcDependency = await _bcDependencyRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCDependencyForEditOutput { BCDependency = ObjectMapper.Map<CreateOrEditBCDependencyDto>(bcDependency) };

            if (output.BCDependency.BIProcessId != null)
            {
                var _lookupBIProcess = await _lookup_biProcessRepository.FirstOrDefaultAsync((int)output.BCDependency.BIProcessId);
                output.BIProcessTitle = _lookupBIProcess?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCDependencyDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Create)]
        protected virtual async Task Create(CreateOrEditBCDependencyDto input)
        {
            var bcDependency = ObjectMapper.Map<BCDependency>(input);

            if (AbpSession.TenantId != null)
            {
                bcDependency.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcDependencyRepository.InsertAsync(bcDependency);

        }

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Edit)]
        protected virtual async Task Update(CreateOrEditBCDependencyDto input)
        {
            var bcDependency = await _bcDependencyRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcDependency);

        }

        [AbpAuthorize(AppPermissions.Pages_BCDependencies_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcDependencyRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BCDependencies)]
        public async Task<List<BCDependencyBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown()
        {
            return await _lookup_biProcessRepository.GetAll()
                .Select(biProcess => new BCDependencyBIProcessLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString()
                }).ToListAsync();
        }

    }
}