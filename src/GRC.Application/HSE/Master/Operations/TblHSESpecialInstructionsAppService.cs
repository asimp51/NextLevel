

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
	[AbpAuthorize(AppPermissions.Pages_TblHSESpecialInstructions)]
    public class TblHSESpecialInstructionsAppService : GRCAppServiceBase, ITblHSESpecialInstructionsAppService
    {
		 private readonly IRepository<TblHSESpecialInstruction> _tblHSESpecialInstructionRepository;
		 private readonly ITblHSESpecialInstructionsExcelExporter _tblHSESpecialInstructionsExcelExporter;
		 

		  public TblHSESpecialInstructionsAppService(IRepository<TblHSESpecialInstruction> tblHSESpecialInstructionRepository, ITblHSESpecialInstructionsExcelExporter tblHSESpecialInstructionsExcelExporter ) 
		  {
			_tblHSESpecialInstructionRepository = tblHSESpecialInstructionRepository;
			_tblHSESpecialInstructionsExcelExporter = tblHSESpecialInstructionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSESpecialInstructionForViewDto>> GetAll(GetAllTblHSESpecialInstructionsInput input)
         {
			
			var filteredTblHSESpecialInstructions = _tblHSESpecialInstructionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SpecialInstructionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SpecialInstructionNameFilter),  e => e.SpecialInstructionName == input.SpecialInstructionNameFilter);

			var pagedAndFilteredTblHSESpecialInstructions = filteredTblHSESpecialInstructions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSESpecialInstructions = from o in pagedAndFilteredTblHSESpecialInstructions
                         select new GetTblHSESpecialInstructionForViewDto() {
							TblHSESpecialInstruction = new TblHSESpecialInstructionDto
							{
                                SpecialInstructionName = o.SpecialInstructionName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSESpecialInstructions.CountAsync();

            return new PagedResultDto<GetTblHSESpecialInstructionForViewDto>(
                totalCount,
                await tblHSESpecialInstructions.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSESpecialInstructionForViewDto> GetTblHSESpecialInstructionForView(int id)
         {
            var tblHSESpecialInstruction = await _tblHSESpecialInstructionRepository.GetAsync(id);

            var output = new GetTblHSESpecialInstructionForViewDto { TblHSESpecialInstruction = ObjectMapper.Map<TblHSESpecialInstructionDto>(tblHSESpecialInstruction) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSESpecialInstructions_Edit)]
		 public async Task<GetTblHSESpecialInstructionForEditOutput> GetTblHSESpecialInstructionForEdit(EntityDto input)
         {
            var tblHSESpecialInstruction = await _tblHSESpecialInstructionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSESpecialInstructionForEditOutput {TblHSESpecialInstruction = ObjectMapper.Map<CreateOrEditTblHSESpecialInstructionDto>(tblHSESpecialInstruction)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSESpecialInstructionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESpecialInstructions_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSESpecialInstructionDto input)
         {
            var tblHSESpecialInstruction = ObjectMapper.Map<TblHSESpecialInstruction>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSESpecialInstruction.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSESpecialInstructionRepository.InsertAsync(tblHSESpecialInstruction);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESpecialInstructions_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSESpecialInstructionDto input)
         {
            var tblHSESpecialInstruction = await _tblHSESpecialInstructionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSESpecialInstruction);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESpecialInstructions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSESpecialInstructionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSESpecialInstructionsToExcel(GetAllTblHSESpecialInstructionsForExcelInput input)
         {
			
			var filteredTblHSESpecialInstructions = _tblHSESpecialInstructionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SpecialInstructionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SpecialInstructionNameFilter),  e => e.SpecialInstructionName == input.SpecialInstructionNameFilter);

			var query = (from o in filteredTblHSESpecialInstructions
                         select new GetTblHSESpecialInstructionForViewDto() { 
							TblHSESpecialInstruction = new TblHSESpecialInstructionDto
							{
                                SpecialInstructionName = o.SpecialInstructionName,
                                Id = o.Id
							}
						 });


            var tblHSESpecialInstructionListDtos = await query.ToListAsync();

            return _tblHSESpecialInstructionsExcelExporter.ExportToFile(tblHSESpecialInstructionListDtos);
         }


    }
}