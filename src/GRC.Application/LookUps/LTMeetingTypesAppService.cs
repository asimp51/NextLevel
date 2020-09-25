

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
	[AbpAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes)]
    public class LTMeetingTypesAppService : GRCAppServiceBase, ILTMeetingTypesAppService
    {
		 private readonly IRepository<LTMeetingType> _ltMeetingTypeRepository;
		 private readonly ILTMeetingTypesExcelExporter _ltMeetingTypesExcelExporter;
		 

		  public LTMeetingTypesAppService(IRepository<LTMeetingType> ltMeetingTypeRepository, ILTMeetingTypesExcelExporter ltMeetingTypesExcelExporter ) 
		  {
			_ltMeetingTypeRepository = ltMeetingTypeRepository;
			_ltMeetingTypesExcelExporter = ltMeetingTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetLTMeetingTypeForViewDto>> GetAll(GetAllLTMeetingTypesInput input)
         {
			
			var filteredLTMeetingTypes = _ltMeetingTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingTypeNameFilter),  e => e.MeetingTypeName == input.MeetingTypeNameFilter);

			var pagedAndFilteredLTMeetingTypes = filteredLTMeetingTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var ltMeetingTypes = from o in pagedAndFilteredLTMeetingTypes
                         select new GetLTMeetingTypeForViewDto() {
							LTMeetingType = new LTMeetingTypeDto
							{
                                MeetingTypeName = o.MeetingTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredLTMeetingTypes.CountAsync();

            return new PagedResultDto<GetLTMeetingTypeForViewDto>(
                totalCount,
                await ltMeetingTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetLTMeetingTypeForViewDto> GetLTMeetingTypeForView(int id)
         {
            var ltMeetingType = await _ltMeetingTypeRepository.GetAsync(id);

            var output = new GetLTMeetingTypeForViewDto { LTMeetingType = ObjectMapper.Map<LTMeetingTypeDto>(ltMeetingType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes_Edit)]
		 public async Task<GetLTMeetingTypeForEditOutput> GetLTMeetingTypeForEdit(EntityDto input)
         {
            var ltMeetingType = await _ltMeetingTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLTMeetingTypeForEditOutput {LTMeetingType = ObjectMapper.Map<CreateOrEditLTMeetingTypeDto>(ltMeetingType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLTMeetingTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes_Create)]
		 protected virtual async Task Create(CreateOrEditLTMeetingTypeDto input)
         {
            var ltMeetingType = ObjectMapper.Map<LTMeetingType>(input);

			
			if (AbpSession.TenantId != null)
			{
				ltMeetingType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _ltMeetingTypeRepository.InsertAsync(ltMeetingType);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditLTMeetingTypeDto input)
         {
            var ltMeetingType = await _ltMeetingTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, ltMeetingType);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _ltMeetingTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLTMeetingTypesToExcel(GetAllLTMeetingTypesForExcelInput input)
         {
			
			var filteredLTMeetingTypes = _ltMeetingTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MeetingTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MeetingTypeNameFilter),  e => e.MeetingTypeName == input.MeetingTypeNameFilter);

			var query = (from o in filteredLTMeetingTypes
                         select new GetLTMeetingTypeForViewDto() { 
							LTMeetingType = new LTMeetingTypeDto
							{
                                MeetingTypeName = o.MeetingTypeName,
                                Id = o.Id
							}
						 });


            var ltMeetingTypeListDtos = await query.ToListAsync();

            return _ltMeetingTypesExcelExporter.ExportToFile(ltMeetingTypeListDtos);
         }


    }
}