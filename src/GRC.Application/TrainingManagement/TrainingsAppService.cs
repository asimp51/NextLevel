using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.TrainingManagement.Exporting;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.Authorization.Roles;
using NPOI.SS.Formula.Functions;
using GRC.LookUps;
using Abp.Zero.Configuration;
using GRC.Authorization.Users.Dto;
using Abp.Authorization.Users;
using Microsoft.AspNetCore.Identity;
using NUglify.Helpers;
using GRC.LookUps.Dtos;
using GRC.Organizations.Dto;
using Org.BouncyCastle.Crypto.Paddings;
using GRC.DocumentControl.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using GRC.EntityFrameworkCore.StoreProcedure;
using GRC.InternalAudit.Dtos;
using System.Security.Cryptography;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.WorkManagement;
using GRC.DocumentControl;
using Abp.Runtime.Security;
using System.Security.Policy;
using GRC.Inspection.Dtos;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json.Linq;

namespace GRC.TrainingManagement
{
    [AbpAuthorize(AppPermissions.Pages_Trainings)]
    public class TrainingsAppService : GRCAppServiceBase, ITrainingsAppService
    {
        private readonly IRepository<Training> _trainingRepository;
        private readonly ITrainingsExcelExporter _trainingsExcelExporter;
        private readonly IRepository<SkillSetRole> _skillSetRoleRepository;
        private readonly IRepository<SkillSet> _skillSetRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<SkillSetTraining> _skillSetTrainingRepository;
        private readonly IRepository<LTDesignation> _ltDesignationRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<TrainingRegister> _trainingRegisterRepository;
		private readonly IRepository<SkillsetCategory> _skillsetCategoryRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<SkillSetResult> _skillSetResultRepository;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<DocumentManagement> _documentManagementRepository;
        private readonly IBlobMethods _blobMethods;

        public TrainingsAppService(IBlobMethods blobMethods,IRepository<DocumentManagement> documentManagementRepository,IRepository<ProjectFile> projectFileRepository,IRepository<TodoAssignee> todoAssigneeRepository,IRepository<Todolist> todolistRepository,IRepository<SkillSetResult> skillSetResultRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<SkillsetCategory> skillsetCategoryRepository,IRepository<TrainingRegister> trainingRegisterRepository,IRepository<UserRole, long> userRoleRepository,IRepository<LTDesignation> ltDesignationRepository,IRepository<SkillSetTraining> skillSetTrainingRepository, IRepository<Role> roleRepository, IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<User, long> lookup_userRepository,IRepository<SkillSet> skillSetRepository,IRepository<SkillSetRole> skillSetRoleRepository,IRepository<Training> trainingRepository, ITrainingsExcelExporter trainingsExcelExporter)
        {
            _skillSetResultRepository = skillSetResultRepository;
            _trainingRepository = trainingRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _trainingsExcelExporter = trainingsExcelExporter;
            _skillSetRoleRepository = skillSetRoleRepository;
            _skillSetRepository = skillSetRepository;
            _lookup_userRepository = lookup_userRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _roleRepository = roleRepository;
            _skillSetTrainingRepository = skillSetTrainingRepository;
            _ltDesignationRepository = ltDesignationRepository;
            _userRoleRepository = userRoleRepository;
            _trainingRegisterRepository = trainingRegisterRepository;
            _skillsetCategoryRepository = skillsetCategoryRepository;
            _todolistRepository = todolistRepository;
            _todoAssigneeRepository = todoAssigneeRepository;
            _projectFileRepository = projectFileRepository;
            _documentManagementRepository = documentManagementRepository;
            _blobMethods = blobMethods;
        }

        public async Task<PagedResultDto<GetTrainingForViewDto>> GetAll(GetAllTrainingsInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);
                        //.Where(input.CompanyFilter.Contains())
            var pagedAndFilteredTrainings = filteredTrainings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainings = from o in pagedAndFilteredTrainings

                           join st in _skillSetTrainingRepository.GetAll() on o.Id equals st.TrainingId into j1
                           from s1 in j1.DefaultIfEmpty()

                           join sr in _skillSetRoleRepository.GetAll() on s1.SkillSetId equals sr.SkillSetId into j2
                           from s2 in j2.DefaultIfEmpty()


                 //           let Departments = _organizationUnitRepository.GetAll()
                 //.Where(c => c.Id == (s2 != null ? s2.OrganizationUnitId : 0))
                 //.Select(d => d).ToList()

                 //           let Designations = _ltDesignationRepository.GetAll()
                 //.Where(c => c.Id == (s2 != null ? s2.LTDesignationId : 0))
                 //.Select(d => d).ToList()
                 //           let Users = _lookup_userRepository.GetAll()
                 //.Where(c => c.Id == (s2 != null ? s2.UserId : 0))
                 //.Select(d => d).ToList()
                            //                 where st.TrainingId == o.Id
                            //                        select s8).ToList()
                            //let PersonnelCount = (from sr in _skillSetRoleRepository.GetAll()
                            //                      join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId
                            //                      where st.TrainingId == o.Id
                            //                      select sr.UserId).Count()
                            select new
                            {

                                o.Title,
                                o.Description,
                                Id = o.Id,
                                o.TrainingProvider,
                                o.ExpiryNo,
                                o.ExpiryFrequency,
                                SkillSetRole= s2.SkillSetFk.SkillSetRoles,
                                Departments =  s2.SkillSetFk.SkillSetRoles.Select(c=>c.OrganizationUnitFk),
                                Designations = s2.SkillSetFk.SkillSetRoles.Select(c => c.LTDesignationFk),
                                Users = s2.SkillSetFk.SkillSetRoles.Select(c => c.UserFk)
                            };

