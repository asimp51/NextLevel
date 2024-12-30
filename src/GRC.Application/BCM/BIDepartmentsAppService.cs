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

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BIDepartments)]
    public class BIDepartmentsAppService : GRCAppServiceBase, IBIDepartmentsAppService
    {
        private readonly IRepository<BIDepartment> _biDepartmentRepository;
        private readonly IRepository<BusinessImpact, int> _lookup_businessImpactRepository;

        public BIDepartmentsAppService(IRepository<BIDepartment> biDepartmentRepository, IRepository<BusinessImpact, int> lookup_businessImpactRepository)
        {
            _biDepartmentRepository = biDepartmentRepository;
            _lookup_businessImpactRepository = lookup_businessImpactRepository;

        }

        public async Task<PagedResultDto<GetBIDepartmentForViewDto>> GetAll(GetAllBIDepartmentsInput input)
        {

            var filteredBIDepartments = _biDepartmentRepository.GetAll()
                        .Include(e => e.BusinessImpactFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Department.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DepartmentFilter), e => e.Department == input.DepartmentFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BusinessImpactTitleFilter), e => e.BusinessImpactFk != null && e.BusinessImpactFk.Title == input.BusinessImpactTitleFilter);

            var pagedAndFilteredBIDepartments = filteredBIDepartments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biDepartments = from o in pagedAndFilteredBIDepartments
                                join o1 in _lookup_businessImpactRepository.GetAll() on o.BusinessImpactId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                select new
                                {

                                    o.Department,
                                    Id = o.Id,
                                    BusinessImpactTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                                };

            var totalCount = await filteredBIDepartments.CountAsync();

            var dbList = await biDepartments.ToListAsync();
            var results = new List<GetBIDepartmentForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBIDepartmentForViewDto()
                {
                    BIDepartment = new BIDepartmentDto
                    {

                        Department = o.Department,
                        Id = o.Id,
                    },
                    BusinessImpactTitle = o.BusinessImpactTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBIDepartmentForViewDto>(
                totalCount,
                results
            );

        }
        public async Task<GetBIDepartmentForEditOutput> GetAllBIDepartment(EntityDto input)
        {
            var riskHazard = (from rh in _biDepartmentRepository.GetAll()//.Include(c => c.RiskMitigations)
                                                                       //  .Include(c => c.RiskControls)
                                                                       // .Include(c => c.RiskHazardResponsibilties)
                                                                       // .Include(c=>c.RiskPostMitigations)
                              where rh.BusinessImpactId == input.Id
                              select new CreateOrEditBIDepartmentDto
                              {
                                  Id = rh.Id,
                                  Department = rh.Department,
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


            var output = new GetBIDepartmentForEditOutput { BIDepartments = ObjectMapper.Map<List<CreateOrEditBIDepartmentDto>>(riskHazard) };


            return output;
        }

        public async Task<GetBIDepartmentForEditOutput> GetBIDepartmentForEdit(int? Id)
        {
            var filteredBIDepartments = _biDepartmentRepository.GetAll().Include(o => o.BIProcesses)
                 .Where(e => e.BusinessImpactId == Id).ToList();


            var output = new GetBIDepartmentForEditOutput { BIDepartments = ObjectMapper.Map<List<CreateOrEditBIDepartmentDto>>(filteredBIDepartments) };
            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBIDepartmentDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Create)]
        protected virtual async Task Create(CreateOrEditBIDepartmentDto input)
        {
            var biDepartment = ObjectMapper.Map<BIDepartment>(input);

            if (AbpSession.TenantId != null)
            {
                biDepartment.TenantId = (int?)AbpSession.TenantId;
            }

            await _biDepartmentRepository.InsertAsync(biDepartment);

        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Edit)]
        protected virtual async Task Update(CreateOrEditBIDepartmentDto input)
        {
            var biDepartment = await _biDepartmentRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, biDepartment);

        }

        [AbpAuthorize(AppPermissions.Pages_BIDepartments_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _biDepartmentRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BIDepartments)]
        public async Task<List<BIDepartmentBusinessImpactLookupTableDto>> GetAllBusinessImpactForTableDropdown()
        {
            return await _lookup_businessImpactRepository.GetAll()
                .Select(businessImpact => new BIDepartmentBusinessImpactLookupTableDto
                {
                    Id = businessImpact.Id,
                    DisplayName = businessImpact == null || businessImpact.Title == null ? "" : businessImpact.Title.ToString()
                }).ToListAsync();
        }

    }
}