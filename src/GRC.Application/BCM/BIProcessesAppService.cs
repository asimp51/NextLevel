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
                                  o.IsProcessActive,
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
                        IsProcessActive = o.IsProcessActive,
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
            //if (input.Id == null)
            //{
            //    await Create(input);
            //}
            //else
            if(input.BIProcesses!=null && input.BIProcesses.Count > 0)
            {
                foreach (var itm in input.BIProcesses)
                {
                    if (itm.Id != 0)
                    {
                        var biProcess = await _biProcessRepository.FirstOrDefaultAsync((int)itm.Id);
                        biProcess.Title = itm.Title;
                        biProcess.IsProcessActive = itm.IsProcessActive;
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
            else
            {
                await Update(input);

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

            // Get existing BIGeneral record to determine if this is an update
            var existingBIGeneral = await _biGeneralsAppService.GetBIGeneralForEdit(processId);

            // Log the operation type for debugging
            if (existingBIGeneral?.Id != null)
            {
                Logger.Info($"UpdateGeneral: Updating existing BIGeneral record ID {existingBIGeneral.Id} for BIProcess {processId}");
            }
            else
            {
                Logger.Info($"UpdateGeneral: Creating new BIGeneral record for BIProcess {processId}");
            }

            // Create BIGeneralDto from the flat input structure
            var biGeneralDto = new CreateOrEditBIGeneralDto
            {
                Id = existingBIGeneral?.Id, // Set the BIGeneral ID for update, null for create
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
            if (!string.IsNullOrWhiteSpace(Convert.ToString(input.UpstreamDependenciesJson)))
            {
                biGeneralDto.UpstreamDependenciesJson = Convert.ToString(input.UpstreamDependenciesJson);
            }

            if (!string.IsNullOrWhiteSpace(Convert.ToString(input.DownstreamDependenciesJson)))
            {
                biGeneralDto.DownstreamDependenciesJson = Convert.ToString(input.DownstreamDependenciesJson);
            }

            if (!string.IsNullOrWhiteSpace(Convert.ToString(input.DependenciesJson)))
            {
                biGeneralDto.DependenciesJson = Convert.ToString(input.DependenciesJson);
            }
            if (!string.IsNullOrWhiteSpace(Convert.ToString(input.ExternalDependenciesJson)))
            {
                biGeneralDto.ExternalDependenciesJson = Convert.ToString(input.ExternalDependenciesJson);
            }

            // Handle BIGenerals data
            await _biGeneralsAppService.CreateOrEdit(biGeneralDto);
        }
   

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
        public async Task UpdateProcessDependencies(UpdateProcessDependenciesInput input)
        {
            var currentProcess = await _biProcessRepository.GetAsync(input.ProcessId);
            
            // Parse new dependencies
            var newUpstream = ParseDependencies(input.UpstreamJson, "Upstream");
            var newDownstream = ParseDependencies(input.DownstreamJson, "Downstream");
            
            // Get existing dependencies for comparison
            var existingUpstream = ParseDependencies(currentProcess.UpstreamDependenciesJson, "Upstream");
            var existingDownstream = ParseDependencies(currentProcess.DownstreamDependenciesJson, "Downstream");
            
            // Update current process dependencies
            currentProcess.UpstreamDependenciesJson = input.UpstreamJson;
            currentProcess.DownstreamDependenciesJson = input.DownstreamJson;
            currentProcess.ExternalDependenciesJson = input.ExternalJson;

            // Update dependenciesJson if provided
            if (!string.IsNullOrWhiteSpace(input.DependenciesJson))
            {
                currentProcess.DependenciesJson = input.DependenciesJson;
            }
            
            await _biProcessRepository.UpdateAsync(currentProcess);

            // Sync bidirectional dependencies
            await SyncBidirectionalDependencies(input.ProcessId, newUpstream, newDownstream, existingUpstream, existingDownstream);
        }

        /// <summary>
        /// Synchronizes bidirectional dependencies for a process
        /// </summary>
        private async Task SyncBidirectionalDependencies(int? sourceProcessId, 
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
        private async Task UpdateReciprocalDependency(int? sourceProcessId, int targetProcessId,
            List<DependencyItem> newUpstream, List<DependencyItem> newDownstream,
            List<DependencyItem> removedUpstream, List<DependencyItem> removedDownstream)
        {
            var targetProcess = await _biProcessRepository.GetAsync(targetProcessId);
            var sourceProcess = await _biProcessRepository.GetAsync((int)sourceProcessId);
            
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
                    ProcessId = (int)sourceProcessId,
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
                    ProcessId = (int)sourceProcessId,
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
                
                // Update combined DependenciesJson with all dependency types
                targetProcess.DependenciesJson = $"{{\"upstream\":{targetProcess.UpstreamDependenciesJson ?? "[]"},\"downstream\":{targetProcess.DownstreamDependenciesJson ?? "[]"},\"external\":{targetProcess.ExternalDependenciesJson ?? "[]"}}}";
                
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
            if (organizationUnitId <= 0) return "";
            
            var orgUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync(ou => ou.Id == organizationUnitId);
            return orgUnit?.DisplayName ?? "";
        }



        public async Task<ProcessDependencyResponseDto> GetProcessDependencies(int processId)
        {
            var response = new ProcessDependencyResponseDto();

            // Get the main process with all JSON data
            var mainProcess = await _biProcessRepository.GetAll().Include(c => c.OrganizationUnitFk)
                .Where(p => p.Id == processId)
                .FirstOrDefaultAsync();

            if (mainProcess == null)
            {
                throw new UserFriendlyException("Process not found");
            }

            // Set main process info
            response.MainProcessName = mainProcess.Title;
            response.MainProcessId = mainProcess.Id;
            response.MainProcessDepartment = mainProcess.OrganizationUnitFk?.DisplayName ?? "Unknown Department";

            try
            {
                // Parse External Dependencies JSON
                if (!string.IsNullOrEmpty(mainProcess.ExternalDependenciesJson))
                {
                    response.ExternalDependencies = JsonConvert.DeserializeObject<List<ExternalDependencyDto>>(
                        mainProcess.ExternalDependenciesJson);
                }

                // Parse Upstream Dependencies JSON
                if (!string.IsNullOrEmpty(mainProcess.UpstreamDependenciesJson))
                {
                    response.UpstreamDependencies = JsonConvert.DeserializeObject<List<UpstreamDependencyDto>>(
                        mainProcess.UpstreamDependenciesJson);
                }

                // Parse Downstream Dependencies JSON
                if (!string.IsNullOrEmpty(mainProcess.DownstreamDependenciesJson))
                {
                    response.DownstreamDependencies = JsonConvert.DeserializeObject<List<DownstreamDependencyDto>>(
                        mainProcess.DownstreamDependenciesJson);
                }

                // Alternative: Parse from the complex DependenciesJson structure
                if (!string.IsNullOrEmpty(mainProcess.DependenciesJson))
                {
                    var complexDependencies = JsonConvert.DeserializeObject<ComplexDependenciesDto>(mainProcess.DependenciesJson);
                    response = MapComplexToSimpleResponse(response, complexDependencies);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error parsing dependency JSON", ex);
                throw new UserFriendlyException("Error parsing dependency data");
            }

            return response;
        }

        // Helper method to map complex structure to simple response
        private ProcessDependencyResponseDto MapComplexToSimpleResponse(
            ProcessDependencyResponseDto response,
            ComplexDependenciesDto complexDependencies)
        {
            // Map external dependencies
            if (complexDependencies?.Dependencies?.External != null)
            {
                response.ExternalDependencies = complexDependencies.Dependencies.External.Select(ext => new ExternalDependencyDto
                {
                    VendorId = ext.VendorId,
                    VendorName = ext.VendorName,
                    ServiceName = ext.ServiceName,
                    DependencyLevel = ext.DependencyLevel,
                    Type = ext.Type
                }).ToList();
            }

            // Map upstream dependencies (flatten department grouping)
            if (complexDependencies?.Dependencies?.Upstream != null)
            {
                response.UpstreamDependencies = complexDependencies.Dependencies.Upstream
                    .SelectMany(dept => dept.Processes.Select(proc => new UpstreamDependencyDto
                    {
                        ProcessId = proc.ProcessId,
                        ProcessTitle = proc.ProcessName, // Note: different property name
                        DepartmentId = dept.DepartmentId,
                        DepartmentName = dept.DepartmentName,
                        DependencyLevel = proc.DependencyLevel,
                        Type = "Upstream"
                    }))
                    .ToList();
            }

            // Map downstream dependencies (flatten department grouping)
            if (complexDependencies?.Dependencies?.Downstream != null)
            {
                response.DownstreamDependencies = complexDependencies.Dependencies.Downstream
                    .SelectMany(dept => dept.Processes.Select(proc => new DownstreamDependencyDto
                    {
                        ProcessId = proc.ProcessId,
                        ProcessTitle = proc.ProcessName, // Note: different property name
                        DepartmentId = dept.DepartmentId,
                        DepartmentName = dept.DepartmentName,
                        DependencyLevel = proc.DependencyLevel,
                        Type = "Downstream"
                    }))
                    .ToList();
            }

            return response;
        }

        /// <summary>
        /// Dependency item class for parsing JSON dependencies
        /// </summary>
        public class DependencyItem
        {
            public int ProcessId { get; set; }
            public string ProcessTitle { get; set; }
            public long DepartmentId { get; set; }
            public string DepartmentName { get; set; }
            public int DependencyLevel { get; set; }
            public string Type { get; set; }
        }

    }
}