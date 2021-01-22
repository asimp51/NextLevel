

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEProposedControlTypes)]
    public class TblHSEProposedControlTypesAppService : GRCAppServiceBase, ITblHSEProposedControlTypesAppService
    {
		 private readonly IRepository<TblHSEProposedControlType> _tblHSEProposedControlTypeRepository;
		 private readonly ITblHSEProposedControlTypesExcelExporter _tblHSEProposedControlTypesExcelExporter;
		 

		  public TblHSEProposedControlTypesAppService(IRepository<TblHSEProposedControlType> tblHSEProposedControlTypeRepository, ITblHSEProposedControlTypesExcelExporter tblHSEProposedControlTypesExcelExporter ) 
		  {
			_tblHSEProposedControlTypeRepository = tblHSEProposedControlTypeRepository;
			_tblHSEProposedControlTypesExcelExporter = tblHSEProposedControlTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEProposedControlTypeForViewDto>> GetAll(GetAllTblHSEProposedControlTypesInput input)
         {
			
			var filteredTblHSEProposedControlTypes = _tblHSEProposedControlTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProposedControlTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProposedControlTypeNameFilter),  e => e.ProposedControlTypeName == input.ProposedControlTypeNameFilter);

			var pagedAndFilteredTblHSEProposedControlTypes = filteredTblHSEProposedControlTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEProposedControlTypes = from o in pagedAndFilteredTblHSEProposedControlTypes
                         select new GetTblHSEProposedControlTypeForViewDto() {
							TblHSEProposedControlType = new TblHSEProposedControlTypeDto
							{
                                ProposedControlTypeName = o.ProposedControlTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEProposedControlTypes.CountAsync();

            return new PagedResultDto<GetTblHSEProposedControlTypeForViewDto>(
                totalCount,
                await tblHSEProposedControlTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEProposedControlTypeForViewDto> GetTblHSEProposedControlTypeForView(int id)
         {
            var tblHSEProposedControlType = await _tblHSEProposedControlTypeRepository.GetAsync(id);

            var output = new GetTblHSEProposedControlTypeForViewDto { TblHSEProposedControlType = ObjectMapper.Map<TblHSEProposedControlTypeDto>(tblHSEProposedControlType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEProposedControlTypes_Edit)]
		 public async Task<GetTblHSEProposedControlTypeForEditOutput> GetTblHSEProposedControlTypeForEdit(EntityDto input)
         {
            var tblHSEProposedControlType = await _tblHSEProposedControlTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEProposedControlTypeForEditOutput {TblHSEProposedControlType = ObjectMapper.Map<CreateOrEditTblHSEProposedControlTypeDto>(tblHSEProposedControlType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEProposedControlTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEProposedControlTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEProposedControlTypeDto input)
         {
            var tblHSEProposedControlType = ObjectMapper.Map<TblHSEProposedControlType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEProposedControlType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEProposedControlTypeRepository.InsertAsync(tblHSEProposedControlType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEProposedControlTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEProposedControlTypeDto input)
         {
            var tblHSEProposedControlType = await _tblHSEProposedControlTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEProposedControlType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEProposedControlTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEProposedControlTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEProposedControlTypesToExcel(GetAllTblHSEProposedControlTypesForExcelInput input)
         {
			
			var filteredTblHSEProposedControlTypes = _tblHSEProposedControlTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProposedControlTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProposedControlTypeNameFilter),  e => e.ProposedControlTypeName == input.ProposedControlTypeNameFilter);

			var query = (from o in filteredTblHSEProposedControlTypes
                         select new GetTblHSEProposedControlTypeForViewDto() { 
							TblHSEProposedControlType = new TblHSEProposedControlTypeDto
							{
                                ProposedControlTypeName = o.ProposedControlTypeName,
                                Id = o.Id
							}
						 });


            var tblHSEProposedControlTypeListDtos = await query.ToListAsync();

            return _tblHSEProposedControlTypesExcelExporter.ExportToFile(tblHSEProposedControlTypeListDtos);
         }


    }
}