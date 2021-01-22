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
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableConsequences)]
    public class TblHSEEmergencyProbableConsequencesAppService : GRCAppServiceBase, ITblHSEEmergencyProbableConsequencesAppService
    {
		 private readonly IRepository<TblHSEEmergencyProbableConsequence> _tblHSEEmergencyProbableConsequenceRepository;
		 private readonly ITblHSEEmergencyProbableConsequencesExcelExporter _tblHSEEmergencyProbableConsequencesExcelExporter;
		 

		  public TblHSEEmergencyProbableConsequencesAppService(IRepository<TblHSEEmergencyProbableConsequence> tblHSEEmergencyProbableConsequenceRepository, ITblHSEEmergencyProbableConsequencesExcelExporter tblHSEEmergencyProbableConsequencesExcelExporter ) 
		  {
			_tblHSEEmergencyProbableConsequenceRepository = tblHSEEmergencyProbableConsequenceRepository;
			_tblHSEEmergencyProbableConsequencesExcelExporter = tblHSEEmergencyProbableConsequencesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyProbableConsequenceForViewDto>> GetAll(GetAllTblHSEEmergencyProbableConsequencesInput input)
         {
			
			var filteredTblHSEEmergencyProbableConsequences = _tblHSEEmergencyProbableConsequenceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyProbableConsequenceName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyProbableConsequenceNameFilter),  e => e.EmergencyProbableConsequenceName == input.EmergencyProbableConsequenceNameFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) );

			var pagedAndFilteredTblHSEEmergencyProbableConsequences = filteredTblHSEEmergencyProbableConsequences
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyProbableConsequences = from o in pagedAndFilteredTblHSEEmergencyProbableConsequences
                         select new GetTblHSEEmergencyProbableConsequenceForViewDto() {
							TblHSEEmergencyProbableConsequence = new TblHSEEmergencyProbableConsequenceDto
							{
                                EmergencyProbableConsequenceName = o.EmergencyProbableConsequenceName,
                                IsActive = o.IsActive,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEmergencyProbableConsequences.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyProbableConsequenceForViewDto>(
                totalCount,
                await tblHSEEmergencyProbableConsequences.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyProbableConsequenceForViewDto> GetTblHSEEmergencyProbableConsequenceForView(int id)
         {
            var tblHSEEmergencyProbableConsequence = await _tblHSEEmergencyProbableConsequenceRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyProbableConsequenceForViewDto { TblHSEEmergencyProbableConsequence = ObjectMapper.Map<TblHSEEmergencyProbableConsequenceDto>(tblHSEEmergencyProbableConsequence) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Edit)]
		 public async Task<GetTblHSEEmergencyProbableConsequenceForEditOutput> GetTblHSEEmergencyProbableConsequenceForEdit(EntityDto input)
         {
            var tblHSEEmergencyProbableConsequence = await _tblHSEEmergencyProbableConsequenceRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyProbableConsequenceForEditOutput {TblHSEEmergencyProbableConsequence = ObjectMapper.Map<CreateOrEditTblHSEEmergencyProbableConsequenceDto>(tblHSEEmergencyProbableConsequence)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyProbableConsequenceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyProbableConsequenceDto input)
         {
            var tblHSEEmergencyProbableConsequence = ObjectMapper.Map<TblHSEEmergencyProbableConsequence>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyProbableConsequence.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyProbableConsequenceRepository.InsertAsync(tblHSEEmergencyProbableConsequence);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyProbableConsequenceDto input)
         {
            var tblHSEEmergencyProbableConsequence = await _tblHSEEmergencyProbableConsequenceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyProbableConsequence);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyProbableConsequenceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyProbableConsequencesToExcel(GetAllTblHSEEmergencyProbableConsequencesForExcelInput input)
         {
			
			var filteredTblHSEEmergencyProbableConsequences = _tblHSEEmergencyProbableConsequenceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyProbableConsequenceName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyProbableConsequenceNameFilter),  e => e.EmergencyProbableConsequenceName == input.EmergencyProbableConsequenceNameFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) );

			var query = (from o in filteredTblHSEEmergencyProbableConsequences
                         select new GetTblHSEEmergencyProbableConsequenceForViewDto() { 
							TblHSEEmergencyProbableConsequence = new TblHSEEmergencyProbableConsequenceDto
							{
                                EmergencyProbableConsequenceName = o.EmergencyProbableConsequenceName,
                                IsActive = o.IsActive,
                                Id = o.Id
							}
						 });


            var tblHSEEmergencyProbableConsequenceListDtos = await query.ToListAsync();

            return _tblHSEEmergencyProbableConsequencesExcelExporter.ExportToFile(tblHSEEmergencyProbableConsequenceListDtos);
         }


    }
}