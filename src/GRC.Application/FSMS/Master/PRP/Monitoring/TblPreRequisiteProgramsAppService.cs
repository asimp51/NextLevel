

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.FSMS.Master.PRP.Monitoring.Exporting;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.FSMS.Master.PRP.Monitoring
{
	[AbpAuthorize(AppPermissions.Pages_TblPreRequisitePrograms)]
    public class TblPreRequisiteProgramsAppService : GRCAppServiceBase, ITblPreRequisiteProgramsAppService
    {
		 private readonly IRepository<TblPreRequisiteProgram> _tblPreRequisiteProgramRepository;
		 private readonly ITblPreRequisiteProgramsExcelExporter _tblPreRequisiteProgramsExcelExporter;
		 

		  public TblPreRequisiteProgramsAppService(IRepository<TblPreRequisiteProgram> tblPreRequisiteProgramRepository, ITblPreRequisiteProgramsExcelExporter tblPreRequisiteProgramsExcelExporter ) 
		  {
			_tblPreRequisiteProgramRepository = tblPreRequisiteProgramRepository;
			_tblPreRequisiteProgramsExcelExporter = tblPreRequisiteProgramsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblPreRequisiteProgramForViewDto>> GetAll(GetAllTblPreRequisiteProgramsInput input)
         {
			
			var filteredTblPreRequisitePrograms = _tblPreRequisiteProgramRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.NameofthePreRequisiteprogram.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameofthePreRequisiteprogramFilter),  e => e.NameofthePreRequisiteprogram == input.NameofthePreRequisiteprogramFilter);

			var pagedAndFilteredTblPreRequisitePrograms = filteredTblPreRequisitePrograms
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblPreRequisitePrograms = from o in pagedAndFilteredTblPreRequisitePrograms
                         select new GetTblPreRequisiteProgramForViewDto() {
							TblPreRequisiteProgram = new TblPreRequisiteProgramDto
							{
                                NameofthePreRequisiteprogram = o.NameofthePreRequisiteprogram,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblPreRequisitePrograms.CountAsync();

            return new PagedResultDto<GetTblPreRequisiteProgramForViewDto>(
                totalCount,
                await tblPreRequisitePrograms.ToListAsync()
            );
         }
		 
		 public async Task<GetTblPreRequisiteProgramForViewDto> GetTblPreRequisiteProgramForView(int id)
         {
            var tblPreRequisiteProgram = await _tblPreRequisiteProgramRepository.GetAsync(id);

            var output = new GetTblPreRequisiteProgramForViewDto { TblPreRequisiteProgram = ObjectMapper.Map<TblPreRequisiteProgramDto>(tblPreRequisiteProgram) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblPreRequisitePrograms_Edit)]
		 public async Task<GetTblPreRequisiteProgramForEditOutput> GetTblPreRequisiteProgramForEdit(EntityDto input)
         {
            var tblPreRequisiteProgram = await _tblPreRequisiteProgramRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblPreRequisiteProgramForEditOutput {TblPreRequisiteProgram = ObjectMapper.Map<CreateOrEditTblPreRequisiteProgramDto>(tblPreRequisiteProgram)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblPreRequisiteProgramDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPreRequisitePrograms_Create)]
		 protected virtual async Task Create(CreateOrEditTblPreRequisiteProgramDto input)
         {
            var tblPreRequisiteProgram = ObjectMapper.Map<TblPreRequisiteProgram>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblPreRequisiteProgram.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblPreRequisiteProgramRepository.InsertAsync(tblPreRequisiteProgram);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPreRequisitePrograms_Edit)]
		 protected virtual async Task Update(CreateOrEditTblPreRequisiteProgramDto input)
         {
            var tblPreRequisiteProgram = await _tblPreRequisiteProgramRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblPreRequisiteProgram);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPreRequisitePrograms_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblPreRequisiteProgramRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblPreRequisiteProgramsToExcel(GetAllTblPreRequisiteProgramsForExcelInput input)
         {
			
			var filteredTblPreRequisitePrograms = _tblPreRequisiteProgramRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.NameofthePreRequisiteprogram.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameofthePreRequisiteprogramFilter),  e => e.NameofthePreRequisiteprogram == input.NameofthePreRequisiteprogramFilter);

			var query = (from o in filteredTblPreRequisitePrograms
                         select new GetTblPreRequisiteProgramForViewDto() { 
							TblPreRequisiteProgram = new TblPreRequisiteProgramDto
							{
                                NameofthePreRequisiteprogram = o.NameofthePreRequisiteprogram,
                                Id = o.Id
							}
						 });


            var tblPreRequisiteProgramListDtos = await query.ToListAsync();

            return _tblPreRequisiteProgramsExcelExporter.ExportToFile(tblPreRequisiteProgramListDtos);
         }


    }
}