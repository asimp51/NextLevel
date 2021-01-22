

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEMSDSTypes)]
    public class TblHSEMSDSTypesAppService : GRCAppServiceBase, ITblHSEMSDSTypesAppService
    {
		 private readonly IRepository<TblHSEMSDSType> _tblHSEMSDSTypeRepository;
		 private readonly ITblHSEMSDSTypesExcelExporter _tblHSEMSDSTypesExcelExporter;
		 

		  public TblHSEMSDSTypesAppService(IRepository<TblHSEMSDSType> tblHSEMSDSTypeRepository, ITblHSEMSDSTypesExcelExporter tblHSEMSDSTypesExcelExporter ) 
		  {
			_tblHSEMSDSTypeRepository = tblHSEMSDSTypeRepository;
			_tblHSEMSDSTypesExcelExporter = tblHSEMSDSTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEMSDSTypeForViewDto>> GetAll(GetAllTblHSEMSDSTypesInput input)
         {
			
			var filteredTblHSEMSDSTypes = _tblHSEMSDSTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MSDSTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MSDSTypeNameFilter),  e => e.MSDSTypeName == input.MSDSTypeNameFilter);

			var pagedAndFilteredTblHSEMSDSTypes = filteredTblHSEMSDSTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEMSDSTypes = from o in pagedAndFilteredTblHSEMSDSTypes
                         select new GetTblHSEMSDSTypeForViewDto() {
							TblHSEMSDSType = new TblHSEMSDSTypeDto
							{
                                MSDSTypeName = o.MSDSTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEMSDSTypes.CountAsync();

            return new PagedResultDto<GetTblHSEMSDSTypeForViewDto>(
                totalCount,
                await tblHSEMSDSTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEMSDSTypeForViewDto> GetTblHSEMSDSTypeForView(int id)
         {
            var tblHSEMSDSType = await _tblHSEMSDSTypeRepository.GetAsync(id);

            var output = new GetTblHSEMSDSTypeForViewDto { TblHSEMSDSType = ObjectMapper.Map<TblHSEMSDSTypeDto>(tblHSEMSDSType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEMSDSTypes_Edit)]
		 public async Task<GetTblHSEMSDSTypeForEditOutput> GetTblHSEMSDSTypeForEdit(EntityDto input)
         {
            var tblHSEMSDSType = await _tblHSEMSDSTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEMSDSTypeForEditOutput {TblHSEMSDSType = ObjectMapper.Map<CreateOrEditTblHSEMSDSTypeDto>(tblHSEMSDSType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEMSDSTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEMSDSTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEMSDSTypeDto input)
         {
            var tblHSEMSDSType = ObjectMapper.Map<TblHSEMSDSType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEMSDSType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEMSDSTypeRepository.InsertAsync(tblHSEMSDSType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEMSDSTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEMSDSTypeDto input)
         {
            var tblHSEMSDSType = await _tblHSEMSDSTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEMSDSType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEMSDSTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEMSDSTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEMSDSTypesToExcel(GetAllTblHSEMSDSTypesForExcelInput input)
         {
			
			var filteredTblHSEMSDSTypes = _tblHSEMSDSTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MSDSTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MSDSTypeNameFilter),  e => e.MSDSTypeName == input.MSDSTypeNameFilter);

			var query = (from o in filteredTblHSEMSDSTypes
                         select new GetTblHSEMSDSTypeForViewDto() { 
							TblHSEMSDSType = new TblHSEMSDSTypeDto
							{
                                MSDSTypeName = o.MSDSTypeName,
                                Id = o.Id
							}
						 });


            var tblHSEMSDSTypeListDtos = await query.ToListAsync();

            return _tblHSEMSDSTypesExcelExporter.ExportToFile(tblHSEMSDSTypeListDtos);
         }


    }
}