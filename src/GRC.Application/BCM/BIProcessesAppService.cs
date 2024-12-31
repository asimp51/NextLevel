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

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BIProcesses)]
    public class BIProcessesAppService : GRCAppServiceBase, IBIProcessesAppService
    {
        private readonly IRepository<BIProcess> _biProcessRepository;
        private readonly IRepository<BIDepartment, int> _lookup_biDepartmentRepository;

        public BIProcessesAppService(IRepository<BIProcess> biProcessRepository, IRepository<BIDepartment, int> lookup_biDepartmentRepository)
        {
            _biProcessRepository = biProcessRepository;
            _lookup_biDepartmentRepository = lookup_biDepartmentRepository;

        }

        public async Task<PagedResultDto<GetBIProcessForViewDto>> GetAll(GetAllBIProcessesInput input)
        {

            var filteredBIProcesses = _biProcessRepository.GetAll()
                        .Include(e => e.BIDepartmentFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BIDepartmentDepartmentFilter), e => e.BIDepartmentFk != null && e.BIDepartmentFk.Department == input.BIDepartmentDepartmentFilter);

            var pagedAndFilteredBIProcesses = filteredBIProcesses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biProcesses = from o in pagedAndFilteredBIProcesses
                              join o1 in _lookup_biDepartmentRepository.GetAll() on o.BIDepartmentId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()

                              select new
                              {

                                  o.Title,
                                  o.Description,
                                  Id = o.Id,
                                  BIDepartmentDepartment = s1 == null || s1.Department == null ? "" : s1.Department.ToString()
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
                    BIDepartmentDepartment = o.BIDepartmentDepartment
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
            var riskHazard = (from rh in _biProcessRepository.GetAll()//.Include(c => c.RiskMitigations)
                                                                         //  .Include(c => c.RiskControls)
                                                                         // .Include(c => c.RiskHazardResponsibilties)
                                                                         // .Include(c=>c.RiskPostMitigations)
                              where rh.BIDepartmentId == input.Id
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

            if (output.BIProcess.BIDepartmentId != null)
            {
                var _lookupBIDepartment = await _lookup_biDepartmentRepository.FirstOrDefaultAsync((int)output.BIProcess.BIDepartmentId);
                output.BIDepartmentDepartment = _lookupBIDepartment?.Department?.ToString();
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
                        riskHazard1.BIDepartmentId = itm.BIDepartmentId;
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
        public async Task<List<BIProcessBIDepartmentLookupTableDto>> GetAllBIDepartmentForTableDropdown()
        {
            return await _lookup_biDepartmentRepository.GetAll()
                .Select(biDepartment => new BIProcessBIDepartmentLookupTableDto
                {
                    Id = biDepartment.Id,
                    DisplayName = biDepartment == null || biDepartment.Department == null ? "" : biDepartment.Department.ToString()
                }).ToListAsync();
        }

    }
}