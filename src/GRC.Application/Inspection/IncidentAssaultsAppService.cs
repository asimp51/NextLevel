using GRC.Authorization.Users;
					using System.Collections.Generic;
using Abp.Organizations;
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
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Inspection
{
    public class IncidentAssaultsAppService : GRCAppServiceBase, IIncidentAssaultsAppService
    {
		 private readonly IRepository<IncidentAssault> _incidentAssaultRepository;
		 private readonly IIncidentAssaultsExcelExporter _incidentAssaultsExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;


		public IncidentAssaultsAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<IncidentAssault> incidentAssaultRepository, IIncidentAssaultsExcelExporter incidentAssaultsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<Incident, int> lookup_incidentRepository) 
		  {
			_incidentAssaultRepository = incidentAssaultRepository;
			_incidentAssaultsExcelExporter = incidentAssaultsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_incidentRepository = lookup_incidentRepository;
			_storeProcedureRepository = storeProcedureRepository;


		  }

		 public async Task<PagedResultDto<GetIncidentAssaultForViewDto>> GetAll(GetAllIncidentAssaultsInput input)
         {
			
			var filteredIncidentAssaults = _incidentAssaultRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var pagedAndFilteredIncidentAssaults = filteredIncidentAssaults
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentAssaults = from o in pagedAndFilteredIncidentAssaults
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetIncidentAssaultForViewDto() {
							IncidentAssault = new IncidentAssaultDto
							{
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	IncidentIncidentName = s3 == null || s3.IncidentName == null ? "" : s3.IncidentName.ToString()
						};

            var totalCount = await filteredIncidentAssaults.CountAsync();

            return new PagedResultDto<GetIncidentAssaultForViewDto>(
                totalCount,
                await incidentAssaults.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentAssaultForViewDto> GetIncidentAssaultForView(int id)
         {
            var incidentAssault = await _incidentAssaultRepository.GetAsync(id);

            var output = new GetIncidentAssaultForViewDto { IncidentAssault = ObjectMapper.Map<IncidentAssaultDto>(incidentAssault) };

		    if (output.IncidentAssault.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentAssault.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.IncidentAssault.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.IncidentAssault.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.IncidentAssault.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentAssault.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }
        public async Task<List<CreateOrEditIncidentAssaultDto>> GetAssaults(int incidentId)
        {
            return ObjectMapper.Map<List<CreateOrEditIncidentAssaultDto>>(await _incidentAssaultRepository.GetAll().Where(c => c.IncidentId == incidentId).ToListAsync());

        }
        public async Task<GetIncidentAssaultForEditOutput> GetIncidentAssaultForEdit(EntityDto input)
         {
            var incidentAssault = await _incidentAssaultRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentAssaultForEditOutput {IncidentAssault = ObjectMapper.Map<CreateOrEditIncidentAssaultDto>(incidentAssault)};

		    if (output.IncidentAssault != null && output.IncidentAssault.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentAssault.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.IncidentAssault != null && output.IncidentAssault.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.IncidentAssault.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.IncidentAssault != null && output.IncidentAssault.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentAssault.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentAssaultDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 protected virtual async Task Create(CreateOrEditIncidentAssaultDto input)
         {
            var incidentAssault = ObjectMapper.Map<IncidentAssault>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentAssault.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentAssaultRepository.InsertAsync(incidentAssault);
         }

		 protected virtual async Task Update(CreateOrEditIncidentAssaultDto input)
         {
            var incidentAssault = await _incidentAssaultRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentAssault);
         }

         public async Task Delete(EntityDto input)
         {
            await _incidentAssaultRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentAssaultsToExcel(GetAllIncidentAssaultsForExcelInput input)
         {
			
			var filteredIncidentAssaults = _incidentAssaultRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var query = (from o in filteredIncidentAssaults
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetIncidentAssaultForViewDto() { 
							IncidentAssault = new IncidentAssaultDto
							{
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	IncidentIncidentName = s3 == null || s3.IncidentName == null ? "" : s3.IncidentName.ToString()
						 });


            var incidentAssaultListDtos = await query.ToListAsync();

            return _incidentAssaultsExcelExporter.ExportToFile(incidentAssaultListDtos);
         }


			public async Task<List<IncidentAssaultUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new IncidentAssaultUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
					}).ToListAsync();
			}

		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);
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

		public async Task<List<IncidentAssaultOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new IncidentAssaultOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}
							
			public async Task<List<IncidentAssaultIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new IncidentAssaultIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
					}).ToListAsync();
			}
							
    }
}