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
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.Analytics.Dtos;
using GRC.Authorization.Users;
using System.Text.RegularExpressions;
using GRC.MRM;
using GRC.Authorization.Roles;
using PayPalCheckoutSdk.Orders;
using System.Runtime.Intrinsics.X86;
using Abp.Domain.Uow;
using GRC.ObjectiveManagement;
using GRC.LookUps;
using GRC.Inspection;
using Abp.Organizations;
using Microsoft.AspNetCore.Http;
using GRC.DocumentControl.Dtos;
using Newtonsoft.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.ComponentModel.Design;
using Abp.Collections.Extensions;
using GRC.Organizations.Dto;
using GRC.LookUps.Dtos;
using GRC.Authorization.Users.Dto;

namespace GRC.TrainingManagement
{
    [AbpAuthorize(AppPermissions.Pages_SkillSets)]
    public class SkillSetsAppService : GRCAppServiceBase, ISkillSetsAppService
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<SkillSet> _skillSetRepository;
        private readonly ISkillSetsExcelExporter _skillSetsExcelExporter;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<SkillSetRole> _skillSetRoleRepository;
        private readonly IRepository<SkillSetTraining> _skillSetTrainingRepository;
        private readonly IRepository<SkillsetCategory> _skillsetCategoryRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<SkillSetResult> _skillSetResultRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<LTDesignation> _ltdesignationRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRepository<Training> _trainingRepository;

        public SkillSetsAppService(IRepository<Training> trainingRepository,IRepository<Todolist> todolistRepository ,IUnitOfWorkManager unitOfWorkManager,IRepository<SkillSetResult> skillSetResultRepository,IRepository<User, long> lookup_userRepository,IRepository<SkillsetCategory> skillsetCategoryRepository,IRepository<SkillSetTraining> skillSetTrainingRepository,IRepository<SkillSetRole> skillSetRoleRepository,IStoreProcedureRepository storeProcedureRepository, IRepository<SkillSet> skillSetRepository, ISkillSetsExcelExporter skillSetsExcelExporter, IRepository<LTDesignation> ltdesignationRepository, IRepository<User, long> userRepository, IHttpContextAccessor httpContextAccessor, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository)
        {
            _trainingRepository = trainingRepository;
            _todolistRepository = todolistRepository;
            _skillSetRepository = skillSetRepository;
            _skillSetsExcelExporter = skillSetsExcelExporter;
            _storeProcedureRepository = storeProcedureRepository;
            _skillSetRoleRepository = skillSetRoleRepository;
            _skillSetTrainingRepository = skillSetTrainingRepository;
            _skillsetCategoryRepository = skillsetCategoryRepository;
            _lookup_userRepository = lookup_userRepository;
            _skillSetResultRepository = skillSetResultRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _ltdesignationRepository = ltdesignationRepository;
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;

        }

        public async Task<PagedResultDto<GetSkillSetForViewDto>> GetAll(GetAllSkillSetsInput input)
        {
           
           
            
            var filteredSkillSets = _skillSetRepository.GetAll()


                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => false || e.Title.Contains(input.TitleFilter) || e.SkillsetCategoryFk.Title.Contains(input.TitleFilter))
.WhereIf(
    input.CompanyFilter != null && input.CompanyFilter.Any(),
    e => input.CompanyFilter.Any(cf =>
        EF.Functions.Like(
            "," + (e.SkillSetOrganizationUnitIds ?? "") + ",",
            "%," + cf.ToString() + ",%"
        )
    )
);

            var pagedAndFilteredSkillSets = filteredSkillSets
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            // First get just the paged skill set IDs (fast database query)
            var skillSetIds = await pagedAndFilteredSkillSets
                .Select(o => o.Id)
                .ToListAsync();

