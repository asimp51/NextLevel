

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_Administration_LTDesignations)]
    public class LTDesignationsAppService : GRCAppServiceBase, ILTDesignationsAppService
    {
		 private readonly IRepository<LTDesignation> _ltDesignationRepository;
		 private readonly ILTDesignationsExcelExporter _ltDesignationsExcelExporter;
		 

		  public LTDesignationsAppService(IRepository<LTDesignation> ltDesignationRepository, ILTDesignationsExcelExporter ltDesignationsExcelExporter ) 
		  {
			_ltDesignationRepository = ltDesignationRepository;
			_ltDesignationsExcelExporter = ltDesignationsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetLTDesignationForViewDto>> GetAll(GetAllLTDesignationsInput input)
         {
			
			var filteredLTDesignations = _ltDesignationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DesignationTitle.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DesignationTitleFilter),  e => e.DesignationTitle == input.DesignationTitleFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter);

			var pagedAndFilteredLTDesignations = filteredLTDesignations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var ltDesignations = from o in pagedAndFilteredLTDesignations
                         select new GetLTDesignationForViewDto() {
							LTDesignation = new LTDesignationDto
							{
                                DesignationTitle = o.DesignationTitle,
                                ParentId = o.ParentId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredLTDesignations.CountAsync();

            return new PagedResultDto<GetLTDesignationForViewDto>(
                totalCount,
                await ltDesignations.ToListAsync()
            );
         }
		 
		 public async Task<GetLTDesignationForViewDto> GetLTDesignationForView(int id)
         {
            var ltDesignation = await _ltDesignationRepository.GetAsync(id);

            var output = new GetLTDesignationForViewDto { LTDesignation = ObjectMapper.Map<LTDesignationDto>(ltDesignation) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Administration_LTDesignations_Edit)]
		 public async Task<GetLTDesignationForEditOutput> GetLTDesignationForEdit(EntityDto input)
         {
            var ltDesignation = await _ltDesignationRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLTDesignationForEditOutput {LTDesignation = ObjectMapper.Map<CreateOrEditLTDesignationDto>(ltDesignation)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLTDesignationDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTDesignations_Create)]
		 protected virtual async Task Create(CreateOrEditLTDesignationDto input)
         {
            var ltDesignation = ObjectMapper.Map<LTDesignation>(input);

			
			if (AbpSession.TenantId != null)
			{
				ltDesignation.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _ltDesignationRepository.InsertAsync(ltDesignation);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTDesignations_Edit)]
		 protected virtual async Task Update(CreateOrEditLTDesignationDto input)
         {
            var ltDesignation = await _ltDesignationRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, ltDesignation);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTDesignations_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _ltDesignationRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLTDesignationsToExcel(GetAllLTDesignationsForExcelInput input)
         {
			
			var filteredLTDesignations = _ltDesignationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DesignationTitle.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DesignationTitleFilter),  e => e.DesignationTitle == input.DesignationTitleFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter);

			var query = (from o in filteredLTDesignations
                         select new GetLTDesignationForViewDto() { 
							LTDesignation = new LTDesignationDto
							{
                                DesignationTitle = o.DesignationTitle,
                                ParentId = o.ParentId,
                                Id = o.Id
							}
						 });


            var ltDesignationListDtos = await query.ToListAsync();

            return _ltDesignationsExcelExporter.ExportToFile(ltDesignationListDtos);
         }


    }
}