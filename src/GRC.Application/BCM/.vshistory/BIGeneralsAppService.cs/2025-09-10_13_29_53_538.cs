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
using GRC.MRM.Dtos;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using GRC.ObjectiveManagement.Dtos;
using GRC.LookUps;
using GRC.RiskManagement.Dtos;
using GRC.LookUps.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using NPOI.SS.Formula.Functions;
using Abp.Domain.Uow;
using Abp.Organizations;
using Newtonsoft.Json;

namespace GRC.BCM
{
    public class BIGeneralsAppService : GRCAppServiceBase, IBIGeneralsAppService
    {
        private readonly IRepository<BIGeneral> _biGeneralRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<BIProcess, int> _lookup_biProcessRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<TblTeam, int> _lookup_tblTeamRepository;
        private readonly IRepository<BIVendor> _biVendorRepository;
        private readonly IRepository<Vendor, int> _lookup_vendorRepository;
        private readonly IRepository<BCMatrix> _bcMatrixRepository;
        private readonly IRepository<BCCriticality> _bcCriticalityRepository;
        private readonly IRepository<BCResource> _bcResourceRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<BIProcess> _biProcessRepository;
        private readonly IRepository<Vendor> _vendorRepository;

        public BIGeneralsAppService(IRepository<Vendor> vendorRepository,IRepository<BIProcess> biProcessRepository,IRepository<BCResource> bcResourceRepository,IRepository<BCCriticality> bcCriticalityRepository,IRepository<BCMatrix> bcMatrixRepository,IRepository<Vendor, int> lookup_vendorRepository,IRepository<BIVendor> biVendorRepository,IRepository<TblTeam, int> lookup_tblTeamRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<BIGeneral> biGeneralRepository, IRepository<User, long> lookup_userRepository, IRepository<BIProcess, int> lookup_biProcessRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository)
        {
            _bcCriticalityRepository = bcCriticalityRepository;
            _bcMatrixRepository = bcMatrixRepository;
            _biVendorRepository = biVendorRepository;
            _biGeneralRepository = biGeneralRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_biProcessRepository = lookup_biProcessRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _lookup_tblTeamRepository = lookup_tblTeamRepository;
            _lookup_vendorRepository = lookup_vendorRepository;
            _bcResourceRepository = bcResourceRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _biProcessRepository = biProcessRepository;
            _vendorRepository = vendorRepository;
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

        public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


            var selectListGroups = data
            .Where(c => c.ParentId == null)
            .Select(i => new
            {
                Code = i.Code,
                Group = new SelectListGroup { Name = i.DisplayName }
            })
            .ToDictionary(x => x.Code, x => x.Group);

            // Create the SelectListItems with appropriate groups  
            var selectListItems = data
            .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
            .Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.DisplayName,
                Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            })
            .ToList();
            //var selectListItems = data
            //    .Where(user => user.ParentId != null || data.Any(child => child.ParentId == user.Id))
            //    .Select(user => new SelectListItem
            //    {
            //        Value = user.Id.ToString(),
            //        Text = user.DisplayName,
            //        Group = user.ParentId == null ? null : selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            //    })
            //    .ToList();

