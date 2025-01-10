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
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement;
using Abp.Organizations;

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BIProcesses)]
    public class BIProcessesAppService : GRCAppServiceBase, IBIProcessesAppService
    {
        private readonly IRepository<BIProcess> _biProcessRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<BusinessImpact, int> _lookup_businessImpactRepository;

        public BIProcessesAppService(IRepository<BIProcess> biProcessRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<BusinessImpact, int> lookup_businessImpactRepository)
        {
            _biProcessRepository = biProcessRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_businessImpactRepository = lookup_businessImpactRepository;

        }

        public async Task<PagedResultDto<GetBIProcessForViewDto>> GetAll(GetAllBIProcessesInput input)
        {

            var filteredBIProcesses = _biProcessRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredBIProcesses = filteredBIProcesses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biProcesses = from o in pagedAndFilteredBIProcesses
                              join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()

                              join o2 in _lookup_businessImpactRepository.GetAll() on o.BusinessImpactId equals o2.Id into j2
                              from s2 in j2.DefaultIfEmpty()

                              select new
                              {

                                  o.Title,
                                  o.Description,
                                  Id = o.Id,
                                  OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                  BusinessImpactTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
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
                    },
                    OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                    BusinessImpactTitle = o.BusinessImpactTitle
                };

                results.Add(res);
            }



            return new PagedResultDto<GetBIProcessForViewDto>(
                totalCount,
                results
            );

        }


        public async Task<GetBIProcessForEditOutput> GetAllBIProcess(EntityDto input)
        {
            var riskHazard = (from rh in _biProcessRepository.GetAll()
                              where rh.OrganizationUnitId == input.Id
                              select new CreateOrEditBIProcessDto
                              {
                                  Id = rh.Id,
                                  Title = rh.Title,
                                  //  RiskOwner = rh.RiskOwner,
                                  ////     IsLegelConcern = rh.IsLegelConcern,
                                  //  ExistingControls = rh.ExistingControls,
                                  //  BaseRiskRatingName = rh.BaseRiskRatingName,
                                  //  BaseRiskRatingColor = rh.BaseRiskRatingColor,
                                  //  BaseRiskMatrixToolId = rh.BaseRiskMatrixToolId,
                                  //                          CurrentRiskRatingName = rh.CurrentRiskRatingName,
                                  //                          CurrentRiskRatingColor = rh.CurrentRiskRatingColor,
                                  //                          CurrentRiskMatrixToolId = rh.CurrentRiskMatrixToolId,
                                  //                          IsBaseRiskAcceptable = rh.IsBaseRiskAcceptable,
                                  //  IsContigencyPlan = rh.IsContigencyPlan,
                                  //  FilePath = rh.FilePath,
                                  //  NextRiskDate = rh.NextRiskDate ?? DateTime.Now,
                                  //  ContigencyPlan = rh.ContigencyPlan,
                                  //  ResidualRiskRatingName = rh.ResidualRiskRatingName,
                                  //  ResidualRiskRatingColor = rh.ResidualRiskRatingColor,
                                  //  ResidualRiskMatrixToolId = rh.ResidualRiskMatrixToolId,
                                  //  IsResidualRiskAcceptable = rh.IsResidualRiskAcceptable,
                                  //  RiskImpactId = rh.RiskImpactId,
                                  //  RiskTypeId = rh.RiskTypeId,
                                  //  BaseRiskChangeReasonId = rh.BaseRiskChangeReasonId,
                                  //  ResidualRiskChangeReasonId= rh.ResidualRiskChangeReasonId,
                                  //  RiskActivityId = rh.RiskActivityId,
                                  //  NoOfControls = rh.NoOfControls,
                                  //  BaseMatrixScore = rh.BaseMatrixScore,
                                  //                          CurrentMatrixScore = rh.CurrentMatrixScore,
                                  //                          LastModifierUserId = rh.LastModifierUserId,
                                  //  LastModificationTime = rh.LastModificationTime,
                                  //  CreationTime = rh.CreationTime,
                                  //  CreatorUserId = rh.CreatorUserId,
                                  //  ResidualMatrixScore = rh.ResidualMatrixScore,
                                  //  BaseMatrixLikelihood=rh.BaseMatrixLikelihood,
                                  //  BaseMatrixConsequences = rh.BaseMatrixConsequences,
                                  //                          CurrentMatrixLikelihood = rh.CurrentMatrixLikelihood,
                                  //                          CurrentMatrixConsequences = rh.CurrentMatrixConsequences,
                                  //                          ResidualMatrixLikelihood =rh.ResidualMatrixLikelihood,
                                  //  ResidualMatrixConsequences=rh.ResidualMatrixConsequences,
                                  //  Control = ObjectMapper.Map<List<CreateOrEditRiskControlDto>>(rh.RiskControls),
                                  //  Mitigation = ObjectMapper.Map<List<CreateOrEditRiskMitigationDto>>(rh.RiskMitigations),
                                  //                          Cause = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c=>c.Type==1)),
                                  //                          Consequence = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 2)),
                                  //                          PostMitigation = ObjectMapper.Map<List<CreateOrEditRiskPostMitigationDto>>(rh.RiskPostMitigations.Where(c => c.Type == 3)),
                                  //                          MemberedParticipant = rh.RiskHazardResponsibilties.Select(c => c.UserId).ToList()
                              }).ToList();


            var output = new GetBIProcessForEditOutput { BIProcesses = ObjectMapper.Map<List<CreateOrEditBIProcessDto>>(riskHazard) };


            return output;
        }


        [AbpAuthorize(AppPermissions.Pages_BIProcesses_Edit)]
        public async Task<GetBIProcessForEditOutput> GetBIProcessForEdit(EntityDto input)
        {
            var biProcess = await _biProcessRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBIProcessForEditOutput { BIProcess = ObjectMapper.Map<CreateOrEditBIProcessDto>(biProcess) };

            if (output.BIProcess.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.BIProcess.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.BIProcess.BusinessImpactId != null)
            {
                var _lookupBusinessImpact = await _lookup_businessImpactRepository.FirstOrDefaultAsync((int)output.BIProcess.BusinessImpactId);
                output.BusinessImpactTitle = _lookupBusinessImpact?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBIProcessDto input)
        {
            //         if(input.Id == null){
            //	await Create(input);
            //}
            //else{
            //	await Update(input);
            //}

            foreach (var itm in input.BIProcesses)
            {
                if (itm.Id != 0)
                {
                    var riskHazard = await _biProcessRepository.FirstOrDefaultAsync((int)itm.Id);
                    riskHazard.Title = itm.Title;
                    await _biProcessRepository.InsertOrUpdateAsync(riskHazard);
                }
                else
                {

                    var riskHazard1 = ObjectMapper.Map<BIProcess>(itm);
                    riskHazard1.OrganizationUnitId = input.OrganizationUnitId;
                    if (AbpSession.TenantId != null)
                    {
                        riskHazard1.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _biProcessRepository.InsertOrUpdateAsync(riskHazard1);
                }
            }

        }

        //public async Task CreateOrEdit(CreateOrEditBIProcessDto input)
        //{
        //    if (input.Id == null)
        //    {
        //        await Create(input);
        //    }
        //    else
        //    {
        //        await Update(input);
        //    }
        //}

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
        [AbpAuthorize(AppPermissions.Pages_BIProcesses)]
        public async Task<List<BIProcessOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new BIProcessOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BIProcesses)]
        public async Task<List<BIProcessBusinessImpactLookupTableDto>> GetAllBusinessImpactForTableDropdown()
        {
            return await _lookup_businessImpactRepository.GetAll()
                .Select(businessImpact => new BIProcessBusinessImpactLookupTableDto
                {
                    Id = businessImpact.Id,
                    DisplayName = businessImpact == null || businessImpact.Title == null ? "" : businessImpact.Title.ToString()
                }).ToListAsync();
        }

    }
}