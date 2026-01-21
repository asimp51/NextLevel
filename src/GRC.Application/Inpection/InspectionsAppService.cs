using Abp.Organizations;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inpection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using GRC.Authorization.Users;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;

namespace GRC.Inpection
{
    [AbpAuthorize(AppPermissions.Pages_Inspections)]
    public class InspectionsAppService : GRCAppServiceBase, IInspectionsAppService
    {
        private readonly IRepository<GRC.Inpection.Inspection> _inspectionRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<InpectionType> _lookup_inspectionTypeRepository;
        private readonly IRepository<InspectionLocation> _lookup_inspectionLocationRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public InspectionsAppService(
            IRepository<GRC.Inpection.Inspection> inspectionRepository,
            IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,
            IRepository<InpectionType> lookup_inspectionTypeRepository,
            IRepository<InspectionLocation> lookup_inspectionLocationRepository,
            IRepository<User, long> lookup_userRepository,
            IStoreProcedureRepository storeProcedureRepository)
        {
            _inspectionRepository = inspectionRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_inspectionTypeRepository = lookup_inspectionTypeRepository;
            _lookup_inspectionLocationRepository = lookup_inspectionLocationRepository;
            _lookup_userRepository = lookup_userRepository;
            _storeProcedureRepository = storeProcedureRepository;
        }

        public async Task<PagedResultDto<GetInspectionForViewDto>> GetAll(GetAllInspectionsInput input)
        {

            var filteredInspections = _inspectionRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Purpose.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.ExternalUser.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.InternalUser.Contains(input.Filter) || e.FileName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinDateFilter != null, e => e.Date >= input.MinDateFilter)
                        .WhereIf(input.MaxDateFilter != null, e => e.Date <= input.MaxDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PurposeFilter), e => e.Purpose == input.PurposeFilter)
                        .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        .WhereIf(input.MinChecklistIdFilter != null, e => e.ChecklistId >= input.MinChecklistIdFilter)
                        .WhereIf(input.MaxChecklistIdFilter != null, e => e.ChecklistId <= input.MaxChecklistIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ShiftFilter), e => e.Shift == input.ShiftFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ExternalUserFilter), e => e.ExternalUser == input.ExternalUserFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.InternalUserFilter), e => e.InternalUser == input.InternalUserFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
                        .WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
                        .WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

            var pagedAndFilteredInspections = filteredInspections
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var inspections = from o in pagedAndFilteredInspections
                              join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()

                              join o2 in _lookup_inspectionTypeRepository.GetAll() on o.InspectionTypeId equals o2.Id into j2
                              from s2 in j2.DefaultIfEmpty()

                              join o3 in _lookup_inspectionLocationRepository.GetAll() on o.InspectionLocationId equals o3.Id into j3
                              from s3 in j3.DefaultIfEmpty()

                              select new
                              {

                                  o.Title,
                                  o.Date,
                                  o.Purpose,
                                  o.Status,
                                  o.ChecklistId,
                                  o.Shift,
                                  o.ExternalUser,
                                  o.FilePath,
                                  o.FileExtension,
                                  o.InternalUser,
                                  o.FileName,
                                  o.FileSize,
                                  o.InspectionTypeId,
                                  o.InspectionLocationId,
                                  Id = o.Id,
                                  OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                  InspectionTypeTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString(),
                                  InspectionLocationTitle = s3 == null || s3.Title == null ? "" : s3.Title.ToString()
                              };

            var totalCount = await filteredInspections.CountAsync();

            var dbList = await inspections.ToListAsync();
            var results = new List<GetInspectionForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetInspectionForViewDto()
                {
                    Inspection = new InspectionDto
                    {

                        Title = o.Title,
                        Date = o.Date,
                        Purpose = o.Purpose,
                        Status = o.Status,
                        ChecklistId = o.ChecklistId,
                        Shift = o.Shift,
                        ExternalUser = o.ExternalUser,
                        FilePath = o.FilePath,
                        FileExtension = o.FileExtension,
                        InternalUser = o.InternalUser,
                        FileName = o.FileName,
                        FileSize = o.FileSize,
                        InspectionTypeId = o.InspectionTypeId,
                        InspectionLocationId = o.InspectionLocationId,
                        Id = o.Id,
                    },
                    OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                    InspectionTypeTitle = o.InspectionTypeTitle,
                    InspectionLocationTitle = o.InspectionLocationTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetInspectionForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<GetInspectionForEditOutput> GetInspectionForEdit(EntityDto input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetInspectionForEditOutput { Inspection = ObjectMapper.Map<CreateOrEditInspectionDto>(inspection) };

            if (output.Inspection.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Inspection.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.Inspection.InspectionTypeId != null)
            {
                var _lookupInspectionType = await _lookup_inspectionTypeRepository.FirstOrDefaultAsync((int)output.Inspection.InspectionTypeId);
                output.InspectionTypeTitle = _lookupInspectionType?.Title?.ToString();
            }

            if (output.Inspection.InspectionLocationId != null)
            {
                var _lookupInspectionLocation = await _lookup_inspectionLocationRepository.FirstOrDefaultAsync((int)output.Inspection.InspectionLocationId);
                output.InspectionLocationTitle = _lookupInspectionLocation?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditInspectionDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Inspections_Create)]
        protected virtual async Task Create(CreateOrEditInspectionDto input)
        {
            var inspection = ObjectMapper.Map<GRC.Inpection.Inspection>(input);

            if (AbpSession.TenantId != null)
            {
                inspection.TenantId = (int?)AbpSession.TenantId;
            }

            // Set default status to Scheduled (1) on create
            inspection.Status = (int)GRC.Status.ModuleStatusNames.Inspection.Scheduled;

            await _inspectionRepository.InsertAsync(inspection);

        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Edit)]
        protected virtual async Task Update(CreateOrEditInspectionDto input)
        {
            var inspection = await _inspectionRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, inspection);

        }

        [AbpAuthorize(AppPermissions.Pages_Inspections_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _inspectionRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<InspectionOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new InspectionOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<InspectionTypeLookupTableDto>> GetAllInspectionTypeForTableDropdown()
        {
            return await _lookup_inspectionTypeRepository.GetAll()
                .Select(inspectionType => new InspectionTypeLookupTableDto
                {
                    Id = inspectionType.Id,
                    DisplayName = inspectionType == null || inspectionType.Title == null ? "" : inspectionType.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<List<InspectionLocationLookupTableDto>> GetAllInspectionLocationForTableDropdown()
        {
            return await _lookup_inspectionLocationRepository.GetAll()
                .Select(inspectionLocation => new InspectionLocationLookupTableDto
                {
                    Id = inspectionLocation.Id,
                    DisplayName = inspectionLocation == null || inspectionLocation.Title == null ? "" : inspectionLocation.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<IEnumerable<Employee>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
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

        public async Task<List<IncidentUserLookupTableDto1>> GetAllUserForTableDropdown()
        {
            return await (from u in _lookup_userRepository.GetAll()
                          select new IncidentUserLookupTableDto1
                          {
                              Id = u.FullName,
                              Text = u.FullName
                          }).ToListAsync();
        }

    }
}