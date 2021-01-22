

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Operations.Exporting;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences)]
    public class TblHSEEmergencyProbableOccurrencesAppService : GRCAppServiceBase, ITblHSEEmergencyProbableOccurrencesAppService
    {
		 private readonly IRepository<TblHSEEmergencyProbableOccurrence> _tblHSEEmergencyProbableOccurrenceRepository;
		 private readonly ITblHSEEmergencyProbableOccurrencesExcelExporter _tblHSEEmergencyProbableOccurrencesExcelExporter;
		 

		  public TblHSEEmergencyProbableOccurrencesAppService(IRepository<TblHSEEmergencyProbableOccurrence> tblHSEEmergencyProbableOccurrenceRepository, ITblHSEEmergencyProbableOccurrencesExcelExporter tblHSEEmergencyProbableOccurrencesExcelExporter ) 
		  {
			_tblHSEEmergencyProbableOccurrenceRepository = tblHSEEmergencyProbableOccurrenceRepository;
			_tblHSEEmergencyProbableOccurrencesExcelExporter = tblHSEEmergencyProbableOccurrencesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyProbableOccurrenceForViewDto>> GetAll(GetAllTblHSEEmergencyProbableOccurrencesInput input)
         {
			
			var filteredTblHSEEmergencyProbableOccurrences = _tblHSEEmergencyProbableOccurrenceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyProbableOccurrenceName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyProbableOccurrenceNameFilter),  e => e.EmergencyProbableOccurrenceName == input.EmergencyProbableOccurrenceNameFilter);

			var pagedAndFilteredTblHSEEmergencyProbableOccurrences = filteredTblHSEEmergencyProbableOccurrences
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyProbableOccurrences = from o in pagedAndFilteredTblHSEEmergencyProbableOccurrences
                         select new GetTblHSEEmergencyProbableOccurrenceForViewDto() {
							TblHSEEmergencyProbableOccurrence = new TblHSEEmergencyProbableOccurrenceDto
							{
                                EmergencyProbableOccurrenceName = o.EmergencyProbableOccurrenceName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEmergencyProbableOccurrences.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyProbableOccurrenceForViewDto>(
                totalCount,
                await tblHSEEmergencyProbableOccurrences.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyProbableOccurrenceForViewDto> GetTblHSEEmergencyProbableOccurrenceForView(int id)
         {
            var tblHSEEmergencyProbableOccurrence = await _tblHSEEmergencyProbableOccurrenceRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyProbableOccurrenceForViewDto { TblHSEEmergencyProbableOccurrence = ObjectMapper.Map<TblHSEEmergencyProbableOccurrenceDto>(tblHSEEmergencyProbableOccurrence) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Edit)]
		 public async Task<GetTblHSEEmergencyProbableOccurrenceForEditOutput> GetTblHSEEmergencyProbableOccurrenceForEdit(EntityDto input)
         {
            var tblHSEEmergencyProbableOccurrence = await _tblHSEEmergencyProbableOccurrenceRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyProbableOccurrenceForEditOutput {TblHSEEmergencyProbableOccurrence = ObjectMapper.Map<CreateOrEditTblHSEEmergencyProbableOccurrenceDto>(tblHSEEmergencyProbableOccurrence)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyProbableOccurrenceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyProbableOccurrenceDto input)
         {
            var tblHSEEmergencyProbableOccurrence = ObjectMapper.Map<TblHSEEmergencyProbableOccurrence>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyProbableOccurrence.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyProbableOccurrenceRepository.InsertAsync(tblHSEEmergencyProbableOccurrence);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyProbableOccurrenceDto input)
         {
            var tblHSEEmergencyProbableOccurrence = await _tblHSEEmergencyProbableOccurrenceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyProbableOccurrence);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyProbableOccurrenceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyProbableOccurrencesToExcel(GetAllTblHSEEmergencyProbableOccurrencesForExcelInput input)
         {
			
			var filteredTblHSEEmergencyProbableOccurrences = _tblHSEEmergencyProbableOccurrenceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyProbableOccurrenceName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyProbableOccurrenceNameFilter),  e => e.EmergencyProbableOccurrenceName == input.EmergencyProbableOccurrenceNameFilter);

			var query = (from o in filteredTblHSEEmergencyProbableOccurrences
                         select new GetTblHSEEmergencyProbableOccurrenceForViewDto() { 
							TblHSEEmergencyProbableOccurrence = new TblHSEEmergencyProbableOccurrenceDto
							{
                                EmergencyProbableOccurrenceName = o.EmergencyProbableOccurrenceName,
                                Id = o.Id
							}
						 });


            var tblHSEEmergencyProbableOccurrenceListDtos = await query.ToListAsync();

            return _tblHSEEmergencyProbableOccurrencesExcelExporter.ExportToFile(tblHSEEmergencyProbableOccurrenceListDtos);
         }


    }
}