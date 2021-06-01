using GRC.LookUps;
					using System.Collections.Generic;
using Abp.Organizations;
					using System.Collections.Generic;
using GRC.Authorization.Users;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ObjectiveManagement.Exporting;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.ObjectiveManagement
{
	[AbpAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesAppService : GRCAppServiceBase, IObjectivesAppService
    {
		 private readonly IRepository<Objective> _objectiveRepository;
		 private readonly IObjectivesExcelExporter _objectivesExcelExporter;
		 private readonly IRepository<ObjectiveLevel,int> _lookup_objectiveLevelRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<LTMonitoringFrequency,int> _lookup_ltMonitoringFrequencyRepository;
		 private readonly IRepository<LTProcess,int> _lookup_ltProcessRepository;
		 

		  public ObjectivesAppService(IRepository<Objective> objectiveRepository, IObjectivesExcelExporter objectivesExcelExporter , IRepository<ObjectiveLevel, int> lookup_objectiveLevelRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<User, long> lookup_userRepository, IRepository<LTMonitoringFrequency, int> lookup_ltMonitoringFrequencyRepository, IRepository<LTProcess, int> lookup_ltProcessRepository) 
		  {
			_objectiveRepository = objectiveRepository;
			_objectivesExcelExporter = objectivesExcelExporter;
			_lookup_objectiveLevelRepository = lookup_objectiveLevelRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_userRepository = lookup_userRepository;
		_lookup_ltMonitoringFrequencyRepository = lookup_ltMonitoringFrequencyRepository;
		_lookup_ltProcessRepository = lookup_ltProcessRepository;
		
		  }

		 public async Task<PagedResultDto<GetObjectiveForViewDto>> GetAll(GetAllObjectivesInput input)
         {
			
			var filteredObjectives = _objectiveRepository.GetAll()
						.Include( e => e.ObjectiveLevelFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.UserFk)
						.Include( e => e.MonitoringFrequencyFk)
						.Include( e => e.ProcessFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.Score.Contains(input.Filter) || e.ObjectivePeriod.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.IsArchieveFilter > -1,  e => (input.IsArchieveFilter == 1 && e.IsArchieve) || (input.IsArchieveFilter == 0 && !e.IsArchieve) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter),  e => e.Score == input.ScoreFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectivePeriodFilter),  e => e.ObjectivePeriod == input.ObjectivePeriodFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveLevelLevelNameFilter), e => e.ObjectiveLevelFk != null && e.ObjectiveLevelFk.LevelName == input.ObjectiveLevelLevelNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTMonitoringFrequencyFrequencyNameFilter), e => e.MonitoringFrequencyFk != null && e.MonitoringFrequencyFk.FrequencyName == input.LTMonitoringFrequencyFrequencyNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTProcessProcessNameFilter), e => e.ProcessFk != null && e.ProcessFk.ProcessName == input.LTProcessProcessNameFilter);

			var pagedAndFilteredObjectives = filteredObjectives
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var objectives = from o in pagedAndFilteredObjectives
                         join o1 in _lookup_objectiveLevelRepository.GetAll() on o.ObjectiveLevelId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_userRepository.GetAll() on o.UserId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_ltMonitoringFrequencyRepository.GetAll() on o.MonitoringFrequencyId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_ltProcessRepository.GetAll() on o.ProcessId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         select new GetObjectiveForViewDto() {
							Objective = new ObjectiveDto
							{
                                Description = o.Description,
                                IsArchieve = o.IsArchieve,
                                Score = o.Score,
                                ObjectivePeriod = o.ObjectivePeriod,
                                Id = o.Id
							},
                         	ObjectiveLevelLevelName = s1 == null || s1.LevelName == null ? "" : s1.LevelName.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	UserName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                         	LTMonitoringFrequencyFrequencyName = s4 == null || s4.FrequencyName == null ? "" : s4.FrequencyName.ToString(),
                         	LTProcessProcessName = s5 == null || s5.ProcessName == null ? "" : s5.ProcessName.ToString()
						};

            var totalCount = await filteredObjectives.CountAsync();

            return new PagedResultDto<GetObjectiveForViewDto>(
                totalCount,
                await objectives.ToListAsync()
            );
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Objectives_Edit)]
		 public async Task<GetObjectiveForEditOutput> GetObjectiveForEdit(EntityDto input)
         {
            var objective = await _objectiveRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetObjectiveForEditOutput {Objective = ObjectMapper.Map<CreateOrEditObjectiveDto>(objective)};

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

		    if (output.Objective.MonitoringFrequencyId != null)
            {
                var _lookupLTMonitoringFrequency = await _lookup_ltMonitoringFrequencyRepository.FirstOrDefaultAsync((int)output.Objective.MonitoringFrequencyId);
                output.LTMonitoringFrequencyFrequencyName = _lookupLTMonitoringFrequency?.FrequencyName?.ToString();
            }

		    if (output.Objective.ProcessId != null)
            {
                var _lookupLTProcess = await _lookup_ltProcessRepository.FirstOrDefaultAsync((int)output.Objective.ProcessId);
                output.LTProcessProcessName = _lookupLTProcess?.ProcessName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditObjectiveDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Objectives_Create)]
		 protected virtual async Task Create(CreateOrEditObjectiveDto input)
         {
            var objective = ObjectMapper.Map<Objective>(input);

			
			if (AbpSession.TenantId != null)
			{
				objective.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _objectiveRepository.InsertAsync(objective);
         }

		 [AbpAuthorize(AppPermissions.Pages_Objectives_Edit)]
		 protected virtual async Task Update(CreateOrEditObjectiveDto input)
         {
            var objective = await _objectiveRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, objective);
         }

		 [AbpAuthorize(AppPermissions.Pages_Objectives_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _objectiveRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetObjectivesToExcel(GetAllObjectivesForExcelInput input)
         {
			
			var filteredObjectives = _objectiveRepository.GetAll()
						.Include( e => e.ObjectiveLevelFk)
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.UserFk)
						.Include( e => e.MonitoringFrequencyFk)
						.Include( e => e.ProcessFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.Score.Contains(input.Filter) || e.ObjectivePeriod.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.IsArchieveFilter > -1,  e => (input.IsArchieveFilter == 1 && e.IsArchieve) || (input.IsArchieveFilter == 0 && !e.IsArchieve) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter),  e => e.Score == input.ScoreFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectivePeriodFilter),  e => e.ObjectivePeriod == input.ObjectivePeriodFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveLevelLevelNameFilter), e => e.ObjectiveLevelFk != null && e.ObjectiveLevelFk.LevelName == input.ObjectiveLevelLevelNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTMonitoringFrequencyFrequencyNameFilter), e => e.MonitoringFrequencyFk != null && e.MonitoringFrequencyFk.FrequencyName == input.LTMonitoringFrequencyFrequencyNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTProcessProcessNameFilter), e => e.ProcessFk != null && e.ProcessFk.ProcessName == input.LTProcessProcessNameFilter);

			var query = (from o in filteredObjectives
                         join o1 in _lookup_objectiveLevelRepository.GetAll() on o.ObjectiveLevelId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_userRepository.GetAll() on o.UserId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_ltMonitoringFrequencyRepository.GetAll() on o.MonitoringFrequencyId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_ltProcessRepository.GetAll() on o.ProcessId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         select new GetObjectiveForViewDto() { 
							Objective = new ObjectiveDto
							{
                                Description = o.Description,
                                IsArchieve = o.IsArchieve,
                                Score = o.Score,
                                ObjectivePeriod = o.ObjectivePeriod,
                                Id = o.Id
							},
                         	ObjectiveLevelLevelName = s1 == null || s1.LevelName == null ? "" : s1.LevelName.ToString(),
                         	OrganizationUnitDisplayName = s2 == null || s2.DisplayName == null ? "" : s2.DisplayName.ToString(),
                         	UserName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                         	LTMonitoringFrequencyFrequencyName = s4 == null || s4.FrequencyName == null ? "" : s4.FrequencyName.ToString(),
                         	LTProcessProcessName = s5 == null || s5.ProcessName == null ? "" : s5.ProcessName.ToString()
						 });


            var objectiveListDtos = await query.ToListAsync();

            return _objectivesExcelExporter.ExportToFile(objectiveListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_Objectives)]
			public async Task<List<ObjectiveObjectiveLevelLookupTableDto>> GetAllObjectiveLevelForTableDropdown()
			{
				return await _lookup_objectiveLevelRepository.GetAll()
					.Select(objectiveLevel => new ObjectiveObjectiveLevelLookupTableDto
					{
						Id = objectiveLevel.Id,
						DisplayName = objectiveLevel == null || objectiveLevel.LevelName == null ? "" : objectiveLevel.LevelName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Objectives)]
			public async Task<List<ObjectiveOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new ObjectiveOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Objectives)]
			public async Task<List<ObjectiveUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new ObjectiveUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Objectives)]
			public async Task<List<ObjectiveLTMonitoringFrequencyLookupTableDto>> GetAllLTMonitoringFrequencyForTableDropdown()
			{
				return await _lookup_ltMonitoringFrequencyRepository.GetAll()
					.Select(ltMonitoringFrequency => new ObjectiveLTMonitoringFrequencyLookupTableDto
					{
						Id = ltMonitoringFrequency.Id,
						DisplayName = ltMonitoringFrequency == null || ltMonitoringFrequency.FrequencyName == null ? "" : ltMonitoringFrequency.FrequencyName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Objectives)]
			public async Task<List<ObjectiveLTProcessLookupTableDto>> GetAllLTProcessForTableDropdown()
			{
				return await _lookup_ltProcessRepository.GetAll()
					.Select(ltProcess => new ObjectiveLTProcessLookupTableDto
					{
						Id = ltProcess.Id,
						DisplayName = ltProcess == null || ltProcess.ProcessName == null ? "" : ltProcess.ProcessName.ToString()
					}).ToListAsync();
			}
							
    }
}