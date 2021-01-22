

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEOperationControlTypes)]
    public class TblHSEOperationControlTypesAppService : GRCAppServiceBase, ITblHSEOperationControlTypesAppService
    {
		 private readonly IRepository<TblHSEOperationControlType> _tblHSEOperationControlTypeRepository;
		 private readonly ITblHSEOperationControlTypesExcelExporter _tblHSEOperationControlTypesExcelExporter;
		 

		  public TblHSEOperationControlTypesAppService(IRepository<TblHSEOperationControlType> tblHSEOperationControlTypeRepository, ITblHSEOperationControlTypesExcelExporter tblHSEOperationControlTypesExcelExporter ) 
		  {
			_tblHSEOperationControlTypeRepository = tblHSEOperationControlTypeRepository;
			_tblHSEOperationControlTypesExcelExporter = tblHSEOperationControlTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEOperationControlTypeForViewDto>> GetAll(GetAllTblHSEOperationControlTypesInput input)
         {
			
			var filteredTblHSEOperationControlTypes = _tblHSEOperationControlTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.OperationControlTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.OperationControlTypeNameFilter),  e => e.OperationControlTypeName == input.OperationControlTypeNameFilter);

			var pagedAndFilteredTblHSEOperationControlTypes = filteredTblHSEOperationControlTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEOperationControlTypes = from o in pagedAndFilteredTblHSEOperationControlTypes
                         select new GetTblHSEOperationControlTypeForViewDto() {
							TblHSEOperationControlType = new TblHSEOperationControlTypeDto
							{
                                OperationControlTypeName = o.OperationControlTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEOperationControlTypes.CountAsync();

            return new PagedResultDto<GetTblHSEOperationControlTypeForViewDto>(
                totalCount,
                await tblHSEOperationControlTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEOperationControlTypeForViewDto> GetTblHSEOperationControlTypeForView(int id)
         {
            var tblHSEOperationControlType = await _tblHSEOperationControlTypeRepository.GetAsync(id);

            var output = new GetTblHSEOperationControlTypeForViewDto { TblHSEOperationControlType = ObjectMapper.Map<TblHSEOperationControlTypeDto>(tblHSEOperationControlType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEOperationControlTypes_Edit)]
		 public async Task<GetTblHSEOperationControlTypeForEditOutput> GetTblHSEOperationControlTypeForEdit(EntityDto input)
         {
            var tblHSEOperationControlType = await _tblHSEOperationControlTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEOperationControlTypeForEditOutput {TblHSEOperationControlType = ObjectMapper.Map<CreateOrEditTblHSEOperationControlTypeDto>(tblHSEOperationControlType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEOperationControlTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEOperationControlTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEOperationControlTypeDto input)
         {
            var tblHSEOperationControlType = ObjectMapper.Map<TblHSEOperationControlType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEOperationControlType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEOperationControlTypeRepository.InsertAsync(tblHSEOperationControlType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEOperationControlTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEOperationControlTypeDto input)
         {
            var tblHSEOperationControlType = await _tblHSEOperationControlTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEOperationControlType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEOperationControlTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEOperationControlTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEOperationControlTypesToExcel(GetAllTblHSEOperationControlTypesForExcelInput input)
         {
			
			var filteredTblHSEOperationControlTypes = _tblHSEOperationControlTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.OperationControlTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.OperationControlTypeNameFilter),  e => e.OperationControlTypeName == input.OperationControlTypeNameFilter);

			var query = (from o in filteredTblHSEOperationControlTypes
                         select new GetTblHSEOperationControlTypeForViewDto() { 
							TblHSEOperationControlType = new TblHSEOperationControlTypeDto
							{
                                OperationControlTypeName = o.OperationControlTypeName,
                                Id = o.Id
							}
						 });


            var tblHSEOperationControlTypeListDtos = await query.ToListAsync();

            return _tblHSEOperationControlTypesExcelExporter.ExportToFile(tblHSEOperationControlTypeListDtos);
         }


    }
}