            // Get all skill set base data in one query
            var skillSetsData = await (from o in _skillSetRepository.GetAll()
                                       where skillSetIds.Contains(o.Id)
                                       join o1 in _skillsetCategoryRepository.GetAll() on o.SkillsetCategoryId equals o1.Id into j1
                                       from s1 in j1.DefaultIfEmpty()
                                       join o3 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o3.Id into j3
                                       from s3 in j3.DefaultIfEmpty()
                                       select new
                                       {
                                           o.Id,
                                           o.Title,
                                           o.Target,
                                           o.TrainTo,
                                           o.CompetencyMatrixId,
                                           o.CreationTime,
                                           o.CreatorUserId,
                                           o.LastModificationTime,
                                           o.LastModifierUserId,
                                           o.SkillSetTrainings,
                                           o.SkillSetRoles,
                                           CategoryName = s1 == null ? "" : s1.Title,
                                           CreatorName = s3 == null ? "" : s3.FullName
                                       }).ToListAsync();

            // Get all related data in optimized queries
            var trainingData = await (from st in _skillSetTrainingRepository.GetAll()
                                      where skillSetIds.Contains((int)st.SkillSetId)
                                      join t in _trainingRepository.GetAll() on st.TrainingId equals t.Id
                                      select new { st.SkillSetId, t.Title })
                                     .ToListAsync();

            var departmentData = await (from sr in _skillSetRoleRepository.GetAll()
                                        where skillSetIds.Contains(sr.SkillSetId)
                                        join ou in _lookup_organizationUnitRepository.GetAll() on sr.OrganizationUnitId equals ou.Id
                                        select new { sr.SkillSetId, ou.DisplayName })
                                       .ToListAsync();

            var designationData = await (from sr in _skillSetRoleRepository.GetAll()
                                         where skillSetIds.Contains(sr.SkillSetId)
                                         join ld in _ltdesignationRepository.GetAll() on sr.LTDesignationId equals ld.Id
                                         select new { sr.SkillSetId, ld.DesignationTitle })
                                        .ToListAsync();

            var userData = await (from sr in _skillSetRoleRepository.GetAll()
                                  where skillSetIds.Contains(sr.SkillSetId)
                                  join u in _lookup_userRepository.GetAll() on sr.UserId equals u.Id
                                  select new { sr.SkillSetId, u.FullName })
                                  .ToListAsync();

            // Process in memory
            var results = new List<GetSkillSetForViewDto>();

