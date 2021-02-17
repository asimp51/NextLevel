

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
using GRC.LookUps;
using Abp.Organizations;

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
		private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
		private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;


		public ManagementReviewsAppService(IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<ManagementSystemType> managementSystemTypeRepository,IRepository<AgendaTask> agendaTaskRepository,IRepository<ManagementReviewParticipant> managementReviewParticipantRepository,IRepository<ManagementReviewAgenda> managementReviewAgendaRepository,IRepository<AgendaMinute> agendaMinuteRepository,IRepository<ManagementReview> managementReviewRepository, IManagementReviewsExcelExporter managementReviewsExcelExporter ) 
		  {
			_managementReviewRepository = managementReviewRepository;
			_managementReviewsExcelExporter = managementReviewsExcelExporter;
			_agendaMinuteRepository = agendaMinuteRepository;
			_agendaTaskRepository = agendaTaskRepository;
			_managementReviewAgendaRepository = managementReviewAgendaRepository;
			_managementReviewParticipantRepository = managementReviewParticipantRepository;
			_managementSystemTypeRepository = managementSystemTypeRepository;
			_organizationUnitRepository = organizationUnitRepository;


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
                                MeetingTypeName =  _managementSystemTypeRepository.GetAll().Where(m=>m.Id==o.MeetingType).Select(m=>m.ManagementSystemName).FirstOrDefault(),
                                DepartmentName = _organizationUnitRepository.GetAll().Where(m => m.Id == o.Department).Select(m => m.DisplayName).FirstOrDefault(),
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
            var memberparticipent = (from mp in _managementReviewParticipantRepository.GetAll()
                                     where mp.ManagementReviewId == id
                                     select mp).ToList();
            if (memberparticipent != null)
            {
                foreach (var itm in memberparticipent)
                {

                    await _managementReviewParticipantRepository.HardDeleteAsync(itm);
                }
            }
            foreach (var itm in input.Participant)
			{
				var ManagementReviewParticipant = new ManagementReviewParticipant();
				ManagementReviewParticipant.ManagementReviewId = id;
				ManagementReviewParticipant.ParticipantId = itm;
				await _managementReviewParticipantRepository.InsertAsync(ManagementReviewParticipant);
			}
			//var agendas = (from mp in _managementReviewAgendaRepository.GetAll()
			//						 where mp.ManagementReviewId == id
			//						 select mp).ToList();
			//if (agendas != null)
			//{
			//	foreach (var itm in agendas)
			//	{

			//		await _managementReviewAgendaRepository.DeleteAsync(itm);
			//	}
			//}
			foreach (var itm in input.Agenda)
            {
				itm.ManagementReviewId = id;
				var Agenda = ObjectMapper.Map<ManagementReviewAgenda>(itm);
				await _managementReviewAgendaRepository.InsertOrUpdateAsync(Agenda);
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

	//	var table = context.ExecuteStoreQuery<ResultTableTemplate>("SELECT ... FROM " + tableName);
	}
}