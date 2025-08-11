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
using Newtonsoft.Json;

namespace GRC.BCM
{
    public class BIProcessesAppService : GRCAppServiceBase, IBIProcessesAppService
    {
        private readonly IRepository<BIProcess> _biProcessRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<BusinessImpact, int> _lookup_businessImpactRepository;
        private readonly IRepository<BIGeneral> _biGeneralRepository;

        public BIProcessesAppService(IRepository<BIGeneral> biGeneralRepository,IRepository<BIProcess> biProcessRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<BusinessImpact, int> lookup_businessImpactRepository)
        {
            _biProcessRepository = biProcessRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_businessImpactRepository = lookup_businessImpactRepository;
            _biGeneralRepository = biGeneralRepository;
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


        public async Task<GetBIProcessForEditOutput> GetAllBIProcess(long[] Departments, int? type)
        {
            var riskHazard = (from rh in _biProcessRepository.GetAll()
                              join Bg in _biGeneralRepository.GetAll() on rh.Id equals Bg.BIProcessId into j1
                              from s1 in j1.DefaultIfEmpty()
                              where Departments.Contains((long)rh.OrganizationUnitId)
                              select new CreateOrEditBIProcessDto
                              {
                                  Id = rh.Id,
                                  Title = rh.Title,
                                  RTO=s1.RTO
                              }).ToList();


            var output = new GetBIProcessForEditOutput { BIProcesses = ObjectMapper.Map<List<CreateOrEditBIProcessDto>>(riskHazard) };


            return output;
        }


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

        public async Task<GetBIProcessForEditOutput> GetProcessForView(int id)
        {
            var riskHazard = (from rh in _biProcessRepository.GetAll().Include(c => c.BIGenerals)
                              .Include(c => c.BIVendors)
                            //  .Include(c => c.RiskHazardResponsibilties)
                              where rh.Id == id
                              select rh).FirstOrDefault();


            var output = new GetBIProcessForEditOutput { BIProcess = ObjectMapper.Map<CreateOrEditBIProcessDto>(riskHazard) };
        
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

        protected virtual async Task Create(CreateOrEditBIProcessDto input)
        {
            var biProcess = ObjectMapper.Map<BIProcess>(input);

            if (AbpSession.TenantId != null)
            {
                biProcess.TenantId = (int?)AbpSession.TenantId;
            }

            await _biProcessRepository.InsertAsync(biProcess);

        }

        protected virtual async Task Update(CreateOrEditBIProcessDto input)
        {
            var biProcess = await _biProcessRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, biProcess);

        }

        public async Task Delete(EntityDto input)
        {
            await _biProcessRepository.DeleteAsync(input.Id);
        }
        public async Task<List<BIProcessOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new BIProcessOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        public async Task<List<BIProcessBusinessImpactLookupTableDto>> GetAllBusinessImpactForTableDropdown()
        {
            return await _lookup_businessImpactRepository.GetAll()
                .Select(businessImpact => new BIProcessBusinessImpactLookupTableDto
                {
                    Id = businessImpact.Id,
                    DisplayName = businessImpact == null || businessImpact.Title == null ? "" : businessImpact.Title.ToString()
                }).ToListAsync();
        }

        public async Task<object> GetProcessesGroupedByDepartment(long[] departmentIds)
        {
            var processesWithDepartments = from biProcess in _biProcessRepository.GetAll()
                                         join orgUnit in _lookup_organizationUnitRepository.GetAll() 
                                         on biProcess.OrganizationUnitId equals orgUnit.Id into ouJoin
                                         from ou in ouJoin.DefaultIfEmpty()
                                         where departmentIds.Contains(biProcess.OrganizationUnitId ?? 0)
                                         select new
                                         {
                                             ProcessId = biProcess.Id,
                                             ProcessTitle = biProcess.Title,
                                             ProcessDescription = biProcess.Description,
                                             DepartmentId = ou.Id,
                                             DepartmentName = ou.DisplayName
                                         };

            var result = await processesWithDepartments
                .GroupBy(x => new { x.DepartmentId, x.DepartmentName })
                .Select(g => new
                {
                    DepartmentId = g.Key.DepartmentId,
                    DepartmentName = g.Key.DepartmentName,
                    Processes = g.Select(p => new
                    {
                        Id = p.ProcessId,
                        Title = p.ProcessTitle,
                        Description = p.ProcessDescription
                    }).ToList()
                }).ToListAsync();

            return result;
        }

    }
}