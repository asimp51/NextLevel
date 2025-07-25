using GRC.OrganizationContext;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.OrganizationContext.Exporting;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.Organizations;
using GRC.RiskManagement.Dtos;
using GRC.DocumentControl.Dtos;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using GRC.BCM;
using GRC.BCM.Dtos;
using GRC.Organizations.Dto;
using GRC.Organizations;
using GRC.Storage;
using GRC.Common;
using System.Collections.Immutable;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using Abp.Authorization.Users;
using GRC.Authorization.Users;
using GRC.LookUps;

namespace GRC.OrganizationContext
{
    public class ContextIssuesAppService : GRCAppServiceBase, IContextIssuesAppService
    {
        private readonly IRepository<ContextIssue> _contextIssueRepository;
        private readonly IContextIssuesExcelExporter _contextIssuesExcelExporter;
        private readonly IRepository<IssueType, int> _lookup_issueTypeRepository;
        private readonly IRepository<IssueCategory, int> _lookup_issueCategoryRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRepository<BIProcess> _biProcessRepository;
        private readonly IRepository<BIGeneral> _biGeneralRepository;
        private readonly IRepository<BinaryObject, Guid> _binaryObjectRepository;
        private readonly IRepository<Sector> _sectorRepository;
        private readonly IRepository<ContextImpact> _contextImpactRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<ContextOfOrganization> _contextOfOrganizationRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<LTDesignation> _designationRepository;

        public ContextIssuesAppService(IRepository<Sector> sectorRepository,IRepository<BinaryObject, Guid> binaryObjectRepository,IRepository<BIGeneral> biGeneralRepository,IRepository<BIProcess> biProcessRepository,IHttpContextAccessor httpContextAccessor,IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,IRepository<ContextImpact> contextImpactRepository, IRepository<ContextIssue> contextIssueRepository, IContextIssuesExcelExporter contextIssuesExcelExporter, IRepository<IssueType, int> lookup_issueTypeRepository, IRepository<IssueCategory, int> lookup_issueCategoryRepository, IStoreProcedureRepository storeProcedureRepository, IRepository<ContextOfOrganization> contextOfOrganizationRepository, IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository, IRepository<User, long> userRepository, IRepository<LTDesignation> designationRepository)
        {
            _sectorRepository = sectorRepository;
            _binaryObjectRepository = binaryObjectRepository;
            _biGeneralRepository = biGeneralRepository;
            _httpContextAccessor = httpContextAccessor;
            _biProcessRepository = biProcessRepository;
            _contextIssueRepository = contextIssueRepository;
            _contextIssuesExcelExporter = contextIssuesExcelExporter;
            _lookup_issueTypeRepository = lookup_issueTypeRepository;
            _lookup_issueCategoryRepository = lookup_issueCategoryRepository;
            _contextImpactRepository = contextImpactRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _contextOfOrganizationRepository = contextOfOrganizationRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _userRepository = userRepository;
            _designationRepository = designationRepository;

        }

        public async Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitDepartmentsForTableDropdown(long Id)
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

          //  }
           // else
           // {
           //     var organizationUnitIds = _httpContextAccessor.HttpContext.User.Claims
           //  .Where(c => c.Type == "Application_ParentOrganizationUnits").Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value)).FirstOrDefault().ToList();

           //     return await _lookup_organizationUnitRepository.GetAll().Where(c => organizationUnitIds.Contains(c.Id))
           //.Select(organizationUnit => new RiskOrganizationUnitLookupTableDto
           //{
           //    Id = organizationUnit.Id,
           //    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString(),
           //    ProcessCount = organizationUnitProcessCounts.ContainsKey(organizationUnit.Id) ? organizationUnitProcessCounts[organizationUnit.Id] : 0

           //}).ToListAsync();


