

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
    public class ManagementReviewAgendasAppService : GRCAppServiceBase, IManagementReviewAgendasAppService
    {
		 private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;
		 private readonly IManagementReviewAgendasExcelExporter _managementReviewAgendasExcelExporter;
		 

		  public ManagementReviewAgendasAppService(IRepository<ManagementReviewAgenda> managementReviewAgendaRepository, IManagementReviewAgendasExcelExporter managementReviewAgendasExcelExporter ) 
		  {
			_managementReviewAgendaRepository = managementReviewAgendaRepository;
			_managementReviewAgendasExcelExporter = managementReviewAgendasExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetManagementReviewAgendaForViewDto>> GetAll(GetAllManagementReviewAgendasInput input)
         {
			
			var filteredManagementReviewAgendas = _managementReviewAgendaRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingAgenda.Contains(input.Filter))
						.WhereIf(input.MinManagementReviewIdFilter != null, e => e.ManagementReviewId >= input.MinManagementReviewIdFilter)
						.WhereIf(input.MaxManagementReviewIdFilter != null, e => e.ManagementReviewId <= input.MaxManagementReviewIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingAgendaFilter),  e => e.MeetingAgenda == input.MeetingAgendaFilter)
						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter);

			var pagedAndFilteredManagementReviewAgendas = filteredManagementReviewAgendas
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var managementReviewAgendas = from o in pagedAndFilteredManagementReviewAgendas
                         select new GetManagementReviewAgendaForViewDto() {
							ManagementReviewAgenda = new ManagementReviewAgendaDto
							{
                                ManagementReviewId = o.ManagementReviewId,
                                MeetingAgenda = o.MeetingAgenda,
                                Progress = o.Progress,
                                Id = o.Id
							}
						};

            var totalCount = await filteredManagementReviewAgendas.CountAsync();

            return new PagedResultDto<GetManagementReviewAgendaForViewDto>(
                totalCount,
                await managementReviewAgendas.ToListAsync()
            );
         }
		 
		 public async Task<GetManagementReviewAgendaForViewDto> GetManagementReviewAgendaForView(int id)
         {
            var managementReviewAgenda = await _managementReviewAgendaRepository.GetAsync(id);

            var output = new GetManagementReviewAgendaForViewDto { ManagementReviewAgenda = ObjectMapper.Map<ManagementReviewAgendaDto>(managementReviewAgenda) };
			
            return output;
         }
		 
		 public async Task<GetManagementReviewAgendaForEditOutput> GetManagementReviewAgendaForEdit(EntityDto input)
         {
            var managementReviewAgenda = await _managementReviewAgendaRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetManagementReviewAgendaForEditOutput {ManagementReviewAgenda = ObjectMapper.Map<CreateOrEditManagementReviewAgendaDto>(managementReviewAgenda)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditManagementReviewAgendaDto input)
         {
            var managementReviewAgenda = ObjectMapper.Map<ManagementReviewAgenda>(input);
            if (AbpSession.TenantId != null)
            {
                managementReviewAgenda.TenantId = (int?)AbpSession.TenantId;
            }

            var id = await _managementReviewAgendaRepository.InsertOrUpdateAndGetIdAsync(managementReviewAgenda);


            return managementReviewAgenda;
        }

		 protected virtual async Task Create(CreateOrEditManagementReviewAgendaDto input)
         {
			input.Progress = 0;
            var managementReviewAgenda = ObjectMapper.Map<ManagementReviewAgenda>(input);

			
			if (AbpSession.TenantId != null)
			{
				managementReviewAgenda.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _managementReviewAgendaRepository.InsertOrUpdateAsync(managementReviewAgenda);
         }
		 protected virtual async Task Update(CreateOrEditManagementReviewAgendaDto input)
         {
            var managementReviewAgenda = await _managementReviewAgendaRepository.FirstOrDefaultAsync((int)input.Id);
			input.Progress = managementReviewAgenda.Progress;

			 ObjectMapper.Map(input, managementReviewAgenda);
         }

		public async Task<object> Update(EntityDto input)
		{
			var managementReviewAgenda = await _managementReviewAgendaRepository.FirstOrDefaultAsync(input.Id);
			managementReviewAgenda.Progress = 100;
			await _managementReviewAgendaRepository.UpdateAsync(managementReviewAgenda);

			return managementReviewAgenda;

		 }

        public async Task<object> UpdateNotes(UpdateManagementReviewAgendaDto input)
        {
            var managementReviewAgenda = await _managementReviewAgendaRepository.FirstOrDefaultAsync((int)input.Id);
            managementReviewAgenda.Notes = input.Notes;
            await _managementReviewAgendaRepository.UpdateAsync(managementReviewAgenda);

            return managementReviewAgenda;

        }

        public async Task<object> UpdateTask(CreateOrEditManagementReviewAgendaDto input)
        {
            var managementReviewAgenda = await _managementReviewAgendaRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.AssignTask)
            {
                managementReviewAgenda.AssignTask = true;

            }
            else
            {
                managementReviewAgenda.AssignTask = false;

            }
            var UpdateAssignTask= await _managementReviewAgendaRepository.UpdateAsync(managementReviewAgenda);
            await CurrentUnitOfWork.SaveChangesAsync();
			return UpdateAssignTask;
        }
        public async Task Delete(EntityDto input)
         {
            await _managementReviewAgendaRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetManagementReviewAgendasToExcel(GetAllManagementReviewAgendasForExcelInput input)
         {
			
			var filteredManagementReviewAgendas = _managementReviewAgendaRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingAgenda.Contains(input.Filter))
						.WhereIf(input.MinManagementReviewIdFilter != null, e => e.ManagementReviewId >= input.MinManagementReviewIdFilter)
						.WhereIf(input.MaxManagementReviewIdFilter != null, e => e.ManagementReviewId <= input.MaxManagementReviewIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingAgendaFilter),  e => e.MeetingAgenda == input.MeetingAgendaFilter)
						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter);

			var query = (from o in filteredManagementReviewAgendas
                         select new GetManagementReviewAgendaForViewDto() { 
							ManagementReviewAgenda = new ManagementReviewAgendaDto
							{
                                ManagementReviewId = o.ManagementReviewId,
                                MeetingAgenda = o.MeetingAgenda,
                                Progress = o.Progress,
                                Id = o.Id
							}
						 });


            var managementReviewAgendaListDtos = await query.ToListAsync();

            return _managementReviewAgendasExcelExporter.ExportToFile(managementReviewAgendaListDtos);
         }


    }
}