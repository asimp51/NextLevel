using GRC.LookUps;
					using System.Collections.Generic;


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
	[AbpAuthorize(AppPermissions.Pages_MeetingAgendas)]
    public class MeetingAgendasAppService : GRCAppServiceBase, IMeetingAgendasAppService
    {
		 private readonly IRepository<MeetingAgendas> _meetingAgendaRepository;
		 private readonly IMeetingAgendasExcelExporter _meetingAgendasExcelExporter;
		 private readonly IRepository<LTMeetingType,int> _lookup_ltMeetingTypeRepository;
		 

		  public MeetingAgendasAppService(IRepository<MeetingAgendas> meetingAgendaRepository, IMeetingAgendasExcelExporter meetingAgendasExcelExporter , IRepository<LTMeetingType, int> lookup_ltMeetingTypeRepository) 
		  {
			_meetingAgendaRepository = meetingAgendaRepository;
			_meetingAgendasExcelExporter = meetingAgendasExcelExporter;
			_lookup_ltMeetingTypeRepository = lookup_ltMeetingTypeRepository;
		
		  }

		 public async Task<PagedResultDto<GetMeetingAgendaForViewDto>> GetAll(GetAllMeetingAgendasInput input)
         {
			
			var filteredMeetingAgendas = _meetingAgendaRepository.GetAll()
						.Include( e => e.LTMeetingTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingAgenda.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingAgendaFilter),  e => e.MeetingAgenda == input.MeetingAgendaFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTMeetingTypeMeetingTypeNameFilter), e => e.LTMeetingTypeFk != null && e.LTMeetingTypeFk.MeetingTypeName == input.LTMeetingTypeMeetingTypeNameFilter);

			var pagedAndFilteredMeetingAgendas = filteredMeetingAgendas
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var meetingAgendas = from o in pagedAndFilteredMeetingAgendas
                         //join o1 in _lookup_ltMeetingTypeRepository.GetAll() on o.LTMeetingTypeId equals o1.Id into j1
                         //from s1 in j1.DefaultIfEmpty()
                         
                         select new GetMeetingAgendaForViewDto() {
							MeetingAgenda = new MeetingAgendaDto
							{
                                MeetingAgenda = o.MeetingAgenda,
                                Id = o.Id
							},
                         	LTMeetingTypeMeetingTypeName = o.LTMeetingTypeFk.MeetingTypeName ,
							 MeetingTypeId=o.LTMeetingTypeFk.Id
						 };

            var totalCount = await filteredMeetingAgendas.CountAsync();

            return new PagedResultDto<GetMeetingAgendaForViewDto>(
                totalCount,
                await meetingAgendas.ToListAsync()
            );
         }

        //public async Task<GetMeetingAgendaForViewDto> GetMeetingAgendaForView(int id)
        //{
        //    var meetingAgenda = await _meetingAgendaRepository.GetAsync(id);

        //    var output = new GetMeetingAgendaForViewDto { MeetingAgenda = ObjectMapper.Map<MeetingAgendaDto>(meetingAgenda) };

        //    if (output.MeetingAgenda.LTMeetingTypeId != null)
        //    {
        //        var _lookupLTMeetingType = await _lookup_ltMeetingTypeRepository.FirstOrDefaultAsync((int)output.MeetingAgenda.LTMeetingTypeId);
        //        output.LTMeetingTypeMeetingTypeName = _lookupLTMeetingType?.MeetingTypeName?.ToString();
        //    }

        //    return output;
        //}

        //[AbpAuthorize(AppPermissions.Pages_MeetingAgendas_Edit)]
        public async Task<GetMeetingAgendaForEditOutput> GetMeetingAgendaForEdit(EntityDto input)
        {
            var meetingAgenda = await _meetingAgendaRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetMeetingAgendaForEditOutput { MeetingAgenda = ObjectMapper.Map<CreateOrEditMeetingAgendaDto>(meetingAgenda) };

            if (output.MeetingAgenda.LTMeetingTypeId != null)
            {
                var _lookupLTMeetingType = await _lookup_ltMeetingTypeRepository.FirstOrDefaultAsync((int)output.MeetingAgenda.LTMeetingTypeId);
                output.LTMeetingTypeMeetingTypeName = _lookupLTMeetingType?.MeetingTypeName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(List<CreateOrEditMeetingAgendaDto> input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}

			var meetingAgenda = ObjectMapper.Map<List<MeetingAgendas>>(input);

			foreach (var itm in meetingAgenda)
			{
				if (AbpSession.TenantId != null)
				{
					itm.TenantId = (int?)AbpSession.TenantId;
				}


				await _meetingAgendaRepository.InsertOrUpdateAsync(itm);
			}
		}

		 [AbpAuthorize(AppPermissions.Pages_MeetingAgendas_Create)]
		 protected virtual async Task Create(CreateOrEditMeetingAgendaDto input)
         {
            var meetingAgenda = ObjectMapper.Map<MeetingAgendas>(input);

			
			if (AbpSession.TenantId != null)
			{
				meetingAgenda.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _meetingAgendaRepository.InsertAsync(meetingAgenda);
         }

		 [AbpAuthorize(AppPermissions.Pages_MeetingAgendas_Edit)]
		 protected virtual async Task Update(CreateOrEditMeetingAgendaDto input)
         {
            var meetingAgenda = await _meetingAgendaRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, meetingAgenda);
         }

		 [AbpAuthorize(AppPermissions.Pages_MeetingAgendas_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _meetingAgendaRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetMeetingAgendasToExcel(GetAllMeetingAgendasForExcelInput input)
         {
			
			var filteredMeetingAgendas = _meetingAgendaRepository.GetAll()
						.Include( e => e.LTMeetingTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingAgenda.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingAgendaFilter),  e => e.MeetingAgenda == input.MeetingAgendaFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTMeetingTypeMeetingTypeNameFilter), e => e.LTMeetingTypeFk != null && e.LTMeetingTypeFk.MeetingTypeName == input.LTMeetingTypeMeetingTypeNameFilter);

			var query = (from o in filteredMeetingAgendas
                         join o1 in _lookup_ltMeetingTypeRepository.GetAll() on o.LTMeetingTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetMeetingAgendaForViewDto() { 
							MeetingAgenda = new MeetingAgendaDto
							{
                                MeetingAgenda = o.MeetingAgenda,
                                Id = o.Id
							},
                         	LTMeetingTypeMeetingTypeName = s1 == null || s1.MeetingTypeName == null ? "" : s1.MeetingTypeName.ToString()
						 });


            var meetingAgendaListDtos = await query.ToListAsync();

            return _meetingAgendasExcelExporter.ExportToFile(meetingAgendaListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_MeetingAgendas)]
			public async Task<List<MeetingAgendaLTMeetingTypeLookupTableDto>> GetAllLTMeetingTypeForTableDropdown()
			{
				return await _lookup_ltMeetingTypeRepository.GetAll()
					.Select(ltMeetingType => new MeetingAgendaLTMeetingTypeLookupTableDto
					{
						Id = ltMeetingType.Id,
						DisplayName = ltMeetingType == null || ltMeetingType.MeetingTypeName == null ? "" : ltMeetingType.MeetingTypeName.ToString()
					}).ToListAsync();
			}
							
    }
}