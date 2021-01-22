

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.Master.DocumentControl.Exporting;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.Master.DocumentControl
{
	[AbpAuthorize(AppPermissions.Pages_TblQMSMediaTypes)]
    public class TblQMSMediaTypesAppService : GRCAppServiceBase, ITblQMSMediaTypesAppService
    {
		 private readonly IRepository<TblQMSMediaType> _tblQMSMediaTypeRepository;
		 private readonly ITblQMSMediaTypesExcelExporter _tblQMSMediaTypesExcelExporter;
		 

		  public TblQMSMediaTypesAppService(IRepository<TblQMSMediaType> tblQMSMediaTypeRepository, ITblQMSMediaTypesExcelExporter tblQMSMediaTypesExcelExporter ) 
		  {
			_tblQMSMediaTypeRepository = tblQMSMediaTypeRepository;
			_tblQMSMediaTypesExcelExporter = tblQMSMediaTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSMediaTypeForViewDto>> GetAll(GetAllTblQMSMediaTypesInput input)
         {
			
			var filteredTblQMSMediaTypes = _tblQMSMediaTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MediaTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MediaTypeNameFilter),  e => e.MediaTypeName == input.MediaTypeNameFilter);

			var pagedAndFilteredTblQMSMediaTypes = filteredTblQMSMediaTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSMediaTypes = from o in pagedAndFilteredTblQMSMediaTypes
                         select new GetTblQMSMediaTypeForViewDto() {
							TblQMSMediaType = new TblQMSMediaTypeDto
							{
                                MediaTypeName = o.MediaTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSMediaTypes.CountAsync();

            return new PagedResultDto<GetTblQMSMediaTypeForViewDto>(
                totalCount,
                await tblQMSMediaTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSMediaTypeForViewDto> GetTblQMSMediaTypeForView(int id)
         {
            var tblQMSMediaType = await _tblQMSMediaTypeRepository.GetAsync(id);

            var output = new GetTblQMSMediaTypeForViewDto { TblQMSMediaType = ObjectMapper.Map<TblQMSMediaTypeDto>(tblQMSMediaType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblQMSMediaTypes_Edit)]
		 public async Task<GetTblQMSMediaTypeForEditOutput> GetTblQMSMediaTypeForEdit(EntityDto input)
         {
            var tblQMSMediaType = await _tblQMSMediaTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSMediaTypeForEditOutput {TblQMSMediaType = ObjectMapper.Map<CreateOrEditTblQMSMediaTypeDto>(tblQMSMediaType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSMediaTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSMediaTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSMediaTypeDto input)
         {
            var tblQMSMediaType = ObjectMapper.Map<TblQMSMediaType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSMediaType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSMediaTypeRepository.InsertAsync(tblQMSMediaType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSMediaTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSMediaTypeDto input)
         {
            var tblQMSMediaType = await _tblQMSMediaTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSMediaType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSMediaTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSMediaTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSMediaTypesToExcel(GetAllTblQMSMediaTypesForExcelInput input)
         {
			
			var filteredTblQMSMediaTypes = _tblQMSMediaTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MediaTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MediaTypeNameFilter),  e => e.MediaTypeName == input.MediaTypeNameFilter);

			var query = (from o in filteredTblQMSMediaTypes
                         select new GetTblQMSMediaTypeForViewDto() { 
							TblQMSMediaType = new TblQMSMediaTypeDto
							{
                                MediaTypeName = o.MediaTypeName,
                                Id = o.Id
							}
						 });


            var tblQMSMediaTypeListDtos = await query.ToListAsync();

            return _tblQMSMediaTypesExcelExporter.ExportToFile(tblQMSMediaTypeListDtos);
         }


    }
}