            foreach (var o in skillSetsData)
            {
                var trainings = trainingData.Where(x => x.SkillSetId == o.Id).ToList();
                var departments = departmentData.Where(x => x.SkillSetId == o.Id).ToList();
                var designations = designationData.Where(x => x.SkillSetId == o.Id).ToList();
                var users = userData.Where(x => x.SkillSetId == o.Id).ToList();

                var res = new GetSkillSetForViewDto()
                {
                    SkillSet = new SkillSetDto
                    {
                        Title = o.Title,
                        Target = o.Target,
                        TrainTo = o.TrainTo,
                        Id = o.Id,
                        TrainingCount = o.SkillSetTrainings.Count,
                        CompetencyMatrixId = o.CompetencyMatrixId,
                        CreationTime = o.CreationTime,
                        CreatorUserId = o.CreatorUserId,
                        LastModificationTime = o.LastModificationTime,
                        LastModifierUserId = o.LastModifierUserId,
                        CreatorName = o.CreatorName,
                        CategoryName = o.CategoryName,
                        DesignationCount = o.SkillSetRoles.Select(r => r.LTDesignationId).Distinct().Count(),
                        DepartmentCount = o.SkillSetRoles.Select(r => r.OrganizationUnitId).Distinct().Count(),
                        PersonnelCount = o.SkillSetRoles.Select(r => r.UserId).Distinct().Count(),
                        Trainings = string.Join(", ", trainings.Select(t => t.Title).Distinct()),
                        OrganizationUnits = string.Join(", ", departments.Select(d => d.DisplayName).Distinct()),
                        Designations = string.Join(", ", designations.Select(d => d.DesignationTitle).Distinct()),
                        Users = string.Join(", ", users.Select(u => u.FullName).Distinct())
                    },
                    CategoryName = o.CategoryName
                };

                results.Add(res);
            }
            var totalCount = await filteredSkillSets.CountAsync();

          
            return new PagedResultDto<GetSkillSetForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<PagedResultDto<GetSkillSetForViewDto>> GetAllUserSkillSets(GetAllSkillSetsInput input)
        {

            var filteredSkillSets = _skillSetRepository.GetAll()
                           // .Include(e => e.SkillSetRoles)
                       //     .Include(e => e.SkillSetTrainings)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinTargetFilter != null, e => e.Target >= input.MinTargetFilter)
                        .WhereIf(input.MaxTargetFilter != null, e => e.Target <= input.MaxTargetFilter)
                        .WhereIf(input.MinTrainToFilter != null, e => e.TrainTo >= input.MinTrainToFilter)
                        .WhereIf(input.MaxTrainToFilter != null, e => e.TrainTo <= input.MaxTrainToFilter)
                        .Where(e => e.SkillSetRoles.Any(c => c.UserId == input.UserId));

            var pagedAndFilteredSkillSets = filteredSkillSets
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillSets = from o in pagedAndFilteredSkillSets
                            join o1 in _skillsetCategoryRepository.GetAll() on o.SkillsetCategoryId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            join sr in _skillSetRoleRepository.GetAll() on o.Id equals sr.SkillSetId into j2
                            from s2 in j2.DefaultIfEmpty()

                                // Subquery to get the latest skill set result for each user and skill set
                            let latestSkillSetResult = _skillSetResultRepository.GetAll()
                                .Where(ssr => ssr.SkillSetId == o.Id && ssr.UserId == s2.UserId)
                                .OrderByDescending(ssr => ssr.Id)
                                .FirstOrDefault()

                            let PreviousSkillSetResult = ObjectMapper.Map<List<SkillSetResultDto>>(_skillSetResultRepository.GetAll()
                            .Where(ssr => ssr.SkillSetId == o.Id && ssr.UserId == s2.UserId && ssr.Id!=latestSkillSetResult.Id)
                            .OrderByDescending(ssr => ssr.Id)
                            .ToList())

                            where s2.UserId == input.UserId
                          //  orderby latestSkillSetResult.Id descending
                            let UserSkillSetCount = _skillSetResultRepository.GetAll()
                                      .Count(st => st.UserId == input.UserId && st.SkillSetId == o.Id)

                            select new
                            {
                                o.Title,
                                s2.Target,
                                o.TrainTo,
                                ResultId = latestSkillSetResult != null ? latestSkillSetResult.Id : 0,
                                latestSkillSetResult.ManagerAssessmentId,
                                latestSkillSetResult.SelfAssessmentId,
                                latestSkillSetResult.SelfValidateDate,
                                latestSkillSetResult.ManagerValidateDate,
                                PreviousSkillSetResult= PreviousSkillSetResult,
                                Id = o.Id,
                                UserId = input.UserId,
                                o.CompetencyMatrixId,
                                CategoryName = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                UserSkillSetCount = UserSkillSetCount,
                                o.CreationTime,
                                o.CreatorUserId,
                                o.LastModificationTime,
                                o.LastModifierUserId,
                            };

            var totalCount = await filteredSkillSets.CountAsync();

            var dbList = await skillSets.ToListAsync();
            var results = new List<GetSkillSetForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSkillSetForViewDto()
                {
                    SkillSet = new SkillSetDto
                    {
                        ResultId = o.ResultId,
                        Title = o.Title,
                        Target = o.Target,
                        TrainTo = o.TrainTo,
                        Id = o.Id,
                        UserSkillSetCount = o.UserSkillSetCount,
                        ManagerAssessmentId = o.ManagerAssessmentId,
                        SelfValidateDate = o.SelfValidateDate,
                        SelfAssessmentId = o.SelfAssessmentId,
                        ManagerValidateDate = o.ManagerValidateDate,
                        CompetencyMatrixId = o.CompetencyMatrixId,
                        CreationTime = o.CreationTime,
                        CreatorUserId = o.CreatorUserId,
                        LastModificationTime = o.LastModificationTime,
                        LastModifierUserId = o.LastModifierUserId,
                        UserId=input.UserId,
                        SkillSetResults=o.PreviousSkillSetResult,
                    },
                    CategoryName = o.CategoryName,

                };

                results.Add(res);
            }

