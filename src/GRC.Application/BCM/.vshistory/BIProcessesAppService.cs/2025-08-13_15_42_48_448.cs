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

        /// <summary>
        /// Update process dependencies with bidirectional synchronization
        /// </summary>
        public async Task UpdateProcessDependencies(int processId, string upstreamJson, string downstreamJson)
        {
            var currentProcess = await _biProcessRepository.GetAsync(processId);
            
            // Parse new dependencies
            var newUpstream = ParseDependencies(upstreamJson, "Upstream");
            var newDownstream = ParseDependencies(downstreamJson, "Downstream");
            
            // Get existing dependencies for comparison
            var existingUpstream = ParseDependencies(currentProcess.UpstreamDependenciesJson, "Upstream");
            var existingDownstream = ParseDependencies(currentProcess.DownstreamDependenciesJson, "Downstream");
            
            // Update current process dependencies
            currentProcess.UpstreamDependenciesJson = upstreamJson;
            currentProcess.DownstreamDependenciesJson = downstreamJson;
            await _biProcessRepository.UpdateAsync(currentProcess);

            // Sync bidirectional dependencies
            await SyncBidirectionalDependencies(processId, newUpstream, newDownstream, existingUpstream, existingDownstream);
        }

        /// <summary>
        /// Synchronizes bidirectional dependencies for a process
        /// </summary>
        private async Task SyncBidirectionalDependencies(int sourceProcessId, 
            List<DependencyItem> newUpstream, List<DependencyItem> newDownstream,
            List<DependencyItem> existingUpstream, List<DependencyItem> existingDownstream)
        {
            var affectedProcessIds = new HashSet<int>();
            
            // Add all current dependency process IDs
            foreach (var upstream in newUpstream ?? new List<DependencyItem>())
                affectedProcessIds.Add(upstream.ProcessId);
            
            foreach (var downstream in newDownstream ?? new List<DependencyItem>())
                affectedProcessIds.Add(downstream.ProcessId);
                
            // Add removed dependency process IDs for cleanup
            var removedUpstream = existingUpstream.Where(e => !newUpstream.Any(n => n.ProcessId == e.ProcessId)).ToList();
            var removedDownstream = existingDownstream.Where(e => !newDownstream.Any(n => n.ProcessId == e.ProcessId)).ToList();
            
            foreach (var removed in removedUpstream.Concat(removedDownstream))
                affectedProcessIds.Add(removed.ProcessId);

            // Update all affected processes
            foreach (var affectedId in affectedProcessIds)
            {
                await UpdateReciprocalDependency(sourceProcessId, affectedId, newUpstream, newDownstream, removedUpstream, removedDownstream);
            }
        }

        /// <summary>
        /// Updates the reciprocal dependency for an affected process
        /// </summary>
        private async Task UpdateReciprocalDependency(int sourceProcessId, int targetProcessId,
            List<DependencyItem> newUpstream, List<DependencyItem> newDownstream,
            List<DependencyItem> removedUpstream, List<DependencyItem> removedDownstream)
        {
            var targetProcess = await _biProcessRepository.GetAsync(targetProcessId);
            var sourceProcess = await _biProcessRepository.GetAsync(sourceProcessId);
            
            var targetUpstream = ParseDependencies(targetProcess.UpstreamDependenciesJson, "Upstream");
            var targetDownstream = ParseDependencies(targetProcess.DownstreamDependenciesJson, "Downstream");

            bool updated = false;

            // If sourceProcess added targetProcess as upstream, then targetProcess should have sourceProcess as downstream
            var upstreamDep = newUpstream?.FirstOrDefault(u => u.ProcessId == targetProcessId);
            if (upstreamDep != null)
            {
                targetDownstream.RemoveAll(d => d.ProcessId == sourceProcessId);
                
                targetDownstream.Add(new DependencyItem
                {
                    ProcessId = sourceProcessId,
                    ProcessTitle = sourceProcess.Title,
                    DepartmentId = sourceProcess.OrganizationUnitId ?? 0,
                    DepartmentName = await GetOrganizationUnitName(sourceProcess.OrganizationUnitId ?? 0),
                    DependencyLevel = upstreamDep.DependencyLevel,
                    Type = "Downstream"
                });
                updated = true;
            }

            // If sourceProcess added targetProcess as downstream, then targetProcess should have sourceProcess as upstream
            var downstreamDep = newDownstream?.FirstOrDefault(d => d.ProcessId == targetProcessId);
            if (downstreamDep != null)
            {
                targetUpstream.RemoveAll(u => u.ProcessId == sourceProcessId);
                
                targetUpstream.Add(new DependencyItem
                {
                    ProcessId = sourceProcessId,
                    ProcessTitle = sourceProcess.Title,
                    DepartmentId = sourceProcess.OrganizationUnitId ?? 0,
                    DepartmentName = await GetOrganizationUnitName(sourceProcess.OrganizationUnitId ?? 0),
                    DependencyLevel = downstreamDep.DependencyLevel,
                    Type = "Upstream"
                });
                updated = true;
            }

            // Handle removed dependencies - cleanup reciprocal entries
            if (removedUpstream.Any(r => r.ProcessId == targetProcessId))
            {
                targetDownstream.RemoveAll(d => d.ProcessId == sourceProcessId);
                updated = true;
            }

            if (removedDownstream.Any(r => r.ProcessId == targetProcessId))
            {
                targetUpstream.RemoveAll(u => u.ProcessId == sourceProcessId);
                updated = true;
            }

            // Update target process if changes were made
            if (updated)
            {
                targetProcess.UpstreamDependenciesJson = JsonConvert.SerializeObject(targetUpstream);
                targetProcess.DownstreamDependenciesJson = JsonConvert.SerializeObject(targetDownstream);
                await _biProcessRepository.UpdateAsync(targetProcess);
            }
        }

        /// <summary>
        /// Parse JSON dependencies into list of DependencyItem objects
        /// </summary>
        private List<DependencyItem> ParseDependencies(string json, string type)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<DependencyItem>();

            try
            {
                var dependencies = JsonConvert.DeserializeObject<List<DependencyItem>>(json) ?? new List<DependencyItem>();
                return dependencies.Where(d => d.Type == type).ToList();
            }
            catch
            {
                return new List<DependencyItem>();
            }
        }

        /// <summary>
        /// Get organization unit name by ID
        /// </summary>
        private async Task<string> GetOrganizationUnitName(long organizationUnitId)
        {
            if (organizationUnitId == 0) return "Unknown";
            
            var orgUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync(organizationUnitId);
            return orgUnit?.DisplayName ?? $"Department_{organizationUnitId}";
        }

    }

    /// <summary>
    /// Dependency item structure matching your existing JSON format
    /// </summary>
    public class DependencyItem
    {
        public int ProcessId { get; set; }
        public string ProcessTitle { get; set; }
        public long DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DependencyLevel { get; set; }
        public string Type { get; set; } // "Upstream" or "Downstream"
    }
}