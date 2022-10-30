using GRC.WorkManagement;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.WorkManagement.Exporting;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.WorkManagement
{
	[AbpAuthorize(AppPermissions.Pages_CalenderEvents)]
    public class CalenderEventsAppService : GRCAppServiceBase, ICalenderEventsAppService
    {
		 private readonly IRepository<CalenderEvent> _calenderEventRepository;
		 private readonly ICalenderEventsExcelExporter _calenderEventsExcelExporter;
		 private readonly IRepository<Project,int> _lookup_projectRepository;
		 

		  public CalenderEventsAppService(IRepository<CalenderEvent> calenderEventRepository, ICalenderEventsExcelExporter calenderEventsExcelExporter , IRepository<Project, int> lookup_projectRepository) 
		  {
			_calenderEventRepository = calenderEventRepository;
			_calenderEventsExcelExporter = calenderEventsExcelExporter;
			_lookup_projectRepository = lookup_projectRepository;
		
		  }

		 public async Task<PagedResultDto<GetCalenderEventForViewDto>> GetAll(GetAllCalenderEventsInput input)
         {
			
			var filteredCalenderEvents = _calenderEventRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.title.Contains(input.Filter) || e.description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.titleFilter),  e => e.title == input.titleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.descriptionFilter),  e => e.description == input.descriptionFilter)
						.WhereIf(input.Minevent_startFilter != null, e => e.event_start >= input.Minevent_startFilter)
						.WhereIf(input.Maxevent_startFilter != null, e => e.event_start <= input.Maxevent_startFilter)
						.WhereIf(input.Minevent_endFilter != null, e => e.event_end >= input.Minevent_endFilter)
						.WhereIf(input.Maxevent_endFilter != null, e => e.event_end <= input.Maxevent_endFilter)
						.WhereIf(input.all_dayFilter > -1,  e => (input.all_dayFilter == 1 && e.all_day) || (input.all_dayFilter == 0 && !e.all_day) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var pagedAndFilteredCalenderEvents = filteredCalenderEvents
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var calenderEvents = from o in pagedAndFilteredCalenderEvents
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetCalenderEventForViewDto() {
							CalenderEvent = new CalenderEventDto
							{
                                title = o.title,
                                description = o.description,
                                event_start = o.event_start,
                                event_end = o.event_end,
                                all_day = o.all_day,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						};

            var totalCount = await filteredCalenderEvents.CountAsync();

            return new PagedResultDto<GetCalenderEventForViewDto>(
                totalCount,
                await calenderEvents.ToListAsync()
            );
         }
		 
		 public async Task<GetCalenderEventForViewDto> GetCalenderEventForView(int id)
         {
            var calenderEvent = await _calenderEventRepository.GetAsync(id);

            var output = new GetCalenderEventForViewDto { CalenderEvent = ObjectMapper.Map<CalenderEventDto>(calenderEvent) };

		    if (output.CalenderEvent.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.CalenderEvent.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_CalenderEvents_Edit)]
		 public async Task<GetCalenderEventForEditOutput> GetCalenderEventForEdit(EntityDto input)
         {
            var calenderEvent = await _calenderEventRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetCalenderEventForEditOutput {CalenderEvent = ObjectMapper.Map<CreateOrEditCalenderEventDto>(calenderEvent)};

		    if (output.CalenderEvent.ProjectId != null)
            {
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.CalenderEvent.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditCalenderEventDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_CalenderEvents_Create)]
		 protected virtual async Task Create(CreateOrEditCalenderEventDto input)
         {
            var calenderEvent = ObjectMapper.Map<CalenderEvent>(input);

			
			if (AbpSession.TenantId != null)
			{
				calenderEvent.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _calenderEventRepository.InsertAsync(calenderEvent);
         }

		 [AbpAuthorize(AppPermissions.Pages_CalenderEvents_Edit)]
		 protected virtual async Task Update(CreateOrEditCalenderEventDto input)
         {
            var calenderEvent = await _calenderEventRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, calenderEvent);
         }

		 [AbpAuthorize(AppPermissions.Pages_CalenderEvents_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _calenderEventRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetCalenderEventsToExcel(GetAllCalenderEventsForExcelInput input)
         {
			
			var filteredCalenderEvents = _calenderEventRepository.GetAll()
						.Include( e => e.ProjectFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.title.Contains(input.Filter) || e.description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.titleFilter),  e => e.title == input.titleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.descriptionFilter),  e => e.description == input.descriptionFilter)
						.WhereIf(input.Minevent_startFilter != null, e => e.event_start >= input.Minevent_startFilter)
						.WhereIf(input.Maxevent_startFilter != null, e => e.event_start <= input.Maxevent_startFilter)
						.WhereIf(input.Minevent_endFilter != null, e => e.event_end >= input.Minevent_endFilter)
						.WhereIf(input.Maxevent_endFilter != null, e => e.event_end <= input.Maxevent_endFilter)
						.WhereIf(input.all_dayFilter > -1,  e => (input.all_dayFilter == 1 && e.all_day) || (input.all_dayFilter == 0 && !e.all_day) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

			var query = (from o in filteredCalenderEvents
                         join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetCalenderEventForViewDto() { 
							CalenderEvent = new CalenderEventDto
							{
                                title = o.title,
                                description = o.description,
                                event_start = o.event_start,
                                event_end = o.event_end,
                                all_day = o.all_day,
                                Id = o.Id
							},
                         	ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						 });


            var calenderEventListDtos = await query.ToListAsync();

            return _calenderEventsExcelExporter.ExportToFile(calenderEventListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_CalenderEvents)]
			public async Task<List<CalenderEventProjectLookupTableDto>> GetAllProjectForTableDropdown()
			{
				return await _lookup_projectRepository.GetAll()
					.Select(project => new CalenderEventProjectLookupTableDto
					{
						Id = project.Id,
						DisplayName = project == null || project.Name == null ? "" : project.Name.ToString()
					}).ToListAsync();
			}
							
    }
}