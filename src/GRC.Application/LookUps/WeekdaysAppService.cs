

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.LookUps.Exporting;
//using GRC.LookUps.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.LookUps
//{
//	[AbpAuthorize(AppPermissions.Pages_Weekdays)]
//    public class WeekdaysAppService : GRCAppServiceBase, IWeekdaysAppService
//    {
//		 private readonly IRepository<Weekday> _weekdayRepository;
//		 private readonly IWeekdaysExcelExporter _weekdaysExcelExporter;
		 

//		  public WeekdaysAppService(IRepository<Weekday> weekdayRepository, IWeekdaysExcelExporter weekdaysExcelExporter ) 
//		  {
//			_weekdayRepository = weekdayRepository;
//			_weekdaysExcelExporter = weekdaysExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetWeekdayForViewDto>> GetAll(GetAllWeekdaysInput input)
//         {
			
//			var filteredWeekdays = _weekdayRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DayName.Contains(input.Filter) || e.ModuleName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DayNameFilter),  e => e.DayName == input.DayNameFilter)
//						.WhereIf(input.MinMasterRecordIdFilter != null, e => e.MasterRecordId >= input.MinMasterRecordIdFilter)
//						.WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId <= input.MaxMasterRecordIdFilter)
//						.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
//						.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter),  e => e.ModuleName == input.ModuleNameFilter)
//						.WhereIf(input.MinDayIdFilter != null, e => e.DayId >= input.MinDayIdFilter)
//						.WhereIf(input.MaxDayIdFilter != null, e => e.DayId <= input.MaxDayIdFilter);

//			var pagedAndFilteredWeekdays = filteredWeekdays
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var weekdays = from o in pagedAndFilteredWeekdays
//                         select new GetWeekdayForViewDto() {
//							Weekday = new WeekdayDto
//							{
//                                DayName = o.DayName,
//                                MasterRecordId = o.MasterRecordId,
//                                ModuleId = o.ModuleId,
//                                ModuleName = o.ModuleName,
//                                DayId = o.DayId,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredWeekdays.CountAsync();

//            return new PagedResultDto<GetWeekdayForViewDto>(
//                totalCount,
//                await weekdays.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetWeekdayForViewDto> GetWeekdayForView(int id)
//         {
//            var weekday = await _weekdayRepository.GetAsync(id);

//            var output = new GetWeekdayForViewDto { Weekday = ObjectMapper.Map<WeekdayDto>(weekday) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Edit)]
//		 public async Task<GetWeekdayForEditOutput> GetWeekdayForEdit(EntityDto input)
//         {
//            var weekday = await _weekdayRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetWeekdayForEditOutput {Weekday = ObjectMapper.Map<CreateOrEditWeekdayDto>(weekday)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditWeekdayDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Create)]
//		 protected virtual async Task Create(CreateOrEditWeekdayDto input)
//         {
//            var weekday = ObjectMapper.Map<Weekday>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				weekday.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _weekdayRepository.InsertAsync(weekday);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Edit)]
//		 protected virtual async Task Update(CreateOrEditWeekdayDto input)
//         {
//            var weekday = await _weekdayRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, weekday);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Weekdays_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _weekdayRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetWeekdaysToExcel(GetAllWeekdaysForExcelInput input)
//         {
			
//			var filteredWeekdays = _weekdayRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DayName.Contains(input.Filter) || e.ModuleName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DayNameFilter),  e => e.DayName == input.DayNameFilter)
//						.WhereIf(input.MinMasterRecordIdFilter != null, e => e.MasterRecordId >= input.MinMasterRecordIdFilter)
//						.WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId <= input.MaxMasterRecordIdFilter)
//						.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
//						.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter),  e => e.ModuleName == input.ModuleNameFilter)
//						.WhereIf(input.MinDayIdFilter != null, e => e.DayId >= input.MinDayIdFilter)
//						.WhereIf(input.MaxDayIdFilter != null, e => e.DayId <= input.MaxDayIdFilter);

//			var query = (from o in filteredWeekdays
//                         select new GetWeekdayForViewDto() { 
//							Weekday = new WeekdayDto
//							{
//                                DayName = o.DayName,
//                                MasterRecordId = o.MasterRecordId,
//                                ModuleId = o.ModuleId,
//                                ModuleName = o.ModuleName,
//                                DayId = o.DayId,
//                                Id = o.Id
//							}
//						 });


//            var weekdayListDtos = await query.ToListAsync();

//            return _weekdaysExcelExporter.ExportToFile(weekdayListDtos);
//         }


//    }
//}