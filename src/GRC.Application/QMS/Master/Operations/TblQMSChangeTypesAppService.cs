

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.Master.Operations.Exporting;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblQMSChangeTypes)]
    public class TblQMSChangeTypesAppService : GRCAppServiceBase, ITblQMSChangeTypesAppService
    {
		 private readonly IRepository<TblQMSChangeType> _tblQMSChangeTypeRepository;
		 private readonly ITblQMSChangeTypesExcelExporter _tblQMSChangeTypesExcelExporter;
		 

		  public TblQMSChangeTypesAppService(IRepository<TblQMSChangeType> tblQMSChangeTypeRepository, ITblQMSChangeTypesExcelExporter tblQMSChangeTypesExcelExporter ) 
		  {
			_tblQMSChangeTypeRepository = tblQMSChangeTypeRepository;
			_tblQMSChangeTypesExcelExporter = tblQMSChangeTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSChangeTypeForViewDto>> GetAll(GetAllTblQMSChangeTypesInput input)
         {
			
			var filteredTblQMSChangeTypes = _tblQMSChangeTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChangeTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChangeTypeNameFilter),  e => e.ChangeTypeName == input.ChangeTypeNameFilter);

			var pagedAndFilteredTblQMSChangeTypes = filteredTblQMSChangeTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSChangeTypes = from o in pagedAndFilteredTblQMSChangeTypes
                         select new GetTblQMSChangeTypeForViewDto() {
							TblQMSChangeType = new TblQMSChangeTypeDto
							{
                                ChangeTypeName = o.ChangeTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSChangeTypes.CountAsync();

            return new PagedResultDto<GetTblQMSChangeTypeForViewDto>(
                totalCount,
                await tblQMSChangeTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSChangeTypeForViewDto> GetTblQMSChangeTypeForView(int id)
         {
            var tblQMSChangeType = await _tblQMSChangeTypeRepository.GetAsync(id);

            var output = new GetTblQMSChangeTypeForViewDto { TblQMSChangeType = ObjectMapper.Map<TblQMSChangeTypeDto>(tblQMSChangeType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblQMSChangeTypes_Edit)]
		 public async Task<GetTblQMSChangeTypeForEditOutput> GetTblQMSChangeTypeForEdit(EntityDto input)
         {
            var tblQMSChangeType = await _tblQMSChangeTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSChangeTypeForEditOutput {TblQMSChangeType = ObjectMapper.Map<CreateOrEditTblQMSChangeTypeDto>(tblQMSChangeType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSChangeTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSChangeTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSChangeTypeDto input)
         {
            var tblQMSChangeType = ObjectMapper.Map<TblQMSChangeType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSChangeType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSChangeTypeRepository.InsertAsync(tblQMSChangeType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSChangeTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSChangeTypeDto input)
         {
            var tblQMSChangeType = await _tblQMSChangeTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSChangeType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSChangeTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSChangeTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSChangeTypesToExcel(GetAllTblQMSChangeTypesForExcelInput input)
         {
			
			var filteredTblQMSChangeTypes = _tblQMSChangeTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChangeTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChangeTypeNameFilter),  e => e.ChangeTypeName == input.ChangeTypeNameFilter);

			var query = (from o in filteredTblQMSChangeTypes
                         select new GetTblQMSChangeTypeForViewDto() { 
							TblQMSChangeType = new TblQMSChangeTypeDto
							{
                                ChangeTypeName = o.ChangeTypeName,
                                Id = o.Id
							}
						 });


            var tblQMSChangeTypeListDtos = await query.ToListAsync();

            return _tblQMSChangeTypesExcelExporter.ExportToFile(tblQMSChangeTypeListDtos);
         }


    }
}