            var totalCount = await filteredTrainings.CountAsync();

            var dbList = await trainings.ToListAsync();
            var results = new List<GetTrainingForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingForViewDto()
                {
                    Training = new TrainingDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                        TrainingProvider = o.TrainingProvider,
                        ExpiryFrequency = o.ExpiryFrequency,
                        ExpiryNo = o.ExpiryNo,

                    },
                    DesignationCount = o.SkillSetRole.GroupBy(c => c.LTDesignationId).Count(),//o.SkillSetRole.GroupBy(c => new { c.LTDesignationId }).Count(),
                    OrganizationUnits =string.Join(", ", o.SkillSetRole.Where(c => c.OrganizationUnitFk != null).Select(t => t.OrganizationUnitFk.DisplayName) ?? Enumerable.Empty<string>()),  
                    Designations = string.Join(", ", o.SkillSetRole.Where(c => c.LTDesignationFk != null).Select(t => t.LTDesignationFk.DesignationTitle) ?? Enumerable.Empty<string>()),
                    Users = string.Join(", ", o.SkillSetRole.Where(c => c.UserFk != null).Select(t => t.UserFk.FullName) ?? Enumerable.Empty<string>()),

                    PersonnelCount = o.SkillSetRole.Select(c=>c.UserId).Count(),
                    DepartmentCount= o.SkillSetRole.GroupBy(c => c.OrganizationUnitId).Count(),
                    SkillSetCount =o.SkillSetRole.Count()
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<PagedResultDto<GetTrainingForViewDto>> GetAllUserTraining(GetAllTrainingsInput input)
        {

            var filteredTrainings = _skillSetTrainingRepository.GetAll()
                        // .Include(c=>c.SkillSetTrainings)
                      //   .ThenInclude(c=>c.SkillSetFk).ThenInclude(c=>c.SkillSetRoles)
                  //      .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                  //      .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                   //     .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .Where(c=>c.SkillSetFk.SkillSetRoles.Any(c => c.UserId == input.UserId));

            var pagedAndFilteredTrainings = filteredTrainings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainings = from o in pagedAndFilteredTrainings
                            join st in _trainingRepository.GetAll() on o.TrainingId equals st.Id into j1
                            from s1 in j1.DefaultIfEmpty()
                            join sr in _skillSetRoleRepository.GetAll() on o.SkillSetId equals sr.SkillSetId into j2
                            from s2 in j2.DefaultIfEmpty()
                            join ss in _skillSetRepository.GetAll() on s2.SkillSetId equals ss.Id  into j3
                            from s3 in j3.DefaultIfEmpty()

                                // Subquery to get the latest skill set result for each user and skill set
                            let latestTrainingRegister = _trainingRegisterRepository.GetAll()
                                .Where(tr => tr.TrainingId == o.Id && tr.UserId == s2.UserId)
                                .OrderByDescending(tr => tr.Id)
                                .FirstOrDefault()

                            let PreviousTrainingRegister = ObjectMapper.Map<List<TrainingRegisterDto>>(_trainingRegisterRepository.GetAll()
                            .Where(tr => tr.TrainingId == o.Id && tr.UserId == s2.UserId && tr.Id != latestTrainingRegister.Id)
                            .OrderByDescending(tr => tr.Id)
                            .ToList())

                            where s2.UserId == input.UserId 
                            let UserTrainingCount = (from st in _trainingRegisterRepository.GetAll()
                                             where st.UserId == input.UserId && st.TrainingId == o.Id
													 select st).Count()
                            //let PersonnelCount = (from sr in _skillSetRoleRepository.GetAll()
                            //                      join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId
                            //                      where st.TrainingId == o.Id
                            //                      select sr.UserId).Count()
                            select new
                            {

                                s1.Title,
                                s1.Description,
                                Id = o.Id,
                                o.IsRequired,
                                Skillset=s3.Title,
                                latestTrainingRegister.TrainingProvider,
                                latestTrainingRegister.Expiry,
                                latestTrainingRegister.BookingDate,
                                latestTrainingRegister.Notes,
                                latestTrainingRegister.ParentId,
                                UserId=input.UserId,
                                RegisterId= latestTrainingRegister.Id,
                                s1.ExpiryFrequency,
                                PreviousTrainingRegister = PreviousTrainingRegister,

                                UserTrainingCount = UserTrainingCount,// DataCount.DistinctBy(c=>c.LTDesignationId).Count(),
                                PersonnelCount = 0,// DataCount.Select(c=>c.UserId).Count(),
                            };

            var totalCount = await filteredTrainings.CountAsync();

            var dbList = await trainings.ToListAsync();
            var results = new List<GetTrainingForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingForViewDto()
                {
                    Training = new TrainingDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                        RegisterId=o.RegisterId,
                        TrainingProvider = o.TrainingProvider,
                        ExpiryFrequency = o.ExpiryFrequency,
                        Expiry = o.Expiry,
                        ParentId = o.ParentId,
                        Booking=o.BookingDate,
                        Notes = o.Notes,
                        UserId=input.UserId.Value,
                        IsRequired=o.IsRequired,
                        TrainingRegisters = o.PreviousTrainingRegister
                    },
                    SkillSet= o.Skillset,
                    UserTrainingCount = o.UserTrainingCount,//o.SkillSetRole.GroupBy(c => new { c.LTDesignationId }).Count(),
                    PersonnelCount = o.PersonnelCount,
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<PagedResultDto<GetTrainingForViewDto>> GetAllDesignationTraining(GetAllTrainingsInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        // .Include(c=>c.SkillSetTrainings)
                        //   .ThenInclude(c=>c.SkillSetFk).ThenInclude(c=>c.SkillSetRoles)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .Where(e => e.SkillSetTrainings.Any(c => c.SkillSetFk.SkillSetRoles.Any(c => c.LTDesignationId == input.UserId)));

            var pagedAndFilteredTrainings = filteredTrainings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainings = from o in pagedAndFilteredTrainings
                            join st in _skillSetTrainingRepository.GetAll() on o.Id equals st.TrainingId into j1
                            from s1 in j1.DefaultIfEmpty()
                            join sr in _skillSetRoleRepository.GetAll() on s1.SkillSetId equals sr.SkillSetId into j2
                            from s2 in j2.DefaultIfEmpty()
                                //join tr in _trainingRegisterRepository.GetAll() on new { P1=(int?)o.Id, P2=s2.UserId } equals new { P1=tr.TrainingId, P2=tr.UserId }  into j3
                                //from s3 in j3.DefaultIfEmpty()

                                // Subquery to get the latest skill set result for each user and skill set
                            let latestTrainingRegister = _trainingRegisterRepository.GetAll()
                                .Where(tr => tr.TrainingId == o.Id && tr.UserId == s2.UserId)
                                .OrderByDescending(tr => tr.Id)
                                .FirstOrDefault()

                            let PreviousTrainingRegister = ObjectMapper.Map<List<TrainingRegisterDto>>(_trainingRegisterRepository.GetAll()
                            .Where(tr => tr.TrainingId == o.Id && tr.UserId == s2.UserId && tr.Id != latestTrainingRegister.Id)
                            .OrderByDescending(tr => tr.Id)
                            .ToList())

                            where s2.UserId == input.UserId
                            let UserTrainingCount = (from st in _trainingRegisterRepository.GetAll()
                                                     where st.UserId == input.UserId && st.TrainingId == o.Id
                                                     select st).Count()
                            //let PersonnelCount = (from sr in _skillSetRoleRepository.GetAll()
                            //                      join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId
                            //                      where st.TrainingId == o.Id
                            //                      select sr.UserId).Count()
                            select new
                            {

                                o.Title,
                                o.Description,
                                Id = o.Id,
                                s1.IsRequired,
                                latestTrainingRegister.TrainingProvider,
                                latestTrainingRegister.Expiry,
                                latestTrainingRegister.BookingDate,
                                latestTrainingRegister.Notes,
                                latestTrainingRegister.ParentId,
                                UserId = input.UserId,
                                RegisterId = latestTrainingRegister.Id,
                                o.ExpiryFrequency,
                                PreviousTrainingRegister = PreviousTrainingRegister,

                                UserTrainingCount = UserTrainingCount,// DataCount.DistinctBy(c=>c.LTDesignationId).Count(),
                                PersonnelCount = 0,// DataCount.Select(c=>c.UserId).Count(),
                            };

            var totalCount = await filteredTrainings.CountAsync();

            var dbList = await trainings.ToListAsync();
            var results = new List<GetTrainingForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingForViewDto()
                {
                    Training = new TrainingDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                        RegisterId = o.RegisterId,
                        TrainingProvider = o.TrainingProvider,
                        ExpiryFrequency = o.ExpiryFrequency,
                        Expiry = o.Expiry,
                        ParentId = o.ParentId,
                        Booking = o.BookingDate,
                        Notes = o.Notes,
                        UserId = input.UserId.Value,
                        IsRequired = o.IsRequired,
                        TrainingRegisters = o.PreviousTrainingRegister,
                    },
                    UserTrainingCount = o.UserTrainingCount,//o.SkillSetRole.GroupBy(c => new { c.LTDesignationId }).Count(),
                    PersonnelCount = o.PersonnelCount,
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<PagedResultDto<GetTrainingForViewDto>> GetAllDepartmentTraining(GetAllTrainingsInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        // .Include(c=>c.SkillSetTrainings)
                        //   .ThenInclude(c=>c.SkillSetFk).ThenInclude(c=>c.SkillSetRoles)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .Where(e => e.SkillSetTrainings.Any(c => c.SkillSetFk.SkillSetRoles.Any(c => c.OrganizationUnitId == input.UserId)));

            var pagedAndFilteredTrainings = filteredTrainings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainings = from o in pagedAndFilteredTrainings
                            join st in _skillSetTrainingRepository.GetAll() on o.Id equals st.TrainingId into j1
                            from s1 in j1.DefaultIfEmpty()
                            join sr in _skillSetRoleRepository.GetAll() on s1.SkillSetId equals sr.SkillSetId into j2
                            from s2 in j2.DefaultIfEmpty()
                                //join tr in _trainingRegisterRepository.GetAll() on new { P1=(int?)o.Id, P2=s2.UserId } equals new { P1=tr.TrainingId, P2=tr.UserId }  into j3
                                //from s3 in j3.DefaultIfEmpty()

                                // Subquery to get the latest skill set result for each user and skill set
                            let latestTrainingRegister = _trainingRegisterRepository.GetAll()
                                .Where(tr => tr.TrainingId == o.Id && tr.UserId == s2.UserId)
                                .OrderByDescending(tr => tr.Id)
                                .FirstOrDefault()

                            let PreviousTrainingRegister = ObjectMapper.Map<List<TrainingRegisterDto>>(_trainingRegisterRepository.GetAll()
                            .Where(tr => tr.TrainingId == o.Id && tr.UserId == s2.UserId && tr.Id != latestTrainingRegister.Id)
                            .OrderByDescending(tr => tr.Id)
                            .ToList())

                            where s2.UserId == input.UserId
                            let UserTrainingCount = (from st in _trainingRegisterRepository.GetAll()
                                                     where st.UserId == input.UserId && st.TrainingId == o.Id
                                                     select st).Count()
                            //let PersonnelCount = (from sr in _skillSetRoleRepository.GetAll()
                            //                      join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId
                            //                      where st.TrainingId == o.Id
                            //                      select sr.UserId).Count()
                            select new
                            {

                                o.Title,
                                o.Description,
                                Id = o.Id,
                                s1.IsRequired,
                                latestTrainingRegister.TrainingProvider,
                                latestTrainingRegister.Expiry,
                                latestTrainingRegister.BookingDate,
                                latestTrainingRegister.Notes,
                                latestTrainingRegister.ParentId,
                                UserId = input.UserId,
                                RegisterId = latestTrainingRegister.Id,
                                o.ExpiryFrequency,
                                PreviousTrainingRegister = PreviousTrainingRegister,

                                UserTrainingCount = UserTrainingCount,// DataCount.DistinctBy(c=>c.LTDesignationId).Count(),
                                PersonnelCount = 0,// DataCount.Select(c=>c.UserId).Count(),
                            };

            var totalCount = await filteredTrainings.CountAsync();

            var dbList = await trainings.ToListAsync();
            var results = new List<GetTrainingForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingForViewDto()
                {
                    Training = new TrainingDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                        RegisterId = o.RegisterId,
                        TrainingProvider = o.TrainingProvider,
                        ExpiryFrequency = o.ExpiryFrequency,
                        Expiry = o.Expiry,
                        ParentId = o.ParentId,
                        Booking = o.BookingDate,
                        Notes = o.Notes,
                        UserId = input.UserId.Value,
                        IsRequired = o.IsRequired,
                        TrainingRegisters = o.PreviousTrainingRegister,
                    },
                    UserTrainingCount = o.UserTrainingCount,//o.SkillSetRole.GroupBy(c => new { c.LTDesignationId }).Count(),
                    PersonnelCount = o.PersonnelCount,
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<PagedResultDto<UserListDto>> GetAllPersonnel(GetUsersInput input)
        {

            var query = GetUsersFilteredQuery(input);

            var userCount = await query.CountAsync();
            //(from ss in _skillSetRoleRepository.GetAll()
            //             join u in query on ss.UserId equals u.Id
            //             select u).Distinct().Count();//

            var users = await query
                .OrderBy(input.Sorting)
                .PageBy(input)
                .ToListAsync();

                var userListDtos = ObjectMapper.Map<List<UserListDto>>(users);
            //   await FillRoleNames(userListDtos);
            userListDtos = (from u in userListDtos
                          //  join ss in _skillSetRoleRepository.GetAll() on u.Id equals ss.UserId into j1
                          //  from s1 in j1.DefaultIfEmpty()

                            let Training = (from sr in _skillSetRoleRepository.GetAll()
                                                 join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId
                                                 join t in _trainingRepository.GetAll() on st.TrainingId equals t.Id//into j8
                                            //     from s8 in j8.DefaultIfEmpty()
                                                 where sr.UserId == u.Id
                                                 select t).ToList() //remvoce the distinct for testing purpose

                            select new UserListDto
                            {
                                Id = u.Id,
                                UserName = u.UserName,
                                Name = u.FullName,
                                Department = u.OrganizationUnitFk.DisplayName,
                                Designation = u.LTDesignationFk.DesignationTitle,
                                //    Roles= u.Roles,
                                TrainingList = ObjectMapper.Map<List<TrainingDto>>(Training)
                            }).ToList();
            

            return new PagedResultDto<UserListDto>(
                userCount,
                userListDtos.DistinctBy(c=>c.Id).ToList()
                );

        }


        public async Task<PagedResultDto<GetLTDesignationForViewDto>> GetAllDesignation(GetAllLTDesignationsInput input)
        {

            var filteredLTDesignations = _ltDesignationRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DesignationTitle.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DesignationTitleFilter), e => e.DesignationTitle == input.DesignationTitleFilter);

            var pagedAndFilteredLTDesignations = filteredLTDesignations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var DesignationListDtos = ObjectMapper.Map<List<LTDesignationDto>>(pagedAndFilteredLTDesignations);

            var ltDesignations = from o in DesignationListDtos
                                  join ss in _skillSetRoleRepository.GetAll() on o.Id equals ss.LTDesignationId into j2
                                  from s2 in j2.DefaultIfEmpty()

                                  let DCount = (from sr in _skillSetRoleRepository.GetAll()
                                                join u in _lookup_userRepository.GetAll() on sr.UserId equals u.Id
                                                where sr.LTDesignationId == o.Id
                                                select u).DistinctBy(c => c.Id).ToList()
                                  let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                                                       join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId into j8
                                                       from s8 in j8.DefaultIfEmpty()
                                                       join t in _trainingRepository.GetAll() on  s8.TrainingId equals t.Id
                                                       where sr.LTDesignationId == o.Id
                                                       select t.Title).Distinct().ToList()
                                  select new
                                  {
                                      o.DesignationTitle,
                                      Id = o.Id,
                                      DCount,
                                      TrainingCount
                                  };

              var totalCount = await filteredLTDesignations.CountAsync();

            var dbList = ltDesignations.DistinctBy(c => c.Id).ToList();
            var results = new List<GetLTDesignationForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetLTDesignationForViewDto()
                {
                    LTDesignation = new LTDesignationDto
                    {
                        DesignationTitle = o.DesignationTitle,
                        Id = o.Id
                    },
                    //     SkillSetRoles = ObjectMapper.Map<List<SkillSetRoleDto>>(DCount),
                    PersonnelCount = o.DCount.Count,
                    TrainingCount = o.TrainingCount.Count,
                    Users = string.Join(", ", o.DCount.Select(t => t.FullName) ?? Enumerable.Empty<string>()),

                    Trainings = string.Join(", ", o.TrainingCount.Select(t => t) ?? Enumerable.Empty<string>()),

                };

                results.Add(res);
            }

