

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MRM.Exporting;
using GRC.MRM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.MRM
{
	[AbpAuthorize(AppPermissions.Pages_ManagementReviews)]
    public class ManagementReviewsAppService : GRCAppServiceBase, IManagementReviewsAppService
    {
		 private readonly IRepository<ManagementReview> _managementReviewRepository;
		 private readonly IManagementReviewsExcelExporter _managementReviewsExcelExporter;
		private readonly IRepository<AgendaMinute> _agendaMinuteRepository;
		private readonly IRepository<AgendaTask> _agendaTaskRepository;
		private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;
		private readonly IRepository<ManagementReviewParticipant> _managementReviewParticipantRepository;


		public ManagementReviewsAppService(IRepository<AgendaTask> agendaTaskRepository,IRepository<ManagementReviewParticipant> managementReviewParticipantRepository,IRepository<ManagementReviewAgenda> managementReviewAgendaRepository,IRepository<AgendaMinute> agendaMinuteRepository,IRepository<ManagementReview> managementReviewRepository, IManagementReviewsExcelExporter managementReviewsExcelExporter ) 
		  {
			_managementReviewRepository = managementReviewRepository;
			_managementReviewsExcelExporter = managementReviewsExcelExporter;
			_agendaMinuteRepository = agendaMinuteRepository;
			_agendaTaskRepository = agendaTaskRepository;
			_managementReviewAgendaRepository = managementReviewAgendaRepository;
			_managementReviewParticipantRepository = managementReviewParticipantRepository;


		  }

		 public async Task<PagedResultDto<GetManagementReviewForViewDto>> GetAll(GetAllManagementReviewsInput input)
         {
			
			var filteredManagementReviews = _managementReviewRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingLocation.Contains(input.Filter))
						.WhereIf(input.MinMeetingTypeFilter != null, e => e.MeetingType >= input.MinMeetingTypeFilter)
						.WhereIf(input.MaxMeetingTypeFilter != null, e => e.MeetingType <= input.MaxMeetingTypeFilter)
						.WhereIf(input.MinDepartmentFilter != null, e => e.Department >= input.MinDepartmentFilter)
						.WhereIf(input.MaxDepartmentFilter != null, e => e.Department <= input.MaxDepartmentFilter)
						.WhereIf(input.MinMeetingDateFilter != null, e => e.MeetingDate >= input.MinMeetingDateFilter)
						.WhereIf(input.MaxMeetingDateFilter != null, e => e.MeetingDate <= input.MaxMeetingDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingLocationFilter),  e => e.MeetingLocation == input.MeetingLocationFilter);

			var pagedAndFilteredManagementReviews = filteredManagementReviews
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var managementReviews = from o in pagedAndFilteredManagementReviews
                         select new GetManagementReviewForViewDto() {
							ManagementReview = new ManagementReviewDto
							{
                                MeetingType = o.MeetingType,
                                Department = o.Department,
                                MeetingDate = o.MeetingDate,
                                MeetingLocation = o.MeetingLocation,
                                Id = o.Id
							}
						};

            var totalCount = await filteredManagementReviews.CountAsync();

            return new PagedResultDto<GetManagementReviewForViewDto>(
                totalCount,
                await managementReviews.ToListAsync()
            );
         }
		 
		 public async Task<GetManagementReviewForViewDto> GetManagementReviewForView(int id)
         {
            var managementReview = await _managementReviewRepository.GetAsync(id);

            var output = new GetManagementReviewForViewDto { ManagementReview = ObjectMapper.Map<ManagementReviewDto>(managementReview) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Edit)]
		 public async Task<GetManagementReviewForEditOutput> GetManagementReviewForEdit(EntityDto input)
         {
            var managementReview = await _managementReviewRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetManagementReviewForEditOutput {ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(managementReview)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditManagementReviewDto input)
         {
   //         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			
				var managementReview = ObjectMapper.Map<ManagementReview>(input);


				if (AbpSession.TenantId != null)
				{
					managementReview.TenantId = (int?)AbpSession.TenantId;
				}


			var id =await _managementReviewRepository.InsertOrUpdateAndGetIdAsync(managementReview);
			foreach (var itm in input.Participant)
			{
				var ManagementReviewParticipant = new ManagementReviewParticipant();
				ManagementReviewParticipant.ManagementReviewId = id;
				ManagementReviewParticipant.ParticipantId = itm;
				await _managementReviewParticipantRepository.InsertAsync(ManagementReviewParticipant);
			}
			foreach (var itm in input.Agenda)
            {
				itm.ManagementReviewId = id;
				var Agenda = ObjectMapper.Map<ManagementReviewAgenda>(itm);
				await _managementReviewAgendaRepository.InsertAsync(Agenda);
			}
			return id;
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Create)]
		 protected virtual async Task Create(CreateOrEditManagementReviewDto input)
         {
            var managementReview = ObjectMapper.Map<ManagementReview>(input);

			
			if (AbpSession.TenantId != null)
			{
				managementReview.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _managementReviewRepository.InsertAsync(managementReview);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Edit)]
		 protected virtual async Task Update(CreateOrEditManagementReviewDto input)
         {
            var managementReview = await _managementReviewRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, managementReview);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementReviews_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _managementReviewRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetManagementReviewsToExcel(GetAllManagementReviewsForExcelInput input)
         {
			
			var filteredManagementReviews = _managementReviewRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingLocation.Contains(input.Filter))
						.WhereIf(input.MinMeetingTypeFilter != null, e => e.MeetingType >= input.MinMeetingTypeFilter)
						.WhereIf(input.MaxMeetingTypeFilter != null, e => e.MeetingType <= input.MaxMeetingTypeFilter)
						.WhereIf(input.MinDepartmentFilter != null, e => e.Department >= input.MinDepartmentFilter)
						.WhereIf(input.MaxDepartmentFilter != null, e => e.Department <= input.MaxDepartmentFilter)
						.WhereIf(input.MinMeetingDateFilter != null, e => e.MeetingDate >= input.MinMeetingDateFilter)
						.WhereIf(input.MaxMeetingDateFilter != null, e => e.MeetingDate <= input.MaxMeetingDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingLocationFilter),  e => e.MeetingLocation == input.MeetingLocationFilter);

			var query = (from o in filteredManagementReviews
                         select new GetManagementReviewForViewDto() { 
							ManagementReview = new ManagementReviewDto
							{
                                MeetingType = o.MeetingType,
                                Department = o.Department,
                                MeetingDate = o.MeetingDate,
                                MeetingLocation = o.MeetingLocation,
                                Id = o.Id
							}
						 });


            var managementReviewListDtos = await query.ToListAsync();

            return _managementReviewsExcelExporter.ExportToFile(managementReviewListDtos);
         }


    }
}