            return selectListItems;
        }

        public async Task<CreateOrEditBIGeneralDto> GetBIGeneralForEdit(int Id)
        {
            var biGeneral = await _biGeneralRepository.FirstOrDefaultAsync(c=>c.BIProcessId==Id);

            var  BIGeneral = ObjectMapper.Map<CreateOrEditBIGeneralDto>(biGeneral) ?? new CreateOrEditBIGeneralDto();
            BIGeneral.VendorsList = BIGeneral.Vendors != null ? BIGeneral.Vendors.Split(',').Select(item => { int.TryParse(item, out int id); return id; }).ToArray() : null;
            BIGeneral.DepartmentList = BIGeneral.UpDepartments != null ? BIGeneral.UpDepartments.Split(',').Select(item => { long.TryParse(item, out long id); return id; }).ToArray() : null; 
            BIGeneral.DepartmentList1 = BIGeneral.DNDepartments != null ? BIGeneral.DNDepartments.Split(',').Select(item => { long.TryParse(item, out long id); return id; }).ToArray() : null;
            BIGeneral.UpProcessesList = BIGeneral.UpProcesses != null ? BIGeneral.UpProcesses.Split(',').Select(item => { int.TryParse(item, out int id); return id; }).ToArray() : null;
            BIGeneral.DownProcessesList = BIGeneral.DNProcesses != null ? BIGeneral.DNProcesses.Split(',').Select(item => { int.TryParse(item, out int id); return id; }).ToArray() : null;




            return BIGeneral;
        }

        public async Task<List<ObjectiveTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown()
        {
            return await _lookup_tblTeamRepository.GetAll()
                .Select(tblTeam => new ObjectiveTblTeamLookupTableDto
                {
                    Id = tblTeam.Id,
                    DisplayName = tblTeam == null || tblTeam.TeamName == null ? "" : tblTeam.TeamName.ToString()
                }).ToListAsync();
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

        protected virtual async Task Create(CreateOrEditBIGeneralDto input)
        {
            var biGeneral = ObjectMapper.Map<BIGeneral>(input);

            if (AbpSession.TenantId != null)
            {
                biGeneral.TenantId = (int?)AbpSession.TenantId;
            }

            await _biGeneralRepository.InsertAsync(biGeneral);

        }

        protected virtual async Task Update(CreateOrEditBIGeneralDto input)
        {
            var biGeneral = await _biGeneralRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, biGeneral);

        }

        public async Task<List<CreateOrEditBIVendorDto>> GetVendors(int ProcessId)
        {
            return ObjectMapper.Map<List<CreateOrEditBIVendorDto>>(await _biVendorRepository.GetAll().Where(c => c.BIProcessId == ProcessId).ToListAsync());

        }

        public async Task<List<BIVendorVendorLookupTableDto>> GetAllVendorForTableDropdown()
        {
            return await _lookup_vendorRepository.GetAll()
                .Select(vendor => new BIVendorVendorLookupTableDto
                {
                    Id = vendor.Id,
                    DisplayName = vendor == null || vendor.SupplierName == null ? "" : vendor.SupplierName.ToString()
                }).ToListAsync();
        }

        public async Task Delete(EntityDto input)
        {
            await _biGeneralRepository.DeleteAsync(input.Id);
        }
        public async Task<IEnumerable<Employee>> GetAllUserForTableDropdown()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = true,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }


            }
            return result;

        }
        public async Task<string> GetBCMatrix()
        {
            var bcMatrix = await _bcMatrixRepository.GetAll().FirstOrDefaultAsync();


            return bcMatrix.JsonData;
        }
        public async Task<List<string>> GetAllBCCriticality()
        {
            var bcCriticality = await _bcCriticalityRepository.GetAllListAsync();

            var output = ObjectMapper.Map<List<CreateOrEditBCCriticalityDto>>(bcCriticality) ;
            List<string> formattedResults = new List<string>();

            foreach (var result in output)
            {
                string rangeDisplay = GetRangeDisplayName(result.RRORange);
                string signDisplay = GetSignDisplayName(result.RTOSign);
                string numberDisplay = GetNumberDisplayName(result.RTONumber);

                string formattedResult = $"{signDisplay}{numberDisplay} {rangeDisplay}";
                formattedResults.Add(formattedResult);
            }

            return formattedResults;
        }

        public async Task<List<CreateOrEditBCResourceDto>> GetBCAllResource()
        {
            var bcResources = _bcResourceRepository.GetAll();
            var data = new List<CreateOrEditBCResourceDto>();
             var output = ObjectMapper.Map<List<CreateOrEditBCResourceDto>>(bcResources);
            foreach (var result in output)
            {
                result.BCSubResources = result.Subcategory != null ? result.Subcategory.Split(',').Select(item => item.Trim().ToString()).ToArray() : null;
                data.Add(result);
            }
            return data;
           

        }


        public string GetRangeDisplayName(int? id)
        {
            CreateOrEditBCCriticalityDto data = new CreateOrEditBCCriticalityDto();
            return data.Range.FirstOrDefault(r => r.Id == id)?.DisplayName ?? string.Empty;
        }

        public string GetSignDisplayName(int? id)
        {
            CreateOrEditBCCriticalityDto data = new CreateOrEditBCCriticalityDto();
            return data.Sign.FirstOrDefault(s => s.Id == id)?.DisplayName ?? string.Empty;
        }

        public string GetNumberDisplayName(int? id)
        {
            CreateOrEditBCCriticalityDto data = new CreateOrEditBCCriticalityDto();
            return data.Number.FirstOrDefault(n => n.Id == id)?.DisplayName ?? string.Empty;
        }
        public async Task<List<BIGeneralBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown()
        {
            return await _lookup_biProcessRepository.GetAll()
                .Select(biProcess => new BIGeneralBIProcessLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString()
                }).ToListAsync();
        }

        /// <summary>
        /// Update process dependencies with bidirectional synchronization
        /// </summary>
        public async Task UpdateProcessDependencies(int processId, string upstreamJson, string downstreamJson, string dependenciesJson = null)
        {
            var currentProcess = await _lookup_biProcessRepository.GetAsync(processId);
            
            // Parse new dependencies
            var newUpstream = ParseDependencies(upstreamJson, "Upstream");
            var newDownstream = ParseDependencies(downstreamJson, "Downstream");
            
            // Get existing dependencies for comparison
            var existingUpstream = ParseDependencies(currentProcess.UpstreamDependenciesJson, "Upstream");
            var existingDownstream = ParseDependencies(currentProcess.DownstreamDependenciesJson, "Downstream");
            
            // Update current process dependencies
            currentProcess.UpstreamDependenciesJson = upstreamJson;
            currentProcess.DownstreamDependenciesJson = downstreamJson;
            
            // Update dependenciesJson if provided
            if (!string.IsNullOrWhiteSpace(dependenciesJson))
            {
                currentProcess.DependenciesJson = dependenciesJson;
            }
            
            await _lookup_biProcessRepository.UpdateAsync(currentProcess);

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
            var targetProcess = await _lookup_biProcessRepository.GetAsync(targetProcessId);
            var sourceProcess = await _lookup_biProcessRepository.GetAsync(sourceProcessId);
            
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
                await _lookup_biProcessRepository.UpdateAsync(targetProcess);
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

        public async Task<ProcessDependencyResponseDto> GetProcessDependencies(int processId)
        {
            var response = new ProcessDependencyResponseDto();

            // Get the main process with all JSON data
            var mainProcess = await _processRepository.GetAll()
                .Where(p => p.Id == processId)
                .FirstOrDefaultAsync();

            if (mainProcess == null)
            {
                throw new UserFriendlyException("Process not found");
            }

            // Set main process info
            response.MainProcessName = mainProcess.Name;
            response.MainProcessId = mainProcess.Id;
            response.MainProcessDepartment = mainProcess.Department?.Name ?? "Unknown Department";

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

        // DTO for the complex nested structure
        public class ComplexDependenciesDto
        {
            public DependenciesContainer Dependencies { get; set; }
        }

        public class DependenciesContainer
        {
            public List<DepartmentProcessesDto> Upstream { get; set; }
            public List<DepartmentProcessesDto> Downstream { get; set; }
            public List<ExternalDependencyDto> External { get; set; }
        }

        public class DepartmentProcessesDto
        {
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; }
            public List<ProcessDetailDto> Processes { get; set; }
        }

        public class ProcessDetailDto
        {
            public int ProcessId { get; set; }
            public string ProcessName { get; set; }
            public int DependencyLevel { get; set; }
            public string DependencyLevelName { get; set; }
        }
        public class ExternalDependencyDto
        {
            public int VendorId { get; set; }
            public string VendorName { get; set; }
            public string ServiceName { get; set; }
            public int DependencyLevel { get; set; }
            public string Type { get; set; } = "External";
        }
        public class UpstreamDependencyDto
        {
            public int ProcessId { get; set; }
            public string ProcessTitle { get; set; }
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; }
            public int DependencyLevel { get; set; }
            public string Type { get; set; } = "Upstream";
        }

        public class DownstreamDependencyDto
        {
            public int ProcessId { get; set; }
            public string ProcessTitle { get; set; }
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; }
            public int DependencyLevel { get; set; }
            public string Type { get; set; } = "Downstream";
        }

        public class ProcessDependencyResponseDto
        {
            public string MainProcessName { get; set; }
            public int MainProcessId { get; set; }
            public string MainProcessDepartment { get; set; }
            public List<ExternalDependencyDto> ExternalDependencies { get; set; } = new List<ExternalDependencyDto>();
            public List<UpstreamDependencyDto> UpstreamDependencies { get; set; } = new List<UpstreamDependencyDto>();
            public List<DownstreamDependencyDto> DownstreamDependencies { get; set; } = new List<DownstreamDependencyDto>();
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