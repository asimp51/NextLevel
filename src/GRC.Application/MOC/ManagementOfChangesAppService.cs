using GRC.Authorization.Users;
using GRC.MOC;
using Abp.Organizations;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MOC.Exporting;
using GRC.MOC.Dtos;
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
using GRC.OrganizationContext.Dtos;
using GRC.WorkManagement.Dtos;
using GRC.StoreProcedure;
using GRC.WorkManagement;
using Microsoft.Data.SqlClient;
using GRC.DocumentControl.Dtos;
using GRC.MRM;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using GRC.CAR.Dtos;
using GRC.BCM;
using GRC.FileStorage;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using Abp.EntityHistory;
using Abp.Events.Bus.Entities;

namespace GRC.MOC
{
    [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
    public class ManagementOfChangesAppService : GRCAppServiceBase, IManagementOfChangesAppService
    {
        private readonly IRepository<ManagementOfChange> _managementOfChangeRepository;
        private readonly IManagementOfChangesExcelExporter _managementOfChangesExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<TypeOfChange, int> _lookup_typeOfChangeRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<RiskCategory> _riskCategoryRepository;
        private readonly IRepository<MOCCategory> _mocCategoryRepository;
        private readonly IRepository<MOCSubCategory> _mocSubCategoryRepository;
        private readonly IRepository<GRC.BCM.BIProcess> _biProcessRepository;
        private readonly IRepository<RiskIdentification> _riskIdentificationRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRepository<GRC.DocumentControl.DocumentManagement, int> _lookup_documentManagementRepository;
        private readonly IRepository<Vendor> _vendorRepository;
        private readonly IRepository<BCSoftware> _softwareRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly IRepository<EntityChange, long> _entityChangeRepository;
        private readonly IRepository<EntityChangeSet, long> _entityChangeSetRepository;
        private readonly IRepository<EntityPropertyChange, long> _entityPropertyChangeRepository;

        public ManagementOfChangesAppService(IRepository<GRC.DocumentControl.DocumentManagement, int> lookup_documentManagementRepository,IRepository<Todolist> todolistRepository,IRepository<ProjectFile> projectFileRepository,IRepository<ProjectFileWorkflow> projectFileWorkflowRepository, IStoreProcedureRepository storeProcedureRepository, IRepository<RiskIdentification> riskIdentificationRepository,IRepository<RiskCategory> riskCategoryRepository,IRepository<MOCCategory> mocCategoryRepository,IRepository<MOCSubCategory> mocSubCategoryRepository,IRepository<GRC.BCM.BIProcess> biProcessRepository,IRepository<ManagementOfChange> managementOfChangeRepository, IManagementOfChangesExcelExporter managementOfChangesExcelExporter, IRepository<User, long> lookup_userRepository, IRepository<TypeOfChange, int> lookup_typeOfChangeRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IHttpContextAccessor httpContextAccessor, IRepository<Vendor> vendorRepository, IRepository<BCSoftware> softwareRepository, IBlobMethods blobMethods, IRepository<EntityChange, long> entityChangeRepository, IRepository<EntityChangeSet, long> entityChangeSetRepository, IRepository<EntityPropertyChange, long> entityPropertyChangeRepository)
        {
            _lookup_documentManagementRepository = lookup_documentManagementRepository;
            _managementOfChangeRepository = managementOfChangeRepository;
            _managementOfChangesExcelExporter = managementOfChangesExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _lookup_typeOfChangeRepository = lookup_typeOfChangeRepository;
            _riskCategoryRepository = riskCategoryRepository;
            _mocCategoryRepository = mocCategoryRepository;
            _mocSubCategoryRepository = mocSubCategoryRepository;
            _biProcessRepository = biProcessRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _riskIdentificationRepository = riskIdentificationRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _projectFileRepository = projectFileRepository;
            _todolistRepository = todolistRepository;
            _httpContextAccessor = httpContextAccessor;
            _vendorRepository = vendorRepository;
            _softwareRepository = softwareRepository;
            _blobMethods = blobMethods;
            _entityChangeRepository = entityChangeRepository;
            _entityChangeSetRepository = entityChangeSetRepository;
            _entityPropertyChangeRepository = entityPropertyChangeRepository;

        }

        public async Task<PagedResultDto<GetManagementOfChangeForViewDto>> GetAll(GetAllManagementOfChangesInput input)
        {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {

                var filteredManagementOfChanges = _managementOfChangeRepository.GetAll()
                       .Include(e => e.AssignedToFk)
                       .Include(e => e.ImplementedByFk)
                       .Include(e => e.TypeOfChangeFk)
                       .Include(e => e.OrganizationUnitFk)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.Signature.Contains(input.Filter) || e.ImplementeeSignature.Contains(input.Filter) || e.AutoCode.Contains(input.Filter) || e.MitigationAction.Contains(input.Filter) || e.CustomerEmails.Contains(input.Filter))
                       .WhereIf(input.MinChangeSourceFilter != null, e => e.ChangeSource >= input.MinChangeSourceFilter)
                       .WhereIf(input.MaxChangeSourceFilter != null, e => e.ChangeSource <= input.MaxChangeSourceFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                       .WhereIf(input.MinIsRiskFilter != null, e => e.IsRisk >= input.MinIsRiskFilter)
                       .WhereIf(input.MaxIsRiskFilter != null, e => e.IsRisk <= input.MaxIsRiskFilter)
                       .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                       .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter), e => e.ModuleName == input.ModuleNameFilter)
                       .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                       .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                       .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                       .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.SignatureFilter), e => e.Signature == input.SignatureFilter)
                       .WhereIf(input.MinImplementationDateFilter != null, e => e.ImplementationDate >= input.MinImplementationDateFilter)
                       .WhereIf(input.MaxImplementationDateFilter != null, e => e.ImplementationDate <= input.MaxImplementationDateFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.ImplementeeSignatureFilter), e => e.ImplementeeSignature == input.ImplementeeSignatureFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.MOCCodeFilter), e => e.MOCCode == input.MOCCodeFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.MitigationActionFilter), e => e.MitigationAction == input.MitigationActionFilter)
                       .WhereIf(input.IsCustomerFilter.HasValue && input.IsCustomerFilter > -1, e => (input.IsCustomerFilter == 1 && e.IsCustomer) || (input.IsCustomerFilter == 0 && !e.IsCustomer))
                       .WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailsFilter), e => e.CustomerEmails == input.CustomerEmailsFilter)
                       .WhereIf(input.IsDocumentModifiedFilter.HasValue && input.IsDocumentModifiedFilter > -1, e => (input.IsDocumentModifiedFilter == 1 && e.IsDocumentModified) || (input.IsDocumentModifiedFilter == 0 && !e.IsDocumentModified))
                       .WhereIf(input.IsPersonnelTrainedFilter.HasValue && input.IsPersonnelTrainedFilter > -1, e => (input.IsPersonnelTrainedFilter == 1 && e.IsPersonnelTrained) || (input.IsPersonnelTrainedFilter == 0 && !e.IsPersonnelTrained))
                       .WhereIf(input.IsCustomerNotifiedFilter.HasValue && input.IsCustomerNotifiedFilter > -1, e => (input.IsCustomerNotifiedFilter == 1 && e.IsCustomerNotified) || (input.IsCustomerNotifiedFilter == 0 && !e.IsCustomerNotified))
                       .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ImplementedByFk != null && e.ImplementedByFk.Name == input.UserName2Filter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.TypeOfChangeTitleFilter), e => e.TypeOfChangeFk != null && e.TypeOfChangeFk.Title == input.TypeOfChangeTitleFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

                var pagedAndFilteredManagementOfChanges = filteredManagementOfChanges
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var managementOfChanges = from o in pagedAndFilteredManagementOfChanges
                                          join o1 in _lookup_userRepository.GetAll() on o.AssignedToId equals o1.Id into j1
                                          from s1 in j1.DefaultIfEmpty()

                                          join o2 in _lookup_userRepository.GetAll() on o.ImplementedById equals o2.Id into j2
                                          from s2 in j2.DefaultIfEmpty()

                                          join o3 in _lookup_typeOfChangeRepository.GetAll() on o.TypeOfChangeId equals o3.Id into j3
                                          from s3 in j3.DefaultIfEmpty()

                                          join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                                          from s4 in j4.DefaultIfEmpty()

                                          join o5 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o5.Id into j5
                                          from s5 in j5.DefaultIfEmpty()

                                              //join o6 in _projectFileRepository.GetAll() on new { Id=o.Id, MId=o.ModuleId} equals new { Id=o6.RecordId, MId=(int?)Status.ModuleStatusNames.ChatModuleName.MOC }  into j6
                                              //from s6 in j6.DefaultIfEmpty()

                                          select new
                                          {

                                              o.ChangeSource,
                                              o.Description,
                                              o.IsRisk,
                                              o.ModuleId,
                                              o.ModuleName,
                                              o.RecordId,
                                              o.IsApproved,
                                              o.Signature,
                                              o.ImplementationDate,
                                              o.ImplementeeSignature,
                                              o.AutoCode,
                                              o.MitigationAction,
                                              o.IsCustomer,
                                              o.CustomerEmails,
                                              o.IsDocumentModified,
                                              o.IsPersonnelTrained,
                                              o.IsCustomerNotified,
                                              o.CreationTime,
                                              o.CreatorUserId,
                                              //   s6.FlowType,
                                              Id = o.Id,
                                              UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                              UserName3 = s5 == null || s5.FullName == null ? "" : s5.FullName.ToString(),
                                              UserName2 = s2 == null || s2.FullName == null ? "" : s2.FullName.ToString(),
                                              TypeOfChangeTitle = s3 == null || s3.Title == null ? "" : s3.Title.ToString(),
                                              OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString()
                                          };

                var totalCount = await filteredManagementOfChanges.CountAsync();

                var dbList = await managementOfChanges.ToListAsync();
                var results = new List<GetManagementOfChangeForViewDto>();

                foreach (var o in dbList)
                {
                    var res = new GetManagementOfChangeForViewDto()
                    {
                        ManagementOfChange = new ManagementOfChangeDto
                        {

                            ChangeSource = o.ChangeSource,
                            Description = o.Description,
                            IsRisk = o.IsRisk,
                            ModuleId = o.ModuleId,
                            ModuleName = o.ModuleName,
                            RecordId = o.RecordId,
                            IsApproved = o.IsApproved,
                            Signature = o.Signature,
                            ImplementationDate = o.ImplementationDate,
                            ImplementeeSignature = o.ImplementeeSignature,
                            AutoCode = o.AutoCode,
                            MitigationAction = o.MitigationAction,
                            IsCustomer = o.IsCustomer,
                            CustomerEmails = o.CustomerEmails,
                            IsDocumentModified = o.IsDocumentModified,
                            IsPersonnelTrained = o.IsPersonnelTrained,
                            IsCustomerNotified = o.IsCustomerNotified,
                            Id = o.Id,
                            //   FlowType=o.FlowType,
                            CreationTime = o.CreationTime,
                            CreatorUserId = o.CreatorUserId,
                        },
                        UserName = o.UserName,
                        UserName2 = o.UserName2,
                        UserName3 = o.UserName3,
                        TypeOfChangeTitle = o.TypeOfChangeTitle,
                        OrganizationUnitDisplayName = o.OrganizationUnitDisplayName
                    };

                    results.Add(res);
                }

                return new PagedResultDto<GetManagementOfChangeForViewDto>(
                    totalCount,
                    results
                );

            }
            else
            {
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                var parentOrganizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_ParentOrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                organizationUnitsClaims.Concat(parentOrganizationUnitsClaims).ToList();
                var parentOrganizationUnitClaims = claims
                   .Where(c => c.Type == "Application_UserParentOrganizationUnit")
                   .Select(c => Convert.ToInt64(c.Value));
                organizationUnitsClaims.Concat(parentOrganizationUnitClaims).ToList();


                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();




                using (CurrentUnitOfWork.EnableFilter("MayHaveOrganizationUnit"))
                {
                    var filteredManagementOfChanges = _managementOfChangeRepository.GetAll()
                       .Include(e => e.AssignedToFk)
                       .Include(e => e.ImplementedByFk)
                       .Include(e => e.TypeOfChangeFk)
                       .Include(e => e.OrganizationUnitFk)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.Signature.Contains(input.Filter) || e.ImplementeeSignature.Contains(input.Filter) || e.AutoCode.Contains(input.Filter) || e.MitigationAction.Contains(input.Filter) || e.CustomerEmails.Contains(input.Filter))
                       .WhereIf(input.MinChangeSourceFilter != null, e => e.ChangeSource >= input.MinChangeSourceFilter)
                       .WhereIf(input.MaxChangeSourceFilter != null, e => e.ChangeSource <= input.MaxChangeSourceFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                       .WhereIf(input.MinIsRiskFilter != null, e => e.IsRisk >= input.MinIsRiskFilter)
                       .WhereIf(input.MaxIsRiskFilter != null, e => e.IsRisk <= input.MaxIsRiskFilter)
                       .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                       .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter), e => e.ModuleName == input.ModuleNameFilter)
                       .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                       .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                       .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                       .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.SignatureFilter), e => e.Signature == input.SignatureFilter)
                       .WhereIf(input.MinImplementationDateFilter != null, e => e.ImplementationDate >= input.MinImplementationDateFilter)
                       .WhereIf(input.MaxImplementationDateFilter != null, e => e.ImplementationDate <= input.MaxImplementationDateFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.ImplementeeSignatureFilter), e => e.ImplementeeSignature == input.ImplementeeSignatureFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.MOCCodeFilter), e => e.MOCCode == input.MOCCodeFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.MitigationActionFilter), e => e.MitigationAction == input.MitigationActionFilter)
                       .WhereIf(input.IsCustomerFilter.HasValue && input.IsCustomerFilter > -1, e => (input.IsCustomerFilter == 1 && e.IsCustomer) || (input.IsCustomerFilter == 0 && !e.IsCustomer))
                       .WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailsFilter), e => e.CustomerEmails == input.CustomerEmailsFilter)
                       .WhereIf(input.IsDocumentModifiedFilter.HasValue && input.IsDocumentModifiedFilter > -1, e => (input.IsDocumentModifiedFilter == 1 && e.IsDocumentModified) || (input.IsDocumentModifiedFilter == 0 && !e.IsDocumentModified))
                       .WhereIf(input.IsPersonnelTrainedFilter.HasValue && input.IsPersonnelTrainedFilter > -1, e => (input.IsPersonnelTrainedFilter == 1 && e.IsPersonnelTrained) || (input.IsPersonnelTrainedFilter == 0 && !e.IsPersonnelTrained))
                       .WhereIf(input.IsCustomerNotifiedFilter.HasValue && input.IsCustomerNotifiedFilter > -1, e => (input.IsCustomerNotifiedFilter == 1 && e.IsCustomerNotified) || (input.IsCustomerNotifiedFilter == 0 && !e.IsCustomerNotified))
                       .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ImplementedByFk != null && e.ImplementedByFk.Name == input.UserName2Filter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.TypeOfChangeTitleFilter), e => e.TypeOfChangeFk != null && e.TypeOfChangeFk.Title == input.TypeOfChangeTitleFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                       .Where(c => organizationUnitIds.Contains((long)c.OrganizationUnitId));
                    var pagedAndFilteredManagementOfChanges = filteredManagementOfChanges
                        .OrderBy(input.Sorting ?? "id asc")
                        .PageBy(input);

                    var managementOfChanges = from o in pagedAndFilteredManagementOfChanges
                                              join o1 in _lookup_userRepository.GetAll() on o.AssignedToId equals o1.Id into j1
                                              from s1 in j1.DefaultIfEmpty()

                                              join o2 in _lookup_userRepository.GetAll() on o.ImplementedById equals o2.Id into j2
                                              from s2 in j2.DefaultIfEmpty()

                                              join o3 in _lookup_typeOfChangeRepository.GetAll() on o.TypeOfChangeId equals o3.Id into j3
                                              from s3 in j3.DefaultIfEmpty()

                                              join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                                              from s4 in j4.DefaultIfEmpty()

                                              join o5 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o5.Id into j5
                                              from s5 in j5.DefaultIfEmpty()

                                                  //join o6 in _projectFileRepository.GetAll() on new { Id=o.Id, MId=o.ModuleId} equals new { Id=o6.RecordId, MId=(int?)Status.ModuleStatusNames.ChatModuleName.MOC }  into j6
                                                  //from s6 in j6.DefaultIfEmpty()

                                              select new
                                              {

                                                  o.ChangeSource,
                                                  o.Description,
                                                  o.IsRisk,
                                                  o.ModuleId,
                                                  o.ModuleName,
                                                  o.RecordId,
                                                  o.IsApproved,
                                                  o.Signature,
                                                  o.ImplementationDate,
                                                  o.ImplementeeSignature,
                                                  o.AutoCode,
                                                  o.MitigationAction,
                                                  o.IsCustomer,
                                                  o.CustomerEmails,
                                                  o.IsDocumentModified,
                                                  o.IsPersonnelTrained,
                                                  o.IsCustomerNotified,
                                                  o.CreationTime,
                                                  o.CreatorUserId,
                                                  //   s6.FlowType,
                                                  Id = o.Id,
                                                  UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                                  UserName3 = s5 == null || s5.FullName == null ? "" : s5.FullName.ToString(),
                                                  UserName2 = s2 == null || s2.FullName == null ? "" : s2.FullName.ToString(),
                                                  TypeOfChangeTitle = s3 == null || s3.Title == null ? "" : s3.Title.ToString(),
                                                  OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString()
                                              };

                    var totalCount = await filteredManagementOfChanges.CountAsync();

                    var dbList = await managementOfChanges.ToListAsync();
                    var results = new List<GetManagementOfChangeForViewDto>();

                    foreach (var o in dbList)
                    {
                        var res = new GetManagementOfChangeForViewDto()
                        {
                            ManagementOfChange = new ManagementOfChangeDto
                            {

                                ChangeSource = o.ChangeSource,
                                Description = o.Description,
                                IsRisk = o.IsRisk,
                                ModuleId = o.ModuleId,
                                ModuleName = o.ModuleName,
                                RecordId = o.RecordId,
                                IsApproved = o.IsApproved,
                                Signature = o.Signature,
                                ImplementationDate = o.ImplementationDate,
                                ImplementeeSignature = o.ImplementeeSignature,
                                AutoCode = o.AutoCode,
                                MitigationAction = o.MitigationAction,
                                IsCustomer = o.IsCustomer,
                                CustomerEmails = o.CustomerEmails,
                                IsDocumentModified = o.IsDocumentModified,
                                IsPersonnelTrained = o.IsPersonnelTrained,
                                IsCustomerNotified = o.IsCustomerNotified,
                                Id = o.Id,
                                //   FlowType=o.FlowType,
                                CreationTime = o.CreationTime,
                                CreatorUserId = o.CreatorUserId,
                            },
                            UserName = o.UserName,
                            UserName2 = o.UserName2,
                            UserName3 = o.UserName3,
                            TypeOfChangeTitle = o.TypeOfChangeTitle,
                            OrganizationUnitDisplayName = o.OrganizationUnitDisplayName
                        };

                        results.Add(res);
                    }

                    return new PagedResultDto<GetManagementOfChangeForViewDto>(
                        totalCount,
                        results
                    );

                }

            }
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

        public async Task<List<ProjectFileWorkflowDto>> GetSelectedUser(int? id)
        {
            var workflows = await _projectFileWorkflowRepository.GetAll()
                .Include(w => w.UserFk)
                    .ThenInclude(u => u.OrganizationUnitFK)
                .Where(w => _projectFileRepository.GetAll()
                    .Any(p => p.Id == w.ProjectFileId
                        && p.RecordId == id
                        && p.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC))
                .ToListAsync();

            return ObjectMapper.Map<List<ProjectFileWorkflowDto>>(workflows);
        }

        public async Task<GetManagementOfChangeForViewDto> GetManagementOfChangeForView(int id)
        {
            var managementOfChange = await _managementOfChangeRepository.GetAsync(id);

            var output = new GetManagementOfChangeForViewDto { ManagementOfChange = ObjectMapper.Map<ManagementOfChangeDto>(managementOfChange) };

            if (output.ManagementOfChange.AssignedToId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.AssignedToId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.ManagementOfChange.ImplementedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.ImplementedById);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            if (output.ManagementOfChange.TypeOfChangeId != null)
            {
                var _lookupTypeOfChange = await _lookup_typeOfChangeRepository.FirstOrDefaultAsync((int)output.ManagementOfChange.TypeOfChangeId);
                output.TypeOfChangeTitle = _lookupTypeOfChange?.Title?.ToString();
            }

            if (output.ManagementOfChange.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Edit)]
        public async Task<GetManagementOfChangeForEditOutput> GetManagementOfChangeForEdit(EntityDto input)
        {
           
                var managementOfChange = await _managementOfChangeRepository.FirstOrDefaultAsync(input.Id);
                var Pf = await _projectFileRepository.FirstOrDefaultAsync(c => c.RecordId == input.Id && c.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC);

                var output = new GetManagementOfChangeForEditOutput { ManagementOfChange = ObjectMapper.Map<CreateOrEditManagementOfChangeDto>(managementOfChange) };

                if (Pf != null)
                {
                    output.ManagementOfChange.FlowType = Pf.FlowType;
                    output.ManagementOfChange.ProjectFileId = Pf.Id;
                }
                if (output.ManagementOfChange.AssignedToId != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.AssignedToId);
                    output.UserName = _lookupUser?.Name?.ToString();
                }


                if (output.ManagementOfChange.ImplementedById != null)
                {
                    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.ImplementedById);
                    output.UserName2 = _lookupUser?.Name?.ToString();
                }

                if (output.ManagementOfChange.TypeOfChangeId != null)
                {
                    var _lookupTypeOfChange = await _lookup_typeOfChangeRepository.FirstOrDefaultAsync((int)output.ManagementOfChange.TypeOfChangeId);
                    output.TypeOfChangeTitle = _lookupTypeOfChange?.Title?.ToString();
                }

                if (output.ManagementOfChange.OrganizationUnitId != null)
                {
                    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.OrganizationUnitId);
                    output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
                }

                return output;
            
          
        }

        public async Task<List<RiskIdentificationDto>> GetAllRiskIdentification(int id)
        {
            return  ObjectMapper.Map<List<RiskIdentificationDto>>(from o in await _riskIdentificationRepository.GetAllListAsync()
                                                            where o.ManagementOfChangeId == id
                                                            select o).ToList();
        }


        public async Task<List<ManagementOfChangeUserLookupTableDto>> GetAllDocumentManagementForTableDropdown()
        {
            return await _projectFileRepository.GetAll()
                .Where(c => c.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document
                    && c.IsApproved == true
                    && c.CurrentFile == true)
                .Select(documentManagement => new ManagementOfChangeUserLookupTableDto
                {
                    Id = documentManagement.Id,
                    DisplayName = documentManagement.DocumentName ?? ""
                })
                .OrderBy(d => d.DisplayName)
                .ToListAsync();
        }

        public async Task<List<ManagementOfChangeUserLookupTableDto>> GetApprovedAndCurrentDocuments()
        {
            return await _projectFileRepository.GetAll()
                .Where(pf => pf.ResolutionStatus == 2
                    && pf.CurrentFile == true)
                .Select(pf => new ManagementOfChangeUserLookupTableDto
                {
                    Id = pf.RecordId ?? pf.Id,
                    DisplayName = pf.DocumentName ?? ""
                })
                .OrderBy(d => d.DisplayName)
                .ToListAsync();
        }



        public async Task UpdateImplementeeSignature(int mocId, string implementeeSignature)
        {
            var moc = await _managementOfChangeRepository.GetAsync(mocId);
            moc.ImplementeeSignature = implementeeSignature;
        }

        public async Task<List<ActivityHistoryDto>> GetMOCActivityHistory(int mocId)
        {
            var activities = new List<ActivityHistoryDto>();
            var moc = await _managementOfChangeRepository.FirstOrDefaultAsync(mocId);
            if (moc == null) return activities;

            // 1. MOC Entity Changes (from ABP audit system)
            var entityChanges = await (
                from ec in _entityChangeRepository.GetAll()
                join ecs in _entityChangeSetRepository.GetAll() on ec.EntityChangeSetId equals ecs.Id
                join u in _lookup_userRepository.GetAll() on ecs.UserId equals u.Id
                where ec.EntityTypeFullName == "GRC.MOC.ManagementOfChange"
                      && ec.EntityId == mocId.ToString()
                select new
                {
                    ActivityDate = ec.ChangeTime,
                    UserId = ecs.UserId,
                    UserName = u.Name + " " + u.Surname,
                    ChangeType = ec.ChangeType,
                    EntityChangeId = ec.Id
                }
            ).ToListAsync();

            var mocRelevantFields = new[]
            {
                "Description", "Reason", "Benefit", "ChangePriority", "ChangeDuration",
                "IsApproved", "ImplementationStatus", "ImplementationNotes",
                "ImplementeeSignature", "ImplementationDate", "ImplementationClosingDate",
                "ActualImplementationStartDate", "ActualClosingDate",
                "PostEvaluationMethod", "PostEvaluationResult",
                "TypeOfChangeId", "OrganizationUnitId", "ProcessId", "VendorId", "SoftwareId",
                "MOCCategoryId", "MOCSubCategoryId", "FlowType", "ApprovalNotes",
                "ImpactItemsJson", "CostItemsJson", "TrainingItemsJson",
                "InitiatorName", "InitiatorDepartment", "AssignedToId", "VerifiedById"
            };

            foreach (var change in entityChanges)
            {
                var propertyChanges = await _entityPropertyChangeRepository.GetAll()
                    .Where(epc => epc.EntityChangeId == change.EntityChangeId)
                    .ToListAsync();

                var relevantChanges = propertyChanges
                    .Where(pc => mocRelevantFields.Contains(pc.PropertyName))
                    .ToList();

                var formattedChanges = new List<string>();
                foreach (var pc in relevantChanges)
                {
                    var propName = FormatMOCPropertyName(pc.PropertyName);
                    var oldVal = pc.OriginalValue ?? "-";
                    var newVal = pc.NewValue ?? "-";
                    // Truncate long JSON values
                    if (oldVal.Length > 50) oldVal = oldVal.Substring(0, 47) + "...";
                    if (newVal.Length > 50) newVal = newVal.Substring(0, 47) + "...";
                    formattedChanges.Add($"{propName}: {oldVal} → {newVal}");
                }

                var details = formattedChanges.Any() ? string.Join(", ", formattedChanges) : null;

                string activityType, icon, colorClass, description;
                switch (change.ChangeType)
                {
                    case EntityChangeType.Created:
                        activityType = "MOCCreated";
                        icon = "fa-plus-circle";
                        colorClass = "success";
                        description = L("MOCCreated");
                        break;
                    case EntityChangeType.Updated:
                        activityType = "MOCUpdated";
                        icon = "fa-edit";
                        colorClass = "info";
                        description = L("MOCUpdated");
                        break;
                    case EntityChangeType.Deleted:
                        activityType = "MOCDeleted";
                        icon = "fa-trash";
                        colorClass = "danger";
                        description = L("MOCDeleted");
                        break;
                    default:
                        activityType = "MOCChanged";
                        icon = "fa-sync";
                        colorClass = "secondary";
                        description = L("MOCChanged");
                        break;
                }

                activities.Add(new ActivityHistoryDto
                {
                    Id = change.EntityChangeId,
                    ActivityDate = change.ActivityDate,
                    UserId = change.UserId,
                    UserName = change.UserName,
                    ActivityType = activityType,
                    Icon = icon,
                    ColorClass = colorClass,
                    Description = description,
                    Details = details
                });
            }

            // 2. Workflow Actions (if MOC has a ProjectFile linked)
            if (moc.ProjectFileId.HasValue && moc.ProjectFileId.Value > 0)
            {
                var workflowActions = await (
                    from pfw in _projectFileWorkflowRepository.GetAll()
                    join u in _lookup_userRepository.GetAll() on pfw.UserId equals u.Id
                    where pfw.ProjectFileId == moc.ProjectFileId.Value
                    select new
                    {
                        CreationTime = pfw.CreationTime,
                        LastModificationTime = pfw.LastModificationTime,
                        UserId = pfw.UserId,
                        UserName = u.Name + " " + u.Surname,
                        Status = pfw.Status,
                        Comment = pfw.Comment,
                        StageNumber = pfw.StageNumber,
                        StageName = pfw.StageName,
                        WorkflowStepType = pfw.WorkflowStepType,
                        ActivateFlow = pfw.ActivateFlow,
                        WorkflowId = pfw.Id
                    }
                ).ToListAsync();

                foreach (var action in workflowActions)
                {
                    // Workflow Assignment
                    activities.Add(new ActivityHistoryDto
                    {
                        Id = action.WorkflowId,
                        ActivityDate = action.CreationTime,
                        UserId = action.UserId,
                        UserName = action.UserName,
                        ActivityType = "WorkflowAssigned",
                        Icon = "fa-user-plus",
                        ColorClass = "secondary",
                        Description = action.StageName != null
                            ? $"{L("AssignedToWorkflow")} - {action.StageName}"
                            : L("AssignedToWorkflow"),
                        Details = action.ActivateFlow == true ? L("Active") : L("PendingActivation"),
                        StageNumber = action.StageNumber,
                        StageName = action.StageName,
                        WorkflowStatus = action.Status
                    });

                    // Workflow Action (approved/rejected)
                    if (action.Status.HasValue && action.Status != 0)
                    {
                        string wfActivityType, wfIcon, wfColorClass, wfDescription;
                        if (action.Status == 1)
                        {
                            wfActivityType = "WorkflowApproved";
                            wfIcon = "fa-check";
                            wfColorClass = "success";
                            wfDescription = action.StageName != null
                                ? $"{L("Approved")} - {action.StageName}"
                                : L("Approved");
                        }
                        else
                        {
                            wfActivityType = "WorkflowRejected";
                            wfIcon = "fa-times";
                            wfColorClass = "danger";
                            wfDescription = action.StageName != null
                                ? $"{L("Rejected")} - {action.StageName}"
                                : L("Rejected");
                        }

                        activities.Add(new ActivityHistoryDto
                        {
                            Id = action.WorkflowId,
                            ActivityDate = action.LastModificationTime ?? action.CreationTime,
                            UserId = action.UserId,
                            UserName = action.UserName,
                            ActivityType = wfActivityType,
                            Icon = wfIcon,
                            ColorClass = wfColorClass,
                            Description = wfDescription,
                            Details = action.Comment,
                            StageNumber = action.StageNumber,
                            StageName = action.StageName,
                            WorkflowStatus = action.Status
                        });
                    }
                }
            }

            return activities.OrderByDescending(a => a.ActivityDate).ToList();
        }

        private string FormatMOCPropertyName(string propertyName)
        {
            if (propertyName.EndsWith("Id")) propertyName = propertyName.Substring(0, propertyName.Length - 2);
            if (propertyName.EndsWith("Json")) propertyName = propertyName.Substring(0, propertyName.Length - 4);
            // Insert spaces before capitals: "ChangePriority" -> "Change Priority"
            return System.Text.RegularExpressions.Regex.Replace(propertyName, "(\\B[A-Z])", " $1");
        }

        public async Task<int> CreateOrEdit(CreateOrEditManagementOfChangeDto input)
        {
            if (input.Id == null)
            {
              return  await Create(input);
            }
            else
            {
             return   await Update(input);
            }
        }

        public async Task<List<DocumentManagementUserLookupTableDto>> GetSelectedUserForDM(int Id)
        {
          
                return (from u in await _lookup_userRepository.GetAllListAsync()

                        join oc in await _todolistRepository.GetAllListAsync() on u.Id equals oc.AssignedTo into ps2
                        from sub in ps2.DefaultIfEmpty()
                        where u.Id == (sub == null ? 0 : sub.AssignedTo) && sub.MasterRecordId == Id && sub.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC

                        select new DocumentManagementUserLookupTableDto
                        {
                            Id = u.Id,
                            DisplayName = u.FullName,
                            Status = sub.Status,
                            Date = sub.CreationTime
                        }).ToList();
            
            
        }



        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Create)]
        protected virtual async Task<int> Create(CreateOrEditManagementOfChangeDto input)
        {
            var managementOfChange = ObjectMapper.Map<ManagementOfChange>(input);
            if(input.Communicated!=null)
				managementOfChange.CommunicatedTo = string.Join(",", input.Communicated);
            if (AbpSession.TenantId != null)
            {
                managementOfChange.TenantId = (int?)AbpSession.TenantId;
            }

         var Id=   await _managementOfChangeRepository.InsertAndGetIdAsync(managementOfChange);
            return Id;
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Edit)]
        protected virtual async Task<int> Update(CreateOrEditManagementOfChangeDto input)
        {

                var managementOfChange = await _managementOfChangeRepository.FirstOrDefaultAsync((int)input.Id);

                // Preserve fields that should not be overwritten by the form
                var originalCreatorUserId = managementOfChange.CreatorUserId;
                var originalProjectFileId = managementOfChange.ProjectFileId;

                if (input.Communicated != null)
                    input.CommunicatedTo = string.Join(",", input.Communicated);
                ObjectMapper.Map(input, managementOfChange);

                // Restore preserved fields
                managementOfChange.CreatorUserId = originalCreatorUserId;
                if (originalProjectFileId.HasValue)
                    managementOfChange.ProjectFileId = originalProjectFileId;

                return (int)input.Id;
            
           
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Delete)]
        public async Task Delete(EntityDto input)
        {
        
                await _managementOfChangeRepository.DeleteAsync(input.Id);

            
        }

        public async Task<FileDto> GetManagementOfChangesToExcel(GetAllManagementOfChangesForExcelInput input)
        {

            var filteredManagementOfChanges = _managementOfChangeRepository.GetAll()
                        .Include(e => e.AssignedToFk)
                        .Include(e => e.ImplementedByFk)
                        .Include(e => e.TypeOfChangeFk)
                        .Include(e => e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.Signature.Contains(input.Filter) || e.ImplementeeSignature.Contains(input.Filter) || e.AutoCode.Contains(input.Filter) || e.MitigationAction.Contains(input.Filter) || e.CustomerEmails.Contains(input.Filter))
                        .WhereIf(input.MinChangeSourceFilter != null, e => e.ChangeSource >= input.MinChangeSourceFilter)
                        .WhereIf(input.MaxChangeSourceFilter != null, e => e.ChangeSource <= input.MaxChangeSourceFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.MinIsRiskFilter != null, e => e.IsRisk >= input.MinIsRiskFilter)
                        .WhereIf(input.MaxIsRiskFilter != null, e => e.IsRisk <= input.MaxIsRiskFilter)
                        .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                        .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter), e => e.ModuleName == input.ModuleNameFilter)
                        .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                        .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                        .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                        .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SignatureFilter), e => e.Signature == input.SignatureFilter)
                        .WhereIf(input.MinImplementationDateFilter != null, e => e.ImplementationDate >= input.MinImplementationDateFilter)
                        .WhereIf(input.MaxImplementationDateFilter != null, e => e.ImplementationDate <= input.MaxImplementationDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ImplementeeSignatureFilter), e => e.ImplementeeSignature == input.ImplementeeSignatureFilter)
                       // .WhereIf(!string.IsNullOrWhiteSpace(input.MOCCodeFilter), e => e.MOCCode == input.MOCCodeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.MitigationActionFilter), e => e.MitigationAction == input.MitigationActionFilter)
                        .WhereIf(input.IsCustomerFilter.HasValue && input.IsCustomerFilter > -1, e => (input.IsCustomerFilter == 1 && e.IsCustomer) || (input.IsCustomerFilter == 0 && !e.IsCustomer))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailsFilter), e => e.CustomerEmails == input.CustomerEmailsFilter)
                        .WhereIf(input.IsDocumentModifiedFilter.HasValue && input.IsDocumentModifiedFilter > -1, e => (input.IsDocumentModifiedFilter == 1 && e.IsDocumentModified) || (input.IsDocumentModifiedFilter == 0 && !e.IsDocumentModified))
                        .WhereIf(input.IsPersonnelTrainedFilter.HasValue && input.IsPersonnelTrainedFilter > -1, e => (input.IsPersonnelTrainedFilter == 1 && e.IsPersonnelTrained) || (input.IsPersonnelTrainedFilter == 0 && !e.IsPersonnelTrained))
                        .WhereIf(input.IsCustomerNotifiedFilter.HasValue && input.IsCustomerNotifiedFilter > -1, e => (input.IsCustomerNotifiedFilter == 1 && e.IsCustomerNotified) || (input.IsCustomerNotifiedFilter == 0 && !e.IsCustomerNotified))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ImplementedByFk != null && e.ImplementedByFk.Name == input.UserName2Filter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TypeOfChangeTitleFilter), e => e.TypeOfChangeFk != null && e.TypeOfChangeFk.Title == input.TypeOfChangeTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

            var query = (from o in filteredManagementOfChanges
                         join o1 in _lookup_userRepository.GetAll() on o.AssignedToId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()


                         join o2 in _lookup_userRepository.GetAll() on o.ImplementedById equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         join o3 in _lookup_typeOfChangeRepository.GetAll() on o.TypeOfChangeId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()

                         join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()

                         select new GetManagementOfChangeForViewDto()
                         {
                             ManagementOfChange = new ManagementOfChangeDto
                             {
                                 ChangeSource = o.ChangeSource,
                                 Description = o.Description,
                                 IsRisk = o.IsRisk,
                                 ModuleId = o.ModuleId,
                                 ModuleName = o.ModuleName,
                                 RecordId = o.RecordId,
                                 IsApproved = o.IsApproved,
                                 Signature = o.Signature,
                                 ImplementationDate = o.ImplementationDate,
                                 ImplementeeSignature = o.ImplementeeSignature,
                                 AutoCode = o.AutoCode,
                                 MitigationAction = o.MitigationAction,
                                 IsCustomer = o.IsCustomer,
                                 CustomerEmails = o.CustomerEmails,
                                 IsDocumentModified = o.IsDocumentModified,
                                 IsPersonnelTrained = o.IsPersonnelTrained,
                                 IsCustomerNotified = o.IsCustomerNotified,
                                 Id = o.Id
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                             UserName2 = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                             TypeOfChangeTitle = s3 == null || s3.Title == null ? "" : s3.Title.ToString(),
                             OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString()
                         });

            var managementOfChangeListDtos = await query.ToListAsync();

            return _managementOfChangesExcelExporter.ExportToFile(managementOfChangeListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeUserLookupTableDto>> GetAllUserForTableDropdown()
        {
           
                return await _lookup_userRepository.GetAll()
               .Select(user => new ManagementOfChangeUserLookupTableDto
               {
                   Id = user.Id,
                   DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
               }).ToListAsync();
            
           
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllTypeOfChangeForTableDropdown()
        {
            return await _lookup_typeOfChangeRepository.GetAll()
                .Select(typeOfChange => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = typeOfChange.Id,
                    DisplayName = typeOfChange == null || typeOfChange.Title == null ? "" : typeOfChange.Title.ToString()
                }).ToListAsync();
        }

        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllRiskCategoryForTableDropdown()
        {
            return await _riskCategoryRepository.GetAll()
                .Select(riskCategory => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = riskCategory.Id,
                    DisplayName = riskCategory == null || riskCategory.Title == null ? "" : riskCategory.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllMOCCategoryForTableDropdown()
        {
            return await _mocCategoryRepository.GetAll()
                .Select(mocCategory => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = mocCategory.Id,
                    DisplayName = mocCategory == null || mocCategory.Title == null ? "" : mocCategory.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllMOCSubCategoryForTableDropdown()
        {
            return await _mocSubCategoryRepository.GetAll()
                .Select(mocSubCategory => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = mocSubCategory.Id,
                    DisplayName = mocSubCategory == null || mocSubCategory.Title == null ? "" : mocSubCategory.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetMOCSubCategoryByMOCCategoryId(int mocCategoryId)
        {
            return await _mocSubCategoryRepository.GetAll()
                .Where(x => x.MOCCategoryId == mocCategoryId)
                .Select(mocSubCategory => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = mocSubCategory.Id,
                    DisplayName = mocSubCategory == null || mocSubCategory.Title == null ? "" : mocSubCategory.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllBIProcessForTableDropdown()
        {
            return await _biProcessRepository.GetAll()
                .Select(biProcess => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetBIProcessByOrganizationUnitId(long organizationUnitId)
        {
            return await _biProcessRepository.GetAll()
                .Where(x => x.OrganizationUnitId == organizationUnitId)
                .Select(biProcess => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetProcessesByDepartments(long[] departmentIds)
        {
            return await _biProcessRepository.GetAll()
                .Where(p => departmentIds.Contains(p.OrganizationUnitId ?? 0))
                .Include(p => p.OrganizationUnitFk)
                .Select(biProcess => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString(),
                    OrganizationUnitId = biProcess.OrganizationUnitId,
                    OrganizationUnitDisplayName = biProcess.OrganizationUnitFk != null ? biProcess.OrganizationUnitFk.DisplayName : ""
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new ManagementOfChangeOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllVendorForTableDropdown()
        {
            return await _vendorRepository.GetAll()
                .Select(vendor => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = vendor.Id,
                    DisplayName = vendor == null || vendor.SupplierName == null ? "" : vendor.SupplierName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllSoftwareForTableDropdown()
        {
            return await _softwareRepository.GetAll()
                .Select(software => new ManagementOfChangeTypeOfChangeLookupTableDto
                {
                    Id = software.Id,
                    DisplayName = software == null || software.ApplicationName == null ? "" : software.ApplicationName.ToString()
                }).ToListAsync();
        }

        #region Send for Approval Workflow

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task SendForApproval(SendMOCForApprovalInput input)
        {
            var moc = await _managementOfChangeRepository.GetAsync(input.ManagementOfChangeId);

            // Prevent duplicate workflows
            if (moc.ProjectFileId.HasValue && moc.ProjectFileId.Value > 0)
            {
                throw new UserFriendlyException(L("ApprovalWorkflowAlreadyExists"));
            }

            if (input.WorkflowDefinition == null || !input.WorkflowDefinition.Stages.Any())
            {
                throw new UserFriendlyException(L("PleaseDefineAtLeastOneWorkflowStage"));
            }

            // Create ProjectFile record for MOC approval
            var projectFile = new ProjectFile
            {
                RecordId = moc.Id,
                ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC,
                DocumentName = input.ApprovalTitle ?? $"MOC Approval - {moc.AutoCode}",
                FlowType = 3,  // Always Custom
                IsApproval = true,
                ResolutionStatus = 1,  // Pending
                TenantId = AbpSession.TenantId,
                OrganizationUnitId = moc.OrganizationUnitId
            };

            var projectFileId = await _projectFileRepository.InsertAndGetIdAsync(projectFile);

            // Update MOC with ProjectFile reference
            moc.ProjectFileId = projectFileId;
            await _managementOfChangeRepository.UpdateAsync(moc);

            // Create workflow records
            await CreateWorkflowRecords(projectFileId, input.WorkflowDefinition);
        }

        private async Task CreateWorkflowRecords(int projectFileId, WorkflowDefinitionDto definition)
        {
            foreach (var stage in definition.Stages.OrderBy(s => s.StageNumber))
            {
                var isFirstStage = stage.StageNumber == 1;

                foreach (var step in stage.Steps.OrderBy(s => s.StepOrder))
                {
                    var workflow = new ProjectFileWorkflow
                    {
                        ProjectFileId = projectFileId,
                        UserId = step.UserId,
                        StageNumber = stage.StageNumber,
                        StageName = stage.StageName,
                        StepOrder = step.StepOrder,
                        IsParallelStep = stage.IsParallelStage,
                        WorkflowStepType = definition.WorkflowType,
                        // Activate first stage users
                        ActivateFlow = isFirstStage && (stage.IsParallelStage || step.StepOrder == 1),
                        TenantId = AbpSession.TenantId,
                        CreatorUserId = AbpSession.UserId
                    };

                    await _projectFileWorkflowRepository.InsertAsync(workflow);
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<WorkflowDefinitionDto> GetMOCWorkflowDefinition(int mocId)
        {
            var moc = await _managementOfChangeRepository.FirstOrDefaultAsync(mocId);
            if (moc?.ProjectFileId == null) return null;

            var workflows = await _projectFileWorkflowRepository.GetAllListAsync(
                w => w.ProjectFileId == moc.ProjectFileId && w.StageNumber.HasValue);

            if (!workflows.Any()) return null;

            var definition = new WorkflowDefinitionDto
            {
                FlowType = 3,
                WorkflowType = workflows.FirstOrDefault()?.WorkflowStepType ?? 1,
                Stages = workflows.GroupBy(w => w.StageNumber)
                    .OrderBy(g => g.Key)
                    .Select(g => new WorkflowStageDto
                    {
                        StageNumber = g.Key.Value,
                        StageName = g.First().StageName,
                        IsParallelStage = g.First().IsParallelStep,
                        Steps = g.OrderBy(s => s.StepOrder).Select(s => new WorkflowStepDto
                        {
                            UserId = s.UserId ?? 0,
                            UserName = s.UserFk?.FullName ?? "",
                            StepOrder = s.StepOrder ?? 0,
                            Status = s.Status
                        }).ToList()
                    }).ToList()
            };

            return definition;
        }

        #endregion

        #region Analytics Methods

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<IEnumerable<dynamic>> MOCCountByStatus()
        {
            return await (from moc in _managementOfChangeRepository.GetAll()
                          group moc by moc.IsApproved into g
                          select new
                          {
                              Status = g.Key == 1 ? "Approved" : g.Key == 0 ? "Rejected" : "Pending",
                              Count = g.Count()
                          }).ToDynamicListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<IEnumerable<dynamic>> MOCCountByDepartment()
        {
            return await (from moc in _managementOfChangeRepository.GetAll()
                          join ou in _lookup_organizationUnitRepository.GetAll()
                              on moc.OrganizationUnitId equals ou.Id into ouJoin
                          from ou in ouJoin.DefaultIfEmpty()
                          group moc by ou.DisplayName into g
                          select new { Department = g.Key ?? "Unassigned", Count = g.Count() }).ToDynamicListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<IEnumerable<dynamic>> MOCCountByPriority()
        {
            return await (from moc in _managementOfChangeRepository.GetAll()
                          group moc by moc.ChangePriority into g
                          select new
                          {
                              Priority = g.Key == 1 ? "Low" : g.Key == 2 ? "Medium" : g.Key == 3 ? "High" : "Critical",
                              Count = g.Count()
                          }).ToDynamicListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<IEnumerable<dynamic>> MOCCountByTypeOfChange()
        {
            return await (from moc in _managementOfChangeRepository.GetAll()
                          join toc in _lookup_typeOfChangeRepository.GetAll()
                              on moc.TypeOfChangeId equals toc.Id into tocJoin
                          from toc in tocJoin.DefaultIfEmpty()
                          group moc by toc.Title into g
                          select new { TypeOfChange = g.Key ?? "Not Set", Count = g.Count() }).ToDynamicListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<IEnumerable<dynamic>> MOCTrendByMonth()
        {
            return await (from moc in _managementOfChangeRepository.GetAll()
                          where moc.CreationTime.Year == DateTime.Now.Year
                          group moc by moc.CreationTime.Month into g
                          orderby g.Key
                          select new { Month = g.Key, Count = g.Count() }).ToDynamicListAsync();
        }

        #endregion

        #region MOC Files - Azure Blob

        /// <summary>
        /// Get all files for a specific MOC from Azure Blob Storage
        /// </summary>
        public async Task<List<MOCFileDto>> GetMOCFiles(int mocId)
        {
            var moc = await _managementOfChangeRepository.FirstOrDefaultAsync(mocId);
            if (moc == null)
                return new List<MOCFileDto>();

            var directoryName = $"MOC/{moc.AutoCode}";
            return await GetFilesInSubfolder(directoryName);
        }

        /// <summary>
        /// Get files from Azure Blob subfolder
        /// </summary>
        private async Task<List<MOCFileDto>> GetFilesInSubfolder(string directoryName)
        {
            await _blobMethods.SetUpContainer();
            var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
            var model = new List<MOCFileDto>();

            foreach (IListBlobItem blobItem in blobs)
            {
                CloudBlockBlob blob = (CloudBlockBlob)blobItem;
                await blob.FetchAttributesAsync();
                var obj = new MOCFileDto
                {
                    URL = blob.Uri.ToString(),
                    FileName = Path.GetFileNameWithoutExtension(blob.Name),
                    FileExtension = Path.GetExtension(blob.Name),
                    FileSize = blob.Properties.Length
                };
                model.Add(obj);
            }

            return model;
        }

        /// <summary>
        /// Upload a document for a MOC to Azure Blob Storage
        /// </summary>
        public async Task<string> UploadMOCDocument(int mocId, Stream fileStream, string fileName, string directoryName)
        {
            var container = await _blobMethods.SetUpContainer();
            var uniqueFileName = $"{directoryName}/{Guid.NewGuid()}_{fileName}";
            var blob = container.GetBlockBlobReference(uniqueFileName);
            await blob.UploadFromStreamAsync(fileStream);
            return blob.Uri.ToString();
        }

        /// <summary>
        /// Delete a file from Azure Blob Storage
        /// </summary>
        public async Task<bool> DeleteMOCDocument(string url)
        {
            var container = await _blobMethods.SetUpContainer();
            return await _blobMethods.DeleteBlob(container, url);
        }

        /// <summary>
        /// Download a document from Azure Blob Storage
        /// </summary>
        public async Task<(byte[], string)> DownloadDocument(string url)
        {
            var container = await _blobMethods.SetUpContainer();
            var uri = new Uri(url);
            var blobName = uri.Segments.Last();
            var blob = container.GetBlockBlobReference(Uri.UnescapeDataString(url.Replace(container.Uri.ToString() + "/", "")));

            using (var memoryStream = new MemoryStream())
            {
                await blob.DownloadToStreamAsync(memoryStream);
                var contentType = blob.Properties.ContentType ?? "application/octet-stream";
                return (memoryStream.ToArray(), contentType);
            }
        }

        #endregion

        #region MOC Tasks

        /// <summary>
        /// Get all tasks for a specific MOC
        /// </summary>
        public async Task<List<TodolistDto>> GetMOCTasks(int mocId)
        {
            var tasks = await _todolistRepository.GetAll()
                .Include(t => t.TodoAssignees)
                .Where(t => t.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC && t.MasterRecordId == mocId)
                .OrderByDescending(t => t.CreationTime)
                .ToListAsync();

            return ObjectMapper.Map<List<TodolistDto>>(tasks);
        }

        /// <summary>
        /// Check if MOC has any open (incomplete) tasks
        /// </summary>
        public async Task<bool> HasOpenTasks(int mocId)
        {
            return await _todolistRepository.GetAll()
                .AnyAsync(t => t.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC
                            && t.MasterRecordId == mocId
                            && !t.IsCompleted);
        }

        /// <summary>
        /// Get count of open tasks for a MOC
        /// </summary>
        public async Task<int> GetOpenTasksCount(int mocId)
        {
            return await _todolistRepository.GetAll()
                .CountAsync(t => t.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC
                              && t.MasterRecordId == mocId
                              && !t.IsCompleted);
        }

        /// <summary>
        /// Validate if MOC can be closed (no open tasks)
        /// </summary>
        public async Task ValidateMOCCanBeClosed(int mocId)
        {
            var openTasksCount = await GetOpenTasksCount(mocId);
            if (openTasksCount > 0)
            {
                throw new UserFriendlyException(L("CannotCloseMOCWithOpenTasks", openTasksCount));
            }
        }

        #endregion

        public async Task<int?> GetMOCIdByDocumentRecordId(int recordId)
        {
            var moc = await _managementOfChangeRepository.GetAll()
                .Where(m => (m.RecordId == recordId && m.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
                          || m.DocumentManagementId == recordId)
                .Select(m => (int?)m.Id)
                .FirstOrDefaultAsync();

            return moc;
        }

    }
}