using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Organizations;
using Abp.UI;
using GRC.Authorization;
using GRC.BCM.Dtos;
using GRC.Dto;
using GRC.Inspection;
using GRC.LookUps;
using GRC.ObjectiveManagement.Dtos;
using GRC.Organizations.Dto;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Storage;
using GRC.StoreProcedure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BusinessImpacts)]
    public class BusinessImpactsAppService : GRCAppServiceBase, IBusinessImpactsAppService
    {
        private readonly IRepository<BusinessImpact> _businessImpactRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<BIDepartment> _biDepartmentRepository;
        private readonly IRepository<TblTeam, int> _lookup_tblTeamRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<BIProcess> _biProcessRepository;
        private readonly IRepository<BIGeneral> _biGeneralRepository;

        public BusinessImpactsAppService(IRepository<TblTeam, int> lookup_tblTeamRepository,IRepository<BIDepartment> biDepartmentRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<BusinessImpact> businessImpactRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<BIProcess> biProcessRepository, IRepository<BIGeneral> biGeneralRepository)
        {
            _businessImpactRepository = businessImpactRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _biDepartmentRepository = biDepartmentRepository;
            _lookup_tblTeamRepository = lookup_tblTeamRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _biProcessRepository = biProcessRepository;
            _biGeneralRepository = biGeneralRepository;
        }

        public async Task<PagedResultDto<GetBusinessImpactForViewDto>> GetAll(GetAllBusinessImpactsInput input)
        {

            var filteredBusinessImpacts = _businessImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Methodology.Contains(input.Filter) || e.Purpose.Contains(input.Filter) || e.Steps.Contains(input.Filter) || e.OrganizationUnits.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinNextReviewDateFilter != null, e => e.NextReviewDate >= input.MinNextReviewDateFilter)
                        .WhereIf(input.MaxNextReviewDateFilter != null, e => e.NextReviewDate <= input.MaxNextReviewDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.MethodologyFilter), e => e.Methodology == input.MethodologyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PurposeFilter), e => e.Purpose == input.PurposeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.StepsFilter), e => e.Steps == input.StepsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitsFilter), e => e.OrganizationUnits == input.OrganizationUnitsFilter);

            var pagedAndFilteredBusinessImpacts = filteredBusinessImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var businessImpacts = from o in pagedAndFilteredBusinessImpacts
                                  select new
                                  {

                                      o.Title,
                                      o.NextReviewDate,
                                      o.Methodology,
                                      o.Purpose,
                                      o.Steps,
                                      o.OrganizationUnits,
                                      Id = o.Id
                                  };

            var totalCount = await filteredBusinessImpacts.CountAsync();

            var dbList = await businessImpacts.ToListAsync();
            var results = new List<GetBusinessImpactForViewDto>();

            foreach (var o in dbList)
            {
                // Convert comma-separated organization unit IDs to names
                string organizationUnitNames = "";
                if (!string.IsNullOrWhiteSpace(o.OrganizationUnits))
                {
                    var orgUnitIds = o.OrganizationUnits.Split(',').Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
                    if (orgUnitIds.Any())
                    {
                        var longIds = orgUnitIds.Where(id => long.TryParse(id.Trim(), out _))
                                               .Select(id => long.Parse(id.Trim())).ToList();
                        
                        var orgUnits = await _organizationUnitRepository.GetAll()
                                            .Where(ou => longIds.Contains(ou.Id))
                                            .Select(ou => ou.DisplayName)
                                            .ToListAsync();
                        organizationUnitNames = string.Join(", ", orgUnits);
                    }
                }

                var res = new GetBusinessImpactForViewDto()
                {
                    BusinessImpact = new BusinessImpactDto
                    {

                        Title = o.Title,
                        NextReviewDate = o.NextReviewDate,
                        Methodology = o.Methodology,
                        Purpose = o.Purpose,
                        Steps = o.Steps,
                        OrganizationUnits = organizationUnitNames,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBusinessImpactForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Edit)]
        public async Task<GetBusinessImpactForEditOutput> GetBusinessImpactForEdit(EntityDto input)
        {
            var businessImpact = await _businessImpactRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBusinessImpactForEditOutput { BusinessImpact = ObjectMapper.Map<CreateOrEditBusinessImpactDto>(businessImpact) };

            return output;
        }
        public async Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitProcessesForTableDropdown(long Id)
        {
            var organizationUnitProcessCounts = await _biProcessRepository.GetAll()
           .GroupBy(x => x.OrganizationUnitId)
           .Select(groupedUsers => new
           {
               organizationUnitId = groupedUsers.Key,
               count = groupedUsers.Count()
           }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);
            //  if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            //   {
            var Departments = await GetAllChildAndInnerChildEntities(Id);
            return Departments
             .Select(organizationUnit => new RiskOrganizationUnitLookupTableDto
             {
                 Id = organizationUnit.Id,
                 DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString(),
                 ProcessCount = organizationUnitProcessCounts.ContainsKey(organizationUnit.Id) ? organizationUnitProcessCounts[organizationUnit.Id] : 0

             }).ToList();

        }
        public async Task<List<OrganizationUnit>> GetAllChildAndInnerChildEntities(long parentId)
        {
            var allChildEntities = new List<OrganizationUnit>();

            // Recursive function to get all child and inner child entities  
            async Task GetChildEntities(long parentId)
            {
                var childEntities = await _organizationUnitRepository.GetAll()
                    .Where(c => c.ParentId == parentId)
                    .ToListAsync();

                if (childEntities.Any())
                {
                    allChildEntities.AddRange(childEntities);
                    foreach (var childEntity in childEntities)
                    {
                        await GetChildEntities(childEntity.Id); // Recursively get child entities of the current child entities  
                    }
                }
            }

            await GetChildEntities(parentId);
            return allChildEntities;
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


        public async Task<List<RiskOrganizationUnitLookupTableDto>> GetCompanies()
        {
            return await _organizationUnitRepository.GetAll().Where(c => c.ParentId == null)
                .Select(organizationUnit => new RiskOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();

        }

        public async Task<object> CreateOrEdit(CreateOrEditBusinessImpactDto input)
        {
            int? id = 0;
            if (input.Id == null)
            {
                id = await Create(input);
            }
            else
            {
                await Update(input);
                id = input.Id;
            }


            return id;
        }

        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Create)]
        protected virtual async Task<int> Create(CreateOrEditBusinessImpactDto input)
        {
            var businessImpact = ObjectMapper.Map<BusinessImpact>(input);
            if (input.OrganizationUnits != null)
            {
                businessImpact.OrganizationUnits = string.Join(",", input.OrganizationUnits);

            }
            if (input.Teams != null)
            {
                businessImpact.Teams = string.Join(",", input.Teams);

            }
            if (AbpSession.TenantId != null)
            {
                businessImpact.TenantId = (int?)AbpSession.TenantId;
            }

            var id =await _businessImpactRepository.InsertOrUpdateAndGetIdAsync(businessImpact);

            //foreach (var itm in input.Departments)
            //{
            //    var Departments = ObjectMapper.Map<BIDepartment>(itm);
            //    if (AbpSession.TenantId != null)
            //    {
            //        Departments.TenantId = (int?)AbpSession.TenantId;
            //    }
            //    Departments.BusinessImpactId = id;


            //    await _biDepartmentRepository.InsertOrUpdateAsync(Departments);
            //}
            return id;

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


        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Edit)]
        protected virtual async Task Update(CreateOrEditBusinessImpactDto input)
        {
            var businessImpact = await _businessImpactRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.OrganizationUnits != null)
            {
                input.OrganizationUnits = string.Join(",", input.OrganizationUnits);

            }
            if (input.Teams != null)
            {
                businessImpact.Teams = string.Join(",", input.Teams);

            }
            ObjectMapper.Map(input, businessImpact);

            //foreach (var itm in input.Departments)
            //{
            //    var Departments = ObjectMapper.Map<BIDepartment>(itm);
            //    if (AbpSession.TenantId != null)
            //    {
            //        Departments.TenantId = (int?)AbpSession.TenantId;
            //    }
            //    Departments.BusinessImpactId = (int)input.Id;


            //    await _biDepartmentRepository.InsertOrUpdateAsync(Departments);
            //}
        }

        [AbpAuthorize(AppPermissions.Pages_BusinessImpacts_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _businessImpactRepository.DeleteAsync(input.Id);
        }

        // Dependency page methods implementation
        public async Task<List<OrganizationUnitDto>> GetAllOrganizationUnitDepartmentsForTableDropdown(long companyId)
        {
            return await _organizationUnitRepository.GetAll()
                .Where(ou => ou.ParentId == companyId)
                .Select(ou => new OrganizationUnitDto
                {
                    Id = ou.Id,
                    DisplayName = ou.DisplayName
                })
                .ToListAsync();
        }

        public async Task<List<BIProcessDto>> GetProcessesByDepartment(int departmentId)
        {
            return await _biProcessRepository.GetAll()
                .Where(p => p.OrganizationUnitId == departmentId)
                .Select(p => new BIProcessDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    OrganizationUnitId = p.OrganizationUnitId
                })
                .ToListAsync();
        }

        public async Task<List<BIProcessDto>> GetProcessesByDepartments(int[] departmentIds)
        {
            var longDepartmentIds = departmentIds.Select(id => (long)id).ToArray();
            
            return await _biProcessRepository.GetAll()
                .Where(p => longDepartmentIds.Contains(p.OrganizationUnitId ?? 0))
                .Include(p => p.OrganizationUnitFk)
                .Select(p => new BIProcessDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    OrganizationUnitId = p.OrganizationUnitId,
                    OrganizationUnitDisplayName = p.OrganizationUnitFk != null ? p.OrganizationUnitFk.DisplayName : ""
                })
                .ToListAsync();
        }

        public async Task SaveProcessDependencies(int processId, string upstreamDependencies, string downstreamDependencies, string externalDependencies = null)
        {
            // Save to BIGeneral table as authoritative source
            // First find or create BIGeneral record for this process
            var biGeneral = await _biGeneralRepository.FirstOrDefaultAsync(bg => bg.BIProcessId == processId);
            
            if (biGeneral == null)
            {
                // Create new BIGeneral record
                biGeneral = new BIGeneral
                {
                    BIProcessId = processId,
                    TenantId = AbpSession.TenantId,
                    UpstreamDependenciesJson = upstreamDependencies,
                    DownstreamDependenciesJson = downstreamDependencies,
                    ExternalDependenciesJson = externalDependencies,
                    DependenciesJson = $"{{\"upstream\":{upstreamDependencies ?? "[]"},\"downstream\":{downstreamDependencies ?? "[]"},\"external\":{externalDependencies ?? "[]"}}}"
                };
                await _biGeneralRepository.InsertAsync(biGeneral);
            }
            else
            {
                // Update existing BIGeneral record
                biGeneral.UpstreamDependenciesJson = upstreamDependencies;
                biGeneral.DownstreamDependenciesJson = downstreamDependencies;
                biGeneral.ExternalDependenciesJson = externalDependencies;
                biGeneral.DependenciesJson = $"{{\"upstream\":{upstreamDependencies ?? "[]"},\"downstream\":{downstreamDependencies ?? "[]"},\"external\":{externalDependencies ?? "[]"}}}";
                await _biGeneralRepository.UpdateAsync(biGeneral);
            }
        }

        public async Task<GetBIProcessForEditOutput> GetAllBIProcess(int? id)
        {
            var processes = await _biProcessRepository.GetAll()
                .Where(p => p.OrganizationUnitId == id)
                .Select(p => new BIProcessDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    OrganizationUnitId = p.OrganizationUnitId,
                    BusinessImpactId = p.BusinessImpactId,
                    DependenciesJson = p.DependenciesJson,
                    UpstreamDependenciesJson = p.UpstreamDependenciesJson,
                    DownstreamDependenciesJson = p.DownstreamDependenciesJson
                })
                .ToListAsync();

            return new GetBIProcessForEditOutput
            {
                Processes = processes
            };
        }
        
        public async Task<List<BIProcessGroupDto>> GetAllDepartmentWithBIProcess(long[] Departments, int? type)
        {
            var data = (from rh in _biProcessRepository.GetAll()
                        join Bg in _biGeneralRepository.GetAll() on rh.Id equals Bg.BIProcessId into j1
                        from s1 in j1.DefaultIfEmpty()
                        where Departments.Contains((long)rh.OrganizationUnitId)
                        select new CreateOrEditBIProcessDto
                        {
                            Id = rh.Id,
                            Title = rh.Title,
                            RTO = s1.RTO,
                            OrganizationUnitId = (int)rh.OrganizationUnitId,
                            BIGenerals = s1 != null
                            ? new List<BIGeneralDto> {
                             new BIGeneralDto {
                            Id = s1.Id,
                            Description = s1.Description,
                            PeakPeriod = s1.PeakPeriod,
                            MinimumLevel = s1.MinimumLevel,
                            PrimaryLocation = s1.PrimaryLocation,
                            IsRemoteWorkPosibble = s1.IsRemoteWorkPosibble,
                            Teams = s1.Teams,
                            FTEMax = s1.FTEMax,
                            FTEMin = s1.FTEMin,
                            ProcessOwner = s1.ProcessOwner,
                            BIProcessId = s1.BIProcessId,
                            DependencyType = s1.DependencyType,
                            DependencyDescription = s1.DependencyDescription,
                            Comments = s1.Comments,
                            Processes = s1.Processes,
                            Activity = s1.Activity,
                            Vendors = s1.Vendors,
                            UpDepartments = s1.UpDepartments,
                            DNDepartments = s1.DNDepartments,
                            EActivity = s1.EActivity,
                            UActivity = s1.UActivity,
                            DActivity = s1.DActivity,
                            EComments = s1.EComments,
                            DComments = s1.DComments,
                            UComments = s1.UComments,
                            RTO = s1.RTO,
                            MTPD = s1.MTPD,
                            MBCO = s1.MBCO,
                            Rationale = s1.Rationale,
                            WorsePossibleTimeOfDisruption = s1.WorsePossibleTimeOfDisruption,
                            UpProcesses = s1.UpProcesses,
                            DNProcesses = s1.DNProcesses,
                            ResourcesJson = s1.ResourcesJson,
                            ImpactMatrix = s1.ImpactMatrix,
                            DownstreamDependenciesJson = s1.DownstreamDependenciesJson,
                            UpstreamDependenciesJson = s1.UpstreamDependenciesJson,
                            DependenciesJson = s1.DependenciesJson

                             }
                            }
                            : new List<BIGeneralDto>()


                        }).ToList();

            var grouped = data
                .GroupBy(x => x.OrganizationUnitId)
                .Select(g => new BIProcessGroupDto
                {
                    OrganizationUnitId = g.Key,
                    Processes = g.ToList()
                })
                .ToList();
            MapDependenciesToProcesses(grouped);
            return grouped;
        }
        //private void MapDependenciesToProcesses(List<BIProcessGroupDto> processGroups)
        //{
        //    if (processGroups == null)
        //        return;

        //    foreach (var group in processGroups)
        //    {
        //        if (group?.Processes == null)
        //            continue;

        //        foreach (var proc in group.Processes)
        //        {
        //            string jsonDownstream = proc.DownstreamDependenciesJson;
        //            string jsonUpstream = proc.UpstreamDependenciesJson;

        //            // Fallback from BIGenerals
        //            if (string.IsNullOrWhiteSpace(jsonDownstream))
        //            {
        //                jsonDownstream = proc.BIGenerals?
        //                    .Select(bg => bg.DownstreamDependenciesJson)
        //                    .FirstOrDefault(j => !string.IsNullOrWhiteSpace(j));
        //            }
        //            if (string.IsNullOrWhiteSpace(jsonUpstream))
        //            {
        //                jsonUpstream = proc.BIGenerals?
        //                    .Select(bg => bg.UpstreamDependenciesJson)
        //                    .FirstOrDefault(j => !string.IsNullOrWhiteSpace(j));
        //            }

        //            if (string.IsNullOrWhiteSpace(jsonDownstream))
        //                continue;

        //            try
        //            {
        //                proc.DownstreamDependencies = JsonConvert.DeserializeObject<List<DependencyMatrix>>(jsonDownstream);
        //            }
        //            catch
        //            {
        //                // ignore corrupt JSON
        //            }

        //            if (string.IsNullOrWhiteSpace(jsonUpstream))
        //                continue;

        //            try
        //            {
        //                proc.UpstreamDependencies = JsonConvert.DeserializeObject<List<DependencyMatrix>>(jsonUpstream);
        //            }
        //            catch
        //            {
        //                // ignore corrupt JSON
        //            }
        //        }
        //    }
        //}

        //private void MapDependenciesToProcesses(List<BIProcessGroupDto> groups)
        //{
        //    if (groups == null) return;

        //    foreach (var proc in groups
        //        .Where(g => g?.Processes != null)
        //        .SelectMany(g => g.Processes))
        //    {
        //        string dsJson = proc.DownstreamDependenciesJson
        //                      ?? proc.BIGenerals?.FirstOrDefault(bg =>
        //                             !string.IsNullOrWhiteSpace(bg.DownstreamDependenciesJson))
        //                         ?.DownstreamDependenciesJson;

        //        string usJson = proc.UpstreamDependenciesJson
        //                      ?? proc.BIGenerals?.FirstOrDefault(bg =>
        //                             !string.IsNullOrWhiteSpace(bg.UpstreamDependenciesJson))
        //                         ?.UpstreamDependenciesJson;

        //        // Parse Downstream
        //        if (!string.IsNullOrWhiteSpace(dsJson))
        //        {
        //            try { proc.DownstreamDependencies = JsonConvert.DeserializeObject<List<DependencyMatrix>>(dsJson); }
        //            catch { proc.DownstreamDependencies = new List<DependencyMatrix>(); }
        //        }

        //        // Parse Upstream
        //        if (!string.IsNullOrWhiteSpace(usJson))
        //        {
        //            try { proc.UpstreamDependencies = JsonConvert.DeserializeObject<List<DependencyMatrix>>(usJson); }
        //            catch { proc.UpstreamDependencies = new List<DependencyMatrix>(); }
        //        }

        //            try
        //            {
        //            string rsJson = proc.ResourcesJson
        //                  ?? proc.BIGenerals?.FirstOrDefault(bg =>
        //                         !string.IsNullOrWhiteSpace(bg.ResourcesJson))
        //                     ?.ResourcesJson;
        //            var obj = JsonConvert.DeserializeObject<PeopleJsonRoot>(rsJson);
        //                var subcategories = obj?.People?.Subcategories ?? new List<PeopleSubcategory>();
        //                var customColumns = obj?.People?.CustomColumnHeaders ?? new List<PeopleCustomColumnHeader>();

        //                proc.PeopleSubcategories = subcategories;
        //                proc.PeopleCustomColumnHeaders = customColumns;

        //                // Dynamic headers: Name, NormalBusiness, unique criticalities, custom columns
        //                proc.PeopleTableHeaders = new List<string> { "Name", "NormalBusiness" };
        //                var criticalityHeaders = subcategories
        //                    .SelectMany(s => s.Criticalities ?? new List<string>())
        //                    .Distinct()
        //                    .ToList();
        //                proc.PeopleTableHeaders.AddRange(criticalityHeaders);
        //                proc.PeopleTableHeaders.AddRange(customColumns.Select(c => c.Name));

        //                // Build table rows
        //                proc.PeopleTableRows = new List<Dictionary<string, object>>();
        //                foreach (var sub in subcategories)
        //                {
        //                    var row = new Dictionary<string, object>
        //                    {
        //                        ["Name"] = sub.Name,
        //                        ["NormalBusiness"] = sub.NormalBusiness
        //                    };

        //                    // Fill criticalities
        //                    foreach (var c in criticalityHeaders)
        //                        row[c] = sub.Criticalities != null && sub.Criticalities.Contains(c) ? c : "";

        //                    // Fill custom columns
        //                    if (sub.CustomColumns != null)
        //                        foreach (var kvp in sub.CustomColumns)
        //                            row[kvp.Key] = kvp.Value;

        //                    proc.PeopleTableRows.Add(row);
        //                }
        //            }
        //            catch
        //            {
        //                proc.PeopleSubcategories = new List<PeopleSubcategory>();
        //                proc.PeopleCustomColumnHeaders = new List<PeopleCustomColumnHeader>();
        //                proc.PeopleTableHeaders = new List<string>();
        //                proc.PeopleTableRows = new List<Dictionary<string, object>>();
        //            }

        //    }
        //}
        private void MapDependenciesToProcesses(List<BIProcessGroupDto> groups)
        {
            if (groups == null) return;

            foreach (var proc in groups
                .Where(g => g?.Processes != null)
                .SelectMany(g => g.Processes))
            {
                // -------------------- DOWNSTREAM --------------------
                string dsJson = proc.DownstreamDependenciesJson
                              ?? proc.BIGenerals?.FirstOrDefault(bg =>
                                     !string.IsNullOrWhiteSpace(bg.DownstreamDependenciesJson))
                                 ?.DownstreamDependenciesJson;

                if (!string.IsNullOrWhiteSpace(dsJson))
                {
                    try { proc.DownstreamDependencies = JsonConvert.DeserializeObject<List<DependencyMatrix>>(dsJson); }
                    catch { proc.DownstreamDependencies = new List<DependencyMatrix>(); }
                }

                // -------------------- UPSTREAM --------------------
                string usJson = proc.UpstreamDependenciesJson
                              ?? proc.BIGenerals?.FirstOrDefault(bg =>
                                     !string.IsNullOrWhiteSpace(bg.UpstreamDependenciesJson))
                                 ?.UpstreamDependenciesJson;

                if (!string.IsNullOrWhiteSpace(usJson))
                {
                    try { proc.UpstreamDependencies = JsonConvert.DeserializeObject<List<DependencyMatrix>>(usJson); }
                    catch { proc.UpstreamDependencies = new List<DependencyMatrix>(); }
                }

                // -------------------- PEOPLE / RESOURCES JSON --------------------
                //string rsJson = proc.ResourcesJson
                //                ?? proc.BIGenerals?.FirstOrDefault(bg =>
                //                       !string.IsNullOrWhiteSpace(bg.ResourcesJson))
                //                   ?.ResourcesJson;
                //proc.ResourceRoot = JsonConvert.DeserializeObject<RootDto>(rsJson);
                try
                {
                    string rsJson = proc.ResourcesJson
                                ?? proc.BIGenerals?.FirstOrDefault(bg =>
                                       !string.IsNullOrWhiteSpace(bg.ResourcesJson))
                                   ?.ResourcesJson;

                    if (string.IsNullOrWhiteSpace(rsJson))
                        throw new Exception("People/Resources JSON not found");

                    var obj = JsonConvert.DeserializeObject<PeopleJsonRoot>(rsJson);

                    var subcategories = obj?.People?.Subcategories ?? new List<PeopleSubcategory>();
                    var customColumns = obj?.People?.CustomColumnHeaders ?? new List<PeopleCustomColumnHeader>();

                    proc.PeopleSubcategories = subcategories;
                    proc.PeopleCustomColumnHeaders = customColumns;

                    // -------------------- BUILD HEADERS --------------------
                    var headers = new List<string> { "Name", "NormalBusiness" };

                    var criticalityHeaders = subcategories
                        .SelectMany(s => s.Criticalities ?? new List<string>())
                        .Distinct()
                        .ToList();

                    headers.AddRange(criticalityHeaders); // ZXC, XC, etc.
                    headers.AddRange(customColumns.Select(c => c.Name)); // abc, etc.

                    proc.PeopleTableHeaders = headers;

                    // -------------------- BUILD ROWS (In Same Header Order) --------------------
                    proc.PeopleTableRows = new List<Dictionary<string, object>>();

                    foreach (var sub in subcategories)
                    {
                        var row = new Dictionary<string, object>();

                        foreach (var header in headers)
                        {
                            if (header == "Name")
                                row[header] = sub.Name;

                            else if (header == "NormalBusiness")
                                row[header] = sub.NormalBusiness;

                            else if (sub.Criticalities != null && sub.Criticalities.Contains(header))
                                row[header] = header;  // show value (ZXC, XC)

                            else if (sub.CustomColumns != null && sub.CustomColumns.ContainsKey(header))
                                row[header] = sub.CustomColumns[header];

                            else
                                row[header] = "";   // blank if not available
                        }

                        proc.PeopleTableRows.Add(row);
                    }
                }
                catch
                {
                    proc.PeopleSubcategories = new List<PeopleSubcategory>();
                    proc.PeopleCustomColumnHeaders = new List<PeopleCustomColumnHeader>();
                    proc.PeopleTableHeaders = new List<string>();
                    proc.PeopleTableRows = new List<Dictionary<string, object>>();
                }
            }
        }

    }
}