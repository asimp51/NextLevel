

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
    public class ManagementReviewParticipantsAppService : GRCAppServiceBase, IManagementReviewParticipantsAppService
    {
		 private readonly IRepository<ManagementReviewParticipant> _managementReviewParticipantRepository;
		 private readonly IManagementReviewParticipantsExcelExporter _managementReviewParticipantsExcelExporter;
		 

		  public ManagementReviewParticipantsAppService(IRepository<ManagementReviewParticipant> managementReviewParticipantRepository, IManagementReviewParticipantsExcelExporter managementReviewParticipantsExcelExporter ) 
		  {
			_managementReviewParticipantRepository = managementReviewParticipantRepository;
			_managementReviewParticipantsExcelExporter = managementReviewParticipantsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetManagementReviewParticipantForViewDto>> GetAll(GetAllManagementReviewParticipantsInput input)
         {
			
			var filteredManagementReviewParticipants = _managementReviewParticipantRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinManagementReviewIdFilter != null, e => e.ManagementReviewId >= input.MinManagementReviewIdFilter)
						.WhereIf(input.MaxManagementReviewIdFilter != null, e => e.ManagementReviewId <= input.MaxManagementReviewIdFilter)
						.WhereIf(input.MinParticipantIdFilter != null, e => e.ParticipantId >= input.MinParticipantIdFilter)
						.WhereIf(input.MaxParticipantIdFilter != null, e => e.ParticipantId <= input.MaxParticipantIdFilter);

			var pagedAndFilteredManagementReviewParticipants = filteredManagementReviewParticipants
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var managementReviewParticipants = from o in pagedAndFilteredManagementReviewParticipants
                         select new GetManagementReviewParticipantForViewDto() {
							ManagementReviewParticipant = new ManagementReviewParticipantDto
							{
                                ManagementReviewId = o.ManagementReviewId,
                                ParticipantId = o.ParticipantId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredManagementReviewParticipants.CountAsync();

            return new PagedResultDto<GetManagementReviewParticipantForViewDto>(
                totalCount,
                await managementReviewParticipants.ToListAsync()
            );
         }
		 
		 public async Task<GetManagementReviewParticipantForViewDto> GetManagementReviewParticipantForView(int id)
         {
            var managementReviewParticipant = await _managementReviewParticipantRepository.GetAsync(id);

            var output = new GetManagementReviewParticipantForViewDto { ManagementReviewParticipant = ObjectMapper.Map<ManagementReviewParticipantDto>(managementReviewParticipant) };
			
            return output;
         }
		 
		 public async Task<GetManagementReviewParticipantForEditOutput> GetManagementReviewParticipantForEdit(EntityDto input)
         {
            var managementReviewParticipant = await _managementReviewParticipantRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetManagementReviewParticipantForEditOutput {ManagementReviewParticipant = ObjectMapper.Map<CreateOrEditManagementReviewParticipantDto>(managementReviewParticipant)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditManagementReviewParticipantDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 protected virtual async Task Create(CreateOrEditManagementReviewParticipantDto input)
         {
            var managementReviewParticipant = ObjectMapper.Map<ManagementReviewParticipant>(input);

			
			if (AbpSession.TenantId != null)
			{
				managementReviewParticipant.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _managementReviewParticipantRepository.InsertAsync(managementReviewParticipant);
         }

		 protected virtual async Task Update(CreateOrEditManagementReviewParticipantDto input)
         {
            var managementReviewParticipant = await _managementReviewParticipantRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, managementReviewParticipant);
         }

         public async Task Delete(ManagementReviewParticipantDto input)
         {
            await _managementReviewParticipantRepository.DeleteAsync(c=>c.ManagementReviewId==input.ManagementReviewId && c.ParticipantId==input.ParticipantId );
         } 

		public async Task<FileDto> GetManagementReviewParticipantsToExcel(GetAllManagementReviewParticipantsForExcelInput input)
         {
			
			var filteredManagementReviewParticipants = _managementReviewParticipantRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinManagementReviewIdFilter != null, e => e.ManagementReviewId >= input.MinManagementReviewIdFilter)
						.WhereIf(input.MaxManagementReviewIdFilter != null, e => e.ManagementReviewId <= input.MaxManagementReviewIdFilter)
						.WhereIf(input.MinParticipantIdFilter != null, e => e.ParticipantId >= input.MinParticipantIdFilter)
						.WhereIf(input.MaxParticipantIdFilter != null, e => e.ParticipantId <= input.MaxParticipantIdFilter);

			var query = (from o in filteredManagementReviewParticipants
                         select new GetManagementReviewParticipantForViewDto() { 
							ManagementReviewParticipant = new ManagementReviewParticipantDto
							{
                                ManagementReviewId = o.ManagementReviewId,
                                ParticipantId = o.ParticipantId,
                                Id = o.Id
							}
						 });


            var managementReviewParticipantListDtos = await query.ToListAsync();

            return _managementReviewParticipantsExcelExporter.ExportToFile(managementReviewParticipantListDtos);
         }


    }
}