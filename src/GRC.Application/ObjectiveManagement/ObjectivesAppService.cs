using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.EntityFrameworkCore.EFPlus;
using Abp.Extensions;
using Abp.Linq;
using Abp.Linq.Extensions;
using Abp.Organizations;
using Abp.Timing;
using Abp.UI;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Common;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.FileStorage;
using GRC.Inspection.Dtos;
using GRC.InternalAudit.Dtos;
using GRC.Lookups;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using GRC.Migrations;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.MultiTenancy.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.ObjectiveManagement.Exporting;
using GRC.Organizations;
using GRC.RiskManagement.Dtos;
using GRC.StoreProcedure;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Ical.Net.CalendarComponents;
using IdentityModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Rest.Serialization;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using PayPalCheckoutSdk.Orders;
using System;
					using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UglyToad.PdfPig.Core;
using static GRC.Status.ModuleStatusNames;

namespace GRC.ObjectiveManagement
{
    [AbpAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesAppService : GRCAppServiceBase, IObjectivesAppService
    {
        private readonly IRepository<Objective> _objectiveRepository;
        private readonly IObjectivesExcelExporter _objectivesExcelExporter;
        private readonly IRepository<ObjectiveLevel, int> _lookup_objectiveLevelRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;
        private readonly IRepository<TblTeamMember> _tblTeamMemberRepository;
        private readonly IRepository<CorporateObjective> _corporateObjectiveRepository;
        private readonly IRepository<Todolist, int> _todolistRepository;
        private readonly IRepository<TblTeam, int> _lookup_tblTeamRepository;
        private readonly IRepository<KeyResult> _keyResultRepository;
        private readonly IRepository<LinkedCorporateObjective> _linkedCorporateObjectiveRepository;
        private readonly IRepository<LinkedObjective> _linkedObjectiveRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<Weekday> _weekdayRepository;
        private readonly IRepository<MRM.TaskStatus> _taskStatusRepository;
        private readonly IRepository<ProjectAssignee> _projectAssigneeRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBlobMethods _blobMethods;
        private readonly IRepository<ApplicationComments> _applicationCommentsRepository;

        public IAsyncQueryableExecuter AsyncQueryableExecuter
        {
            get;
            set;
        }
        public ObjectivesAppService(IBlobMethods blobMethods, IHttpContextAccessor httpContextAccessor,IRepository<ProjectAssignee> projectAssigneeRepository, IRepository<MRM.TaskStatus> taskStatusRepository, IRepository<Weekday> weekdayRepository, IRepository<Project> projectRepository, IUnitOfWorkManager unitOfWorkManager, IStoreProcedureRepository storeProcedureRepository, IRepository<LinkedObjective> linkedObjectiveRepository, IRepository<LinkedCorporateObjective> linkedCorporateObjectiveRepository, IRepository<KeyResult> keyResultRepository, IRepository<CorporateObjective> corporateObjectiveRepository, IRepository<TblTeamMember> tblTeamMemberRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository, IRepository<Objective> objectiveRepository, IObjectivesExcelExporter objectivesExcelExporter, IRepository<ObjectiveLevel, int> lookup_objectiveLevelRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<User, long> lookup_userRepository, IRepository<TblTeam, int> lookup_tblTeamRepository, IRepository<Todolist> todolistRepository,IRepository<ApplicationComments> applicationCommentsRepository)
        {
            _blobMethods = blobMethods;

            _todolistRepository = todolistRepository;
            _httpContextAccessor = httpContextAccessor;
            _objectiveRepository = objectiveRepository;
            _objectivesExcelExporter = objectivesExcelExporter;
            _lookup_objectiveLevelRepository = lookup_objectiveLevelRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_tblTeamRepository = lookup_tblTeamRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _agendaTaskRepository = agendaTaskRepository;
            _tblTeamMemberRepository = tblTeamMemberRepository;
            _corporateObjectiveRepository = corporateObjectiveRepository;
            _keyResultRepository = keyResultRepository;
            _linkedCorporateObjectiveRepository = linkedCorporateObjectiveRepository;
            _linkedObjectiveRepository = linkedObjectiveRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _projectRepository = projectRepository;
            _weekdayRepository = weekdayRepository;
            _taskStatusRepository = taskStatusRepository;
            _projectAssigneeRepository = projectAssigneeRepository;
            _todolistRepository = todolistRepository;
            _applicationCommentsRepository = applicationCommentsRepository;
        }
        public static string StripHTML(string input)
        {
            return Regex.Replace(input, "<.*?>", String.Empty);
        }

        public async Task<PagedResultDto<GetObjectiveForViewDto>> GetStrategies(GetAllObjectivesInput input)
        {
            var Allobjectives = _objectiveRepository.GetAll();

            var filteredObjectives = _objectiveRepository.GetAll()
                .Where(c => c.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Strategy)
                .WhereIf(!string.IsNullOrWhiteSpace(input.StrategyHubOrganizationUnitFilter), e => e.OrganizationUnitId.ToString() == input.StrategyHubOrganizationUnitFilter);

            var pagedAndFilteredObjectives = filteredObjectives
                    .OrderBy(input.Sorting ?? "id desc")
                    .PageBy(input);

            var objectives = from o in pagedAndFilteredObjectives


                             join o6 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o6.Id into j6
                             from s6 in j6.DefaultIfEmpty()
                             let strategicObjectivesCount = (from perspective in Allobjectives
                                                                    where perspective.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective && perspective.ParentId == o.Id
                                                                    from strategicObjective in Allobjectives
                                                                    where strategicObjective.Type == (int?)ObjectiveType.StrategicObjective && strategicObjective.ParentId == perspective.Id
                                                                    select strategicObjective
                                                                ).Count()
                                                            

            select new GetObjectiveForViewDto()
                             {
                                 Objective = new ObjectiveDto
                                 {
                                     Description = StripHTML(o.Description),
                                     Id = o.Id,
                                     Duration = o.Duration,
                                     CreationTime = o.CreationTime,
                                     CreatorUserId = o.CreatorUserId
                                 },
                                 UserName3 = s6 == null ? "" : s6.FullName,
                                 StrategicObjectivesCount = strategicObjectivesCount
                             };

            var totalCount = await filteredObjectives.CountAsync();

            return new PagedResultDto<GetObjectiveForViewDto>(
                totalCount,
                await objectives.ToListAsync()
            );




        }

        public async Task<PagedResultDto<GetObjectiveForViewDto>> GetAllProjects(GetAllObjectivesInput input)
        {
          //  if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
         //   {
                var filteredObjectives = _objectiveRepository.GetAll()
       // .Include(e => e.ObjectiveLevelFk)
      //  .Include(e => e.OrganizationUnitFk)
     //   .Include(e => e.UserFk)
     //   .Include(e => e.TeamFk)
        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.Score.Contains(input.Filter))
        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
        .WhereIf(input.IsArchieveFilter > -1, e => (input.IsArchieveFilter == 1 && e.IsArchieve) || (input.IsArchieveFilter == 0 && !e.IsArchieve))
        .WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter), e => e.Score == input.ScoreFilter)
        //.WhereIf(input.MinObjectivePeriodFilter != null, e => e.ObjectivePeriod >= input.MinObjectivePeriodFilter)
        //.WhereIf(input.MaxObjectivePeriodFilter != null, e => e.ObjectivePeriod <= input.MaxObjectivePeriodFilter)
        //.WhereIf(input.MinFromDateFilter != null, e => e.FromDate >= input.MinFromDateFilter)
        //.WhereIf(input.MaxFromDateFilter != null, e => e.FromDate <= input.MaxFromDateFilter)
        //.WhereIf(input.MinToDateFilter != null, e => e.ToDate >= input.MinToDateFilter)
        //.WhereIf(input.MaxToDateFilter != null, e => e.ToDate <= input.MaxToDateFilter)
        //.WhereIf(input.IsQuarterlyFilter > -1,  e => (input.IsQuarterlyFilter == 1 && e.IsQuarterly) || (input.IsQuarterlyFilter == 0 && !e.IsQuarterly) )
        .WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
        .WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
        //.WhereIf(input.IsTeamFilter > -1,  e => (input.IsTeamFilter == 1 && e.IsTeam) || (input.IsTeamFilter == 0 && !e.IsTeam) )
        .WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveLevelLevelNameFilter), e => e.ObjectiveLevelFk != null && e.ObjectiveLevelFk.LevelName == input.ObjectiveLevelLevelNameFilter)
        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
        .WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TeamFk != null && e.TeamFk.TeamName == input.TblTeamTeamNameFilter)
        .Where(e => e.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Project);

                var pagedAndFilteredObjectives = filteredObjectives
                    .OrderBy(input.Sorting ?? "id desc")
                    .PageBy(input);

                var objectives = from o in pagedAndFilteredObjectives
                                 join o1 in _lookup_objectiveLevelRepository.GetAll() on o.ObjectiveLevelId equals o1.Id into j1
                                 from s1 in j1.DefaultIfEmpty()
                                 join o4 in _lookup_objectiveLevelRepository.GetAll() on o.ProjectId equals o4.Id into j4
                                 from s4 in j4.DefaultIfEmpty()


                                 join o3 in _lookup_userRepository.GetAll() on o.UserId equals o3.Id into j3
                                 from s3 in j3.DefaultIfEmpty()


                                 join o6 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o6.Id into j6
                                 from s6 in j6.DefaultIfEmpty()

                                 join o2 in _objectiveRepository.GetAll() on o.ParentId equals o2.Id into j2
                                 from s2 in j2.DefaultIfEmpty()
                                     //where o2.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Objective

                                 select new GetObjectiveForViewDto()
                                 {
                                     Objective = new ObjectiveDto
                                     {
                                         AutoCode = o.AutoCode,
                                         Description = StripHTML(o.Description),
                                         IsArchieve = o.IsArchieve,
                                         Score = o.Score,
                                         ObjectivePeriod = o.ObjectivePeriod,
                                         FromDate = o.FromDate,
                                         ToDate = o.ToDate,
                                         IsQuarterly = o.IsQuarterly,
                                         Progress = o.Progress,
                                         IsTeam = o.IsTeam,
                                         Id = o.Id,
                                         UserId = o.UserId,
                                         CreationTime = o.CreationTime,
                                         CreatorUserId = o.CreatorUserId,
                                         Status = o.Status
                                     },
                                     SpaceId = _projectRepository.GetAll().Where(c => c.MasterRecordId == o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Objective).FirstOrDefault().ParentId,
                                     ObjectiveLevelLevelName = s1 == null || s1.LevelName == null ? "" : s1.LevelName.ToString(),
                                    ObjectiveLevelProjectName = s4 == null || s4.LevelName == null ? "" : s4.LevelName.ToString(),
                                     UserName3 = s6 == null ? "" : s6.FullName.ToString(),
                                     UserName = s3 == null ? "" : s3.FullName.ToString(),
                                     ParentName = s2 == null ? "" : s2.Description.ToString()
                                 };

                var totalCount = await filteredObjectives.CountAsync();

                return new PagedResultDto<GetObjectiveForViewDto>(
                    totalCount,
                    await objectives.ToListAsync()
                );

            //}
            //else
            //{
            //    var claims = _httpContextAccessor.HttpContext.User.Claims;

            //    // Extract claims for Application_OrganizationUnits (array of numbers)
            //    var organizationUnitsClaims = claims
            //        .Where(c => c.Type == "Application_OrganizationUnits")
            //        .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
            //        .SelectMany(c => c);
            //    var parentOrganizationUnitsClaims = claims
            //        .Where(c => c.Type == "Application_ParentOrganizationUnits")
            //        .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
            //        .SelectMany(c => c);
            //    organizationUnitsClaims.Concat(parentOrganizationUnitsClaims).ToList();
            //    var parentOrganizationUnitClaims = claims
            //       .Where(c => c.Type == "Application_UserParentOrganizationUnit")
            //       .Select(c => Convert.ToInt64(c.Value));
            //    organizationUnitsClaims.Concat(parentOrganizationUnitClaims).ToList();


            //    // Extract claim for Application_OrganizationUnit (single number)
            //    var singleUnitClaims = claims
            //        .Where(c => c.Type == "Application_OrganizationUnit")
            //        .Select(c => Convert.ToInt64(c.Value));

            //    // Combine both lists
            //    var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();
            //    //using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
            //    //{
            //    var filteredObjectives = _objectiveRepository.GetAll()
            //                    .Include(e => e.ObjectiveLevelFk)
            //                    .Include(e => e.OrganizationUnitFk)
            //                    .Include(e => e.UserFk)
            //                    .Include(e => e.TeamFk)
            //                    .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.Score.Contains(input.Filter))
            //                    .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
            //                    .WhereIf(input.IsArchieveFilter > -1, e => (input.IsArchieveFilter == 1 && e.IsArchieve) || (input.IsArchieveFilter == 0 && !e.IsArchieve))
            //                    .WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter), e => e.Score == input.ScoreFilter)
            //                    //.WhereIf(input.MinObjectivePeriodFilter != null, e => e.ObjectivePeriod >= input.MinObjectivePeriodFilter)
            //                    //.WhereIf(input.MaxObjectivePeriodFilter != null, e => e.ObjectivePeriod <= input.MaxObjectivePeriodFilter)
            //                    //.WhereIf(input.MinFromDateFilter != null, e => e.FromDate >= input.MinFromDateFilter)
            //                    //.WhereIf(input.MaxFromDateFilter != null, e => e.FromDate <= input.MaxFromDateFilter)
            //                    //.WhereIf(input.MinToDateFilter != null, e => e.ToDate >= input.MinToDateFilter)
            //                    //.WhereIf(input.MaxToDateFilter != null, e => e.ToDate <= input.MaxToDateFilter)
            //                    //.WhereIf(input.IsQuarterlyFilter > -1,  e => (input.IsQuarterlyFilter == 1 && e.IsQuarterly) || (input.IsQuarterlyFilter == 0 && !e.IsQuarterly) )
            //                    .WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
            //                    .WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
            //                    //.WhereIf(input.IsTeamFilter > -1,  e => (input.IsTeamFilter == 1 && e.IsTeam) || (input.IsTeamFilter == 0 && !e.IsTeam) )
            //                    .WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveLevelLevelNameFilter), e => e.ObjectiveLevelFk != null && e.ObjectiveLevelFk.LevelName == input.ObjectiveLevelLevelNameFilter)
            //                    .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
            //                    .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
            //                    .WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TeamFk != null && e.TeamFk.TeamName == input.TblTeamTeamNameFilter)
            //                    .Where(e => (e.OrganizationUnitId == null && e.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Project) || (e.OrganizationUnitId!=null && e.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Project && organizationUnitIds.Contains((long)e.OrganizationUnitId)));


            //        var pagedAndFilteredObjectives = filteredObjectives
            //            .OrderBy(input.Sorting ?? "id desc")
            //            .PageBy(input);

            //    var objectives = from o in pagedAndFilteredObjectives
            //                     join o1 in _lookup_objectiveLevelRepository.GetAll() on o.ObjectiveLevelId equals o1.Id into j1
            //                     from s1 in j1.DefaultIfEmpty()
            //                     join o4 in _lookup_objectiveLevelRepository.GetAll() on o.ProjectId equals o4.Id into j4
            //                     from s4 in j4.DefaultIfEmpty()


            //                     join o3 in _lookup_userRepository.GetAll() on o.UserId equals o3.Id into j3
            //                     from s3 in j3.DefaultIfEmpty()


            //                     join o6 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o6.Id into j6
            //                     from s6 in j6.DefaultIfEmpty()

            //                     join o2 in _objectiveRepository.GetAll() on o.ParentId equals o2.Id into j2
            //                     from s2 in j2.DefaultIfEmpty()
            //                         //where o2.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Objective

            //                     select new GetObjectiveForViewDto()
            //                     {
            //                         Objective = new ObjectiveDto
            //                         {
            //                             AutoCode = o.AutoCode,
            //                             Description = StripHTML(o.Description),
            //                             IsArchieve = o.IsArchieve,
            //                             Score = o.Score,
            //                             ObjectivePeriod = o.ObjectivePeriod,
            //                             FromDate = o.FromDate,
            //                             ToDate = o.ToDate,
            //                             IsQuarterly = o.IsQuarterly,
            //                             Progress = o.Progress,
            //                             IsTeam = o.IsTeam,
            //                             Id = o.Id,
            //                             UserId = o.UserId,
            //                             CreationTime = o.CreationTime,
            //                             CreatorUserId = o.CreatorUserId,
            //                             Status = o.Status
            //                         },
            //                         SpaceId = _projectRepository.GetAll().Where(c => c.MasterRecordId == o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Objective).FirstOrDefault().ParentId,
            //                         ObjectiveLevelLevelName = s1 == null || s1.LevelName == null ? "" : s1.LevelName.ToString(),
            //                         ObjectiveLevelProjectName = s4 == null || s4.LevelName == null ? "" : s4.LevelName.ToString(),
            //                         UserName3 = s6 == null ? "" : s6.FullName.ToString(),
            //                         UserName = s3 == null ? "" : s3.FullName.ToString(),
            //                         ParentName = s2 == null ? "" : s2.Description.ToString()
            //                     };

            //    var totalCount = await filteredObjectives.CountAsync();

            //        return new PagedResultDto<GetObjectiveForViewDto>(
            //            totalCount,
            //            await objectives.ToListAsync()
            //        );
            //    }


         //   }


        }
        
        public async Task<PagedResultDto<GetObjectiveForViewDto>> GetAll(GetAllObjectivesInput input)
        {

            // First get filtered and paged objectives
            var objectivesQuery = _objectiveRepository.GetAll().AsNoTracking()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => e.Description.Contains(input.Filter) || e.Score.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                .WhereIf(input.IsArchieveFilter > -1, e => (input.IsArchieveFilter == 1 && e.IsArchieve) || (input.IsArchieveFilter == 0 && !e.IsArchieve))
                .WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter), e => e.Score == input.ScoreFilter)
                .WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
                .WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
                .WhereIf(input.OrganizationUnitDisplayNameFilter1 != null, e => e.OrganizationUnitId == input.OrganizationUnitDisplayNameFilter1)
                .WhereIf(input.ObjectiveLevelId != null, e => e.ObjectiveLevelId == input.ObjectiveLevelId)
                .Where(e => e.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Objective);

            // Get total count before pagination
            var totalCount = await objectivesQuery.CountAsync();

            // Apply sorting and pagination
            var pagedObjectives = await objectivesQuery
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input)
                .Select(o => new
                {
                    Objective = o,
                    ObjectiveLevelId = o.ObjectiveLevelId,
                    OrganizationUnitId = o.OrganizationUnitId,
                    UserId = o.UserId,
                    TeamId = o.TeamId,
                    CreatorUserId = o.CreatorUserId
                })
                .ToListAsync();

            // Batch load all related data in single queries
            var objectiveIds = pagedObjectives.Select(o => o.Objective.Id).ToList();

            // Get all Key Results in one query
            var allKeyResults = await _objectiveRepository.GetAll().AsNoTracking()
    .Where(kr => kr.ParentId.HasValue && objectiveIds.Contains(kr.ParentId.Value))
    .Select(kr => new
    {
        kr.ParentId,
        KeyResult = ObjectMapper.Map<CreateOrEditObjectiveDto>(kr)
    })
    .ToListAsync();

            // Group key results by parent ID
            var keyResultsLookup = allKeyResults
                .GroupBy(kr => kr.ParentId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.KeyResult).ToList());

            // Get all lookup data in single queries
            var levelIds = pagedObjectives.Select(o => o.ObjectiveLevelId).Distinct().ToList();
            var orgUnitIds = pagedObjectives.Select(o => o.OrganizationUnitId).Distinct().ToList();
            var userIds = pagedObjectives.Select(o => o.UserId).Distinct().ToList();
            var teamIds = pagedObjectives.Select(o => o.TeamId).Distinct().ToList();
            var creatorUserIds = pagedObjectives.Select(o => o.CreatorUserId).Distinct().ToList();

            var levels = await _lookup_objectiveLevelRepository.GetAll().AsNoTracking()
                .Where(l => levelIds.Contains(l.Id))
                .ToDictionaryAsync(l => l.Id);

            var orgUnits = await _lookup_organizationUnitRepository.GetAll().AsNoTracking()
                .Where(ou => orgUnitIds.Contains(ou.Id))
                .ToDictionaryAsync(ou => ou.Id);

            var users = await _lookup_userRepository.GetAll().AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            var teams = await _lookup_tblTeamRepository.GetAll().AsNoTracking()
                .Where(t => teamIds.Contains(t.Id))
                .ToDictionaryAsync(t => t.Id);

            var creatorUsers = await _lookup_userRepository.GetAll().AsNoTracking()
                .Where(u => creatorUserIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            // First get all team members for the relevant teams
            var teamMemberList = await _tblTeamMemberRepository.GetAll().AsNoTracking()
                .Where(tm => teamIds.Contains(tm.TblTeamId))
                .Select(tm => new { tm.TblTeamId, tm.UserId })
                .ToListAsync();

            // Then group them in memory
            var teamMembers = teamMemberList
                .GroupBy(tm => tm.TblTeamId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.UserId).ToList());

            // Build final result
            var result = pagedObjectives.Select(o =>
            {
                var objective = o.Objective;

                // Handle nullable lookups
                levels.TryGetValue(o.ObjectiveLevelId ?? 0, out var level);
                orgUnits.TryGetValue(o.OrganizationUnitId ?? 0, out var orgUnit);
                users.TryGetValue(o.UserId ?? 0, out var user);
                teams.TryGetValue(o.TeamId ?? 0, out var team);
                creatorUsers.TryGetValue(o.CreatorUserId ?? 0, out var creatorUser);

                // Safely handle team members lookup
                List<long> memberIds = new List<long>();
                if (o.TeamId.HasValue)
                {
                    teamMembers.TryGetValue(o.TeamId.Value, out memberIds);
                }

                return new GetObjectiveForViewDto()
                {
                    Objective = new ObjectiveDto
                    {
                        AutoCode = objective.AutoCode,
                        Description = StripHTML(objective.Description),
                        IsArchieve = objective.IsArchieve,
                        Score = objective.Score,
                        ObjectivePeriod = objective.ObjectivePeriod,
                        FromDate = objective.FromDate,
                        ToDate = objective.ToDate,
                        IsQuarterly = objective.IsQuarterly,
                        Progress = objective.Progress,
                        IsTeam = objective.IsTeam,
                        Id = objective.Id,
                        UserId = objective.UserId,
                        CreationTime = objective.CreationTime,
                        CreatorUserId = objective.CreatorUserId
                    },
                    ObjectiveLevelLevelName = level?.LevelName ?? "",
                    OrganizationUnitDisplayName = objective.IsTeam == 1
                        ? orgUnit?.DisplayName ?? ""
                        : team?.TeamName ?? "",
                    UserName3 = creatorUser?.FullName ?? "",
                    UserName = user?.FullName ?? "",
                    TblTeamTeamName = team?.TeamName ?? "",
                    TblTeamId = memberIds ?? new List<long>(),
                    KeyResults = keyResultsLookup.TryGetValue(objective.Id, out var krs)
                        ? krs
                        : new List<CreateOrEditObjectiveDto>()
                };
            }).ToList();

            return new PagedResultDto<GetObjectiveForViewDto>(totalCount, result);
          

        }

        [AbpAuthorize(AppPermissions.Pages_Objectives_Edit)]
        public async Task<GetObjectiveForEditOutput> GetObjectiveForEdit(EntityDto input)
        {

            var objective = await _objectiveRepository.FirstOrDefaultAsync(c => c.Id == input.Id);

            var output = new GetObjectiveForEditOutput { Objective = ObjectMapper.Map<CreateOrEditObjectiveDto>(objective) };


            if (output.Objective.ObjectiveLevelId != null)
            {
                var _lookupObjectiveLevel = await _lookup_objectiveLevelRepository.FirstOrDefaultAsync((int)output.Objective.ObjectiveLevelId);
                output.ObjectiveLevelLevelName = _lookupObjectiveLevel?.LevelName?.ToString();
            }

            if (output.Objective.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Objective.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.Objective.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Objective.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.Objective.TeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.Objective.TeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }

            if (output.Objective.Status == 2)
            {
                var _lookupObjective = await _projectRepository.FirstOrDefaultAsync(c => c.MasterRecordId == (int)output.Objective.Id && c.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Objective);
                output.SpaceId = _lookupObjective.ParentId;
                WeekdayDto[] WeekDay = null;
                // var ProId = _projectRepository.FirstOrDefault(c => c.Name == output.Objective.Description && c.ParentId == output.SpaceId);

                WeekDay = ObjectMapper.Map<WeekdayDto[]>(await _weekdayRepository.GetAll().Where(e => e.ProjectId == _lookupObjective.Id).ToArrayAsync());
                output.WorkingDays = WeekDay;

                //var output = new GetProjectForEditOutput { Project = ObjectMapper.Map<CreateOrEditProjectDto>(project), WorkingDays = WeekDay };

            }
            return output;

        }

        public async Task<List<ObjectiveDto>> GetAllPerspective(int? Type, int? Id)
        {
            //using (_unitOfWorkManager.Current.DisableFilter(AbpDataFilters.MayHaveTenant))
            //{
            var filteredObjectivePerspective = _objectiveRepository.GetAll().Where(c => c.Type == Type && c.ParentId == Id);



            var objectivePerspective = from o in filteredObjectivePerspective
                                       select new ObjectiveDto()
                                       {
                                           Description = o.Description,
                                           Id = o.Id,
                                           ParentId = o.ParentId,

                                       };


            return await objectivePerspective.ToListAsync();
            //}
        }

        public async Task<object> CreateOrEdit(CreateOrEditObjectiveDto input)
        {
            if (input.Id == null)
            {
                return await Create(input);
            }
            else
            {
                return await Update(input);
            }
        }

        public async Task<List<CreateOrEditObjectiveDto>> GetAllKeyResults(int? ParentId)
        {
            return await _objectiveRepository.GetAll()
                .AsNoTracking()
                .Where(o => o.ParentId == ParentId)
                .Select(o => ObjectMapper.Map<CreateOrEditObjectiveDto>(o))
                .ToListAsync();
        }
        public async Task CreateObjectiveList(CreateOrEditObjectiveDto input)
        {
            foreach (var obj in input.Perspective)
            {
                obj.ParentId = input.ParentId;
                obj.Status = input.Status;
                obj.Type = input.Type;
                obj.ProjectId = input.ProjectId;
                obj.ObjectiveLevelId = input.ObjectiveLevelId;
                var todolist = ObjectMapper.Map<Objective>(obj);


                if (AbpSession.TenantId != null)
                {
                    todolist.TenantId = (int?)AbpSession.TenantId;
                }
                todolist.Code = await GetNextChildCodeAsync(input.ParentId);


                await _objectiveRepository.InsertAsync(todolist);
            }

        }


        public async Task CreateList(List<CreateOrEditObjectiveDto> input)
        {
            foreach (var obj in input)
            {
                var todolist = ObjectMapper.Map<Objective>(obj);


                if (AbpSession.TenantId != null)
                {
                    todolist.TenantId = (int?)AbpSession.TenantId;
                }
                todolist.Code = await GetNextChildCodeAsync(todolist.ParentId);


                await _objectiveRepository.InsertAsync(todolist);
            }

        }

        [AbpAuthorize(AppPermissions.Pages_Objectives_Create)]
        protected virtual async Task<int> Create(CreateOrEditObjectiveDto input)
        {
            var objective = ObjectMapper.Map<Objective>(input);


            if (AbpSession.TenantId != null)
            {
                objective.TenantId = (int?)AbpSession.TenantId;
            }
            //   if(input.Type== (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Project || input.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.KeyResult)
            // {
            objective.Code = await GetNextChildCodeAsync(input.ParentId);
            if(input.ToDate.HasValue && input.FromDate.HasValue)
            objective.Duration = (int?)(input.ToDate.Value - input.FromDate.Value).TotalDays;

            // }

            //else
            //{
            //    objective.Code = await GetNextChildCodeAsync(objective.ParentId);

            //}
            //objective.Code = await GetNextChildCodeAsync(objective.ParentId);

            var id = await _objectiveRepository.InsertAndGetIdAsync(objective);
            if (input.LinkedObjective != null)
            {
                foreach (var item in input.LinkedObjective)
                {
                    var LinkedObjective = new LinkedObjective();


                    if (AbpSession.TenantId != null)
                    {
                        LinkedObjective.TenantId = (int?)AbpSession.TenantId;
                    }
                    LinkedObjective.LinkedObjectiveId = item;
                    LinkedObjective.ObjectiveId = id;
                    LinkedObjective.LinkedObjectiveType = 2;

                    await _linkedObjectiveRepository.InsertOrUpdateAsync(LinkedObjective);
                }
            }

            if (input.UNLinkedObjective != null)
            {
                foreach (var item in input.UNLinkedObjective)
                {
                    var UNLinkedObjective = new LinkedObjective();


                    if (AbpSession.TenantId != null)
                    {
                        UNLinkedObjective.TenantId = (int?)AbpSession.TenantId;
                    }
                    UNLinkedObjective.LinkedObjectiveId = item;
                    UNLinkedObjective.LinkedObjectiveType = 1;
                    UNLinkedObjective.ObjectiveId = id;

                    await _linkedObjectiveRepository.InsertOrUpdateAsync(UNLinkedObjective);
                }
            }

            if (input.Status == 2)
            {
                var SpaceId = await _projectRepository.FirstOrDefaultAsync(input.SpaceId.Value);
                var data = await GetStatus(SpaceId.ParentId);
                var stastus = data.FirstOrDefault().Id;
                Project project = new Project();
                project.Name = input.Description;
                project.ParentId = SpaceId.Id;
                project.Type = 2;
                project.Code = await GetNextChildCodeAsync1(project.ParentId);
                project.Status = stastus;
                project.MasterRecordId = id;
                project.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Objective;
                project.Startdate = input.FromDate;
                project.Enddate = input.ToDate;
                project.Duration = objective.Duration;
                project.Icon = "fas fa-parking text-success";
                project.AssignedTo = input.UserId;
                if (AbpSession.TenantId != null)
                {
                    project.TenantId = (int?)AbpSession.TenantId;
                }
                var PId = await _projectRepository.InsertAndGetIdAsync(project);

                if (input.AssigneesId != null)
                {
                    foreach (var itm in input.AssigneesId)
                    {
                        ProjectAssignee Reviewer = new ProjectAssignee();
                        Reviewer.ProjectId = PId;
                        Reviewer.UserId = itm;
                        if (AbpSession.TenantId != null)
                        {
                            Reviewer.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _projectAssigneeRepository.InsertAsync(Reviewer);
                    }
                }
                if (input.WorkingDays != null)
                {
                    foreach (var itm in input.WorkingDays)
                    {
                        Weekday day = new Weekday();
                        day.ProjectId = PId;
                        day.DayName = itm;
                        day.DayCode = (itm == "Monday" ? 1 : itm == "Tuesday" ? 2 : itm == "Wednesday" ? 3 : itm == "Thursday" ? 4 : itm == "Friday" ? 5 : itm == "Saturday" ? 6 : 0);
                        if (AbpSession.TenantId != null)
                        {
                            day.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _weekdayRepository.InsertAsync(day);
                    }
                }

            }

            //if (input.agendaTask != null)
            //{
            //    foreach (var item in input.agendaTask)
            //    {
            //        var keyResult = ObjectMapper.Map<KeyResult>(item);

            //        keyResult.Progress = 0;
            //        if (AbpSession.TenantId != null)
            //        {
            //            keyResult.TenantId = (int?)AbpSession.TenantId;
            //        }
            //        keyResult.ObjectiveId = id;

            //        await _keyResultRepository.InsertOrUpdateAsync(keyResult);
            //    }
            //}
            return id;

        }

        public async Task Update(ProgressObjectiveDto input)
        {


            var objective = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
            objective.Progress = input.Progress;
            await _objectiveRepository.InsertOrUpdateAsync(objective);
            //   ObjectMapper.Map(input, objective);
        }
        [UnitOfWork]
        public async Task<List<TaskStatusDto>> GetStatus(int? id)
        {
            var TaskStatusList = ObjectMapper.Map<List<TaskStatusDto>>(_taskStatusRepository.GetAll().Where(c => c.ProjectId == id).OrderBy(c => c.SerialNo));
            if (TaskStatusList.Count() == 0)
            {
                List<TaskStatusDto> StatusList = new List<TaskStatusDto>
                {
                  new TaskStatusDto { TaskName = "New", Color ="#6576ff"  },
                  new TaskStatusDto { TaskName = "Working On It", Color = "#02BCD4" },
                  new TaskStatusDto { TaskName = "On Hold", Color = "#E80231" },
                  new TaskStatusDto { TaskName = "Completed", Color = "#2ECD6F" },
				//  new TaskStatusDto { TaskName = "Cancelled", Color = "rgb(230, 81, 0)" },

		        };
                TaskStatusList.AddRange(StatusList);
                int i = 1;
                foreach (var itm in TaskStatusList)
                {
                    MRM.TaskStatus Status = new MRM.TaskStatus();
                    Status.ProjectId = id;
                    Status.SerialNo = i;
                    Status.TaskName = itm.TaskName;
                    Status.Color = itm.Color;

                    if (AbpSession.TenantId != null)
                    {
                        Status.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _taskStatusRepository.InsertAsync(Status);
                    await CurrentUnitOfWork.SaveChangesAsync();

                    i++;
                }
                TaskStatusList = ObjectMapper.Map<List<TaskStatusDto>>(_taskStatusRepository.GetAll().Where(c => c.ProjectId == id).OrderBy(c => c.SerialNo));

            }


            return TaskStatusList;
        }

        public async Task UpdateStatus(UpdateObjectiveStatusDto input)
        {

            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
                var objective = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
                objective.Status = input.Status;
                await _objectiveRepository.InsertOrUpdateAsync(objective);
                //    ObjectMapper.Map(input, objective);
                await _unitOfWorkManager.Current.SaveChangesAsync();

                unitOfWork.Complete();
            }
        }

        protected virtual async Task<int> Update(CreateOrEditObjectiveDto input)
        {


            var objective = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.Status == 1)
            {
                input.ParentId = objective.ParentId;
            }
            ObjectMapper.Map(input, objective);
            if (input.LinkedObjective != null)
            {
                await _linkedObjectiveRepository.DeleteAsync(c => c.ObjectiveId == input.Id && c.LinkedObjectiveType == 2);
                foreach (var item in input.LinkedObjective)
                {
                    var LinkedObjective = new LinkedObjective();


                    if (AbpSession.TenantId != null)
                    {
                        LinkedObjective.TenantId = (int?)AbpSession.TenantId;
                    }
                    LinkedObjective.LinkedObjectiveId = item;
                    LinkedObjective.ObjectiveId = input.Id;
                    LinkedObjective.LinkedObjectiveType = 2;

                    await _linkedObjectiveRepository.InsertAsync(LinkedObjective);
                }
            }

            if (input.UNLinkedObjective != null)
            {

                foreach (var item in input.UNLinkedObjective)
                {
                    await _linkedObjectiveRepository.DeleteAsync(c => c.ObjectiveId == input.Id && c.LinkedObjectiveType == 1);

                    var UNLinkedObjective = new LinkedObjective();


                    if (AbpSession.TenantId != null)
                    {
                        UNLinkedObjective.TenantId = (int?)AbpSession.TenantId;
                    }
                    UNLinkedObjective.LinkedObjectiveId = item;
                    UNLinkedObjective.LinkedObjectiveType = 1;
                    UNLinkedObjective.ObjectiveId = input.Id;

                    await _linkedObjectiveRepository.InsertAsync(UNLinkedObjective);
                }

            }

            return input.Id.Value;

        }

        public async Task<GetObjectiveForViewDto> LinkedObjective(int?[] id)
        {

            var filteredRiskActivities = _objectiveRepository.GetAll()
                        .Where(e => id.Contains(e.Id));

            var output = new GetObjectiveForViewDto { Objectives = ObjectMapper.Map<List<ObjectiveDto>>(filteredRiskActivities) };
            return output;


        }


        public async Task<GetObjectiveForViewDto> PerspectiveObjective(int? id)
        {

            var filteredRiskActivities = _objectiveRepository.GetAll()
                        .Where(e => e.ParentId == id);

            var output = new GetObjectiveForViewDto { Objectives = ObjectMapper.Map<List<ObjectiveDto>>(filteredRiskActivities) };
            return output;


        }


        public async Task<List<GetObjectiveForViewDto>> GetKeyResults(int? id)
        {
            var KR = await (from o in _objectiveRepository.GetAll().AsNoTracking()
                            join o1 in _lookup_userRepository.GetAll().AsNoTracking() on o.UserId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()
                            where o.ParentId == id
                            select new GetObjectiveForViewDto()
                            {
                                Objective = new ObjectiveDto
                                {
                                    Description = o.Description,
                                    ParentId = o.ParentId,
                                    ResultType = o.ResultType,
                                    ResultTypeName = o.ResultTypeName,
                                    StartValue = o.StartValue,
                                    TargetValue = o.TargetValue,
                                    Id = o.Id,
                                    Progress = o.Progress,
                                    UserId = o.UserId,
                                    CreationTime = o.CreationTime,
                                    CreatorUserId = o.CreatorUserId,
                                    LastModificationTime = o.LastModificationTime,
                                    LastModifierUserId = o.LastModifierUserId
                                },
                                UserName = s1 == null || s1.FullName == null ? string.Empty : s1.FullName
                            }).ToListAsync();

            return  KR;
        }


        public async Task CreateOrEditPerspective(CreateOrEditObjectiveDto input)
        {
            if (input.Id == null)
            {
                if (input.FromDateS != "" && input.ToDateS != "")
                {
                    input.FromDate = DateTime.ParseExact(input.FromDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    input.ToDate = DateTime.ParseExact(input.ToDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);


                }
                var objective = ObjectMapper.Map<Objective>(input);


                if (AbpSession.TenantId != null)
                {
                    objective.TenantId = (int?)AbpSession.TenantId;
                }

                objective.Code = await GetNextChildCodeAsync(objective.ParentId);
                objective.Type = (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Strategy;
                var id = await _objectiveRepository.InsertAndGetIdAsync(objective);


                if (input.Perspective.Count > 0)
                {
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {
                        foreach (var item in input.Perspective)
                        {
                            var Perspective = ObjectMapper.Map<Objective>(item);

                            if (AbpSession.TenantId != null)
                            {
                                Perspective.TenantId = (int?)AbpSession.TenantId;
                            }
                            Perspective.ParentId = id;

                            Perspective.Code = await GetNextChildCodeAsync(id);
                            Perspective.Type = (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective;

                            await _objectiveRepository.InsertOrUpdateAsync(Perspective);
                            await _unitOfWorkManager.Current.SaveChangesAsync();

                            unitOfWork.Complete();
                        }


                    }
                }
            }
            else
            {
                
                var objective = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
                if (input.FromDateS != "" && input.ToDateS != "")
                {
                    objective.FromDate = DateTime.ParseExact(input.FromDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    objective.ToDate = DateTime.ParseExact(input.ToDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);


                }
                objective.Description = input.Description;
                objective.Duration = input.Duration;

                await _objectiveRepository.InsertOrUpdateAsync(objective);

                if (input.Perspective.Count > 0)
                {
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {
                        foreach (var item in input.Perspective)
                        {
                            if (item.Id == null)
                            {
                                var Perspective = ObjectMapper.Map<Objective>(item);

                                if (AbpSession.TenantId != null)
                                {
                                    Perspective.TenantId = (int?)AbpSession.TenantId;
                                }
                                Perspective.ParentId = input.Id;

                                Perspective.Code = await GetNextChildCodeAsync(input.Id);
                                Perspective.Type = (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective;

                                await _objectiveRepository.InsertOrUpdateAsync(Perspective);
                                await _unitOfWorkManager.Current.SaveChangesAsync();

                                unitOfWork.Complete();
                            }
                            else
                            {
                                var Perspective = await _objectiveRepository.FirstOrDefaultAsync((int)item.Id);
                                Perspective.Description = item.Description;

                                await _objectiveRepository.InsertOrUpdateAsync(Perspective);
                                await _unitOfWorkManager.Current.SaveChangesAsync();

                                unitOfWork.Complete();
                            }
                        }
                    }
                }
            }

        }

        public async Task CreateOrEditStrategicObjective(CreateOrEditObjectiveDto input)
        {
            foreach (var itm in input.StrategicObjective)
            {
                //   using (var unitOfWork = _unitOfWorkManager.Begin())
                //   {
                if (itm.FromDateS != "" && itm.ToDateS != "")
                {
                    itm.FromDate = DateTime.ParseExact(itm.FromDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    itm.ToDate = DateTime.ParseExact(itm.ToDateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);


                }
                if (itm.Id == null)
                {

                    var objective = ObjectMapper.Map<Objective>(itm);


                    if (AbpSession.TenantId != null)
                    {
                        objective.TenantId = (int?)AbpSession.TenantId;
                    }

                    objective.Code = await GetNextChildCodeAsync(itm.ParentId);
                    objective.Type = (int?)GRC.Status.ModuleStatusNames.ObjectiveType.StrategicObjective;


                    await _objectiveRepository.InsertOrUpdateAsync(objective);
                    //  await _unitOfWorkManager.Current.SaveChangesAsync();

                    //  unitOfWork.Complete();
                }
                else
                {
                    var objective = await _objectiveRepository.FirstOrDefaultAsync((int)itm.Id);

                    ObjectMapper.Map(itm, objective);

                }
                //   }

            }
        }

        public async Task<GetObjectiveForViewDto> GetObjective(int? id)
        {


            var filteredRiskActivities = (from o in _objectiveRepository.GetAll()
                                          join lo in _linkedObjectiveRepository.GetAll() on o.Id equals lo.LinkedObjectiveId
                                          where lo.ObjectiveId == id && lo.LinkedObjectiveType == 2
                                          select new ObjectiveDto
                                          {
                                              Description = o.Description,
                                              Id = o.Id
                                          }).ToList();



            var output = new GetObjectiveForViewDto { Objectives = filteredRiskActivities };
            return output;


        }


        public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
        {
            Objective Objective = await GetLastChildOrNullAsync(parentId);
            if (Objective == null)
            {
                string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync((int)parentId.Value));
                return Objective.AppendCode(parentCode, Objective.CreateCode(1));
            }

            return Objective.CalculateNextCode(Objective.Code);
        }

        public virtual string GetNextChildCode(int? parentId)
        {
            Objective lastChildOrNull = GetLastChildOrNull(parentId);
            if (lastChildOrNull == null)
            {
                return Objective.AppendCode(parentId.HasValue ? GetCode(parentId.Value) : null, Objective.CreateCode(1));
            }

            return Objective.CalculateNextCode(lastChildOrNull.Code);
        }

        //public async Task<GetObjectiveForViewDto> GetObjective()
        //{

        //              var filteredRiskActivities = _objectiveRepository.GetAll().Include(c => c.KeyResults);




        //              var output = new GetObjectiveForViewDto { Objectives = ObjectMapper.Map<List<ObjectiveDto>>(filteredRiskActivities) };
        //              return output;



        //}



        public async Task<object> GetAllObjective(int Id)
        {
            //var parameters = new SqlParameter[] {
            //	new  SqlParameter("@ObjectiveId", Id),
            //					new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

            //};
            //var data = await _storeProcedureRepository.GetStoreProcedureService("LinkedObjType2", parameters);
            //var data1 = data.GroupBy(c => c.mO).ToList();
            //var data2 =  _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == Id && c.LinkedObjectiveType == 1).Select(c => c.LinkedObjectiveId).ToList();

            return null;

        }
        [AbpAuthorize(AppPermissions.Pages_Objectives_Delete)]
        public async Task<object> Delete(EntityDto input)
        {
            var objective = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);

            if (objective == null)
            {
                throw new UserFriendlyException(L("ObjectiveNotFound"));
            }

            var parentId = objective.ParentId;

            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
                // Recursively delete all children (nested hierarchy)
                await DeleteObjectiveWithChildrenAsync(input.Id);

                await _unitOfWorkManager.Current.SaveChangesAsync();
                unitOfWork.Complete();
            }

            // Return parent's progress if parent exists, otherwise return 0
            if (parentId.HasValue)
            {
                var parentObjective = await _objectiveRepository.FirstOrDefaultAsync((int)parentId.Value);
                return parentObjective?.Progress ?? 0;
            }

            return 0;
        }

        /// <summary>
        /// Recursively deletes an objective and all its children (nested hierarchy)
        /// </summary>
        private async Task DeleteObjectiveWithChildrenAsync(int objectiveId)
        {
            // Get all immediate children
            var children = await _objectiveRepository.GetAll()
                .Where(o => o.ParentId == objectiveId)
                .Select(o => o.Id)
                .ToListAsync();

            // Recursively delete each child and its descendants
            foreach (var childId in children)
            {
                await DeleteObjectiveWithChildrenAsync(childId);
            }

            // Delete the objective itself
            await _objectiveRepository.DeleteAsync(objectiveId);
        }

        public async Task<FileDto> GetObjectivesToExcel(GetAllObjectivesForExcelInput input)
        {

            var filteredObjectives = _objectiveRepository.GetAll()
                        .Include(e => e.ObjectiveLevelFk)
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.UserFk)
                        .Include(e => e.TeamFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.Score.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.IsArchieveFilter > -1, e => (input.IsArchieveFilter == 1 && e.IsArchieve) || (input.IsArchieveFilter == 0 && !e.IsArchieve))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter), e => e.Score == input.ScoreFilter)
                        //.WhereIf(input.MinObjectivePeriodFilter != null, e => e.ObjectivePeriod >= input.MinObjectivePeriodFilter)
                        //.WhereIf(input.MaxObjectivePeriodFilter != null, e => e.ObjectivePeriod <= input.MaxObjectivePeriodFilter)
                        .WhereIf(input.MinFromDateFilter != null, e => e.FromDate >= input.MinFromDateFilter)
                        .WhereIf(input.MaxFromDateFilter != null, e => e.FromDate <= input.MaxFromDateFilter)
                        .WhereIf(input.MinToDateFilter != null, e => e.ToDate >= input.MinToDateFilter)
                        .WhereIf(input.MaxToDateFilter != null, e => e.ToDate <= input.MaxToDateFilter)
                        //.WhereIf(input.IsQuarterlyFilter != null,  e => (input.IsQuarterlyFilter == 1 && e.IsQuarterly) || (input.IsQuarterlyFilter == 0 && !e.IsQuarterly) )
                        .WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
                        .WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
                        //.WhereIf(input.IsTeamFilter != null,  e => (input.IsTeamFilter == 1 && e.IsTeam) || (input.IsTeamFilter == 0 && !e.IsTeam) )
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveLevelLevelNameFilter), e => e.ObjectiveLevelFk != null && e.ObjectiveLevelFk.LevelName == input.ObjectiveLevelLevelNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TeamFk != null && e.TeamFk.TeamName == input.TblTeamTeamNameFilter);

            var query = (from o in filteredObjectives
                         join o1 in _lookup_objectiveLevelRepository.GetAll() on o.ObjectiveLevelId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         join o3 in _lookup_userRepository.GetAll() on o.UserId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()

                         join o4 in _lookup_tblTeamRepository.GetAll() on o.TeamId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()

                         select new GetObjectiveForViewDto()
                         {
                             Objective = new ObjectiveDto
                             {
                                 Description = o.Description,
                                 IsArchieve = o.IsArchieve,
                                 Score = o.Score,
                                 ObjectivePeriod = o.ObjectivePeriod,
                                 FromDate = o.FromDate,
                                 ToDate = o.ToDate,
                                 IsQuarterly = o.IsQuarterly,
                                 Progress = o.Progress,
                                 IsTeam = o.IsTeam,
                                 Id = o.Id
                             },
                             ObjectiveLevelLevelName = s1 == null || s1.LevelName == null ? "" : s1.LevelName.ToString(),
                             OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                             UserName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                             TblTeamTeamName = s4 == null || s4.TeamName == null ? "" : s4.TeamName.ToString()
                         });


            var objectiveListDtos = await query.ToListAsync();

            return _objectivesExcelExporter.ExportToFile(objectiveListDtos);
        }

        public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllProjectForTableDropdown()
        {
            
                return await _lookup_objectiveLevelRepository.GetAll().Where(e => e.Type == 3)
                   .Select(objectiveLevel => new ObjectiveObjectiveLevelLookupTableDto
                   {
                       Id = objectiveLevel.Id,
                       DisplayName = objectiveLevel == null || objectiveLevel.LevelName == null ? "" : objectiveLevel.LevelName.ToString()
                   }).ToListAsync();
            
        }

        public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllObjectiveLevelForTableDropdown(int? Type)
        {
            if (Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Project)
            {
                return await _lookup_objectiveLevelRepository.GetAll().Where(e => e.Type == 1)
                   .Select(objectiveLevel => new ObjectiveObjectiveLevelLookupTableDto
                   {
                       Id = objectiveLevel.Id,
                       DisplayName = objectiveLevel == null || objectiveLevel.LevelName == null ? "" : objectiveLevel.LevelName.ToString()
                   }).ToListAsync();
            }
            else
            {
                return await _lookup_objectiveLevelRepository.GetAll().Where(e => e.Type == 2)
                    .Select(objectiveLevel => new ObjectiveObjectiveLevelLookupTableDto
                    {
                        Id = objectiveLevel.Id,
                        DisplayName = objectiveLevel == null || objectiveLevel.LevelName == null ? "" : objectiveLevel.LevelName.ToString()
                    }).ToListAsync();
            }
        }

        public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllCorporateObjectiveForTableDropdown()
        {
            return await _corporateObjectiveRepository.GetAll()
                .Select(objectiveLevel => new ObjectiveObjectiveLevelLookupTableDto
                {
                    Id = objectiveLevel.Id,
                    DisplayName = objectiveLevel == null || objectiveLevel.Objective == null ? "" : objectiveLevel.Objective.ToString()
                }).ToListAsync();
        }

        public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
        {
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

                return selectListItems;
            }
        }

        public async Task<IEnumerable<SelectListItem>> GetAllCompaniesForTableDropdown()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);

            // Return only companies (ParentId == null)
            var selectListItems = data
                .Where(user => user.ParentId == null) // Include only parent items (companies) in the dropdown  
                .Select(user => new SelectListItem
                {
                    Value = user.Id.ToString(),
                    Text = user.DisplayName
                })
                .ToList();

            return selectListItems;
        }

        public async Task<OrganizationUnitDetailsDto> GetOrganizationUnitDetailsById(long id)
        {
            return await _lookup_organizationUnitRepository.GetAll()
          .OfType<OrganizationUnitExtended>()
          .Where(ou => ou.Id == id)
          .Select(ou => new OrganizationUnitDetailsDto
          {
              Vision = ou.Vision,
              Mission = ou.Mission,
              Values = ou.Values
          })
          .FirstOrDefaultAsync();

           // return organizationUnit ?? new { Id = id, DisplayName = "", Vision = "", Mission = "", Values = "" };
        }

        public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllSpaceForTableDropdown()
        {
            return await _projectRepository.GetAll().Where(c => c.Type == 1)
                .Select(organizationUnit => new ObjectiveObjectiveLevelLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.Name == null ? "" : organizationUnit.Name.ToString()
                }).ToListAsync();
        }
        public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllStrategicObjective()
        {
            return await _objectiveRepository.GetAll().Where(c => c.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Strategy)
                .Select(organizationUnit => new ObjectiveObjectiveLevelLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.Description == null ? "" : organizationUnit.Description.ToString()
                }).ToListAsync();
        }

        public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllStrategy()
        {
            return await _objectiveRepository.GetAll().Where(c => c.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Strategy)
                .Select(organizationUnit => new ObjectiveObjectiveLevelLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.Description == null ? "" : organizationUnit.Description.ToString()
                }).ToListAsync();
        }
        public async Task<IEnumerable<SelectListItem>> GetAllStrategyList()
        {
            List<SelectListItem> List = new List<SelectListItem>();
            var data = await _objectiveRepository.GetAll().Where(c => c.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.StrategicObjective || c.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective || c.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Strategy).ToListAsync();
            var data1 = data.Where(c => c.ParentId == null).ToList();

            foreach (var itm in data1)
            {
                var group1 = new SelectListGroup();
                if (itm.Type == (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Strategy)
                {
                    group1.Name = itm.Description;

                }
                if (itm.Children != null)
                { 
                    foreach (var itm1 in itm.Children.Select(c => c.Children))
                    {
                        if (itm1 != null)
                        {
                            foreach (var item in itm1)
                            {
                                var opt = new SelectListItem();

                                opt.Value = item.Id.ToString();
                                opt.Text = item.Description;
                                opt.Group = group1;
                                List.Add(opt);
                            }
                        }

                    }
            }
            }
            return List;
            //var selectListGroups = data.Where(c => c.Type== (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Strategy)
            //       .Select(i => i.Description)
            //       .Distinct()
            //       .ToDictionary(i => i,
            //           i => new SelectListGroup
            //           {
            //               Name = i
            //           });
            //return data.Where(c => c.Type != (int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective)
            //           .Select(user => new SelectListItem
            //           {
            //               Value = user.Id.ToString(),
            //               Text = user == null || user.Description == null ? "" : user.Description.ToString(),
            //               Group = selectListGroups[user.Description]
            //           });
        }


        public async Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdown()
        {

            return await _lookup_userRepository.GetAll()
                    .Select(user => new ObjectiveUserLookupTableDto
                    {
                        Id = user.Id,
                        DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
                    }).ToListAsync();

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
                //var parentNode = new Employee
                //{
                //    Id = group.Key.Id,
                //    ParentId = group.Key.ParentId,
                //    Fullname = group.Key.DisplayName,
                //    Icon = "home",
                //    Expanded = true,
                //    HasTeam = true,
                //    selectable = false,
                //    ChildNodes = group.Select(item => new Employee
                //    {
                //        Id = item.Id,
                //        ParentId = item.ParentId == null ? item.Id : item.ParentId,
                //        UserId=item.UserId,
                //        Fullname = item.Fullname,
                //        DesignationTitle = item.DesignationTitle,
                //        Expanded = true,
                //        HasTeam = true,
                //        selectable = true,
                //    }).ToList()
                //};

            }
            return result;
            //var selectListGroups = data
            //      .Select(i => i.Department)
            //      .Distinct()
            //      .ToDictionary(i => i,
            //          i => new SelectListGroup
            //          {
            //              Name = i
            //          });
            //return data
            //           .Select(user => new SelectListItem
            //           {
            //               Value = user.Id.ToString(),
            //               Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
            //               Group = selectListGroups[user.Department],
            //               Disabled = !user.ActivateLogin
            //           });


        }


        public async Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdownByDepartment(long Id)
		{

			var result =await (from ouUser in _userOrganizationUnitRepository.GetAll()
						join ou in _lookup_organizationUnitRepository.GetAll() on ouUser.OrganizationUnitId equals ou.Id
						join user in UserManager.Users on ouUser.UserId equals user.Id
						where ouUser.OrganizationUnitId == Id
						 select new ObjectiveUserLookupTableDto
						 {
							 Id = user.Id,
							 DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
						 }).ToListAsync();

			//return (from u in  _lookup_userRepository.GetAll()
			//	where u.OrganizationUnits
			//	.Select(user => new ObjectiveUserLookupTableDto
			//	{
			//		Id = user.Id,
			//		DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
			//	}).ToListAsync();
			return result;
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


		public async Task<dynamic> ByObjectiveDepartmentCount()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByObjectiveDepartmentCount", parameters);

			return data;

		}

        public async Task<List<DashboardStrategyDto>> GetAllData()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = ObjectMapper.Map<List<DashboardStrategyDto>>(_storeProcedureRepository.GetStoreProcedureService1("StrategyReport", parameters));
           
             
            return BuildHierarchy(data);

        }

        public static List<DashboardStrategyDto> BuildHierarchy(List<DashboardStrategyDto> employees)
        {
            // Use GroupBy to handle duplicate IDs - take first occurrence of each ID
            var employeeLookup = employees
                .GroupBy(e => e.Id)
                .ToDictionary(g => g.Key, g => g.First());
            List<DashboardStrategyDto> hierarchy = new List<DashboardStrategyDto>();

            foreach (var employee in employees)
            {
                if (employee.ParentId.HasValue)
                {
                    if (employeeLookup.TryGetValue(employee.ParentId.Value, out var manager))
                    {
                        manager.SubStrategy.Add(employee);
                    }
                }
                else
                {
                    hierarchy.Add(employee);
                }
            }

            return hierarchy;
        }

        public static void PrintHierarchy(List<DashboardStrategyDto> employees, int level)
        {
            foreach (var employee in employees)
            {
                Console.WriteLine(new string(' ', level * 2) + employee.Description);
                PrintHierarchy(employee.SubStrategy, level + 1);
            }
        }


        public async Task<List<CreateOrEditObjectiveDto>> MasterStrategyHub(int? id,long? OrganizationUnitId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
               new  SqlParameter("@OrganizationUnitId", OrganizationUnitId),
                              new  SqlParameter("@Id", id)

            };
            
            var data = ObjectMapper.Map<List<CreateOrEditObjectiveDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetObjectiveChildsInc", parameters));

            return data;

        }


        public async Task<List<IncidentFileDto>> GetObjectiveFiles(int? id)
        {

            List<IncidentFileDto> Files = new List<IncidentFileDto>();
            var objective = await _objectiveRepository.FirstOrDefaultAsync((int)id);
          
            //string Department = string.Empty;
            //if (incident.OrganizationUnitId != null)
            //{
            //    var _lookupOU = await _organizationUnitRepository.FirstOrDefaultAsync((int)incident.OrganizationUnitId);
            //    Department = _lookupOU?.DisplayName?.ToString();
            //}

            Files = await GetFilesInSubfolder("Objective/" + objective.AutoCode);
            return Files.ToList();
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


        public async Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
            var model = new List<IncidentFileDto>();

            foreach (IListBlobItem blobItem in blobs)
            {
                CloudBlockBlob blob = (CloudBlockBlob)blobItem;
                await blob.FetchAttributesAsync();
                var obj = new IncidentFileDto();

                obj.URL = blob.Uri.ToString();
                obj.FileName = Path.GetFileNameWithoutExtension(blob.Name);
                obj.FileExtension = Path.GetExtension(blob.Name);
                model.Add(obj);

            }

            return model;
        }

        public async Task<dynamic> ByObjectiveLevelCount()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByObjectiveLevelCount", parameters);

			return data;

		}



        public virtual async Task<string> GetNextChildCodeAsync1(int? parentId)
        {
            Project Objective = await GetLastChildOrNullAsync1(parentId);
            if (Objective == null)
            {
                string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync1((int)parentId.Value));
                return Project.AppendCode(parentCode, Project.CreateCode(1));
            }

            return Project.CalculateNextCode(Objective.Code);
        }

        public virtual string GetNextChildCode1(int? parentId)
        {
            Project lastChildOrNull = GetLastChildOrNull1(parentId);
            if (lastChildOrNull == null)
            {
                return Project.AppendCode(parentId.HasValue ? GetCode(parentId.Value) : null, Project.CreateCode(1));
            }

            return Project.CalculateNextCode(lastChildOrNull.Code);
        }

        public virtual async Task<Project> GetLastChildOrNullAsync1(int? parentId)
        {
            IOrderedQueryable<Project> queryable = from ou in _projectRepository.GetAll()
                                                     where ou.ParentId == parentId
                                                     orderby ou.Code descending
                                                     select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual Project GetLastChildOrNull1(int? parentId)
        {
            return (from ou in _projectRepository.GetAll()
                    where ou.ParentId == parentId
                    orderby ou.Code descending
                    select ou).FirstOrDefault();
        }

        public virtual async Task<string> GetCodeAsync1(int id)
        {
            return (await _projectRepository.GetAsync(id)).Code;
        }

        public virtual string GetCode1(int id)
        {
            return _projectRepository.Get(id).Code;
        }



        public virtual async Task<Objective> GetLastChildOrNullAsync(int? parentId)
        {
            IOrderedQueryable<Objective> queryable = from ou in _objectiveRepository.GetAll()
                                                    where ou.ParentId == parentId
                                                    orderby ou.Code descending
                                                    select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual Objective GetLastChildOrNull(int? parentId)
        {
            return (from ou in _objectiveRepository.GetAll()
                    where ou.ParentId == parentId 
                    orderby ou.Code descending
                    select ou).FirstOrDefault();
        }

        public virtual async Task<string> GetCodeAsync(int id)
        {
            return (await _objectiveRepository.GetAsync(id)).Code;
        }

        public virtual string GetCode(int id)
        {
            return _objectiveRepository.Get(id).Code;
        }
        public async Task<List<ObjectiveDto>> GetObjectiveTree(int Id)
        {
            var allNodes = new List<ObjectiveDto>();
            // Get the main objective with assigned user details
            var mainObjective = await (from o in _objectiveRepository.GetAll()
                                       join u in _lookup_userRepository.GetAll() on o.UserId equals u.Id into userJoin
                                       from user in userJoin.DefaultIfEmpty()
                                       where o.Id == Id
                                       select new ObjectiveDto
                                       {
                                           Id = o.Id,
                                           Description = o.Description,
                                           Title = o.Title,
                                           ParentId = o.ParentId,
                                           CreationTime = o.CreationTime,
                                           CreatorUserId = o.CreatorUserId,
                                           UserId = o.UserId,
                                           AssignedTo = o.UserId,
                                           AssignedToName = user != null ? user.FullName : "",
                                           StartValue = o.StartValue,
                                           TargetValue = o.TargetValue,
                                           Progress = o.Progress,
                                           Status = o.Status,
                                           DueDate = o.DueDate,
                                           StartDate = o.StartDate,
                                           EndDate = o.EndDate,
                                           Duration = o.Duration
                                       }).FirstOrDefaultAsync();

            if (mainObjective == null) return new List<ObjectiveDto>();

            allNodes.Add(mainObjective);

            // Get KeyResults for this objective from Objective table with Type = KeyResult
            var keyResultsQuery = await (from kr in _objectiveRepository.GetAll()
                                         join u in _lookup_userRepository.GetAll() on kr.UserId equals u.Id into userJoin
                                         from user in userJoin.DefaultIfEmpty()
                                         where kr.ParentId == Id
                                         select new { kr, user }).ToListAsync();

            var keyResults = new List<ObjectiveDto>();

            foreach (var krData in keyResultsQuery)
            {
                var kr = krData.kr;
                var user = krData.user;

                // Add KeyResult as ObjectiveDto with ParentId = ObjectiveId
                var keyResultDto = new ObjectiveDto
                {
                    Id = kr.Id,
                    Title = kr.Title,
                    Description = kr.Description,
                    ParentId = Id, // Set ParentId to the main objective ID
                    CreationTime = kr.CreationTime,
                    CreatorUserId = kr.CreatorUserId,
                    UserId = kr.UserId,
                    AssignedTo = kr.UserId,
                    AssignedToName = user != null ? user.FullName : "",
                    StartValue = kr.StartValue,
                    TargetValue = kr.TargetValue,
                    Progress = kr.Progress,
                    ResultType = kr.ResultType,
                    Status = kr.Status,
                    DueDate = kr.DueDate,
                    StartDate = kr.StartDate,
                    EndDate = kr.EndDate,
                    Duration = kr.Duration
                };

                allNodes.Add(keyResultDto);

                // Get all tasks and sub-tasks recursively for this KeyResult
                await GetAllTasksRecursively(kr.Id, allNodes);
            }

            return allNodes;
        }

        private async Task GetAllTasksRecursively(int masterRecordId, List<ObjectiveDto> allNodes)
        {
            // Get direct tasks for this KeyResult (MasterRecordId = KeyResultId)
            var directTasks = await (from t in _todolistRepository.GetAll()
                                     join tu in _lookup_userRepository.GetAll() on t.AssignedTo equals tu.Id into taskUserJoin
                                     from taskUser in taskUserJoin.DefaultIfEmpty()
                                     where t.MasterRecordId == masterRecordId && t.ModuleId == 3
                                     select new { t, taskUser }).ToListAsync();

            foreach (var taskData in directTasks)
            {
                var t = taskData.t;
                var taskUser = taskData.taskUser;

                var taskDto = new ObjectiveDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    ParentId = masterRecordId, // Set ParentId to KeyResult ID for direct tasks
                    CreationTime = t.CreationTime,
                    CreatorUserId = t.CreatorUserId,
                    AssignedTo = t.AssignedTo,
                    AssignedToName = taskUser != null ? taskUser.FullName : "",
                    Progress = t.Progress,
                    Status = t.Status,
                    DueDate = t.DueDate
                };

                allNodes.Add(taskDto);

                // Recursively get sub-tasks for this task
                await GetSubTasksRecursively(t.Id, allNodes);
            }
        }

        private async Task GetSubTasksRecursively(int parentTaskId, List<ObjectiveDto> allNodes)
        {
            // Get sub-tasks for this task (ParentId = TaskId and ModuleId = 3)
            var subTasks = await (from t in _todolistRepository.GetAll()
                                  join tu in _lookup_userRepository.GetAll() on t.AssignedTo equals tu.Id into taskUserJoin
                                  from taskUser in taskUserJoin.DefaultIfEmpty()
                                  where t.ParentId == parentTaskId && t.ModuleId == 3
                                  select new { t, taskUser }).ToListAsync();

            foreach (var taskData in subTasks)
            {
                var t = taskData.t;
                var taskUser = taskData.taskUser;

                var subTaskDto = new ObjectiveDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    ParentId = parentTaskId, // Set ParentId to parent task ID
                    CreationTime = t.CreationTime,
                    CreatorUserId = t.CreatorUserId,
                    AssignedTo = t.AssignedTo,
                    AssignedToName = taskUser != null ? taskUser.FullName : "",
                    Progress = t.Progress,
                    Status = t.Status,
                    DueDate = t.DueDate
                };

                allNodes.Add(subTaskDto);

                // Recursively get sub-tasks of this sub-task (unlimited nesting)
                await GetSubTasksRecursively(t.Id, allNodes);
            }
        }

        //public async Task<List<GetObjectiveReportDto>> GetObjectiveTree(int? id)
        //{
        //    if (id == null) return new List<GetObjectiveReportDto>();

        //    // Get the main objective with all related data
        //    var mainObjective = await (from o in _objectiveRepository.GetAll()
        //                               join ou in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals ou.Id into ouJoin
        //                               from ou in ouJoin.DefaultIfEmpty()
        //                               join ol in _lookup_objectiveLevelRepository.GetAll() on o.ObjectiveLevelId equals ol.Id into olJoin
        //                               from ol in olJoin.DefaultIfEmpty()
        //                               join u in _lookup_userRepository.GetAll() on o.UserId equals u.Id into uJoin
        //                               from u in uJoin.DefaultIfEmpty()
        //                               join t in _lookup_tblTeamRepository.GetAll() on o.TeamId equals t.Id into tJoin
        //                               from t in tJoin.DefaultIfEmpty()
        //                               where o.Id == id
        //                               select new GetObjectiveReportDto
        //                               {
        //                                   Objective = new ObjectiveDto
        //                                   {
        //                                       Id = o.Id,
        //                                       Description = o.Description,
        //                                       Title = o.Title,
        //                                       ParentId = o.ParentId,
        //                                       CreationTime = o.CreationTime,
        //                                       CreatorUserId = o.CreatorUserId,
        //                                       UserId = o.UserId,
        //                                       AssignedTo = o.UserId,
        //                                       StartValue = o.StartValue,
        //                                       TargetValue = o.TargetValue,
        //                                       Progress = o.Progress,
        //                                       Status = o.Status,
        //                                       DueDate = o.DueDate,
        //                                       StartDate = o.StartDate,
        //                                       EndDate = o.EndDate,
        //                                       Duration = o.Duration,
        //                                       ToDate = o.ToDate,
        //                                   },
        //                                   OrganizationUnitDisplayName = ou != null ? ou.DisplayName : null,
        //                                   ObjectiveLevelLevelName = ol != null ? ol.LevelName : null,
        //                                   TblTeamTeamName = t != null ? t.TeamName : null,
        //                                   UserName3 = u != null ? u.FullName : null,
        //                               }).FirstOrDefaultAsync();

        //    if (mainObjective == null) return new List<GetObjectiveReportDto>();

        //    var allNodes = new List<GetObjectiveReportDto>();
        //    allNodes.Add(mainObjective);

        //    // Get all key results (direct children)
        //    var keyResults = await GetKeyResults(id.Value);

        //    // For each key result, get its tasks and add to the result
        //    foreach (var keyResult in keyResults)
        //    {
        //        var tasksStatusReport = await GetTasksForObjective(keyResult.Objective.Id);
        //        keyResult.Task = tasksStatusReport;
        //        allNodes.Add(keyResult);
        //    }

        //    return allNodes;
        //}

        //private async Task<List<GetObjectiveReportDto>> GetKeyResults(int parentId)
        //{
        //    return await (from kr in _objectiveRepository.GetAll()
        //                  join ou in _lookup_organizationUnitRepository.GetAll() on kr.OrganizationUnitId equals ou.Id into ouJoin
        //                  from ou in ouJoin.DefaultIfEmpty()
        //                  join ol in _lookup_objectiveLevelRepository.GetAll() on kr.ObjectiveLevelId equals ol.Id into olJoin
        //                  from ol in olJoin.DefaultIfEmpty()
        //                  join u in _lookup_userRepository.GetAll() on kr.UserId equals u.Id into uJoin
        //                  from u in uJoin.DefaultIfEmpty()
        //                  join t in _lookup_tblTeamRepository.GetAll() on kr.TeamId equals t.Id into tJoin
        //                  from t in tJoin.DefaultIfEmpty()
        //                  where kr.ParentId == parentId
        //                  select new GetObjectiveReportDto
        //                  {
        //                      Objective = new ObjectiveDto
        //                      {
        //                          Id = kr.Id,
        //                          Title = kr.Title,
        //                          Description = kr.Description,
        //                          ParentId = parentId,
        //                          CreationTime = kr.CreationTime,
        //                          CreatorUserId = kr.CreatorUserId,
        //                          UserId = kr.UserId,
        //                          AssignedTo = kr.UserId,
        //                          StartValue = kr.StartValue,
        //                          TargetValue = kr.TargetValue,
        //                          Progress = kr.Progress,
        //                          ResultType = kr.ResultType,
        //                          Status = kr.Status,
        //                          DueDate = kr.DueDate,
        //                          StartDate = kr.StartDate,
        //                          EndDate = kr.EndDate,
        //                          Duration = kr.Duration,
        //                          ToDate = kr.ToDate,
        //                      },
        //                      OrganizationUnitDisplayName = ou != null ? ou.DisplayName : null,
        //                      ObjectiveLevelLevelName = ol != null ? ol.LevelName : null,
        //                      TblTeamTeamName = t != null ? t.TeamName : null,
        //                      UserName3 = u != null ? u.FullName : null,
        //                  }).ToListAsync();
        //}

        //private async Task<List<TaskStatusReportDto>> GetTasksForObjective(int objectiveId)
        //{
        //    // Map status codes to names (adjust based on your actual enum or DB values)
        //    var statusNames = new Dictionary<int, string>
        //    {
        //        { 1, "Pending" },
        //        { 2, "In Progress" },
        //        { 3, "Completed" },
        //        { 4, "On Hold" }
        //        // Add all statuses you use
        //    };

        //    var query = from todo in _todolistRepository.GetAll()
        //                where todo.MasterRecordId == objectiveId &&
        //                      todo.ModuleId == 3 // or use enum cast if preferred
        //                group todo by todo.Status into g
        //                select new TaskStatusReportDto
        //                {
        //                    Status = g.Key.HasValue ? g.Key.Value : 0, // Ensure conversion from nullable int to int
        //                    Count = g.Count(),
        //                    StatusName = g.Key.HasValue && statusNames.ContainsKey(g.Key.Value) ? statusNames[g.Key.Value] : "Unknown"
        //                };

        //    return await query.ToListAsync();
        //}
       


            public async Task<ObjectiveDto> GetObjectiveTree1(int? id)
            {
                if (id == null) return null;

                // Get the main objective with all related data
                var mainObjective = await GetObjectiveWithDetails(id.Value);

                if (mainObjective == null) return null;
            var linkedObjectives = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id.Value && c.LinkedObjectiveType == 1).ToList();
            var linkedObj = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id.Value && c.LinkedObjectiveType == 1).Select(x=> (int?)x.LinkedObjectiveId).ToArray();
      
            var baseUrl = "https://localhost:44302";
            mainObjective.LinkedobjectImage1 = linkedObjectives.Select(lo => new LinkedImageDto
            {
                Id = lo.Id, // Assuming the repository entity has an Id property
                LinkedObjectiveId = lo.LinkedObjectiveId,
                LinkedObjectiveImageId = $"{baseUrl}/Common/Images/box/{lo.LinkedObjectiveId}.png",
                
            }).ToList();
            // var linkedContainer = new LinkedObjectDocumentVault();
            //if (linkedObj == null || linkedObj.Length == 0)
            //{
            //    mainObjective.LinkedObjectDocumentVaults.Linkedobjective = new List<ObjectiveDto>();
            //}
            //else
            //{
            //    mainObjective.LinkedObjectDocumentVaults.Linkedobjective = await LinkedObjectiveAll(linkedObj);
            //}

            //mainObjective.LinkedObjectDocumentVaults.DocumentVaults = _applicationCommentsRepository.GetAll().Where(x=>x.MasterRecordId== id.Value && x.ModuleId == 3).Select(lo => new DocumentVault
            //{
            //    Id = lo.Id, // Assuming the repository entity has an Id property
            //    FileName = lo.FileName,

            //}).ToList(); 
            var linkedContainer = new LinkedObjectDocumentVault();

            if (linkedObj == null || linkedObj.Length == 0)
            {
                linkedContainer.Linkedobjective = new List<ObjectiveDto>();
            }
            else
            {
                linkedContainer.Linkedobjective = await LinkedObjectiveAll(linkedObj);
            }

            linkedContainer.DocumentVaults = await _applicationCommentsRepository.GetAll()
                .Where(x => x.MasterRecordId == id.Value && x.ModuleId == 3)
                .Select(lo => new DocumentVault
                {
                    Id = lo.Id,
                    FileName = lo.FileName
                })
                .ToListAsync();

            mainObjective.LinkedObjectDocumentVaults.Add(linkedContainer);

            // Get all key results (direct children)
            var keyResults = await GetKeyResults1(id.Value);

                // For each key result, get its tasks and add as child
                foreach (var keyResult in keyResults)
                {
                    keyResult.TasksWithCount = await GetTasksForObjective1(keyResult.Id);
                    mainObjective.KeyResults.Add(keyResult);
                }
            var mindMapRoot = new ObjectiveDto
            {
                Id = mainObjective.Id,
                Title = mainObjective.Title,
                Description = mainObjective.Description,
                Progress = mainObjective.Progress,
                LinkedobjectImage1 = mainObjective.LinkedobjectImage1,
                LinkedObjectDocumentVaults = mainObjective.LinkedObjectDocumentVaults,

                // Attach key results as children
                KeyResults = mainObjective.KeyResults
            };
            mainObjective.MindMap.Clear();
            mainObjective.MindMap.Add(mindMapRoot);

            return mainObjective;
            }
        private async Task<ObjectiveDto> GetObjectiveWithDetails(int id)
        {
            // Single query to get all required data with optimal joins
            var objectiveWithDetails = await (from o in _objectiveRepository.GetAll().AsNoTracking()
                                              join ou in _lookup_organizationUnitRepository.GetAll().AsNoTracking()
                                                  on o.OrganizationUnitId equals ou.Id into ouJoin
                                              from ou in ouJoin.DefaultIfEmpty()
                                              join ol in _lookup_objectiveLevelRepository.GetAll().AsNoTracking()
                                                  on o.ObjectiveLevelId equals ol.Id into olJoin
                                              from ol in olJoin.DefaultIfEmpty()
                                              join u in _lookup_userRepository.GetAll().AsNoTracking()
                                                  on o.UserId equals u.Id into uJoin
                                              from u in uJoin.DefaultIfEmpty()
                                              join t in _lookup_tblTeamRepository.GetAll().AsNoTracking()
                                                  on o.TeamId equals t.Id into tJoin
                                              from t in tJoin.DefaultIfEmpty()
                                              where o.Id == id
                                              select new
                                              {
                                                  Objective = o,
                                                  OrganizationUnit = ou,
                                                  ObjectiveLevel = ol,
                                                  User = u,
                                                  Team = t,
                                                  TeamId = o.TeamId
                                              }).FirstOrDefaultAsync();

            if (objectiveWithDetails == null)
                return null;

            // Get team members in a single query if team exists
            var teamMembers = objectiveWithDetails.TeamId.HasValue
                ? await (from tm in _tblTeamMemberRepository.GetAll().AsNoTracking()
                         join u in _lookup_userRepository.GetAll().AsNoTracking()
                     on tm.UserId equals u.Id
                         where tm.TblTeamId == objectiveWithDetails.TeamId
                         select u.Name + " " + u.Surname)
                    .ToListAsync()
                : new List<string>();

            // Construct the result object
            return new ObjectiveDto
            {
                // Basic objective properties
                Id = objectiveWithDetails.Objective.Id,
                Description = objectiveWithDetails.Objective.Description,
                Title = objectiveWithDetails.Objective.Title,
                ParentId = objectiveWithDetails.Objective.ParentId,
                CreationTime = objectiveWithDetails.Objective.CreationTime,
                CreatorUserId = objectiveWithDetails.Objective.CreatorUserId,
                UserId = objectiveWithDetails.Objective.UserId,
                AssignedTo = objectiveWithDetails.Objective.UserId,
                StartValue = objectiveWithDetails.Objective.StartValue,
                TargetValue = objectiveWithDetails.Objective.TargetValue,
                Progress = objectiveWithDetails.Objective.Progress,
                Status = objectiveWithDetails.Objective.Status,
                DueDate = objectiveWithDetails.Objective.DueDate,
                StartDate = objectiveWithDetails.Objective.StartDate,
                EndDate = objectiveWithDetails.Objective.EndDate,
                Duration = objectiveWithDetails.Objective.Duration,
                ToDate = objectiveWithDetails.Objective.ToDate,
                TeamId = objectiveWithDetails.Objective.TeamId,
                AutoCode = objectiveWithDetails.Objective.AutoCode,
                // Related entity properties
                OrganizationUnitDisplayName = objectiveWithDetails.OrganizationUnit?.DisplayName,
                ObjectiveLevelLevelName = objectiveWithDetails.ObjectiveLevel?.LevelName,
                TblTeamTeamName = objectiveWithDetails.Team?.TeamName,
                UserName3 = objectiveWithDetails.User?.FullName,
                TblMember = string.Join(", ", teamMembers),
                LogoTenantId = AbpSession.TenantId ?? 0,
                LogoUserId = AbpSession.UserId ?? 0,
                ObjectivePeriod = objectiveWithDetails.Objective.ObjectivePeriod,
                IsQuarterly = objectiveWithDetails.Objective.IsQuarterly

            };
        }
        //private async Task<ObjectiveDto> GetObjectiveWithDetails(int id)
        //{
        //   var dd = await _objectiveRepository.GetAll()
        //                  .Where(o => o.Id == id)
        //                  .Select(o => new ObjectiveDto
        //                  {
        //                      Id = o.Id,
        //                      TeamId = o.TeamId,
        //                      UserId = o.UserId,
        //                  }).FirstOrDefaultAsync();


        //var teamMembers = await (from tm in _tblTeamMemberRepository.GetAll()
        //                         join u in _lookup_userRepository.GetAll() on tm.UserId equals u.Id
        //                         where tm.TblTeamId == dd.TeamId
        //                         select u.Name + " " + u.Surname)
        //       .ToListAsync();
        //var teamMembersString = string.Join(", ", teamMembers);


        //return await (from o in _objectiveRepository.GetAll()
        //                  join ou in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals ou.Id into ouJoin
        //                  from ou in ouJoin.DefaultIfEmpty()
        //                  join ol in _lookup_objectiveLevelRepository.GetAll() on o.ObjectiveLevelId equals ol.Id into olJoin
        //                  from ol in olJoin.DefaultIfEmpty()
        //                  join u in _lookup_userRepository.GetAll() on o.UserId equals u.Id into uJoin
        //                  from u in uJoin.DefaultIfEmpty()
        //                  join t in _lookup_tblTeamRepository.GetAll() on o.TeamId equals t.Id into tJoin
        //                  from t in tJoin.DefaultIfEmpty()
        //                  where o.Id == id
        //                  select new ObjectiveDto
        //                  {

        //                          Id = o.Id,
        //                          Description = o.Description,
        //                          Title = o.Title,
        //                          ParentId = o.ParentId,
        //                          CreationTime = o.CreationTime,
        //                          CreatorUserId = o.CreatorUserId,
        //                          UserId = o.UserId,
        //                          AssignedTo = o.UserId,
        //                          StartValue = o.StartValue,
        //                          TargetValue = o.TargetValue,
        //                          Progress = o.Progress,
        //                          Status = o.Status,
        //                          DueDate = o.DueDate,
        //                          StartDate = o.StartDate,
        //                          EndDate = o.EndDate,
        //                          Duration = o.Duration,
        //                          ToDate = o.ToDate,
        //                          TeamId = o.TeamId,

        //                      OrganizationUnitDisplayName = ou != null ? ou.DisplayName : null,
        //                      ObjectiveLevelLevelName = ol != null ? ol.LevelName : null,
        //                      TblTeamTeamName = t != null ? t.TeamName : null,
        //                      UserName3 = u != null ? u.FullName : null,
        //                      TblMember = teamMembersString,
        //                  }).FirstOrDefaultAsync();
        //}

        private async Task<List<ObjectiveDto>> GetKeyResults1(int parentId)
            {
            var list = await (from kr in _objectiveRepository.GetAll()
                              join ou in _lookup_organizationUnitRepository.GetAll() on kr.OrganizationUnitId equals ou.Id into ouJoin
                              from ou in ouJoin.DefaultIfEmpty()
                              join ol in _lookup_objectiveLevelRepository.GetAll() on kr.ObjectiveLevelId equals ol.Id into olJoin
                              from ol in olJoin.DefaultIfEmpty()
                              join u in _lookup_userRepository.GetAll() on kr.UserId equals u.Id into uJoin
                              from u in uJoin.DefaultIfEmpty()
                              join t in _lookup_tblTeamRepository.GetAll() on kr.TeamId equals t.Id into tJoin
                              from t in tJoin.DefaultIfEmpty()
                              where kr.ParentId == parentId
                              select new ObjectiveDto
                              {
                                  
                                      Id = kr.Id,
                                      Title = kr.Title,
                                      Description = kr.Description,
                                      ParentId = parentId,
                                      CreationTime = kr.CreationTime,
                                      CreatorUserId = kr.CreatorUserId,
                                      UserId = kr.UserId,
                                      AssignedTo = kr.UserId,
                                      StartValue = kr.StartValue,
                                      TargetValue = kr.TargetValue,
                                      Progress = kr.Progress,
                                      IsQuarterly= kr.IsQuarterly,
                                  ResultType = kr.ResultType,
                                      Status = kr.Status,
                                      DueDate = kr.DueDate,
                                      StartDate = kr.StartDate,
                                      EndDate = kr.EndDate,
                                      Duration = kr.Duration,
                                      ToDate = kr.ToDate,
                                      ResultTypeName = kr.ResultTypeName,
                                      ObjectivePeriod = kr.ObjectivePeriod,
                                  OrganizationUnitDisplayName = ou != null ? ou.DisplayName : null,
                                  ObjectiveLevelLevelName = ol != null ? ol.LevelName : null,
                                  TblTeamTeamName = t != null ? t.TeamName : null,
                                  UserName3 = u != null ? u.FullName : null,
                                  


                              }).ToListAsync();
            foreach (var item in list)
            {
                int progress = Math.Clamp((int)item.Progress, 0, 100);

                string color =
                    progress < 40 ? "#dc3545" :
                    progress < 70 ? "#ffc107" :
                    "#28a745";

                item.KeyDevProgress = $@"
<table width='100%' cellpadding='0' cellspacing='0' style='font-family:Calibri;'>
    <tr>
        <td style='background-color:#e6e6e6;
                   height:8px;                   
                   border-bottom-right-radius:4px !important;
                   border-bottom-top-radius:4px !important;
                   border-bottom-bottom-radius:4px !important;
                   border-bottom-left-radius:4px !important;
                   overflow:hidden;'>

            <table width='{progress}%' cellpadding='0' cellspacing='0'>
                <tr>
                    <td style='height:8px;background-color:#5d34d6;'></td>
                </tr>
            </table>

        </td>

    </tr>
</table>";
            }

            return list;
        }

            

            private async Task<List<TaskStatusReportDto>> GetTasksForObjective1(int objectiveId)
            {
                var statusNames = new Dictionary<int, string>
            {
                { 1, "NEW" },
                { 2, "IN PROGRESS" },
                { 3, "ON HOLD" },
                { 4, "COMPLETED" },
                { 5, "OVERDUE" }
            };
            


                var query = from todo in _todolistRepository.GetAll()
                            where todo.MasterRecordId == objectiveId &&
                                  todo.ModuleId == 3 && todo.Type==null && todo.DueDate !=null
                            group todo by todo.Status into g
                            select new TaskStatusReportDto
                            {
                                Status = g.Key.HasValue ? g.Key.Value : 0,
                                Count = g.Count(),
                                StatusName = g.Key.HasValue && statusNames.ContainsKey(g.Key.Value)
                                    ? statusNames[g.Key.Value]
                                    : "Unknown"
                            };

                return await query.ToListAsync();
            }
        
    
             public async Task<List<ObjectiveDto>> GetAllObjective()
        {
            return await (from o in _objectiveRepository.GetAll().Where(x=>x.Type==4)
                           select new ObjectiveDto
                                       {
                                           Id = o.Id,
                                           Description = o.Description,
                                           Title = o.Title,
                                           ParentId = o.ParentId,
                                           CreationTime = o.CreationTime,
                                           CreatorUserId = o.CreatorUserId,
                                           UserId = o.UserId,
                                           AssignedTo = o.UserId,
                                        //   AssignedToName = user != null ? user.FullName : "",
                                           StartValue = o.StartValue,
                                           TargetValue = o.TargetValue,
                                           Progress = o.Progress,
                                           ResultType = o.ResultType,
                                           Status = o.Status,
                                           DueDate = o.DueDate,
                                           StartDate = o.StartDate,
                                           EndDate = o.EndDate,
                                           Duration = o.Duration,
                                           ObjectivePeriod = o.ObjectivePeriod
                                       }).ToListAsync();
        }
        public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllObjectiveLevelForDropdown()
        {

            return await _lookup_objectiveLevelRepository.GetAll().Where(e => e.Type == 2)
                .Select(objectiveLevel => new ObjectiveObjectiveLevelLookupTableDto
                {
                    Id = objectiveLevel.Id,
                    DisplayName = objectiveLevel == null || objectiveLevel.LevelName == null ? "" : objectiveLevel.LevelName.ToString()
                }).ToListAsync();

        }
        public async Task<List<GetOrganizationUnitDto>> GetAllObjectiveDepartmentForDropdown()
        {
            var query = (from o in _objectiveRepository.GetAll()
                         join org in _lookup_organizationUnitRepository.GetAll()
                             on o.OrganizationUnitId equals org.Id
                         select new GetOrganizationUnitDto
                         {
                             Id = org.Id,
                             DisplayName = org.DisplayName
                         }).Distinct();

            return await query.ToListAsync();
        }
        //private async Task<GetObjectiveForViewDto> LinkedObjectiveAll(int?[] id)
        //{

        //    var filteredRiskActivities = _objectiveRepository.GetAll()
        //                .Where(e => id.Contains(e.Id));

        //    var output = new GetObjectiveForViewDto { Objectives = ObjectMapper.Map<List<ObjectiveDto>>(filteredRiskActivities) };
        //    return output;


        //}
        private async Task<List<ObjectiveDto>> LinkedObjectiveAll(int?[] ids)
        {
            var objectives = await _objectiveRepository.GetAll()
                .Where(e => ids.Contains(e.Id))
                .ToListAsync();

            return ObjectMapper.Map<List<ObjectiveDto>>(objectives);
        }
        public async Task<GetObjectiveForViewDto> GetObjectiveItr(int? id)
        {


            var filteredRiskActivities = (from o in _objectiveRepository.GetAll()
                                          join lo in _linkedObjectiveRepository.GetAll() on o.Id equals lo.LinkedObjectiveId
                                          where lo.ObjectiveId == id && lo.LinkedObjectiveType == 2
                                          select new ObjectiveDto
                                          {
                                              Description = o.Description,
                                              Id = o.Id
                                          }).ToList();



            var output = new GetObjectiveForViewDto { Objectives = filteredRiskActivities };
            return output;


        }
    }

}