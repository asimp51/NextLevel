

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_BodyParts)]
    public class BodyPartsAppService : GRCAppServiceBase, IBodyPartsAppService
    {
		 private readonly IRepository<BodyPart> _bodyPartRepository;
		 private readonly IBodyPartsExcelExporter _bodyPartsExcelExporter;
		 

		  public BodyPartsAppService(IRepository<BodyPart> bodyPartRepository, IBodyPartsExcelExporter bodyPartsExcelExporter ) 
		  {
			_bodyPartRepository = bodyPartRepository;
			_bodyPartsExcelExporter = bodyPartsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetBodyPartForViewDto>> GetAll(GetAllBodyPartsInput input)
         {
			
			var filteredBodyParts = _bodyPartRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.BodyName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.BodyNameFilter),  e => e.BodyName == input.BodyNameFilter);

			var pagedAndFilteredBodyParts = filteredBodyParts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var bodyParts = from o in pagedAndFilteredBodyParts
                         select new GetBodyPartForViewDto() {
							BodyPart = new BodyPartDto
							{
                                BodyName = o.BodyName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredBodyParts.CountAsync();

            return new PagedResultDto<GetBodyPartForViewDto>(
                totalCount,
                await bodyParts.ToListAsync()
            );
         }
		 
		 public async Task<GetBodyPartForViewDto> GetBodyPartForView(int id)
         {
            var bodyPart = await _bodyPartRepository.GetAsync(id);

            var output = new GetBodyPartForViewDto { BodyPart = ObjectMapper.Map<BodyPartDto>(bodyPart) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_BodyParts_Edit)]
		 public async Task<GetBodyPartForEditOutput> GetBodyPartForEdit(EntityDto input)
         {
            var bodyPart = await _bodyPartRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetBodyPartForEditOutput {BodyPart = ObjectMapper.Map<CreateOrEditBodyPartDto>(bodyPart)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditBodyPartDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_BodyParts_Create)]
		 protected virtual async Task Create(CreateOrEditBodyPartDto input)
         {
            var bodyPart = ObjectMapper.Map<BodyPart>(input);

			
			if (AbpSession.TenantId != null)
			{
				bodyPart.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _bodyPartRepository.InsertAsync(bodyPart);
         }

		 [AbpAuthorize(AppPermissions.Pages_BodyParts_Edit)]
		 protected virtual async Task Update(CreateOrEditBodyPartDto input)
         {
            var bodyPart = await _bodyPartRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, bodyPart);
         }

		 [AbpAuthorize(AppPermissions.Pages_BodyParts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _bodyPartRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetBodyPartsToExcel(GetAllBodyPartsForExcelInput input)
         {
			
			var filteredBodyParts = _bodyPartRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.BodyName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.BodyNameFilter),  e => e.BodyName == input.BodyNameFilter);

			var query = (from o in filteredBodyParts
                         select new GetBodyPartForViewDto() { 
							BodyPart = new BodyPartDto
							{
                                BodyName = o.BodyName,
                                Id = o.Id
							}
						 });


            var bodyPartListDtos = await query.ToListAsync();

            return _bodyPartsExcelExporter.ExportToFile(bodyPartListDtos);
         }


    }
}