            return new PagedResultDto<GetLTDesignationForViewDto>(
                totalCount,
                 results.ToList()
            );

        }

        public async Task<DepartmentChartData> GetDesignationChartData()
        {
            var filteredDepartments = _ltDesignationRepository.GetAll();
            var DesignationListDtos = ObjectMapper.Map<List<LTDesignationDto>>(filteredDepartments);


            var departments = from o in DesignationListDtos
                              join ss in _skillSetRoleRepository.GetAll() on o.Id equals ss.OrganizationUnitId into j2
                              from s2 in j2.DefaultIfEmpty()

                              let DCount = (from sr in _skillSetRoleRepository.GetAll()
                                            join u in _lookup_userRepository.GetAll() on sr.UserId equals u.Id
                                            where sr.LTDesignationId == o.Id
                                            select u).DistinctBy(c => c.Id).ToList()
                              let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                                                   join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId into j8
                                                   from s8 in j8.DefaultIfEmpty()
                                                   join t in _trainingRepository.GetAll() on s8.TrainingId equals t.Id
                                                   where sr.LTDesignationId == o.Id
                                                   select t.Title).Distinct().ToList()
                              select new
                              {
                                  o.DesignationTitle,
                                  PersonnelCount = DCount.Count,
                                  TrainingCount = TrainingCount.Count
                              };

