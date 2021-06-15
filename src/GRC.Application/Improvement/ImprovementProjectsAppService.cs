using GRC.LookUps;
					using System.Collections.Generic;
using GRC.Authorization.Users;
					using System.Collections.Generic;
using Abp.Organizations;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Improvement.Exporting;
using GRC.Improvement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Improvement
{
	[AbpAuthorize(AppPermissions.Pages_ImprovementProjects)]
    public class ImprovementProjectsAppService : GRCAppServiceBase, IImprovementProjectsAppService
    {
		 private readonly IRepository<ImprovementProject> _improvementProjectRepository;
		 private readonly IImprovementProjectsExcelExporter _improvementProjectsExcelExporter;
		 private readonly IRepository<TblTeam,int> _lookup_tblTeamRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 

		  public ImprovementProjectsAppService(IRepository<ImprovementProject> improvementProjectRepository, IImprovementProjectsExcelExporter improvementProjectsExcelExporter , IRepository<TblTeam, int> lookup_tblTeamRepository, IRepository<User, long> lookup_userRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository) 
		  {
			_improvementProjectRepository = improvementProjectRepository;
			_improvementProjectsExcelExporter = improvementProjectsExcelExporter;
			_lookup_tblTeamRepository = lookup_tblTeamRepository;
		_lookup_userRepository = lookup_userRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		
		  }

		 public async Task<PagedResultDto<GetImprovementProjectForViewDto>> GetAll(GetAllImprovementProjectsInput input)
         {
			
			var filteredImprovementProjects = _improvementProjectRepository.GetAll()
						.Include( e => e.TeamFk)
						.Include( e => e.ProjectManagerFk)
						.Include( e => e.ProjectApproverFk)
						.Include( e => e.DepartmentFk)
						.Include( e => e.ResponsibilityFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
						.WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
						.WhereIf(input.MinBudgetFilter != null, e => e.Budget >= input.MinBudgetFilter)
						.WhereIf(input.MaxBudgetFilter != null, e => e.Budget <= input.MaxBudgetFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
						.WhereIf(input.IsApprovedFilter > -1,  e => (input.IsApprovedFilter == 1 && e.IsApproved) || (input.IsApprovedFilter == 0 && !e.IsApproved) )
						.WhereIf(input.IsTeamFilter > -1,  e => (input.IsTeamFilter == 1 && e.IsTeam) || (input.IsTeamFilter == 0 && !e.IsTeam) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TeamFk != null && e.TeamFk.TeamName == input.TblTeamTeamNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.ProjectManagerFk != null && e.ProjectManagerFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ProjectApproverFk != null && e.ProjectApproverFk.Name == input.UserName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.DepartmentFk != null && e.DepartmentFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.ResponsibilityFk != null && e.ResponsibilityFk.Name == input.UserName3Filter);

			var pagedAndFilteredImprovementProjects = filteredImprovementProjects
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var improvementProjects = from o in pagedAndFilteredImprovementProjects
                         join o1 in _lookup_tblTeamRepository.GetAll() on o.TeamId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.ProjectManagerId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_userRepository.GetAll() on o.ProjectApproverId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_organizationUnitRepository.GetAll() on o.DepartmentId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_userRepository.GetAll() on o.ResponsibilityId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         select new GetImprovementProjectForViewDto() {
							ImprovementProject = new ImprovementProjectDto
							{
                                Title = o.Title,
                                FilePath = o.FilePath,
                                Description = o.Description,
                                Status = o.Status,
                                Priority = o.Priority,
                                Budget = o.Budget,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Progress = o.Progress,
                                IsApproved = o.IsApproved,
                                IsTeam = o.IsTeam,
                                Id = o.Id
							},
                         	TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                         	UserName2 = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                         	OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),
                         	UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString()
						};

            var totalCount = await filteredImprovementProjects.CountAsync();

            return new PagedResultDto<GetImprovementProjectForViewDto>(
                totalCount,
                await improvementProjects.ToListAsync()
            );
         }
		 
		 public async Task<GetImprovementProjectForViewDto> GetImprovementProjectForView(int id)
         {
            var improvementProject = await _improvementProjectRepository.GetAsync(id);

            var output = new GetImprovementProjectForViewDto { ImprovementProject = ObjectMapper.Map<ImprovementProjectDto>(improvementProject) };

		    if (output.ImprovementProject.TeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.ImprovementProject.TeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }

		    if (output.ImprovementProject.ProjectManagerId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ImprovementProject.ProjectManagerId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ImprovementProject.ProjectApproverId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ImprovementProject.ProjectApproverId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

		    if (output.ImprovementProject.DepartmentId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ImprovementProject.DepartmentId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.ImprovementProject.ResponsibilityId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ImprovementProject.ResponsibilityId);
                output.UserName3 = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ImprovementProjects_Edit)]
		 public async Task<GetImprovementProjectForEditOutput> GetImprovementProjectForEdit(EntityDto input)
         {
            var improvementProject = await _improvementProjectRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetImprovementProjectForEditOutput {ImprovementProject = ObjectMapper.Map<CreateOrEditImprovementProjectDto>(improvementProject)};

		    if (output.ImprovementProject.TeamId != null)
            {
                var _lookupTblTeam = await _lookup_tblTeamRepository.FirstOrDefaultAsync((int)output.ImprovementProject.TeamId);
                output.TblTeamTeamName = _lookupTblTeam?.TeamName?.ToString();
            }

		    if (output.ImprovementProject.ProjectManagerId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ImprovementProject.ProjectManagerId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ImprovementProject.ProjectApproverId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ImprovementProject.ProjectApproverId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

		    if (output.ImprovementProject.DepartmentId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ImprovementProject.DepartmentId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.ImprovementProject.ResponsibilityId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ImprovementProject.ResponsibilityId);
                output.UserName3 = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditImprovementProjectDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ImprovementProjects_Create)]
		 protected virtual async Task Create(CreateOrEditImprovementProjectDto input)
         {
            var improvementProject = ObjectMapper.Map<ImprovementProject>(input);

			
			if (AbpSession.TenantId != null)
			{
				improvementProject.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _improvementProjectRepository.InsertAsync(improvementProject);
         }

		 [AbpAuthorize(AppPermissions.Pages_ImprovementProjects_Edit)]
		 protected virtual async Task Update(CreateOrEditImprovementProjectDto input)
         {
            var improvementProject = await _improvementProjectRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, improvementProject);
         }

		 [AbpAuthorize(AppPermissions.Pages_ImprovementProjects_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _improvementProjectRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetImprovementProjectsToExcel(GetAllImprovementProjectsForExcelInput input)
         {
			
			var filteredImprovementProjects = _improvementProjectRepository.GetAll()
						.Include( e => e.TeamFk)
						.Include( e => e.ProjectManagerFk)
						.Include( e => e.ProjectApproverFk)
						.Include( e => e.DepartmentFk)
						.Include( e => e.ResponsibilityFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
						.WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
						.WhereIf(input.MinBudgetFilter != null, e => e.Budget >= input.MinBudgetFilter)
						.WhereIf(input.MaxBudgetFilter != null, e => e.Budget <= input.MaxBudgetFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
						.WhereIf(input.IsApprovedFilter > -1,  e => (input.IsApprovedFilter == 1 && e.IsApproved) || (input.IsApprovedFilter == 0 && !e.IsApproved) )
						.WhereIf(input.IsTeamFilter > -1,  e => (input.IsTeamFilter == 1 && e.IsTeam) || (input.IsTeamFilter == 0 && !e.IsTeam) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblTeamTeamNameFilter), e => e.TeamFk != null && e.TeamFk.TeamName == input.TblTeamTeamNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.ProjectManagerFk != null && e.ProjectManagerFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ProjectApproverFk != null && e.ProjectApproverFk.Name == input.UserName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.DepartmentFk != null && e.DepartmentFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.ResponsibilityFk != null && e.ResponsibilityFk.Name == input.UserName3Filter);

			var query = (from o in filteredImprovementProjects
                         join o1 in _lookup_tblTeamRepository.GetAll() on o.TeamId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.ProjectManagerId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_userRepository.GetAll() on o.ProjectApproverId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_organizationUnitRepository.GetAll() on o.DepartmentId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_userRepository.GetAll() on o.ResponsibilityId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         select new GetImprovementProjectForViewDto() { 
							ImprovementProject = new ImprovementProjectDto
							{
                                Title = o.Title,
                                FilePath = o.FilePath,
                                Description = o.Description,
                                Status = o.Status,
                                Priority = o.Priority,
                                Budget = o.Budget,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Progress = o.Progress,
                                IsApproved = o.IsApproved,
                                IsTeam = o.IsTeam,
                                Id = o.Id
							},
                         	TblTeamTeamName = s1 == null || s1.TeamName == null ? "" : s1.TeamName.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                         	UserName2 = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                         	OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),
                         	UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString()
						 });


            var improvementProjectListDtos = await query.ToListAsync();

            return _improvementProjectsExcelExporter.ExportToFile(improvementProjectListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_ImprovementProjects)]
			public async Task<List<ImprovementProjectTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown()
			{
				return await _lookup_tblTeamRepository.GetAll()
					.Select(tblTeam => new ImprovementProjectTblTeamLookupTableDto
					{
						Id = tblTeam.Id,
						DisplayName = tblTeam == null || tblTeam.TeamName == null ? "" : tblTeam.TeamName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_ImprovementProjects)]
			public async Task<List<ImprovementProjectUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new ImprovementProjectUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_ImprovementProjects)]
			public async Task<List<ImprovementProjectOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new ImprovementProjectOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}
							
    }
}