

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Planning.Exporting;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Planning
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEAspectSituations)]
    public class TblHSEAspectSituationsAppService : GRCAppServiceBase, ITblHSEAspectSituationsAppService
    {
		 private readonly IRepository<TblHSEAspectSituation> _tblHSEAspectSituationRepository;
		 private readonly ITblHSEAspectSituationsExcelExporter _tblHSEAspectSituationsExcelExporter;
		 

		  public TblHSEAspectSituationsAppService(IRepository<TblHSEAspectSituation> tblHSEAspectSituationRepository, ITblHSEAspectSituationsExcelExporter tblHSEAspectSituationsExcelExporter ) 
		  {
			_tblHSEAspectSituationRepository = tblHSEAspectSituationRepository;
			_tblHSEAspectSituationsExcelExporter = tblHSEAspectSituationsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEAspectSituationForViewDto>> GetAll(GetAllTblHSEAspectSituationsInput input)
         {
			
			var filteredTblHSEAspectSituations = _tblHSEAspectSituationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AspectSituationName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AspectSituationNameFilter),  e => e.AspectSituationName == input.AspectSituationNameFilter);

			var pagedAndFilteredTblHSEAspectSituations = filteredTblHSEAspectSituations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEAspectSituations = from o in pagedAndFilteredTblHSEAspectSituations
                         select new GetTblHSEAspectSituationForViewDto() {
							TblHSEAspectSituation = new TblHSEAspectSituationDto
							{
                                AspectSituationName = o.AspectSituationName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEAspectSituations.CountAsync();

            return new PagedResultDto<GetTblHSEAspectSituationForViewDto>(
                totalCount,
                await tblHSEAspectSituations.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEAspectSituationForViewDto> GetTblHSEAspectSituationForView(int id)
         {
            var tblHSEAspectSituation = await _tblHSEAspectSituationRepository.GetAsync(id);

            var output = new GetTblHSEAspectSituationForViewDto { TblHSEAspectSituation = ObjectMapper.Map<TblHSEAspectSituationDto>(tblHSEAspectSituation) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSituations_Edit)]
		 public async Task<GetTblHSEAspectSituationForEditOutput> GetTblHSEAspectSituationForEdit(EntityDto input)
         {
            var tblHSEAspectSituation = await _tblHSEAspectSituationRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEAspectSituationForEditOutput {TblHSEAspectSituation = ObjectMapper.Map<CreateOrEditTblHSEAspectSituationDto>(tblHSEAspectSituation)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEAspectSituationDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSituations_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEAspectSituationDto input)
         {
            var tblHSEAspectSituation = ObjectMapper.Map<TblHSEAspectSituation>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEAspectSituation.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEAspectSituationRepository.InsertAsync(tblHSEAspectSituation);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSituations_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEAspectSituationDto input)
         {
            var tblHSEAspectSituation = await _tblHSEAspectSituationRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEAspectSituation);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSituations_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEAspectSituationRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEAspectSituationsToExcel(GetAllTblHSEAspectSituationsForExcelInput input)
         {
			
			var filteredTblHSEAspectSituations = _tblHSEAspectSituationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AspectSituationName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AspectSituationNameFilter),  e => e.AspectSituationName == input.AspectSituationNameFilter);

			var query = (from o in filteredTblHSEAspectSituations
                         select new GetTblHSEAspectSituationForViewDto() { 
							TblHSEAspectSituation = new TblHSEAspectSituationDto
							{
                                AspectSituationName = o.AspectSituationName,
                                Id = o.Id
							}
						 });


            var tblHSEAspectSituationListDtos = await query.ToListAsync();

            return _tblHSEAspectSituationsExcelExporter.ExportToFile(tblHSEAspectSituationListDtos);
         }


    }
}