using GRC.WorkManagement;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_Weekdays)]
    public class WeekdaysAppService : GRCAppServiceBase, IWeekdaysAppService
    {
		 private readonly IRepository<Weekday> _weekdayRepository;
		 private readonly IWeekdaysExcelExporter _weekdaysExcelExporter;
		 private readonly IRepository<Project,int> _lookup_projectRepository;
		 

		  public WeekdaysAppService(IRepository<Weekday> weekdayRepository, IWeekdaysExcelExporter weekdaysExcelExporter , IRepository<Project, int> lookup_projectRepository) 
		  {
			_weekdayRepository = weekdayRepository;
			_weekdaysExcelExporter = weekdaysExcelExporter;
			_lookup_projectRepository = lookup_projectRepository;
		
		  }

		 public async Task<PagedResultDto<GetWeekdayForViewDto>> GetAll(GetAllWeekdaysInput input)
         {
			
			var filteredWeekdays = _weekdayRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DayName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DayNameFilter),  e => e.DayName == input.DayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var pagedAndFilteredWeekdays = filteredWeekdays
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var weekdays = from o in pagedAndFilteredWeekdays
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetWeekdayForViewDto() {
							Weekday = new WeekdayDto
							{
                                DayName = o.DayName,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						};

            var totalCount = await filteredWeekdays.CountAsync();

            return new PagedResultDto<GetWeekdayForViewDto>(
                totalCount,
                await weekdays.ToListAsync()
            );
         }
		 
		 public async Task<GetWeekdayForViewDto> GetWeekdayForView(int id)
         {
            var weekday = await _weekdayRepository.GetAsync(id);

            var output = new GetWeekdayForViewDto { Weekday = ObjectMapper.Map<WeekdayDto>(weekday) };

		    if (output.Weekday.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.Weekday.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Edit)]
		 public async Task<GetWeekdayForEditOutput> GetWeekdayForEdit(EntityDto input)
         {
            var weekday = await _weekdayRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetWeekdayForEditOutput {Weekday = ObjectMapper.Map<CreateOrEditWeekdayDto>(weekday)};

		    if (output.Weekday.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.Weekday.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditWeekdayDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Create)]
		 protected virtual async Task Create(CreateOrEditWeekdayDto input)
         {
            var weekday = ObjectMapper.Map<Weekday>(input);

			
			if (AbpSession.TenantId != null)
			{
				weekday.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _weekdayRepository.InsertAsync(weekday);
         }

		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Edit)]
		 protected virtual async Task Update(CreateOrEditWeekdayDto input)
         {
            var weekday = await _weekdayRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, weekday);
         }

		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _weekdayRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetWeekdaysToExcel(GetAllWeekdaysForExcelInput input)
         {
			
			var filteredWeekdays = _weekdayRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DayName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DayNameFilter),  e => e.DayName == input.DayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var query = (from o in filteredWeekdays
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetWeekdayForViewDto() { 
							Weekday = new WeekdayDto
							{
                                DayName = o.DayName,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						 });


            var weekdayListDtos = await query.ToListAsync();

            return _weekdaysExcelExporter.ExportToFile(weekdayListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_Weekdays)]
			public async Task<List<WeekdayProjectLookupTableDto>> GetAllProjectForTableDropdown()
			{
				return await _lookup_projectRepository.GetAll()
					.Select(project => new WeekdayProjectLookupTableDto
					{
						Id = project.Id,
						DisplayName = project == null || project.Name == null ? "" : project.Name.ToString()
					}).ToListAsync();
			}
							
    }
}