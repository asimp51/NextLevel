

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitTypes)]
    public class TblHSEWorkPermitTypesAppService : GRCAppServiceBase, ITblHSEWorkPermitTypesAppService
    {
		 private readonly IRepository<TblHSEWorkPermitType> _tblHSEWorkPermitTypeRepository;
		 private readonly ITblHSEWorkPermitTypesExcelExporter _tblHSEWorkPermitTypesExcelExporter;
		 

		  public TblHSEWorkPermitTypesAppService(IRepository<TblHSEWorkPermitType> tblHSEWorkPermitTypeRepository, ITblHSEWorkPermitTypesExcelExporter tblHSEWorkPermitTypesExcelExporter ) 
		  {
			_tblHSEWorkPermitTypeRepository = tblHSEWorkPermitTypeRepository;
			_tblHSEWorkPermitTypesExcelExporter = tblHSEWorkPermitTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEWorkPermitTypeForViewDto>> GetAll(GetAllTblHSEWorkPermitTypesInput input)
         {
			
			var filteredTblHSEWorkPermitTypes = _tblHSEWorkPermitTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WorkPermitTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.WorkPermitTypeNameFilter),  e => e.WorkPermitTypeName == input.WorkPermitTypeNameFilter);

			var pagedAndFilteredTblHSEWorkPermitTypes = filteredTblHSEWorkPermitTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEWorkPermitTypes = from o in pagedAndFilteredTblHSEWorkPermitTypes
                         select new GetTblHSEWorkPermitTypeForViewDto() {
							TblHSEWorkPermitType = new TblHSEWorkPermitTypeDto
							{
                                WorkPermitTypeName = o.WorkPermitTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEWorkPermitTypes.CountAsync();

            return new PagedResultDto<GetTblHSEWorkPermitTypeForViewDto>(
                totalCount,
                await tblHSEWorkPermitTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEWorkPermitTypeForViewDto> GetTblHSEWorkPermitTypeForView(int id)
         {
            var tblHSEWorkPermitType = await _tblHSEWorkPermitTypeRepository.GetAsync(id);

            var output = new GetTblHSEWorkPermitTypeForViewDto { TblHSEWorkPermitType = ObjectMapper.Map<TblHSEWorkPermitTypeDto>(tblHSEWorkPermitType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitTypes_Edit)]
		 public async Task<GetTblHSEWorkPermitTypeForEditOutput> GetTblHSEWorkPermitTypeForEdit(EntityDto input)
         {
            var tblHSEWorkPermitType = await _tblHSEWorkPermitTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEWorkPermitTypeForEditOutput {TblHSEWorkPermitType = ObjectMapper.Map<CreateOrEditTblHSEWorkPermitTypeDto>(tblHSEWorkPermitType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEWorkPermitTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEWorkPermitTypeDto input)
         {
            var tblHSEWorkPermitType = ObjectMapper.Map<TblHSEWorkPermitType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEWorkPermitType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEWorkPermitTypeRepository.InsertAsync(tblHSEWorkPermitType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEWorkPermitTypeDto input)
         {
            var tblHSEWorkPermitType = await _tblHSEWorkPermitTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEWorkPermitType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEWorkPermitTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEWorkPermitTypesToExcel(GetAllTblHSEWorkPermitTypesForExcelInput input)
         {
			
			var filteredTblHSEWorkPermitTypes = _tblHSEWorkPermitTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WorkPermitTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.WorkPermitTypeNameFilter),  e => e.WorkPermitTypeName == input.WorkPermitTypeNameFilter);

			var query = (from o in filteredTblHSEWorkPermitTypes
                         select new GetTblHSEWorkPermitTypeForViewDto() { 
							TblHSEWorkPermitType = new TblHSEWorkPermitTypeDto
							{
                                WorkPermitTypeName = o.WorkPermitTypeName,
                                Id = o.Id
							}
						 });


            var tblHSEWorkPermitTypeListDtos = await query.ToListAsync();

            return _tblHSEWorkPermitTypesExcelExporter.ExportToFile(tblHSEWorkPermitTypeListDtos);
         }


    }
}