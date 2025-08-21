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
        private readonly IBIGeneralsAppService _biGeneralsAppService;

        public BIProcessesAppService(IRepository<BIGeneral> biGeneralRepository,IRepository<BIProcess> biProcessRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<BusinessImpact, int> lookup_businessImpactRepository, IBIGeneralsAppService biGeneralsAppService)
        {
            _biProcessRepository = biProcessRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_businessImpactRepository = lookup_businessImpactRepository;
            _biGeneralRepository = biGeneralRepository;
            _biGeneralsAppService = biGeneralsAppService;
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
            var biProcess = (from rh in _biProcessRepository.GetAll()//.Include(c => c.BIGenerals)
                           //   .Include(c => c.BIVendors)
                            //  .Include(c => c.RiskHazardResponsibilties)
                              where rh.Id == id
                              select rh).FirstOrDefault();


            var output = new GetBIProcessForEditOutput { BIProcess = ObjectMapper.Map<CreateOrEditBIProcessDto>(biProcess)/*,BIGenerals= biProcess.BIGenerals.Count() != 0 ? ObjectMapper.Map<BIGeneralDto>(biProcess.BIGenerals.FirstOrDefault()) : new BIGeneralDto()*/ };
        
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
                    var biProcess = await _biProcessRepository.FirstOrDefaultAsync((int)itm.Id);
                    biProcess.Title = itm.Title;
                    await _biProcessRepository.InsertOrUpdateAsync(biProcess);
                }
                else
                {

                    var biProcess1 = ObjectMapper.Map<BIProcess>(itm);
                    biProcess1.OrganizationUnitId = input.OrganizationUnitId;
                    if (AbpSession.TenantId != null)
                    {
                        biProcess1.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _biProcessRepository.InsertOrUpdateAsync(biProcess1);
                }
            }

        }
        public async Task UpdateGeneral(dynamic input)
        {
            // Helper method for safe integer conversion
            int? SafeConvertToInt(dynamic value)
            {
                if (value == null) return null;
                var stringValue = Convert.ToString(value);
                if (string.IsNullOrWhiteSpace(stringValue)) return null;
                if (int.TryParse(stringValue, out int result)) return result;
                return null;
            }
            
            // Helper method for safe long conversion
            long? SafeConvertToLong(dynamic value)
            {
                if (value == null) return null;
                var stringValue = Convert.ToString(value);
                if (string.IsNullOrWhiteSpace(stringValue)) return null;
                if (long.TryParse(stringValue, out long result)) return result;
                return null;
            }
            
            // Convert dynamic input to proper structure with safe conversion
            var processIdValue = input.id ?? input.Id;
            var processId = SafeConvertToInt(processIdValue) ?? 0;
            
            // Create BIGeneralDto from the flat input structure
            var biGeneralDto = new CreateOrEditBIGeneralDto
            {
                BIProcessId = processId,
                Description = Convert.ToString(input.description),
                PeakPeriod = Convert.ToString(input.peakPeriod),
                MinimumLevel = Convert.ToString(input.minimumLevel),
                PrimaryLocation = Convert.ToString(input.primaryLocation),
                IsRemoteWorkPosibble = SafeConvertToInt(input.isRemoteWorkPosibble),
                Teams = Convert.ToString(input.teams),
                FTEMax = SafeConvertToInt(input.fTEMax),
                FTEMin = SafeConvertToInt(input.fTEMin),
                ProcessOwner = SafeConvertToLong(input.processOwner),
                UpDepartments = Convert.ToString(input.upDepartments),
                DNDepartments = Convert.ToString(input.dnDepartments),
                UpProcesses = Convert.ToString(input.upProcesses),
                DNProcesses = Convert.ToString(input.dnProcesses),
                EActivity = Convert.ToString(input.eActivity),
                EComments = Convert.ToString(input.eComments),
                Rationale = Convert.ToString(input.rationale),
                RTO = Convert.ToString(input.rTO),
                MTPD = Convert.ToString(input.mTPD),
                MBCO = Convert.ToString(input.mBCO),
                ResourcesJson = Convert.ToString(input.resourcesJson),
                ImpactMatrix = Convert.ToString(input.impactMatrix)
            };
            
            // Handle BIGenerals data
            await _biGeneralsAppService.CreateOrEdit(biGeneralDto);
            
            var biProcess = await _biProcessRepository.FirstOrDefaultAsync(processId);
            
            // Save dependency JSON data to BIProcess fields  
            if (!string.IsNullOrWhiteSpace(Convert.ToString(input.UpstreamDependenciesJson)))
            {
                biProcess.UpstreamDependenciesJson = Convert.ToString(input.UpstreamDependenciesJson);
            }
            
            if (!string.IsNullOrWhiteSpace(Convert.ToString(input.DownstreamDependenciesJson)))
            {
                biProcess.DownstreamDependenciesJson = Convert.ToString(input.DownstreamDependenciesJson);
            }
            
            if (!string.IsNullOrWhiteSpace(Convert.ToString(input.DependenciesJson)))
            {
                biProcess.DependenciesJson = Convert.ToString(input.DependenciesJson);
            }
            
            await _biProcessRepository.UpdateAsync(biProcess);
            
            // Handle bidirectional dependency synchronization if dependency data is provided
            string upstreamJson = Convert.ToString(input.UpstreamDependenciesJson);
            string downstreamJson = Convert.ToString(input.DownstreamDependenciesJson);
            
            if (!string.IsNullOrWhiteSpace(upstreamJson) || !string.IsNullOrWhiteSpace(downstreamJson))
            {
                // Use the injected BIGeneralsAppService for dependency sync
                await _biGeneralsAppService.UpdateProcessDependencies(
                    biProcess.Id, 
                    upstreamJson ?? string.Empty, 
                    downstreamJson ?? string.Empty
                );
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
            var processesWithDepartments = await _biProcessRepository.GetAll()
     .Where(biProcess => departmentIds.Contains(biProcess.OrganizationUnitId ?? 0))
     .Select(biProcess => new
     {
         ProcessId = biProcess.Id,
         ProcessTitle = biProcess.Title,
         ProcessDescription = biProcess.Description,
         DepartmentId = biProcess.OrganizationUnitId,
         DepartmentName = _lookup_organizationUnitRepository.GetAll()
             .Where(ou => ou.Id == biProcess.OrganizationUnitId)
             .Select(ou => ou.DisplayName)
             .FirstOrDefault()
     })
     .ToListAsync();

            var result = processesWithDepartments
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
                })
                .ToList();

            return result;
        }

    }
}