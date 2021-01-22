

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalAspects)]
    public class TblHSEEnvironmentalAspectsAppService : GRCAppServiceBase, ITblHSEEnvironmentalAspectsAppService
    {
		 private readonly IRepository<TblHSEEnvironmentalAspect> _tblHSEEnvironmentalAspectRepository;
		 private readonly ITblHSEEnvironmentalAspectsExcelExporter _tblHSEEnvironmentalAspectsExcelExporter;
		 

		  public TblHSEEnvironmentalAspectsAppService(IRepository<TblHSEEnvironmentalAspect> tblHSEEnvironmentalAspectRepository, ITblHSEEnvironmentalAspectsExcelExporter tblHSEEnvironmentalAspectsExcelExporter ) 
		  {
			_tblHSEEnvironmentalAspectRepository = tblHSEEnvironmentalAspectRepository;
			_tblHSEEnvironmentalAspectsExcelExporter = tblHSEEnvironmentalAspectsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEnvironmentalAspectForViewDto>> GetAll(GetAllTblHSEEnvironmentalAspectsInput input)
         {
			
			var filteredTblHSEEnvironmentalAspects = _tblHSEEnvironmentalAspectRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EnvironmentalAspectName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EnvironmentalAspectNameFilter),  e => e.EnvironmentalAspectName == input.EnvironmentalAspectNameFilter);

			var pagedAndFilteredTblHSEEnvironmentalAspects = filteredTblHSEEnvironmentalAspects
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEnvironmentalAspects = from o in pagedAndFilteredTblHSEEnvironmentalAspects
                         select new GetTblHSEEnvironmentalAspectForViewDto() {
							TblHSEEnvironmentalAspect = new TblHSEEnvironmentalAspectDto
							{
                                EnvironmentalAspectName = o.EnvironmentalAspectName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEnvironmentalAspects.CountAsync();

            return new PagedResultDto<GetTblHSEEnvironmentalAspectForViewDto>(
                totalCount,
                await tblHSEEnvironmentalAspects.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEnvironmentalAspectForViewDto> GetTblHSEEnvironmentalAspectForView(int id)
         {
            var tblHSEEnvironmentalAspect = await _tblHSEEnvironmentalAspectRepository.GetAsync(id);

            var output = new GetTblHSEEnvironmentalAspectForViewDto { TblHSEEnvironmentalAspect = ObjectMapper.Map<TblHSEEnvironmentalAspectDto>(tblHSEEnvironmentalAspect) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalAspects_Edit)]
		 public async Task<GetTblHSEEnvironmentalAspectForEditOutput> GetTblHSEEnvironmentalAspectForEdit(EntityDto input)
         {
            var tblHSEEnvironmentalAspect = await _tblHSEEnvironmentalAspectRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEnvironmentalAspectForEditOutput {TblHSEEnvironmentalAspect = ObjectMapper.Map<CreateOrEditTblHSEEnvironmentalAspectDto>(tblHSEEnvironmentalAspect)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEnvironmentalAspectDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalAspects_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEnvironmentalAspectDto input)
         {
            var tblHSEEnvironmentalAspect = ObjectMapper.Map<TblHSEEnvironmentalAspect>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEnvironmentalAspect.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEnvironmentalAspectRepository.InsertAsync(tblHSEEnvironmentalAspect);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalAspects_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEnvironmentalAspectDto input)
         {
            var tblHSEEnvironmentalAspect = await _tblHSEEnvironmentalAspectRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEnvironmentalAspect);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalAspects_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEnvironmentalAspectRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEnvironmentalAspectsToExcel(GetAllTblHSEEnvironmentalAspectsForExcelInput input)
         {
			
			var filteredTblHSEEnvironmentalAspects = _tblHSEEnvironmentalAspectRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EnvironmentalAspectName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EnvironmentalAspectNameFilter),  e => e.EnvironmentalAspectName == input.EnvironmentalAspectNameFilter);

			var query = (from o in filteredTblHSEEnvironmentalAspects
                         select new GetTblHSEEnvironmentalAspectForViewDto() { 
							TblHSEEnvironmentalAspect = new TblHSEEnvironmentalAspectDto
							{
                                EnvironmentalAspectName = o.EnvironmentalAspectName,
                                Id = o.Id
							}
						 });


            var tblHSEEnvironmentalAspectListDtos = await query.ToListAsync();

            return _tblHSEEnvironmentalAspectsExcelExporter.ExportToFile(tblHSEEnvironmentalAspectListDtos);
         }


    }
}