           // }
        }
        public async Task<List<OrganizationUnit>> GetAllChildAndInnerChildEntities(long parentId)
        {
            var allChildEntities = new List<OrganizationUnit>();

            // Recursive function to get all child and inner child entities  
            async Task GetChildEntities(long parentId)
            {
                var childEntities = await _lookup_organizationUnitRepository.GetAll()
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
        public async Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll().Where(c => c.ParentId == null)
                .Select(organizationUnit => new RiskOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
          
        }
        public async Task<PagedResultDto<GetContextIssueForViewDto>> GetAll(GetAllContextIssuesInput input)
        {

            var filteredContextIssues = _contextIssueRepository.GetAll()
                        .Include(e=>e.ContextImpacts)
                        .Include(e => e.IssueCategoryFk)
                        .Include(e=> e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryIssueCategoryNameFilter), e => e.IssueCategoryFk != null && e.IssueCategoryFk.IssueCategoryName == input.IssueCategoryIssueCategoryNameFilter);

            var pagedAndFilteredContextIssues = filteredContextIssues
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var contextIssues = from o in pagedAndFilteredContextIssues
                                join o1 in _lookup_issueTypeRepository.GetAll() on o.IssueTypeId equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                join o2 in _lookup_issueCategoryRepository.GetAll() on o.IssueCategoryId equals o2.Id into j2
                                from s2 in j2.DefaultIfEmpty()

                                join o3 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o3.Id into j3
                                from s3 in j3.DefaultIfEmpty()
                               
                                let Impact = (from c in _contextImpactRepository.GetAll()
                                                  where c.ContextIssueId== o.Id
                                                  select c.PositiveImapct).ToList()
                                select new GetContextIssueForViewDto()
                                {
                                    ContextIssue = new ContextIssueDto
                                    {
                                        Id = o.Id,
                                        IssueTypeId=o.IssueTypeId,
                                        ContextImpactList= ObjectMapper.Map<List<ContextImpactDto>>(o.ContextImpacts)
                                    },
                                    OrganizationUnitName= s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString(),
                                    IssueTypeIssueTypeName = s1 == null || s1.IssueTypeName == null ? "" : s1.IssueTypeName.ToString(),
                                    IssueCategoryIssueCategoryName = s2 == null || s2.IssueCategoryName == null ? "" : s2.IssueCategoryName.ToString()
                                };

            var totalCount = await filteredContextIssues.CountAsync();

            return new PagedResultDto<GetContextIssueForViewDto>(
                totalCount,
                await contextIssues.ToListAsync()
            );
        }

        public async Task<GetContextIssueForViewDto> GetContextIssueForView(int id)
        {
            var contextIssue = await _contextIssueRepository.GetAsync(id);

            var output = new GetContextIssueForViewDto { ContextIssue = ObjectMapper.Map<ContextIssueDto>(contextIssue) };

            if (output.ContextIssue.IssueTypeId != null)
            {
                var _lookupIssueType = await _lookup_issueTypeRepository.FirstOrDefaultAsync((int)output.ContextIssue.IssueTypeId);
                output.IssueTypeIssueTypeName = _lookupIssueType?.IssueTypeName?.ToString();
            }

            if (output.ContextIssue.IssueCategoryId != null)
            {
                var _lookupIssueCategory = await _lookup_issueCategoryRepository.FirstOrDefaultAsync((int)output.ContextIssue.IssueCategoryId);
                output.IssueCategoryIssueCategoryName = _lookupIssueCategory?.IssueCategoryName?.ToString();
            }

            return output;
        }

        public async Task<GetContextIssueForEditOutput> GetContextIssueForEdit(EntityDto input)
        {
            var contextIssue = await _contextIssueRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetContextIssueForEditOutput { ContextIssue = ObjectMapper.Map<CreateOrEditContextIssueDto>(contextIssue) };

            if (output.ContextIssue.IssueTypeId != null)
            {
                var _lookupIssueType = await _lookup_issueTypeRepository.FirstOrDefaultAsync((int)output.ContextIssue.IssueTypeId);
                output.IssueTypeIssueTypeName = _lookupIssueType?.IssueTypeName?.ToString();
            }

            if (output.ContextIssue.IssueCategoryId != null)
            {
                var _lookupIssueCategory = await _lookup_issueCategoryRepository.FirstOrDefaultAsync((int)output.ContextIssue.IssueCategoryId);
                output.IssueCategoryIssueCategoryName = _lookupIssueCategory?.IssueCategoryName?.ToString();
            }

            return output;
        }

        public async Task<GetOrganizationUnitForEditOutput> GetContextOfOrganization(long? id)
        {

            //var organizationUnits = await (
            //    from ou in _organizationUnitRepository.GetAll()
            //    let extendedOu = ou as OrganizationUnitExtended
            //    select new OrganizationUnitDto
            //    {
            //        Id = ou.Id,
            //        DisplayName = ou.DisplayName,
            //        ParentId = ou.ParentId,
            //        LogoId = extendedOu?.LogoId,
            //        LogoFileType = extendedOu?.LogoFileType,
            //        Image = extendedOu?.Bytes != null ? Convert.ToBase64String(extendedOu.Bytes) : null,
            //        Bytes = extendedOu?.Bytes,
            //        Code = ou.Code
            //    }).ToListAsync();

            //var data = (from ouUser in _userOrganizationUnitRepository.GetAll()
            //            join ou in _organizationUnitRepository.GetAll() on ouUser.OrganizationUnitId equals ou.Id
            //            //  join user in UserManager.Users on ouUser.UserId equals user.Id
            //            where ou.ParentId == null
            //            select ou.Id).ToList();



            //var organizationUnitMemberCounts = await _userOrganizationUnitRepository.GetAll()
            //  .GroupBy(x => x.OrganizationUnitId)
            //  .Select(groupedUsers => new
            //  {
            //      organizationUnitId = groupedUsers.Key,
            //      count = groupedUsers.Count()
            //  }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);

            //var organizationUnitRoleCounts = await _organizationUnitRoleRepository.GetAll()
            //    .GroupBy(x => x.OrganizationUnitId)
            //    .Select(groupedRoles => new
            //    {
            //        organizationUnitId = groupedRoles.Key,
            //        count = groupedRoles.Count()
            //    }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);

            var organizationUnits = await (
from ou in _lookup_organizationUnitRepository.GetAll()
join bo in _binaryObjectRepository.GetAll() on ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).LogoId : null equals bo.Id into oubo
from s1 in oubo.DefaultIfEmpty() // Left join to include organization units without binary objects   
where ou.Id==id
select new OrganizationUnitDto
{
    Id = ou.Id,
    DisplayName = ou.DisplayName,
    ParentId = ou.ParentId,
    LogoId = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).LogoId : null,
    LogoFileType = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).LogoFileType : null,
    Image = s1.Bytes == null ? null : Convert.ToBase64String(s1.Bytes),
    Bytes = s1.Bytes,
    Code = ou.Code,
    SWOT= ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).SWOT : null,
    PESTEL= ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).PESTEL : null,
    Standards= ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Standards : null,
    Stakeholders= ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Stakeholders : null,
    Sections = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Sections : null,
    OrganizationalChart = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).OrganizationalChart : null,
    Locations = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Locations : null,
    Address = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Address : null,
    CountryId = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).CountryId : null,
    CompanySize = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).CompanySize : null,
    Products = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Products : null,
    Scope = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Scope : null,
    Vision = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Vision : null,
    Mission = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Mission : null,
    Values = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Values : null,
    QualityPolicy = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).QualityPolicy : null,
    Sector = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Sector : null,
    Sectors = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Sectors : null,
    SWOTData = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).SWOTData : null,
    PESTELData = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).PESTELData : null,
}).FirstOrDefaultAsync();

            var output = new GetOrganizationUnitForEditOutput { ContextOfOrganization = ObjectMapper.Map<OrganizationUnitDto>(organizationUnits) };
           if(output.ContextOfOrganization.Locations == null)
            {
                output.LocationsList = new List<Locations>();

            }
            else
            {
                output.LocationsList = JsonConvert.DeserializeObject<List<Locations>>(output.ContextOfOrganization.Locations);

            }
            if (output.ContextOfOrganization.Standards == null)
            {
                output.StandardsList = new List<Standards>();

            }
            else
            {
                output.StandardsList = JsonConvert.DeserializeObject<List<Standards>>(output.ContextOfOrganization.Standards);

            }
            if (output.ContextOfOrganization.Stakeholders != null)
            {
             output.ContextOfOrganization.Stakeholders = JsonConvert.DeserializeObject<string>(output.ContextOfOrganization.Stakeholders);

            }
            if (output.ContextOfOrganization.PESTEL != null)
            {
                output.ContextOfOrganization.PESTEL = JsonConvert.DeserializeObject<string>(output.ContextOfOrganization.PESTEL);

            }
            if (output.ContextOfOrganization.SWOT != null)
            {
                output.ContextOfOrganization.SWOT = JsonConvert.DeserializeObject<string>(output.ContextOfOrganization.SWOT);

            }
            if (output.ContextOfOrganization.SWOTData != null)
            {
                output.ContextOfOrganization.SWOTData = output.ContextOfOrganization.SWOTData;

            }
            if (output.ContextOfOrganization.PESTELData != null)
            {
                output.ContextOfOrganization.PESTELData = output.ContextOfOrganization.PESTELData;

            }
            return output;
        }
        public async Task<GetOrganizationUnitForEditOutput> GetContextOfOrganizationReport(long? id)
        {


            if (id == null)
            {
                return null;
            }
            else
            {
                var organizationUnits = await (
                  from ou in _lookup_organizationUnitRepository.GetAll()
                  join bo in _binaryObjectRepository.GetAll() on ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).LogoId : null equals bo.Id into oubo
                  from s1 in oubo.DefaultIfEmpty() // Left join to include organization units without binary objects   
                  where ou.Id == id
                  select new OrganizationUnitDto
                  {
                      Id = ou.Id,
                      DisplayName = ou.DisplayName,
                      ParentId = ou.ParentId,
                      LogoId = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).LogoId : null,
                      LogoFileType = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).LogoFileType : null,
                      Image = s1.Bytes == null ? null : Convert.ToBase64String(s1.Bytes),
                      Bytes = s1.Bytes,
                      Code = ou.Code,
                      SWOT = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).SWOT : null,
                      PESTEL = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).PESTEL : null,
                      Standards = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Standards : null,
                      Stakeholders = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Stakeholders : null,
                      Sections = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Sections : null,
                      OrganizationalChart = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).OrganizationalChart : null,
                      Locations = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Locations : null,
                      Address = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Address : null,
                      CountryId = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).CountryId : null,
                      CompanySize = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).CompanySize : null,
                      Products = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Products : null,
                      Scope = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Scope : null,
                      Vision = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Vision : null,
                      Mission = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Mission : null,
                      Values = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Values : null,
                      QualityPolicy = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).QualityPolicy : null,
                      Sector = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Sector : null,
                      Sectors = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).Sectors : null,
                      SWOTData = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).SWOTData : null,
                      PESTELData = ou is OrganizationUnitExtended ? ((OrganizationUnitExtended)ou).PESTELData : null,
                  }).FirstOrDefaultAsync();

                var output = new GetOrganizationUnitForEditOutput { ContextOfOrganization = ObjectMapper.Map<OrganizationUnitDto>(organizationUnits) };
                if (output.ContextOfOrganization.Locations == null)
                {
                    output.LocationsList = new List<Locations>();

                }
                else
                {
                    var locationsList = JsonConvert.DeserializeObject<List<Locations>>(output.ContextOfOrganization.Locations);
                    for (int i = 0; i < locationsList.Count; i++)
                    {
                        locationsList[i].Id = i + 1; // Starts from 1
                    }
                    output.LocationsList = locationsList;
                }
                if (output.ContextOfOrganization.Standards == null)
                {
                    output.StandardsList = new List<Standards>();

                }
                else
                {
                    var standardsList = JsonConvert.DeserializeObject<List<Standards>>(output.ContextOfOrganization.Standards);
                    for (int i = 0; i < standardsList.Count; i++)
                    {
                        standardsList[i].Id = i + 1; // Starts from 1
                    }

                    output.StandardsList = standardsList;
                }
                if (output.ContextOfOrganization.Stakeholders != null)
                {
                    output.ContextOfOrganization.Stakeholders = JsonConvert.DeserializeObject<string>(output.ContextOfOrganization.Stakeholders);

                }
                if (output.ContextOfOrganization.PESTEL != null)
                {
                    output.ContextOfOrganization.PESTEL = JsonConvert.DeserializeObject<string>(output.ContextOfOrganization.PESTEL);

                }
                if (output.ContextOfOrganization.SWOT != null)
                {
                    output.ContextOfOrganization.SWOT = JsonConvert.DeserializeObject<string>(output.ContextOfOrganization.SWOT);

                }
                if (output.ContextOfOrganization.SWOTData != null)
                {
                    output.ContextOfOrganization.SWOTData = output.ContextOfOrganization.SWOTData;

                }
                if (output.ContextOfOrganization.PESTELData != null)
                {
                    output.ContextOfOrganization.PESTELData = output.ContextOfOrganization.PESTELData;

                }
                return output;
            }
              
        }

        public async Task<GetBIProcessForEditOutput> GetAllBIProcess(long? id)
        {
            var riskHazard = (from rh in _biProcessRepository.GetAll()
                              join Bg in _biGeneralRepository.GetAll() on rh.Id equals Bg.BIProcessId into j1
                              from s1 in j1.DefaultIfEmpty()
                              where rh.OrganizationUnitId==id
                              select new CreateOrEditBIProcessDto
                              {
                                  Id = rh.Id,
                                  Title = rh.Title,
                                  RTO = s1.RTO
                              }).ToList();


            var output = new GetBIProcessForEditOutput { BIProcesses = ObjectMapper.Map<List<CreateOrEditBIProcessDto>>(riskHazard) };


            return output;
        }

        public async Task UpdateContextofOrganization(OrganizationUnitDto input)
        {
            var organizationUnit = (OrganizationUnitExtended) await _lookup_organizationUnitRepository.GetAsync(input.Id);

            if (input.LocationsList.Count > 0)
            {
                //var repeaterValues = new List<Locations>();
                //foreach (var itm in input.LocationsList)
                //{
                //    var name = itm.Name;
                //    var country = itm.Country;
                //    var type = itm.Type;
                //    var address = itm.Address;

                //    repeaterValues.Add(new Locations { Name = name, Country = country, Type = type, Address = address });

                //}
                organizationUnit.Locations = JsonConvert.SerializeObject(input.LocationsList, Formatting.Indented);
            }

            if (input.StandardsList.Count >0)
            {
                //var repeaterValues = new List<Standards>();
                //foreach (var itm in input.StandardsList)
                //{
                //    var name = itm.Name;
                //    var applicability = itm.Applicability;
                //    var intendedResult = itm.IntendedResult;
                //    var scope = itm.Scope;

                //    repeaterValues.Add(new Standards { Name = name, Applicability = applicability, IntendedResult = intendedResult, Scope = scope });

                //}
                organizationUnit.Standards = JsonConvert.SerializeObject(input.StandardsList, Formatting.Indented);
            }
            organizationUnit.Scope = input.Scope;
            organizationUnit.Sector = input.Sector;
            organizationUnit.Vision = input.Vision;
            organizationUnit.Mission = input.Mission;
            organizationUnit.Values = input.Values;
            organizationUnit.Address = input.Address;
            organizationUnit.CountryId = input.CountryId;
            organizationUnit.Products = input.Products;

            organizationUnit.PESTEL = JsonConvert.SerializeObject(input.PESTEL, Formatting.Indented);
            organizationUnit.SWOT = JsonConvert.SerializeObject(input.SWOT, Formatting.Indented);
            organizationUnit.Stakeholders = JsonConvert.SerializeObject(input.Stakeholders, Formatting.Indented);
            organizationUnit.SWOTData = input.SWOTData;
            organizationUnit.PESTELData = input.PESTELData;          
            await _lookup_organizationUnitRepository.UpdateAsync(organizationUnit);


        }
        public async Task CreateOrEdit(CreateOrEditContextIssueDto input)
        {
            //         if(input.Id == null){
            //	await Create(input);
            //}
            //else{
            //	await Update(input);
            //}
            int clmId ;

            for (int i = 0; i < input.ContextIssueList.Count; i++)
            {
                var ContextIssueList = ObjectMapper.Map<ContextIssue>(input.ContextIssueList[i]);


                if (AbpSession.TenantId != null)
                {
                    ContextIssueList.TenantId = (int?)AbpSession.TenantId;
                }


                clmId = await _contextIssueRepository.InsertOrUpdateAndGetIdAsync(ContextIssueList);
                for (int j = 0; j < input.ContextIssueList[i].ContextImpactList.Count; j++)
                {


                    var ContextImpactList = ObjectMapper.Map<ContextImpact>(input.ContextIssueList[i].ContextImpactList[j]);
                    ContextImpactList.ContextIssueId = clmId;
                    if (AbpSession.TenantId != null)
                    {
                        ContextImpactList.TenantId = (int?)AbpSession.TenantId;
                    }

                    await _contextImpactRepository.InsertOrUpdateAsync(ContextImpactList);

                }
            }

        }

        protected virtual async Task Create(CreateOrEditContextIssueDto input)
        {
            var contextIssue = ObjectMapper.Map<ContextIssue>(input);


            if (AbpSession.TenantId != null)
            {
                contextIssue.TenantId = (int?)AbpSession.TenantId;
            }


            await _contextIssueRepository.InsertAsync(contextIssue);
        }

        protected virtual async Task Update(CreateOrEditContextIssueDto input)
        {
            var contextIssue = await _contextIssueRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, contextIssue);
        }

        public async Task Delete(EntityDto input)
        {
            await _contextIssueRepository.DeleteAsync(input.Id);
        }

        public async Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllSector()
        {
            return await _sectorRepository.GetAll()
                .Select(analyticReport => new RiskHazardRiskTypeLookupTableDto
                {
                    Id = analyticReport.Id,
                    DisplayName = analyticReport == null || analyticReport.Title == null ? "" : analyticReport.Title.ToString()
                }).ToListAsync();
        }
        public async Task<FileDto> GetContextIssuesToExcel(GetAllContextIssuesForExcelInput input)
        {

            var filteredContextIssues = _contextIssueRepository.GetAll()
                        .Include(e => e.IssueCategoryFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryIssueCategoryNameFilter), e => e.IssueCategoryFk != null && e.IssueCategoryFk.IssueCategoryName == input.IssueCategoryIssueCategoryNameFilter);

            var query = (from o in filteredContextIssues
                         join o1 in _lookup_issueTypeRepository.GetAll() on o.IssueTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_issueCategoryRepository.GetAll() on o.IssueCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetContextIssueForViewDto()
                         {
                             ContextIssue = new ContextIssueDto
                             {
                                 Id = o.Id
                             },
                             IssueTypeIssueTypeName = s1 == null || s1.IssueTypeName == null ? "" : s1.IssueTypeName.ToString(),
                             IssueCategoryIssueCategoryName = s2 == null || s2.IssueCategoryName == null ? "" : s2.IssueCategoryName.ToString()
                         });


            var contextIssueListDtos = await query.ToListAsync();

            return _contextIssuesExcelExporter.ExportToFile(contextIssueListDtos);
        }


        public async Task<List<ContextIssueIssueTypeLookupTableDto>> GetAllIssueTypeForTableDropdown()
        {
            return await _lookup_issueTypeRepository.GetAll()
                .Select(issueType => new ContextIssueIssueTypeLookupTableDto
                {
                    Id = issueType.Id,
                    DisplayName = issueType == null || issueType.IssueTypeName == null ? "" : issueType.IssueTypeName.ToString()
                }).ToListAsync();
        }


        public async Task<List<ContextImpactDto>> GetAllContextImpact(int id)
        {
            return  ObjectMapper.Map<List<ContextImpactDto>>(from o in _contextImpactRepository.GetAll()
                                                                  where o.ContextIssueId == id
                                                                  select o).ToList();
        }

        public async Task<List<ContextIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown()
        {
            return await _lookup_issueCategoryRepository.GetAll()
                .Select(issueCategory => new ContextIssueIssueCategoryLookupTableDto
                {
                    Id = issueCategory.Id,
                    DisplayName = issueCategory == null || issueCategory.IssueCategoryName == null ? "" : issueCategory.IssueCategoryName.ToString()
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
              
            }
            return result;
           


        }
        public async Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitDepartmentsForTableDropdown2(long? Id)
        {
            var departments = await GetAllChildAndInnerChildDepartment(Id);
            var result = new List<RiskOrganizationUnitLookupTableDto>();

            foreach (var department in departments)
            {
                var processCountQuery =
                    from process in _biProcessRepository.GetAll()
                    join bg in _biGeneralRepository.GetAll() on process.Id equals bg.BIProcessId into bgGroup
                    from bg in bgGroup.DefaultIfEmpty()
                    where process.OrganizationUnitId == department.Id
                    select new processsDto
                    {
                       
                       OrganizationalUnitId = process.OrganizationUnitId,
                        ProcessId = process.Id,
                        TBIProcessTitle = process.Title
                    };

                var processes = await processCountQuery.ToListAsync();
              //  var titles = processes.Select(p => p.TBIProcessTitle).ToList();
                // Process the results for this department
                result.Add(new RiskOrganizationUnitLookupTableDto
                {
                    Id = department.Id,
                    DisplayName = department.DisplayName,
                    TBIProcessTitles = processes
                });
            }

            return result;
        }
        public async Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitDepartmentsForTableDropdown1(long? Id)
        {
            var departmentIds = (await GetAllChildAndInnerChildDepartment(Id))
                .Select(d => d.Id)
                .ToList();

            // First get the process counts
            var processCountQuery =
                from process in _biProcessRepository.GetAll()
                where departmentIds.Contains((long)process.OrganizationUnitId)
                group process by process.OrganizationUnitId into g
                select new
                {
                    OrganizationUnitId = g.Key,
                    Count = g.Count(),
                };

            var processCounts = await processCountQuery
                .ToDictionaryAsync(x => x.OrganizationUnitId, y => y.Count);

            // Then get the first title for each organization unit
            var processTitleQuery =
                from process in _biProcessRepository.GetAll()
                where departmentIds.Contains((long)process.OrganizationUnitId)
                group process by process.OrganizationUnitId into g
                select new
                {
                    OrganizationUnitId = g.Key,
                    Title = g.OrderBy(p => p.Id).First().Title // Order and take first
                };

            var processTitles = await processTitleQuery
                .ToDictionaryAsync(x => x.OrganizationUnitId, y => y.Title);

            var Departments = await GetAllChildAndInnerChildDepartment(Id);

            return Departments
                .Select(organizationUnit => new RiskOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit?.DisplayName?.ToString() ?? "",
                    ProcessCount = processCounts.TryGetValue(organizationUnit.Id, out var count) ? count : 0,
                   // TBIProcessTitle = processTitles.TryGetValue(organizationUnit.Id, out var title) ? title : "",
                }).ToList();
        }
        public async Task<List<OrganizationUnit>> GetAllChildAndInnerChildDepartment(long? parentId)
        {
            var allChildEntities = new List<OrganizationUnit>();

            // Recursive function to get all child and inner child entities  
            async Task GetChildEntities1(long? parentId)
            {
                var childEntities = await _lookup_organizationUnitRepository.GetAll()
                    .Where(c => c.ParentId == parentId)
                    .ToListAsync();

                if (childEntities.Any())
                {
                    allChildEntities.AddRange(childEntities);
                    foreach (var childEntity in childEntities)
                    {
                        await GetChildEntities1(childEntity.Id); // Recursively get child entities of the current child entities  
                    }
                }
            }

            await GetChildEntities1(parentId);
            return allChildEntities;
        }

        // Organizational Chart Methods
        public async Task<List<object>> GetAvailableUsersForOrgChart(long organizationUnitId, string excludeUserIds = "")
        {
            // Get all department IDs under this company (including the company itself and all sub-departments)
            var allDepartmentIds = await GetDepartmentIdsRecursive(organizationUnitId);
            
            // Parse excluded user IDs
            var excludedIds = new List<long>();
            if (!string.IsNullOrEmpty(excludeUserIds))
            {
                excludedIds = excludeUserIds.Split(',')
                    .Where(id => long.TryParse(id, out _))
                    .Select(long.Parse)
                    .ToList();
            }
            
            // Get all users assigned to these departments
            var departmentUsers = await (from uou in _userOrganizationUnitRepository.GetAll()
                                       join u in _userRepository.GetAll() on uou.UserId equals u.Id
                                       join d in _designationRepository.GetAll() on u.DesignationId equals d.Id into designations
                                       from designation in designations.DefaultIfEmpty()
                                       where allDepartmentIds.Contains(uou.OrganizationUnitId) && u.IsActive
                                           && !excludedIds.Contains(u.Id)
                                       select new
                                       {
                                           Id = u.Id,
                                           DisplayName = $"{u.FullName} - {(designation != null ? designation.DesignationTitle : "No Designation")}",
                                           FullName = u.FullName,
                                           EmailAddress = u.EmailAddress,
                                           DesignationName = designation != null ? designation.DesignationTitle : "No Designation"
                                       }).Distinct().OrderBy(u => u.FullName).ToListAsync();

            return departmentUsers.Cast<object>().ToList();
        }

        public async Task<bool> SaveOrgChartData(long organizationUnitId, string chartData)
        {
            try
            {
                // Get or create context organization record
                var contextOrg = await _contextOfOrganizationRepository.FirstOrDefaultAsync(x => x.OrganizationUnitId == organizationUnitId);
                
                if (contextOrg == null)
                {
                    contextOrg = new ContextOfOrganization
                    {
                        OrganizationUnitId = organizationUnitId,
                        CreationTime = DateTime.Now,
                        CreatorUserId = AbpSession.UserId
                    };
                    await _contextOfOrganizationRepository.InsertAsync(contextOrg);
                }

                // Update organizational chart data
                contextOrg.OrganizationalChartData = chartData;
                contextOrg.LastModificationTime = DateTime.Now;
                contextOrg.LastModifierUserId = AbpSession.UserId;

                await _contextOfOrganizationRepository.UpdateAsync(contextOrg);
                await CurrentUnitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Logger.Error("Error saving organizational chart data", ex);
                return false;
            }
        }

        public async Task<(bool HasData, string Data)> LoadOrgChartData(long organizationUnitId)
        {
            try
            {
                var contextOrg = await _contextOfOrganizationRepository.FirstOrDefaultAsync(x => x.OrganizationUnitId == organizationUnitId);
                
                if (contextOrg != null && !string.IsNullOrEmpty(contextOrg.OrganizationalChartData))
                {
                    return (true, contextOrg.OrganizationalChartData);
                }
                
                return (false, "");
            }
            catch (Exception ex)
            {
                Logger.Error("Error loading organizational chart data", ex);
                return (false, "");
            }
        }

        // Helper method to get all department IDs recursively
        private async Task<List<long>> GetDepartmentIdsRecursive(long organizationUnitId)
        {
            var departmentIds = new List<long> { organizationUnitId };
            
            // Get child departments
            var childDepartments = await _lookup_organizationUnitRepository.GetAll()
                .Where(ou => ou.ParentId == organizationUnitId)
                .Select(ou => ou.Id)
                .ToListAsync();

            // Recursively get sub-departments
            foreach (var childId in childDepartments)
            {
                var subDepartments = await GetDepartmentIdsRecursive(childId);
                departmentIds.AddRange(subDepartments);
            }

            return departmentIds;
        }
    }
}