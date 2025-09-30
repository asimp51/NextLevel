using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Organizations;
using Abp.Runtime.Security;
using Abp.Timing;
using Abp.UI;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using GRC.Dto;
using GRC.FileStorage;
using GRC.Lookups;
using GRC.LookUps;
using GRC.MRM.Dtos;
using GRC.Storage;
using GRC.StoreProcedure;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.WindowsAzure.Storage.Blob;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Security.Policy;
using System.Threading.Tasks;

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BCPlans)]
    public class BCPlansAppService : GRCAppServiceBase, IBCPlansAppService
    {
        private readonly IRepository<BCPlan> _bcPlanRepository;
        private readonly IRepository<TblTeam, int> _lookup_tblTeamRepository;
        private readonly IRepository<TblTeamMember, int> _lookup_tblTeamMemberRepository;
        private readonly IRepository<BCRevoveryStrategy, int> _lookup_bcRevoveryStrategyRepository;
        private readonly IRepository<BIProcess, int> _lookup_biProcessRepository;
        private readonly IRepository<Vendor, int> _lookup_vendorRepository;
        private readonly IRepository<BIGeneral, int> _lookup_biGeneralRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public BCPlansAppService(IRepository<BCPlan> bcPlanRepository, IRepository<TblTeam, int> lookup_tblTeamRepository, IRepository<TblTeamMember, int> lookup_tblTeamMemberRepository, IRepository<BCRevoveryStrategy, int> lookup_bcRevoveryStrategyRepository, IRepository<BIProcess, int> lookup_biProcessRepository, IRepository<Vendor, int> lookup_vendorRepository, IRepository<BIGeneral, int> lookup_biGeneralRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<ProjectFile> projectFileRepository, IBlobMethods blobMethods, IStoreProcedureRepository storeProcedureRepository)
        {
            _bcPlanRepository = bcPlanRepository;
            _lookup_tblTeamRepository = lookup_tblTeamRepository;
            _lookup_tblTeamMemberRepository = lookup_tblTeamMemberRepository;
            _lookup_bcRevoveryStrategyRepository = lookup_bcRevoveryStrategyRepository;
            _lookup_biProcessRepository = lookup_biProcessRepository;
            _lookup_vendorRepository = lookup_vendorRepository;
            _lookup_biGeneralRepository = lookup_biGeneralRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _projectFileRepository = projectFileRepository;
            _blobMethods = blobMethods;
            _storeProcedureRepository = storeProcedureRepository;
        }

        public async Task<PagedResultDto<GetBCPlanForViewDto>> GetAll(GetAllBCPlansInput input)
        {

            var filteredBCPlans = _bcPlanRepository.GetAll()
                        .Include(e => e.TblTeamFk)
                        .Include(e => e.BCRevoveryStrategyFk)
                        .Include(e => e.BIProcessFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Scope.Contains(input.Filter) || e.Objective.Contains(input.Filter) || e.Responsibilities.Contains(input.Filter) || e.Criteria.Contains(input.Filter) || e.DisruptionJson.Contains(input.Filter) || e.LinkedProcess.Contains(input.Filter) || e.RecoveryStrategies.Contains(input.Filter) || e.Teams.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ScopeFilter), e => e.Scope == input.ScopeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveFilter), e => e.Objective == input.ObjectiveFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ResponsibilitiesFilter), e => e.Responsibilities == input.ResponsibilitiesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CriteriaFilter), e => e.Criteria == input.CriteriaFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DisruptionJsonFilter), e => e.DisruptionJson == input.DisruptionJsonFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LinkedProcessFilter), e => e.LinkedProcess == input.LinkedProcessFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RecoveryStrategiesFilter), e => e.RecoveryStrategies == input.RecoveryStrategiesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TeamsFilter), e => e.Teams == input.TeamsFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TblTeamFk != null && e.TblTeamFk.TeamName == input.TblTeamTeamNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BCRevoveryStrategyTitleFilter), e => e.BCRevoveryStrategyFk != null && e.BCRevoveryStrategyFk.Title == input.BCRevoveryStrategyTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BIProcessTitleFilter), e => e.BIProcessFk != null && e.BIProcessFk.Title == input.BIProcessTitleFilter);

            var pagedAndFilteredBCPlans = filteredBCPlans
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcPlans = from o in pagedAndFilteredBCPlans
                          join o1 in _lookup_tblTeamRepository.GetAll() on o.TblTeamId equals o1.Id into j1
                          from s1 in j1.DefaultIfEmpty()

                          join o2 in _lookup_bcRevoveryStrategyRepository.GetAll() on o.BCRevoveryStrategyId equals o2.Id into j2
                          from s2 in j2.DefaultIfEmpty()

                          join o3 in _lookup_biProcessRepository.GetAll() on o.BIProcessId equals o3.Id into j3
                          from s3 in j3.DefaultIfEmpty()

                          select new
                          {

                              o.Title,
                              o.Description,
                              o.Scope,
                              o.Objective,
                              o.Responsibilities,
                              o.Criteria,
                              o.DisruptionJson,
                              o.LinkedProcess,
                              o.RecoveryStrategies,
                              o.Teams,
                              o.FilePath,
                              o.FileExtension,
                              o.FileName,
                              o.FileSize,
                              o.IsAttachment,
                              o.CommunicationJson,
                              o.RecoveryStrategyDetail,
                              o.BIProcessIds,
                              o.DependencyJson,
                              o.TeamsIds,
                              o.UserId,
                              o.BCPRoleIds,
                              o.BackUBCPRoleIds,
                              o.VendorsIds,
                              Id = o.Id,
                              TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString(),
                              BCRevoveryStrategyTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString(),
                              BIProcessTitle = s3 == null || s3.Title == null ? "" : s3.Title.ToString()
                          };

            var totalCount = await filteredBCPlans.CountAsync();

            var dbList = await bcPlans.ToListAsync();
            var results = new List<GetBCPlanForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCPlanForViewDto()
                {
                    BCPlan = new BCPlanDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Scope = o.Scope,
                        Objective = o.Objective,
                        Responsibilities = o.Responsibilities,
                        Criteria = o.Criteria,
                        DisruptionJson = o.DisruptionJson,
                        LinkedProcess = o.LinkedProcess,
                        RecoveryStrategies = o.RecoveryStrategies,
                        Teams = o.Teams,
                        FilePath = o.FilePath,
                        FileExtension = o.FileExtension,
                        FileName = o.FileName,
                        FileSize = o.FileSize,
                        IsAttachment = o.IsAttachment,
                        CommunicationJson = o.CommunicationJson,
                        RecoveryStrategyDetail = o.RecoveryStrategyDetail,
                        BIProcessIds = o.BIProcessIds,
                        DependencyJson = o.DependencyJson,
                        TeamsIds = o.TeamsIds,
                        UserId = o.UserId,
                        BCPRoleIds = o.BCPRoleIds,
                        BackUBCPRoleIds = o.BackUBCPRoleIds,
                        VendorsIds = o.VendorsIds,
                        Id = o.Id,
                    },
                    TblTeamTeamName = o.TblTeamTeamName,
                    BCRevoveryStrategyTitle = o.BCRevoveryStrategyTitle,
                    BIProcessTitle = o.BIProcessTitle,
                    FileCount = _projectFileRepository.GetAll().Count(f => f.RecordId == o.Id && f.ModuleId == 15)
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCPlanForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCPlans_Edit)]
        public async Task<GetBCPlanForEditOutput> GetBCPlanForEdit(EntityDto input)
        {
            var bcPlan = await _bcPlanRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCPlanForEditOutput { BCPlan = ObjectMapper.Map<CreateOrEditBCPlanDto>(bcPlan) };

            if (output.BCPlan.TblTeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.BCPlan.TblTeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }

            if (output.BCPlan.BCRevoveryStrategyId != null)
            {
                var _lookupBCRevoveryStrategy = await _lookup_bcRevoveryStrategyRepository.FirstOrDefaultAsync((int)output.BCPlan.BCRevoveryStrategyId);
                output.BCRevoveryStrategyTitle = _lookupBCRevoveryStrategy?.Title?.ToString();
            }

            if (output.BCPlan.BIProcessId != null)
            {
                var _lookupBIProcess = await _lookup_biProcessRepository.FirstOrDefaultAsync((int)output.BCPlan.BIProcessId);
                output.BIProcessTitle = _lookupBIProcess?.Title?.ToString();
            }

            return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditBCPlanDto input)
        {
            int Id = 0;
            if (input.Id == null)
            {
                Id = await Create(input);
            }
            else
            {
                Id = await Update(input);
            }
            return Id;
        }

        [AbpAuthorize(AppPermissions.Pages_BCPlans_Create)]
        protected virtual async Task<int> Create(CreateOrEditBCPlanDto input)
        {
            var bcPlan = ObjectMapper.Map<BCPlan>(input);

            if (AbpSession.TenantId != null)
            {
                bcPlan.TenantId = (int?)AbpSession.TenantId;
            }

          return  await _bcPlanRepository.InsertAndGetIdAsync(bcPlan);

        }

        [AbpAuthorize(AppPermissions.Pages_BCPlans_Edit)]
        protected virtual async Task<int> Update(CreateOrEditBCPlanDto input)
        {
            var bcPlan = await _bcPlanRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcPlan);
            return (int)input.Id;

        }

        [AbpAuthorize(AppPermissions.Pages_BCPlans_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcPlanRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BCPlans)]
        public async Task<List<BCPlanTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown()
        {
            return await _lookup_tblTeamRepository.GetAll()
                .Select(tblTeam => new BCPlanTblTeamLookupTableDto
                {
                    Id = tblTeam.Id,
                    DisplayName = tblTeam == null || tblTeam.TeamName == null ? "" : tblTeam.TeamName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BCPlans)]
        public async Task<List<BCPlanBCRevoveryStrategyLookupTableDto>> GetAllBCRevoveryStrategyForTableDropdown()
        {
            return await _lookup_bcRevoveryStrategyRepository.GetAll()
                .Select(bcRevoveryStrategy => new BCPlanBCRevoveryStrategyLookupTableDto
                {
                    Id = bcRevoveryStrategy.Id,
                    DisplayName = bcRevoveryStrategy == null || bcRevoveryStrategy.Title == null ? "" : bcRevoveryStrategy.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BCPlans)]
        public async Task<List<BCPlanBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown()
        {
            return await _lookup_biProcessRepository.GetAll()
                .Select(biProcess => new BCPlanBIProcessLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<BCPlanBIProcessGroupedLookupTableDto>> GetAllBIProcessGroupedForTableDropdown()
        {
            var processesWithDepartments = await (from biProcess in _lookup_biProcessRepository.GetAll()
                                                  join orgUnit in _lookup_organizationUnitRepository.GetAll()
                                                  on biProcess.OrganizationUnitId equals orgUnit.Id
                                                  orderby orgUnit.DisplayName, biProcess.Title
                                                  select new
                                                  {
                                                      ProcessId = biProcess.Id,
                                                      ProcessTitle = biProcess.Title ?? "",
                                                      DepartmentName = orgUnit.DisplayName ?? "Unknown Department"
                                                  }).ToListAsync();

            var groupedProcesses = processesWithDepartments
                .GroupBy(p => p.DepartmentName)
                .Select(g => new BCPlanBIProcessGroupedLookupTableDto
                {
                    DepartmentName = g.Key,
                    Processes = g.Select(p => new BCPlanBIProcessLookupTableDto
                    {
                        Id = p.ProcessId,
                        DisplayName = p.ProcessTitle
                    }).ToList()
                })
                .OrderBy(g => g.DepartmentName)
                .ToList();

            return groupedProcesses;
        }

        public async Task<List<BCPlanVendorLookupTableDto>> GetAllVendorForTableDropdown()
        {
            return await _lookup_vendorRepository.GetAll()
                .Select(vendor => new BCPlanVendorLookupTableDto
                {
                    Id = vendor.Id,
                    DisplayName = vendor == null || vendor.SupplierName == null ? "" : vendor.SupplierName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BCPlans)]
        public async Task<List<ProcessWithRTODto>> GetProcessesWithRTO(int[] processIds)
        {
            if (processIds == null || processIds.Length == 0)
                return new List<ProcessWithRTODto>();

            var processesWithRTO = await (from process in _lookup_biProcessRepository.GetAll()
                                         join biGeneral in _lookup_biGeneralRepository.GetAll()
                                         on process.Id equals biGeneral.BIProcessId into biGeneralGroup
                                         from biGeneral in biGeneralGroup.DefaultIfEmpty()
                                         where processIds.Contains(process.Id)
                                         select new ProcessWithRTODto
                                         {
                                             ProcessId = process.Id,
                                             ProcessName = process.Title ?? "",
                                             RTO = biGeneral != null ? biGeneral.RTO ?? "Not Defined" : "Not Defined",
                                             UpstreamDependenciesJson = process.UpstreamDependenciesJson ?? "",
                                             DownstreamDependenciesJson = process.DownstreamDependenciesJson ?? "",
                                             ExternalDependenciesJson = process.ExternalDependenciesJson ?? ""
                                         }).ToListAsync();

            return processesWithRTO;
        }

        public async Task<string> UploadDocument(IFormFile files, string documentFolder)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            if (files.Length > 0)
            {
                //process file
                using (var ms = new MemoryStream())
                {
                    var FileName = files.FileName;
                    //take out the timestamp
                    //  var Timestamp = FindTextBetween(FileName, "[", "]");
                    //   FileName = FileName.Replace("[" + Timestamp + "]", "");

                    var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    var Extension = Path.GetExtension(FileName);
                    //put the timestamp back in
                    //   FileName = documentFolder + "/" + FileNameWithoutExtension + "[" + GetTimestamp() + "]" + Extension;

                    FileName = documentFolder + "/" + FileNameWithoutExtension + Extension;

                    var DisplayString = L("DocumentUploadedBy", UserManager.GetUserById((long)AbpSession.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));
                    var MediaType = files.ContentType;

                    files.CopyTo(ms);
                    var fileBytes = ms.ToArray();

                    // post to BlobStorage
                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", MediaType);
                    metaData.Add("TenantId", AbpSession.TenantId.ToString());
                    metaData.Add("UserId", AbpSession.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", documentFolder);

                    var blob = await _blobMethods.UploadFromByteArray(fileBytes, FileName, MediaType, metaData, "no-cache");

                    // Get a reference to a blob  
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(files.FileName);
                    URL = blob.Uri.ToString();
                }
            }
            return URL;
        }

        public async Task<IEnumerable<Employee>> UserListWithDepartment()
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
                    Expanded = false,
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
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
            }
            return result;
        }

        public async Task<List<TeamDetailDto>> GetTeamDetails(int[] teamIds)
        {
            if (teamIds == null || teamIds.Length == 0)
                return new List<TeamDetailDto>();

            // Get team details with team leader and members using proper relationships
            var teamDetails = await (from team in _lookup_tblTeamRepository.GetAll()
                                   join manager in UserManager.Users on team.ManagerId equals manager.Id into managerGroup
                                   from manager in managerGroup.DefaultIfEmpty()
                                   where teamIds.Contains(team.Id)
                                   select new TeamDetailDto
                                   {
                                       TeamId = team.Id,
                                       TeamName = team.TeamName,
                                       CreatedDate = team.CreationTime,
                                       TeamLeader = manager != null ? new TeamLeaderDto
                                       {
                                           UserId = manager.Id,
                                           FullName = manager.FullName,
                                           Email = manager.EmailAddress,
                                           PhoneNumber = manager.PhoneNumber,
                                           ProfilePictureUrl = $"/Profile/GetProfilePictureByUser?userId={manager.Id}"
                                       } : null,
                                       TeamMembers = (from teamMember in _lookup_tblTeamMemberRepository.GetAll()
                                                    join user in UserManager.Users on teamMember.UserId equals user.Id
                                                    where teamMember.TblTeamId == team.Id
                                                    select new TeamMemberDto
                                                    {
                                                        UserId = user.Id,
                                                        FullName = user.FullName,
                                                        Email = user.EmailAddress,
                                                        PhoneNumber = user.PhoneNumber,
                                                        ProfilePictureUrl = $"/Profile/GetProfilePictureByUser?userId={user.Id}",
                                                        Role = "Member"
                                                    }).ToList()
                                   }).ToListAsync();

            return teamDetails;
        }

        public async Task<List<VendorDetailDto>> GetVendorDetails(int[] vendorIds)
        {
            if (vendorIds == null || vendorIds.Length == 0)
                return new List<VendorDetailDto>();

            // Get vendor details
            var vendorDetails = await (from vendor in _lookup_vendorRepository.GetAll()
                                     where vendorIds.Contains(vendor.Id)
                                     select new VendorDetailDto
                                     {
                                         VendorId = vendor.Id,
                                         VendorName = vendor.SupplierName,
                                         Address = vendor.PrimaryAddress,
                                         Services = vendor.Services,
                                         CreatedDate = vendor.CreationTime,
                                         PrimaryContact = new VendorContactDto
                                         {
                                             ContactPersonName = vendor.PrimaryContactPerson,
                                             Email = vendor.PrimaryEmail,
                                             Phone = vendor.PrimaryPhone,
                                             Address = vendor.PrimaryAddress,
                                             Resource = vendor.PrimaryResource,
                                             IsPrimary = true
                                         },
                                         SecondaryContact = new VendorContactDto
                                         {
                                             ContactPersonName = vendor.SecondaryContactPerson,
                                             Email = vendor.SecondaryEmail,
                                             Phone = vendor.SecondaryPhone,
                                             Address = vendor.SecondaryAddress,
                                             Resource = vendor.BackupResource,
                                             IsPrimary = false
                                         }
                                     }).ToListAsync();

            return vendorDetails;
        }
        public async Task<Tuple<Byte[], string>> DownloadDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DownloadToByteArray(container, url);


            return blob;
        }

        public async Task<bool> DeleteDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DeleteBlob(container, url);


            return blob;
        }
        public async Task<List<object>> GetBCPlanFiles(int bcPlanId)
        {
            var files = await _projectFileRepository.GetAll()
                .Where(f => f.RecordId == bcPlanId && f.ModuleId == 15)
                .Select(f => new
                {
                    Id = f.Id,
                    FileName = f.FileName,
                    DocumentName = f.DocumentName,
                    FileExtension = f.FileExtension,
                    ContentType = f.ContentType,
                    FileSize = f.FileSize,
                    CreationTime = f.CreationTime,
                    FilePath = SimpleStringCipher.Instance.Decrypt(f.FilePath)
                })
                .ToListAsync();

            return files.Cast<object>().ToList();
        }

    }
}