            var dbList = departments.DistinctBy(c => c.DesignationTitle).ToList();

            return new DepartmentChartData
            {
                Departments = dbList.Select(d => d.DesignationTitle).ToList(),
                Personnel = dbList.Select(d => d.PersonnelCount).ToList(),
                Trainings = dbList.Select(d => d.TrainingCount).ToList()
            };
        }


        public async Task<PagedResultDto<GetDepartmentForViewDto>> GetAllDepartment(GetAllDepartmentInput input)
        {

            var filteredDepartments = _organizationUnitRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DisplayName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.DisplayName == input.TitleFilter);

            var pagedAndFilteredLTDepartments = filteredDepartments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var DeparmentListDtos = ObjectMapper.Map<List<OrganizationUnitDto>>(pagedAndFilteredLTDepartments);

            var departments = from o in DeparmentListDtos
                                  join ss in _skillSetRoleRepository.GetAll() on o.Id equals ss.OrganizationUnitId into j2
                                  from s2 in j2.DefaultIfEmpty()

                                  let DCount = (from sr in _skillSetRoleRepository.GetAll()
                                                join u in _lookup_userRepository.GetAll() on sr.UserId equals u.Id
                                                where sr.OrganizationUnitId == o.Id
                                                select u).DistinctBy(c => c.Id).ToList()
                               let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                                                   join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId into j8
                                                   from s8 in j8.DefaultIfEmpty()
                                                    join t in _trainingRepository.GetAll() on s8.TrainingId equals t.Id
                                                    where sr.OrganizationUnitId == o.Id
                                                    select t.Title).Distinct().ToList()
                               select new
                               {
                                   o.DisplayName,
                                   Id = o.Id,
                                   DCount,
                                   TrainingCount
                               };
           

            var totalCount = await filteredDepartments.CountAsync();

            var dbList = departments.DistinctBy(c => c.Id).ToList();
            var results = new List<GetDepartmentForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetDepartmentForViewDto()
                {
                    Department = new OrganizationUnitDto
                    {
                        DisplayName = o.DisplayName,
                        Id = o.Id
                    },
                    // SkillSetRoles = ObjectMapper.Map<List<SkillSetRoleDto>>(DCount),

                    PersonnelCount = o.DCount.Count,
                    TrainingCount = o.TrainingCount.Count,
                    Users = string.Join(", ", o.DCount.Select(t => t.FullName) ?? Enumerable.Empty<string>()),

                    Trainings = string.Join(", ", o.TrainingCount.Select(t => t) ?? Enumerable.Empty<string>()),

                };

                results.Add(res);
            }

            return new PagedResultDto<GetDepartmentForViewDto>(
                totalCount,
                 results.ToList()
            );

        }

        public async Task<DepartmentChartData> GetDepartmentChartData()
        {
            var filteredDepartments = _organizationUnitRepository.GetAll();
            var DeparmentListDtos = ObjectMapper.Map<List<OrganizationUnitDto>>(filteredDepartments);


            var departments = from o in DeparmentListDtos
                              join ss in _skillSetRoleRepository.GetAll() on o.Id equals ss.OrganizationUnitId into j2
                              from s2 in j2.DefaultIfEmpty()

                              let DCount = (from sr in _skillSetRoleRepository.GetAll()
                                            join u in _lookup_userRepository.GetAll() on sr.UserId equals u.Id
                                            where sr.OrganizationUnitId == o.Id
                                            select u).DistinctBy(c => c.Id).ToList()
                              let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                                                   join st in _skillSetTrainingRepository.GetAll() on sr.SkillSetId equals st.SkillSetId into j8
                                                   from s8 in j8.DefaultIfEmpty()
                                                   join t in _trainingRepository.GetAll() on s8.TrainingId equals t.Id
                                                   where sr.OrganizationUnitId == o.Id
                                                   select t.Title).Distinct().ToList()
                              select new
                              {
                                  o.DisplayName,
                                  PersonnelCount = DCount.Count,
                                  TrainingCount = TrainingCount.Count
                              };

            var dbList =  departments.DistinctBy(c => c.DisplayName).ToList();

            return new DepartmentChartData
            {
                Departments = dbList.Select(d => d.DisplayName).ToList(),
                Personnel = dbList.Select(d => d.PersonnelCount).ToList(),
                Trainings = dbList.Select(d => d.TrainingCount).ToList()
            };
        }
        public async Task<dynamic> GetTrainingList(int id)
        {
            var userDocTasks = (from t in _todolistRepository.GetAll()
                                join ta in _todoAssigneeRepository.GetAll() on t.Id equals ta.TodolistId
                                join pf in _projectFileRepository.GetAll() on new { P1 = (int)t.MasterRecordId, P2 = t.ModuleId }
                                equals new { P1 = pf.Id, P2 = pf.ModuleId }
                                where ta.UserId == id 
                              //  (pf.FileExtension==".docx" || pf.FileExtension == ".pdf" || pf.FileExtension == ".pptx")
                              //  && IsValidJson(pf.Quiz)
                                select new TodolistDto
                                {
                                    Id=pf.Id,
                                    FileName = pf.FileName,
                                    FileExtension = pf.FileExtension,
                                    MasterRecordId = t.MasterRecordId,
                                    FilePath = pf.FilePath,
                                    Quiz=pf.Quiz
                                }).ToList();

            var UserDocTask = userDocTasks
     .Select(x => new TodolistDto
     {
         Id=x.Id,
         FilePath = SimpleStringCipher.Instance.Decrypt(x.FilePath),
         FileName = x.FileName,
         FileExtension = x.FileExtension,
         MasterRecordId = x.MasterRecordId,
         IsValidJson= IsValidJson(x.Quiz)
     })
     .ToList();



            var UserDetails = (from o3 in _lookup_userRepository.GetAll() 
                            join o6 in _organizationUnitRepository.GetAll() on o3.OrganizationUnitId equals o6.Id
                            join o7 in _ltDesignationRepository.GetAll() on o3.DesignationId equals o7.Id
                             where o3.Id== id
                            select new UserEditDto
                            {
                               FullName= o3.FullName,
                               OrganizationUnitName = o6.DisplayName,
                               DesignationName= o7.DesignationTitle,
                               Id = o3.Id,
                               ManagerId=o3.ManagerId,
                               EmailAddress=o3.EmailAddress,
                               UserDocTask = UserDocTask,

                            }).FirstOrDefault();


            if (UserDetails != null)
            {
                UserDetails.MyFiles = await GetFilesInSubfolder("SkillSetResult/"+ id);
            }

            return UserDetails;


        }
        public static bool IsValidJson(string strInput)
        {
            if (string.IsNullOrWhiteSpace(strInput) || strInput=="[]")
                return false;

            strInput = strInput.Trim();

            if ((strInput.StartsWith("{") && strInput.EndsWith("}")) ||
                (strInput.StartsWith("[") && strInput.EndsWith("]")))
            {
                try
                {
                    JToken.Parse(strInput);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            return false;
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


        public async Task<dynamic> GetDesignationTrainingList(int id)
        {
            var DesignationDetails = (from o7 in _ltDesignationRepository.GetAll() 
                               where o7.Id == id
                               select new LTDesignationDto
                               {
                                   DesignationTitle = o7.DesignationTitle,
                                   Id = o7.Id,
                                 
                               }).FirstOrDefault();




            return DesignationDetails;


        }

        public async Task<dynamic> GetDepartmentTrainingList(int id)
        {
            var DepartmentDetails = (from o3  in _organizationUnitRepository.GetAll() 
                               where o3.Id == id
                               select new DepartmentDto
                               {
                                   DisplayName = o3.DisplayName,
                                  
                                   Id = o3.Id,
                                   
                               }).FirstOrDefault();




            return DepartmentDetails;


        }


        public async Task<List<SkillSetDto>> GetTrainingMatrix(long?[] UserIds, int?[] SkillSetIds, long?[] DepartmentIds)
		{
            //var skillSets = from o0 in _skillsetCategoryRepository.GetAll()

            //				join  o in _skillSetRepository.GetAll() on o0.Id equals o.SkillsetCategoryId into j1
            //				from s1 in j1.DefaultIfEmpty()

            //                         join o2 in _skillSetRoleRepository.GetAll() on s1.Id equals o2.SkillSetId into j3
            //                         from s3 in j3.DefaultIfEmpty()

            //                         join o1 in _skillSetTrainingRepository.GetAll() on s1.Id equals o1.SkillSetId into j2
            //				from s2 in j2.DefaultIfEmpty()

            //				join o3 in _lookup_userRepository.GetAll() on s3.UserId equals o3.Id into j4
            //				from s4 in j4.DefaultIfEmpty()


            //				join o5 in _trainingRepository.GetAll() on s2.TrainingId equals o5.Id into j5
            //				from s5 in j5.DefaultIfEmpty()

            //				join o8 in _trainingRegisterRepository.GetAll() on s5.Id equals o8.TrainingId into j8
            //				from s8 in j8.DefaultIfEmpty()

            //				join o6 in _organizationUnitRepository.GetAll() on s3.OrganizationUnitId equals o6.Id into j6
            //				from s6 in j6.DefaultIfEmpty()

            //				join o7 in _ltDesignationRepository.GetAll() on s3.LTDesignationId equals o7.Id into j7
            //				from s7 in j7.DefaultIfEmpty()
            //					//let UserRole=  RoleManager.GetRoleByIdAsync(o3.Id)
            //				//where o3.Id == id
            //				select new
            //				{
            //					Category = o0.Title,
            //					SkillSetTitle= s1.Title,
            //					TrainingTitle=s5.Title,
            //					s2.IsRequired,
            //					Expiry=(s8 ==null  ? " ": s8.Expiry.Value.ToString("dd/MM/yyyy")),
            //                             Booking = (s8 == null ? " " : s8.BookingDate.Value.ToString("dd/MM/yyyy")),
            //                             s8.Notes,
            //					RegisterId = s8.Id,
            //					s4.FullName,
            //					DepartmentName = s6.DisplayName,
            //					s7.DesignationTitle,
            //                             s1.CompetencyMatrixId,
            //					//Id = o.Id,
            //					//UserId = o3.Id,

            //				};



            //return skillSets;

            var filteredSkillSets = _skillSetRepository.GetAll()
                          .Include(e => e.SkillSetRoles).ThenInclude(c=>c.UserFk).Include(c=>c.SkillSetRoles).ThenInclude(c=>c.OrganizationUnitFk).Include(c=>c.SkillSetRoles).ThenInclude(c => c.LTDesignationFk)
                       //   .Include(e => e.SkillSetTrainings)
                          .Include(c => c.SkillsetCategoryFk)
                          .Include(c=>c.SkillSetResults)
                          .WhereIf(SkillSetIds.Count() !=0 ,c => SkillSetIds.Contains(c.Id))
                          .WhereIf(UserIds.Count() != 0 , c => c.SkillSetRoles.Any(c=>UserIds.Contains(c.UserId)))
                          .WhereIf(DepartmentIds.Count() != 0, c => c.SkillSetRoles.Any(c => DepartmentIds.Contains(c.OrganizationUnitId)));


            var skillSets = from o in filteredSkillSets
                            join o1 in _skillsetCategoryRepository.GetAll() on o.SkillsetCategoryId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            //join sr in _skillSetRoleRepository.GetAll() on o.Id equals sr.SkillSetId into j2
                            //from s2 in j2.DefaultIfEmpty()

                            //join ssr in _skillSetResultRepository.GetAll() on new { P1 = (int)o.Id, P2 = s2.UserId } equals new { P1 = ssr.SkillSetId, P2 = ssr.UserId } into j3
                            //from s3 in j3.DefaultIfEmpty()

                                //join o3 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o3.Id into j3
                                //from s3 in j3.DefaultIfEmpty()
                                //join o4 in _lookup_userRepository.GetAll() on o.LastModifierUserId equals o4.Id into j4
                                //from s4 in j4.DefaultIfEmpty()
                            select new
                            {

                                SkillsetTitle= o.Title,
                                o.Target,
                                o.SkillSetResults,
                                o.TrainTo,
                                //o.SkillSetResults.ManagerAssessmentId,
                                //o.SelfAssessmentId,
                                //o.SelfValidateDate,
                                //o.ManagerValidateDate,
                                Id = o.Id,
                                o.CompetencyMatrixId,
                                CategoryName = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                TrainingCount = o.SkillSetTrainings.Count,
                                SkillSetTrainings= o.SkillSetTrainings,
                                SkillSetRoles = o.SkillSetRoles,
                                o.CreationTime,
                                o.CreatorUserId,
                                o.LastModificationTime,
                                o.LastModifierUserId,
                             //   CreatorName = s3 == null || s3.FullName == null ? "" : s3.FullName.ToString(),
                             //   ModifierName = s4 == null || s4.FullName == null ? "" : s4.FullName.ToString(),


                            };

            var totalCount = await filteredSkillSets.CountAsync();

            var dbList = await skillSets.ToListAsync();
            var results = new List<SkillSetDto>();

            foreach (var o in dbList)
            {

                var SkillSet = new SkillSetDto
                {

                    Title = o.SkillsetTitle,
                    Target = o.Target,
                    TrainTo = o.TrainTo,
                    Id = o.Id,
                    SkillSetResults = ObjectMapper.Map<List<SkillSetResultDto>>(o.SkillSetResults),
                     TrainingCount = o.TrainingCount,
                    CategoryName = o.CategoryName,
                    //   CompetencyMatrixId = o.ManagerAssessmentId ==null ? o.SelfAssessmentId : o.ManagerAssessmentId,
                    CreationTime = o.CreationTime,
                    CreatorUserId = o.CreatorUserId,
                    LastModificationTime = o.LastModificationTime,
                    LastModifierUserId = o.LastModifierUserId,
                    //    CreatorName = o.CreatorName,
                    //    ModifierName = o.ModifierName,
                    SkillSetRoleList = ObjectMapper.Map<List<SkillSetRoleDto>>(o.SkillSetRoles),
                    DesignationCount = o.SkillSetRoles.GroupBy(c => c.LTDesignationId).Count(),
                    DepartmentCount = o.SkillSetRoles.GroupBy(c => c.OrganizationUnitId).Count(),

                };

                results.Add(SkillSet);
            }

            return results;
           

        }



		public async Task<GetTrainingForViewDto> GetTrainingForView(int id)
        {
            var training = await _trainingRepository.GetAsync(id);

            var output = new GetTrainingForViewDto { Training = ObjectMapper.Map<TrainingDto>(training) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Trainings_Edit)]
        public async Task<GetTrainingForEditOutput> GetTrainingForEdit(EntityDto input)
        {
            var training = await _trainingRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTrainingForEditOutput { Training = ObjectMapper.Map<CreateOrEditTrainingDto>(training) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditTrainingDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Trainings_Create)]
        protected virtual async Task Create(CreateOrEditTrainingDto input)
        {
            var training = ObjectMapper.Map<Training>(input);

            if (input.CompaniesIds != null)
            {
                training.Companies = string.Join(",", input.CompaniesIds);

            }
            if (AbpSession.TenantId != null)
            {
                training.TenantId = (int?)AbpSession.TenantId;
            }

            await _trainingRepository.InsertAsync(training);

        }


        private IQueryable<User> GetUsersFilteredQuery(IGetUsersInput input)
        {
            var query = UserManager.Users
                .Include(e => e.LTDesignationFk)
                .Include(e => e.OrganizationUnitFK)
              //  .WhereIf(input.Role.HasValue, u => u.Roles.Any(r => r.RoleId == input.Role.Value))
              //  .WhereIf(input.OnlyLockedUsers, u => u.LockoutEndDateUtc.HasValue && u.LockoutEndDateUtc.Value > DateTime.UtcNow)
                .WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                    u =>
                        u.FullName.Contains(input.Filter) ||
                        u.LTDesignationFk.DesignationTitle.Contains(input.Filter) ||
                        u.OrganizationUnitFK.DisplayName.Contains(input.Filter)
                )
                .WhereIf(input.CompanyFilter !=null,u =>input.CompanyFilter.Any(f=>f.Value ==u.ParentOrganizationUnitId.Value));

         
                //query = from user in query
                //        let TrainingCount = (from sr in _skillSetRoleRepository.GetAll()
                //                             where sr.UserId == user.Id
                //                             select sr.UserId).Count()
                //        select new
                //        {
                //            user,
                //            TrainingCount
                //        };


            return query;
        }

        private async Task FillRoleNames(IReadOnlyCollection<UserListDto> userListDtos)
        {
            /* This method is optimized to fill role names to given list. */
            var userIds = userListDtos.Select(u => u.Id);

            var userRoles = await _userRoleRepository.GetAll()
                .Where(userRole => userIds.Contains(userRole.UserId))
                .Select(userRole => userRole).ToListAsync();

            var distinctRoleIds = userRoles.Select(userRole => userRole.RoleId).Distinct();

            foreach (var user in userListDtos)
            {
                var rolesOfUser = userRoles.Where(userRole => userRole.UserId == user.Id).ToList();
                user.Roles = ObjectMapper.Map<List<UserListRoleDto>>(rolesOfUser);
            }

            var roleNames = new Dictionary<int, string>();
            foreach (var roleId in distinctRoleIds)
            {
                var role = await RoleManager.FindByIdAsync(roleId.ToString());
                if (role != null)
                {
                    roleNames[roleId] = role.DisplayName;
                }
            }

            foreach (var userListDto in userListDtos)
            {
                foreach (var userListRoleDto in userListDto.Roles)
                {
                    if (roleNames.ContainsKey(userListRoleDto.RoleId))
                    {
                        userListRoleDto.RoleName = roleNames[userListRoleDto.RoleId];
                    }
                }

                userListDto.Roles = userListDto.Roles.Where(r => r.RoleName != null).OrderBy(r => r.RoleName).ToList();
            }
        }


        [AbpAuthorize(AppPermissions.Pages_Trainings_Edit)]
        protected virtual async Task Update(CreateOrEditTrainingDto input)
        {
            var training = await _trainingRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.CompaniesIds != null)
            {
                input.Companies = string.Join(",", input.CompaniesIds);

            }
            ObjectMapper.Map(input, training);

        }

        [AbpAuthorize(AppPermissions.Pages_Trainings_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _trainingRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTrainingsToExcel(GetAllTrainingsForExcelInput input)
        {

            var filteredTrainings = _trainingRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredTrainings
                         select new GetTrainingForViewDto()
                         {
                             Training = new TrainingDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var trainingListDtos = await query.ToListAsync();

            return _trainingsExcelExporter.ExportToFile(trainingListDtos);
        }

        public async Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _organizationUnitRepository.GetAll()
                .Select(organizationUnit => new FormBuilderOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        public async Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllCompaniesForTableDropdown()
        {
           return await _organizationUnitRepository.GetAll().Where(c => c.ParentId == null)
                .Select(organizationUnit => new DocumentManagementOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();  
        }

        public async Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllSkillSetForTableDropdown()
        {
            return await _skillSetRepository.GetAll()
                .Select(organizationUnit => new FormBuilderOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.Title == null ? "" : organizationUnit.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllTrainingForTableDropdown()
        {
            return await _trainingRepository.GetAll()
                .Select(organizationUnit => new FormBuilderOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.Title == null ? "" : organizationUnit.Title.ToString()
                }).ToListAsync();
        }

        public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
            var selectListGroups = data
                  .Select(i => i.Department)
                  .Distinct()
                  .ToDictionary(i => i,
                      i => new SelectListGroup
                      {
                          Name = i
                      });
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Group = selectListGroups[user.Department],
                           Disabled = !user.ActivateLogin
                       });


        }

        //    public static IEnumerable<TSource> DistinctBy<TSource, TKey>
        //(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        //    {
        //        HashSet<TKey> seenKeys = new HashSet<TKey>();
        //        foreach (TSource element in source)
        //        {
        //            if (seenKeys.Add(keySelector(element)))
        //            {
        //                yield return element;
        //            }
        //        }
        //    }

    }

}