            return new PagedResultDto<GetSkillSetForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSkillSetForViewDto> GetSkillSetForView(int id)
        {
            var skillSet = await _skillSetRepository.GetAsync(id);

            var output = new GetSkillSetForViewDto { SkillSet = ObjectMapper.Map<SkillSetDto>(skillSet) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_SkillSets_Edit)]
        public async Task<GetSkillSetForEditOutput> GetSkillSetForEdit(EntityDto input)
        {
            var skillSet = await _skillSetRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSkillSetForEditOutput { SkillSet = ObjectMapper.Map<CreateOrEditSkillSetDto>(skillSet) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSkillSetDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SkillSets_Create)]
        protected virtual async Task Create(CreateOrEditSkillSetDto input)
        {



            var skillSet = ObjectMapper.Map<SkillSet>(input);

            
            if (input.Companies != null)
            {
                skillSet.SkillSetOrganizationUnitIds = string.Join(",", input.Companies);

            }
            if (AbpSession.TenantId != null)
            {
                skillSet.TenantId = (int?)AbpSession.TenantId;
            }

           var Id= await _skillSetRepository.InsertAndGetIdAsync(skillSet);

            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
                foreach (var itm in input.User)
                {
                    var user = await UserManager.GetUserByIdAsync((long)itm);
                    SkillSetRole Skillsetrole = new SkillSetRole();
                    Skillsetrole.SkillSetId = Id;
                    Skillsetrole.UserId = itm;
                    Skillsetrole.LTDesignationId = user.DesignationId;
                    Skillsetrole.OrganizationUnitId = user.OrganizationUnitId;
                    Skillsetrole.Target = skillSet.Target;
                    if (AbpSession.TenantId != null)
                    {
                        Skillsetrole.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _skillSetRoleRepository.InsertOrUpdateAsync(Skillsetrole);
                    await _unitOfWorkManager.Current.SaveChangesAsync();

                    unitOfWork.Complete();
                }

                foreach (var itm1 in input.SkillsetTraining)
                {
                    itm1.SkillSetId = Id;
                    var Training = ObjectMapper.Map<SkillSetTraining>(itm1);
                    if (AbpSession.TenantId != null)
                    {
                        Training.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _skillSetTrainingRepository.InsertOrUpdateAsync(Training);
                    await _unitOfWorkManager.Current.SaveChangesAsync();

                    unitOfWork.Complete();
                }


            }

           


        
    }

        [AbpAuthorize(AppPermissions.Pages_SkillSets_Edit)]
        protected virtual async Task Update(CreateOrEditSkillSetDto input)
        {
            var skillSet = await _skillSetRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.Companies != null)
            {
                input.SkillSetOrganizationUnitIds = string.Join(",", input.Companies);

            }
            ObjectMapper.Map(input, skillSet);

            

            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
             //   await _skillSetRoleRepository.DeleteAsync(c => c.SkillSetId == input.Id);
                await _unitOfWorkManager.Current.SaveChangesAsync();

                unitOfWork.Complete();

                foreach (var itm in input.User)
                {
                    var userData = await _skillSetRoleRepository.FirstOrDefaultAsync(x => x.UserId == itm && x.SkillSetId == input.Id);
                    if (userData == null)
                    {
                        var user = await UserManager.GetUserByIdAsync((long)itm);
                        SkillSetRole Skillsetrole = new SkillSetRole();
                        Skillsetrole.SkillSetId = input.Id.Value;
                        Skillsetrole.UserId = itm;
                        Skillsetrole.LTDesignationId = user.DesignationId;
                        Skillsetrole.OrganizationUnitId = user.OrganizationUnitId;
                        Skillsetrole.Target = skillSet.Target;

                        if (AbpSession.TenantId != null)
                        {
                            Skillsetrole.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _skillSetRoleRepository.InsertOrUpdateAsync(Skillsetrole);
                        await _unitOfWorkManager.Current.SaveChangesAsync();

                        unitOfWork.Complete();
                    }

                }

               

                foreach (var itm1 in input.SkillsetTraining)
                {
                    itm1.SkillSetId = input.Id.Value;
                    var Training = ObjectMapper.Map<SkillSetTraining>(itm1);
                    if (AbpSession.TenantId != null)
                    {
                        Training.TenantId = (int?)AbpSession.TenantId;
                    }
                    //  Training.UserId = itm;
                    await _skillSetTrainingRepository.InsertOrUpdateAsync(Training);
                    await _unitOfWorkManager.Current.SaveChangesAsync();

                    unitOfWork.Complete();
                }


            }





        }

