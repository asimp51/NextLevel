using GRC.Authorization.Users;
					using System.Collections.Generic;
using Abp.Organizations;
					using System.Collections.Generic;
using GRC.LookUps;
					using System.Collections.Generic;
using GRC.Inspection;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
    public class IncidentInjuriesAppService : GRCAppServiceBase, IIncidentInjuriesAppService
    {
		 private readonly IRepository<IncidentInjury> _incidentInjuryRepository;
		 private readonly IIncidentInjuriesExcelExporter _incidentInjuriesExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 private readonly IRepository<LTDesignation,int> _lookup_ltDesignationRepository;
		 private readonly IRepository<BodyPart,int> _lookup_bodyPartRepository;
		 private readonly IRepository<InjuryNature,int> _lookup_injuryNatureRepository;
		 private readonly IRepository<IncidentTreatment,int> _lookup_incidentTreatmentRepository;
		 private readonly IRepository<InjuryClassification,int> _lookup_injuryClassificationRepository;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;


		public IncidentInjuriesAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<IncidentInjury> incidentInjuryRepository, IIncidentInjuriesExcelExporter incidentInjuriesExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<LTDesignation, int> lookup_ltDesignationRepository, IRepository<BodyPart, int> lookup_bodyPartRepository, IRepository<InjuryNature, int> lookup_injuryNatureRepository, IRepository<IncidentTreatment, int> lookup_incidentTreatmentRepository, IRepository<InjuryClassification, int> lookup_injuryClassificationRepository, IRepository<Incident, int> lookup_incidentRepository) 
		  {
			_incidentInjuryRepository = incidentInjuryRepository;
			_incidentInjuriesExcelExporter = incidentInjuriesExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_ltDesignationRepository = lookup_ltDesignationRepository;
		_lookup_bodyPartRepository = lookup_bodyPartRepository;
		_lookup_injuryNatureRepository = lookup_injuryNatureRepository;
		_lookup_incidentTreatmentRepository = lookup_incidentTreatmentRepository;
		_lookup_injuryClassificationRepository = lookup_injuryClassificationRepository;
		_lookup_incidentRepository = lookup_incidentRepository;
			_storeProcedureRepository = storeProcedureRepository;


		  }

		 public async Task<PagedResultDto<GetIncidentInjuryForViewDto>> GetAll(GetAllIncidentInjuriesInput input)
         {
			
			var filteredIncidentInjuries = _incidentInjuryRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.LTDesignationFk)
						.Include( e => e.BodyPartFk)
						.Include( e => e.InjuryNatureFk)
						.Include( e => e.IncidentTreatmentFk)
						.Include( e => e.InjuryClassificationFk)
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmployeeName.Contains(input.Filter) || e.Organizationname.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeNameFilter),  e => e.EmployeeName == input.EmployeeNameFilter)
						.WhereIf(input.MinSexFilter != null, e => e.Sex >= input.MinSexFilter)
						.WhereIf(input.MaxSexFilter != null, e => e.Sex <= input.MaxSexFilter)
						.WhereIf(input.MinAgeFilter != null, e => e.Age >= input.MinAgeFilter)
						.WhereIf(input.MaxAgeFilter != null, e => e.Age <= input.MaxAgeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationnameFilter),  e => e.Organizationname == input.OrganizationnameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.LTDesignationFk != null && e.LTDesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BodyPartBodyNameFilter), e => e.BodyPartFk != null && e.BodyPartFk.BodyName == input.BodyPartBodyNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryNatureInjuryNatureNameFilter), e => e.InjuryNatureFk != null && e.InjuryNatureFk.InjuryNatureName == input.InjuryNatureInjuryNatureNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryClassificationNameFilter), e => e.InjuryClassificationFk != null && e.InjuryClassificationFk.Name == input.InjuryClassificationNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var pagedAndFilteredIncidentInjuries = filteredIncidentInjuries
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentInjuries = from o in pagedAndFilteredIncidentInjuries
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_ltDesignationRepository.GetAll() on o.LTDesignationId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_bodyPartRepository.GetAll() on o.BodyPartId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_injuryNatureRepository.GetAll() on o.InjuryNatureId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         join o6 in _lookup_incidentTreatmentRepository.GetAll() on o.IncidentTreatmentId equals o6.Id into j6
                         from s6 in j6.DefaultIfEmpty()
                         
                         join o7 in _lookup_injuryClassificationRepository.GetAll() on o.InjuryClassificationId equals o7.Id into j7
                         from s7 in j7.DefaultIfEmpty()
                         
                         join o8 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o8.Id into j8
                         from s8 in j8.DefaultIfEmpty()
                         
                         select new GetIncidentInjuryForViewDto() {
							IncidentInjury = new IncidentInjuryDto
							{
                                EmployeeName = o.EmployeeName,
                                Sex = o.Sex,
                                Age = o.Age,
                                Organizationname = o.Organizationname,
                                Description = o.Description,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	LTDesignationDesignationTitle = s3 == null || s3.DesignationTitle == null ? "" : s3.DesignationTitle.ToString(),
                         	BodyPartBodyName = s4 == null || s4.BodyName == null ? "" : s4.BodyName.ToString(),
                         	InjuryNatureInjuryNatureName = s5 == null || s5.InjuryNatureName == null ? "" : s5.InjuryNatureName.ToString(),
                         	IncidentTreatmentName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                         	InjuryClassificationName = s7 == null || s7.Name == null ? "" : s7.Name.ToString(),
                         	IncidentIncidentName = s8 == null || s8.IncidentName == null ? "" : s8.IncidentName.ToString()
						};

            var totalCount = await filteredIncidentInjuries.CountAsync();

            return new PagedResultDto<GetIncidentInjuryForViewDto>(
                totalCount,
                await incidentInjuries.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentInjuryForViewDto> GetIncidentInjuryForView(int id)
         {
            var incidentInjury = await _incidentInjuryRepository.GetAsync(id);

            var output = new GetIncidentInjuryForViewDto { IncidentInjury = ObjectMapper.Map<IncidentInjuryDto>(incidentInjury) };

		    if (output.IncidentInjury.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentInjury.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.IncidentInjury.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.IncidentInjury.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.IncidentInjury.LTDesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.IncidentInjury.LTDesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }

		    if (output.IncidentInjury.BodyPartId != null)
            {
                var _lookupBodyPart = await _lookup_bodyPartRepository.FirstOrDefaultAsync((int)output.IncidentInjury.BodyPartId);
                output.BodyPartBodyName = _lookupBodyPart?.BodyName?.ToString();
            }

		    if (output.IncidentInjury.InjuryNatureId != null)
            {
                var _lookupInjuryNature = await _lookup_injuryNatureRepository.FirstOrDefaultAsync((int)output.IncidentInjury.InjuryNatureId);
                output.InjuryNatureInjuryNatureName = _lookupInjuryNature?.InjuryNatureName?.ToString();
            }

		    if (output.IncidentInjury.IncidentTreatmentId != null)
            {
                var _lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.IncidentInjury.IncidentTreatmentId);
                output.IncidentTreatmentName = _lookupIncidentTreatment?.Name?.ToString();
            }

		    if (output.IncidentInjury.InjuryClassificationId != null)
            {
                var _lookupInjuryClassification = await _lookup_injuryClassificationRepository.FirstOrDefaultAsync((int)output.IncidentInjury.InjuryClassificationId);
                output.InjuryClassificationName = _lookupInjuryClassification?.Name?.ToString();
            }

		    if (output.IncidentInjury.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentInjury.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuries_Edit)]
		 public async Task<GetIncidentInjuryForEditOutput> GetIncidentInjuryForEdit(EntityDto input)
         {
            var incidentInjury = await _incidentInjuryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentInjuryForEditOutput {IncidentInjury = ObjectMapper.Map<CreateOrEditIncidentInjuryDto>(incidentInjury)};

		    if (output.IncidentInjury.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentInjury.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.IncidentInjury.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.IncidentInjury.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.IncidentInjury.LTDesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.IncidentInjury.LTDesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }

		    if (output.IncidentInjury.BodyPartId != null)
            {
                var _lookupBodyPart = await _lookup_bodyPartRepository.FirstOrDefaultAsync((int)output.IncidentInjury.BodyPartId);
                output.BodyPartBodyName = _lookupBodyPart?.BodyName?.ToString();
            }

		    if (output.IncidentInjury.InjuryNatureId != null)
            {
                var _lookupInjuryNature = await _lookup_injuryNatureRepository.FirstOrDefaultAsync((int)output.IncidentInjury.InjuryNatureId);
                output.InjuryNatureInjuryNatureName = _lookupInjuryNature?.InjuryNatureName?.ToString();
            }

		    if (output.IncidentInjury.IncidentTreatmentId != null)
            {
                var _lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.IncidentInjury.IncidentTreatmentId);
                output.IncidentTreatmentName = _lookupIncidentTreatment?.Name?.ToString();
            }

		    if (output.IncidentInjury.InjuryClassificationId != null)
            {
                var _lookupInjuryClassification = await _lookup_injuryClassificationRepository.FirstOrDefaultAsync((int)output.IncidentInjury.InjuryClassificationId);
                output.InjuryClassificationName = _lookupInjuryClassification?.Name?.ToString();
            }

		    if (output.IncidentInjury.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentInjury.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentInjuryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuries_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentInjuryDto input)
         {
            var incidentInjury = ObjectMapper.Map<IncidentInjury>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentInjury.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentInjuryRepository.InsertAsync(incidentInjury);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuries_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentInjuryDto input)
         {
            var incidentInjury = await _incidentInjuryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentInjury);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuries_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentInjuryRepository.DeleteAsync(input.Id);
         }

		public async Task<List<dynamic>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
			return await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);


		}
		public async Task<FileDto> GetIncidentInjuriesToExcel(GetAllIncidentInjuriesForExcelInput input)
         {
			
			var filteredIncidentInjuries = _incidentInjuryRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.LTDesignationFk)
						.Include( e => e.BodyPartFk)
						.Include( e => e.InjuryNatureFk)
						.Include( e => e.IncidentTreatmentFk)
						.Include( e => e.InjuryClassificationFk)
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmployeeName.Contains(input.Filter) || e.Organizationname.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeNameFilter),  e => e.EmployeeName == input.EmployeeNameFilter)
						.WhereIf(input.MinSexFilter != null, e => e.Sex >= input.MinSexFilter)
						.WhereIf(input.MaxSexFilter != null, e => e.Sex <= input.MaxSexFilter)
						.WhereIf(input.MinAgeFilter != null, e => e.Age >= input.MinAgeFilter)
						.WhereIf(input.MaxAgeFilter != null, e => e.Age <= input.MaxAgeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationnameFilter),  e => e.Organizationname == input.OrganizationnameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.LTDesignationFk != null && e.LTDesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BodyPartBodyNameFilter), e => e.BodyPartFk != null && e.BodyPartFk.BodyName == input.BodyPartBodyNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryNatureInjuryNatureNameFilter), e => e.InjuryNatureFk != null && e.InjuryNatureFk.InjuryNatureName == input.InjuryNatureInjuryNatureNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryClassificationNameFilter), e => e.InjuryClassificationFk != null && e.InjuryClassificationFk.Name == input.InjuryClassificationNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var query = (from o in filteredIncidentInjuries
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_ltDesignationRepository.GetAll() on o.LTDesignationId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_bodyPartRepository.GetAll() on o.BodyPartId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_injuryNatureRepository.GetAll() on o.InjuryNatureId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         join o6 in _lookup_incidentTreatmentRepository.GetAll() on o.IncidentTreatmentId equals o6.Id into j6
                         from s6 in j6.DefaultIfEmpty()
                         
                         join o7 in _lookup_injuryClassificationRepository.GetAll() on o.InjuryClassificationId equals o7.Id into j7
                         from s7 in j7.DefaultIfEmpty()
                         
                         join o8 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o8.Id into j8
                         from s8 in j8.DefaultIfEmpty()
                         
                         select new GetIncidentInjuryForViewDto() { 
							IncidentInjury = new IncidentInjuryDto
							{
                                EmployeeName = o.EmployeeName,
                                Sex = o.Sex,
                                Age = o.Age,
                                Organizationname = o.Organizationname,
                                Description = o.Description,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	LTDesignationDesignationTitle = s3 == null || s3.DesignationTitle == null ? "" : s3.DesignationTitle.ToString(),
                         	BodyPartBodyName = s4 == null || s4.BodyName == null ? "" : s4.BodyName.ToString(),
                         	InjuryNatureInjuryNatureName = s5 == null || s5.InjuryNatureName == null ? "" : s5.InjuryNatureName.ToString(),
                         	IncidentTreatmentName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                         	InjuryClassificationName = s7 == null || s7.Name == null ? "" : s7.Name.ToString(),
                         	IncidentIncidentName = s8 == null || s8.IncidentName == null ? "" : s8.IncidentName.ToString()
						 });


            var incidentInjuryListDtos = await query.ToListAsync();

            return _incidentInjuriesExcelExporter.ExportToFile(incidentInjuryListDtos);
         }


        [AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
        public async Task<List<IncidentInjuryUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new IncidentInjuryUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
			public async Task<List<IncidentInjuryOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new IncidentInjuryOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
			public async Task<List<IncidentInjuryLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown()
			{
				return await _lookup_ltDesignationRepository.GetAll()
					.Select(ltDesignation => new IncidentInjuryLTDesignationLookupTableDto
					{
						Id = ltDesignation.Id,
						DisplayName = ltDesignation == null || ltDesignation.DesignationTitle == null ? "" : ltDesignation.DesignationTitle.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
			public async Task<List<IncidentInjuryBodyPartLookupTableDto>> GetAllBodyPartForTableDropdown()
			{
				return await _lookup_bodyPartRepository.GetAll()
					.Select(bodyPart => new IncidentInjuryBodyPartLookupTableDto
					{
						Id = bodyPart.Id,
						DisplayName = bodyPart == null || bodyPart.BodyName == null ? "" : bodyPart.BodyName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
			public async Task<List<IncidentInjuryInjuryNatureLookupTableDto>> GetAllInjuryNatureForTableDropdown()
			{
				return await _lookup_injuryNatureRepository.GetAll()
					.Select(injuryNature => new IncidentInjuryInjuryNatureLookupTableDto
					{
						Id = injuryNature.Id,
						DisplayName = injuryNature == null || injuryNature.InjuryNatureName == null ? "" : injuryNature.InjuryNatureName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
			public async Task<List<IncidentInjuryIncidentTreatmentLookupTableDto>> GetAllIncidentTreatmentForTableDropdown()
			{
				return await _lookup_incidentTreatmentRepository.GetAll()
					.Select(incidentTreatment => new IncidentInjuryIncidentTreatmentLookupTableDto
					{
						Id = incidentTreatment.Id,
						DisplayName = incidentTreatment == null || incidentTreatment.Name == null ? "" : incidentTreatment.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
			public async Task<List<IncidentInjuryInjuryClassificationLookupTableDto>> GetAllInjuryClassificationForTableDropdown()
			{
				return await _lookup_injuryClassificationRepository.GetAll()
					.Select(injuryClassification => new IncidentInjuryInjuryClassificationLookupTableDto
					{
						Id = injuryClassification.Id,
						DisplayName = injuryClassification == null || injuryClassification.Name == null ? "" : injuryClassification.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjuries)]
			public async Task<List<IncidentInjuryIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new IncidentInjuryIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
					}).ToListAsync();
			}
							
    }
}