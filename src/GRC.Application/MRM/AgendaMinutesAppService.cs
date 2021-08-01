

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
	[AbpAuthorize(AppPermissions.Pages_AgendaMinutes)]
    public class AgendaMinutesAppService : GRCAppServiceBase, IAgendaMinutesAppService
    {
		 private readonly IRepository<AgendaMinute> _agendaMinuteRepository;
		private readonly IRepository<AgendaTask> _agendaTaskRepository;

		private readonly IAgendaMinutesExcelExporter _agendaMinutesExcelExporter;
		 

		  public AgendaMinutesAppService(IRepository<AgendaTask> agendaTaskRepository,IRepository<AgendaMinute> agendaMinuteRepository, IAgendaMinutesExcelExporter agendaMinutesExcelExporter ) 
		  {
			_agendaMinuteRepository = agendaMinuteRepository;
			_agendaMinutesExcelExporter = agendaMinutesExcelExporter;
            _agendaTaskRepository = agendaTaskRepository;



		  }

		 public async Task<PagedResultDto<GetAgendaMinuteForViewDto>> GetAll(GetAllAgendaMinutesInput input)
         {
			
			var filteredAgendaMinutes = _agendaMinuteRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Notes.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter),  e => e.Notes == input.NotesFilter)
						.WhereIf(input.MinAgendaIdFilter != null, e => e.AgendaId >= input.MinAgendaIdFilter)
						.WhereIf(input.MaxAgendaIdFilter != null, e => e.AgendaId <= input.MaxAgendaIdFilter);

			var pagedAndFilteredAgendaMinutes = filteredAgendaMinutes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var agendaMinutes = from o in pagedAndFilteredAgendaMinutes
                         select new GetAgendaMinuteForViewDto() {
							AgendaMinute = new AgendaMinuteDto
							{
                                Notes = o.Notes,
                                AgendaId = o.AgendaId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredAgendaMinutes.CountAsync();

            return new PagedResultDto<GetAgendaMinuteForViewDto>(
                totalCount,
                await agendaMinutes.ToListAsync()
            );
         }
		 
		 public async Task<GetAgendaMinuteForViewDto> GetAgendaMinuteForView(int id)
         {
            var agendaMinute = await _agendaMinuteRepository.GetAsync(id);

            var output = new GetAgendaMinuteForViewDto { AgendaMinute = ObjectMapper.Map<AgendaMinuteDto>(agendaMinute) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AgendaMinutes_Edit)]
		 public async Task<GetAgendaMinuteForEditOutput> GetAgendaMinuteForEdit(EntityDto input)
         {
            var agendaMinute = await _agendaMinuteRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAgendaMinuteForEditOutput {AgendaMinute = ObjectMapper.Map<CreateOrEditAgendaMinuteDto>(agendaMinute)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditAgendaMinuteDto input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			var agendaMinute = ObjectMapper.Map<AgendaMinute>(input);
			if (AbpSession.TenantId != null)
			{
				agendaMinute.TenantId = (int?)AbpSession.TenantId;
			}
			var id = await _agendaMinuteRepository.InsertOrUpdateAndGetIdAsync(agendaMinute);

    //        foreach (var item in input.agendaTask)
    //        {
				//var agendaTask = ObjectMapper.Map<AgendaTask>(item);


				//if (AbpSession.TenantId != null)
				//{
				//	agendaTask.TenantId = (int?)AbpSession.TenantId;
				//}
				//agendaTask.MasterRecordId = id;
				//agendaTask.ModuleId= 1;

				//await _agendaTaskRepository.InsertOrUpdateAsync(agendaTask);
    //        }
            return agendaMinute;
			
		
		}

		 [AbpAuthorize(AppPermissions.Pages_AgendaMinutes_Create)]
		 protected virtual async Task Create(CreateOrEditAgendaMinuteDto input)
         {
            var agendaMinute = ObjectMapper.Map<AgendaMinute>(input);

			
			if (AbpSession.TenantId != null)
			{
				agendaMinute.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _agendaMinuteRepository.InsertAsync(agendaMinute);
         }

		 [AbpAuthorize(AppPermissions.Pages_AgendaMinutes_Edit)]
		 protected virtual async Task Update(CreateOrEditAgendaMinuteDto input)
         {
            var agendaMinute = await _agendaMinuteRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, agendaMinute);
         }
		public async Task<object> UpdateTask(CreateOrEditAgendaMinuteDto input)
        {
			var agendaMinute = await _agendaMinuteRepository.FirstOrDefaultAsync((int)input.Id);
			agendaMinute.AssignTask = input.AssignTask;
			return await _agendaMinuteRepository.InsertOrUpdateAsync(agendaMinute);
		}

		[AbpAuthorize(AppPermissions.Pages_AgendaMinutes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _agendaMinuteRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAgendaMinutesToExcel(GetAllAgendaMinutesForExcelInput input)
         {
			
			var filteredAgendaMinutes = _agendaMinuteRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Notes.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter),  e => e.Notes == input.NotesFilter)
						.WhereIf(input.MinAgendaIdFilter != null, e => e.AgendaId >= input.MinAgendaIdFilter)
						.WhereIf(input.MaxAgendaIdFilter != null, e => e.AgendaId <= input.MaxAgendaIdFilter);

			var query = (from o in filteredAgendaMinutes
                         select new GetAgendaMinuteForViewDto() { 
							AgendaMinute = new AgendaMinuteDto
							{
                                Notes = o.Notes,
                                AgendaId = o.AgendaId,
                                Id = o.Id
							}
						 });


            var agendaMinuteListDtos = await query.ToListAsync();

            return _agendaMinutesExcelExporter.ExportToFile(agendaMinuteListDtos);
         }


    }
}