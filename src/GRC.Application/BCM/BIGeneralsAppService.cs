using GRC.Authorization.Users;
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
    [AbpAuthorize(AppPermissions.Pages_BIGenerals)]
    public class BIGeneralsAppService : GRCAppServiceBase, IBIGeneralsAppService
    {
        private readonly IRepository<BIGeneral> _biGeneralRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<BIProcess, int> _lookup_biProcessRepository;

        public BIGeneralsAppService(IRepository<BIGeneral> biGeneralRepository, IRepository<User, long> lookup_userRepository, IRepository<BIProcess, int> lookup_biProcessRepository)
        {
            _biGeneralRepository = biGeneralRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_biProcessRepository = lookup_biProcessRepository;

        }

        public async Task<PagedResultDto<GetBIGeneralForViewDto>> GetAll(GetAllBIGeneralsInput input)
        {

            var filteredBIGenerals = _biGeneralRepository.GetAll()
                        .Include(e => e.ProcessOwnerFk)
                        .Include(e => e.BIProcessFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.PeakPeriod.Contains(input.Filter) || e.MinimumLevel.Contains(input.Filter) || e.PrimaryLocation.Contains(input.Filter) || e.Teams.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PeakPeriodFilter), e => e.PeakPeriod == input.PeakPeriodFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.MinimumLevelFilter), e => e.MinimumLevel == input.MinimumLevelFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PrimaryLocationFilter), e => e.PrimaryLocation == input.PrimaryLocationFilter)
                        .WhereIf(input.MinIsRemoteWorkPosibbleFilter != null, e => e.IsRemoteWorkPosibble >= input.MinIsRemoteWorkPosibbleFilter)
                        .WhereIf(input.MaxIsRemoteWorkPosibbleFilter != null, e => e.IsRemoteWorkPosibble <= input.MaxIsRemoteWorkPosibbleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TeamsFilter), e => e.Teams == input.TeamsFilter)
                        .WhereIf(input.MinFTEMaxFilter != null, e => e.FTEMax >= input.MinFTEMaxFilter)
                        .WhereIf(input.MaxFTEMaxFilter != null, e => e.FTEMax <= input.MaxFTEMaxFilter)
                        .WhereIf(input.MinFTEMinFilter != null, e => e.FTEMin >= input.MinFTEMinFilter)
                        .WhereIf(input.MaxFTEMinFilter != null, e => e.FTEMin <= input.MaxFTEMinFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.ProcessOwnerFk != null && e.ProcessOwnerFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BIProcessTitleFilter), e => e.BIProcessFk != null && e.BIProcessFk.Title == input.BIProcessTitleFilter);

            var pagedAndFilteredBIGenerals = filteredBIGenerals
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biGenerals = from o in pagedAndFilteredBIGenerals
                             join o1 in _lookup_userRepository.GetAll() on o.ProcessOwner equals o1.Id into j1
                             from s1 in j1.DefaultIfEmpty()

                             join o2 in _lookup_biProcessRepository.GetAll() on o.BIProcessId equals o2.Id into j2
                             from s2 in j2.DefaultIfEmpty()

                             select new
                             {

                                 o.Description,
                                 o.PeakPeriod,
                                 o.MinimumLevel,
                                 o.PrimaryLocation,
                                 o.IsRemoteWorkPosibble,
                                 o.Teams,
                                 o.FTEMax,
                                 o.FTEMin,
                                 Id = o.Id,
                                 UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                 BIProcessTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
                             };

            var totalCount = await filteredBIGenerals.CountAsync();

            var dbList = await biGenerals.ToListAsync();
            var results = new List<GetBIGeneralForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBIGeneralForViewDto()
                {
                    BIGeneral = new BIGeneralDto
                    {

                        Description = o.Description,
                        PeakPeriod = o.PeakPeriod,
                        MinimumLevel = o.MinimumLevel,
                        PrimaryLocation = o.PrimaryLocation,
                        IsRemoteWorkPosibble = o.IsRemoteWorkPosibble,
                        Teams = o.Teams,
                        FTEMax = o.FTEMax,
                        FTEMin = o.FTEMin,
                        Id = o.Id,
                    },
                    UserName = o.UserName,
                    BIProcessTitle = o.BIProcessTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBIGeneralForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BIGenerals_Edit)]
        public async Task<GetBIGeneralForEditOutput> GetBIGeneralForEdit(EntityDto input)
        {
            var biGeneral = await _biGeneralRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBIGeneralForEditOutput { BIGeneral = ObjectMapper.Map<CreateOrEditBIGeneralDto>(biGeneral) };

            if (output.BIGeneral.ProcessOwner != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.BIGeneral.ProcessOwner);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.BIGeneral.BIProcessId != null)
            {
                var _lookupBIProcess = await _lookup_biProcessRepository.FirstOrDefaultAsync((int)output.BIGeneral.BIProcessId);
                output.BIProcessTitle = _lookupBIProcess?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBIGeneralDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BIGenerals_Create)]
        protected virtual async Task Create(CreateOrEditBIGeneralDto input)
        {
            var biGeneral = ObjectMapper.Map<BIGeneral>(input);

            if (AbpSession.TenantId != null)
            {
                biGeneral.TenantId = (int?)AbpSession.TenantId;
            }

            await _biGeneralRepository.InsertAsync(biGeneral);

        }

        [AbpAuthorize(AppPermissions.Pages_BIGenerals_Edit)]
        protected virtual async Task Update(CreateOrEditBIGeneralDto input)
        {
            var biGeneral = await _biGeneralRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, biGeneral);

        }

        [AbpAuthorize(AppPermissions.Pages_BIGenerals_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _biGeneralRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BIGenerals)]
        public async Task<List<BIGeneralUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new BIGeneralUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BIGenerals)]
        public async Task<List<BIGeneralBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown()
        {
            return await _lookup_biProcessRepository.GetAll()
                .Select(biProcess => new BIGeneralBIProcessLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString()
                }).ToListAsync();
        }

    }
}