        public  async Task UpdateSkillSet(CreateOrEditSkillSetDto input)
        {

            using (var unitOfWork = _unitOfWorkManager.Begin())
            {
                foreach (var itm in input.User)
                {
                    var user = await UserManager.GetUserByIdAsync((long)itm);
                    SkillSetRole Skillsetrole = new SkillSetRole();
                    Skillsetrole.SkillSetId = (int)input.Id;
                    Skillsetrole.UserId = itm;
                    Skillsetrole.LTDesignationId = user.DesignationId;
                    Skillsetrole.OrganizationUnitId = user.OrganizationUnitId;
                    Skillsetrole.Target = input.Target;
                    if (AbpSession.TenantId != null)
                    {
                        Skillsetrole.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _skillSetRoleRepository.InsertOrUpdateAsync(Skillsetrole);
                    await _unitOfWorkManager.Current.SaveChangesAsync();

                    unitOfWork.Complete();
                }

             }

        }


        [AbpAuthorize(AppPermissions.Pages_SkillSets_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _skillSetRepository.DeleteAsync(input.Id);
        }
       
        public async Task<IEnumerable<SelectListItem>> UserListWithDesignation()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDesignation", parameters);
            var selectListGroups = data
                  .Select(i => i.Designation)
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
                           Group = selectListGroups[user.Designation],
                           Disabled = !user.ActivateLogin
                       });


        }

        public async Task<IEnumerable<SelectListItem>> UserListWithRole()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllRole", parameters);
            var selectListGroups = data
                         .Select(user => new SelectListItem
                       {
                           Value = user.Role.ToString(),
                           Text = user == null || user.Role == null ? "" : user.Role.ToString(),
                       });

            return selectListGroups;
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
        public async Task<List<long?>> GetAllUserForTableDropdown(int skillId)
        {
                return await (from ssr in _skillSetRoleRepository.GetAll()
                    where ssr.SkillSetId== skillId
               select ssr.UserId).ToListAsync();
       
        }

        public async Task<List<string>> GetAllRoleForTableDropdown(int skillId)
        {
            return await (_skillSetRoleRepository.GetAll().Where(c=>c.SkillSetId== skillId)
                          .Select(c => c.OrganizationUnitFk.DisplayName).Distinct()).ToListAsync();
                         

        }


        public async Task<FileDto> GetSkillSetsToExcel(GetAllSkillSetsForExcelInput input)
        {

            var filteredSkillSets = _skillSetRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinTargetFilter != null, e => e.Target >= input.MinTargetFilter)
                        .WhereIf(input.MaxTargetFilter != null, e => e.Target <= input.MaxTargetFilter)
                        .WhereIf(input.MinTrainToFilter != null, e => e.TrainTo >= input.MinTrainToFilter)
                        .WhereIf(input.MaxTrainToFilter != null, e => e.TrainTo <= input.MaxTrainToFilter);

            var query = (from o in filteredSkillSets
                         select new GetSkillSetForViewDto()
                         {
                             SkillSet = new SkillSetDto
                             {
                                 Title = o.Title,
                                 Target = o.Target,
                                 TrainTo = o.TrainTo,
                                 Id = o.Id
                             }
                         });

            var skillSetListDtos = await query.ToListAsync();

            return _skillSetsExcelExporter.ExportToFile(skillSetListDtos);
        }

        public async Task<List<AnalyticsTwelveHSESiteLookupTableDto>> GetAllCategoryForTableDropdown()
        {
            return await _skillsetCategoryRepository.GetAll()
                .Select(hseSite => new AnalyticsTwelveHSESiteLookupTableDto
                {
                    Id = hseSite.Id,
                    DisplayName = hseSite == null || hseSite.Title == null ? "" : hseSite.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<AnalyticsTwelveHSESiteLookupTableDto>> GetAllSkillSetForTableDropdown()
        {
            return await _skillSetRepository.GetAll()
                .Select(hseSite => new AnalyticsTwelveHSESiteLookupTableDto
                {
                    SId = hseSite.Title,
                    DisplayName = hseSite == null || hseSite.Title == null ? "" : hseSite.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<string>> GetAllSkillSetDropdown(string search)
        {
            return await _skillSetRepository.GetAll().Where(c=>c.Title.Contains(search)).Select(c=>c.Title).ToListAsync();
        }
        //public async Task<IEnumerable<SelectListItem>> UserListWithDesignationByCompany(long? id)
        //{
        //    var query = from o1 in _userRepository.GetAll()
        //                join o2 in _ltdesignationRepository.GetAll() on o1.DesignationId equals o2.Id 
        //                where o1.OrganizationUnitId == id
        //                group o1 by new { o1.Id, o1.Name, o1.UserName, o2.DesignationTitle, o1.ProfilePictureId, o1.ActivateLogin } into g
        //                select new SelectListItem
        //                {
        //                    Value = g.Key.Id.ToString(),
        //                    Text = g.Key.DesignationTitle
        //                };
        //    var result = query.ToListAsync();
        //    return (IEnumerable<SelectListItem>)result;
        //}
        public async Task<IEnumerable<SelectListItem>> UserListWithDesignationByCompany(string companyId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@ParentOrganizationUnitIds",  companyId),
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDesignationCompany", parameters);
            if (data == null || !data.Any())
            {
                return Enumerable.Empty<SelectListItem>();  // Return an empty list if no data is found
            }
            var selectListGroups = data
                  .Select(i => i.Designation)
                  .Distinct()
                  .ToDictionary(i => i,
                      i => new SelectListGroup
                      {
                          Name = i
                      });
            return data.Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Group = selectListGroups[user.Designation],
                           Disabled = !user.ActivateLogin
                       });


        }

        public async Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllCompaniesForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll().Where(c => c.ParentId == null)
                 .Select(organizationUnit => new DocumentManagementOrganizationUnitLookupTableDto
                 {
                     Id = organizationUnit.Id,
                     DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                 }).ToListAsync();
        }
        public async Task<IEnumerable<SelectListItem>> UserListWithDepartmentCompany(string companyId)
        {




            var parameters = new SqlParameter[] {
                new  SqlParameter("@ParentOrganizationUnitIds", companyId),
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentCompany", parameters);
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
        public async Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
           
                return await _lookup_organizationUnitRepository.GetAll().Where(c => c.ParentId == null)
                .Select(organizationUnit => new DocumentManagementOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();              
            }       

    }
}