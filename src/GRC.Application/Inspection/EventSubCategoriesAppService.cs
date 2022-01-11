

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

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_EventSubCategories)]
    public class EventSubCategoriesAppService : GRCAppServiceBase, IEventSubCategoriesAppService
    {
		 private readonly IRepository<EventSubCategory> _eventSubCategoryRepository;
		 private readonly IEventSubCategoriesExcelExporter _eventSubCategoriesExcelExporter;
		 

		  public EventSubCategoriesAppService(IRepository<EventSubCategory> eventSubCategoryRepository, IEventSubCategoriesExcelExporter eventSubCategoriesExcelExporter ) 
		  {
			_eventSubCategoryRepository = eventSubCategoryRepository;
			_eventSubCategoriesExcelExporter = eventSubCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetEventSubCategoryForViewDto>> GetAll(GetAllEventSubCategoriesInput input)
         {
			
			var filteredEventSubCategories = _eventSubCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SubCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SubCategoryFilter),  e => e.SubCategory == input.SubCategoryFilter)
						.WhereIf(input.MinEventIdFilter != null, e => e.EventId >= input.MinEventIdFilter)
						.WhereIf(input.MaxEventIdFilter != null, e => e.EventId <= input.MaxEventIdFilter);

			var pagedAndFilteredEventSubCategories = filteredEventSubCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var eventSubCategories = from o in pagedAndFilteredEventSubCategories
                         select new GetEventSubCategoryForViewDto() {
							EventSubCategory = new EventSubCategoryDto
							{
                                SubCategory = o.SubCategory,
                                EventId = o.EventId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredEventSubCategories.CountAsync();

            return new PagedResultDto<GetEventSubCategoryForViewDto>(
                totalCount,
                await eventSubCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetEventSubCategoryForViewDto> GetEventSubCategoryForView(int id)
         {
            var eventSubCategory = await _eventSubCategoryRepository.GetAsync(id);

            var output = new GetEventSubCategoryForViewDto { EventSubCategory = ObjectMapper.Map<EventSubCategoryDto>(eventSubCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_EventSubCategories_Edit)]
		 public async Task<GetEventSubCategoryForEditOutput> GetEventSubCategoryForEdit(EntityDto input)
         {
            var eventSubCategory = await _eventSubCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetEventSubCategoryForEditOutput {EventSubCategory = ObjectMapper.Map<CreateOrEditEventSubCategoryDto>(eventSubCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditEventSubCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_EventSubCategories_Create)]
		 protected virtual async Task Create(CreateOrEditEventSubCategoryDto input)
         {
            var eventSubCategory = ObjectMapper.Map<EventSubCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				eventSubCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _eventSubCategoryRepository.InsertAsync(eventSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_EventSubCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditEventSubCategoryDto input)
         {
            var eventSubCategory = await _eventSubCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, eventSubCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_EventSubCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _eventSubCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetEventSubCategoriesToExcel(GetAllEventSubCategoriesForExcelInput input)
         {
			
			var filteredEventSubCategories = _eventSubCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SubCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SubCategoryFilter),  e => e.SubCategory == input.SubCategoryFilter)
						.WhereIf(input.MinEventIdFilter != null, e => e.EventId >= input.MinEventIdFilter)
						.WhereIf(input.MaxEventIdFilter != null, e => e.EventId <= input.MaxEventIdFilter);

			var query = (from o in filteredEventSubCategories
                         select new GetEventSubCategoryForViewDto() { 
							EventSubCategory = new EventSubCategoryDto
							{
                                SubCategory = o.SubCategory,
                                EventId = o.EventId,
                                Id = o.Id
							}
						 });


            var eventSubCategoryListDtos = await query.ToListAsync();

            return _eventSubCategoriesExcelExporter.ExportToFile(eventSubCategoryListDtos);
         }


    }
}