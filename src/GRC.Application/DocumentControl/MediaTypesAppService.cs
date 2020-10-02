

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.DocumentControl.Exporting;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.DocumentControl
{
	[AbpAuthorize(AppPermissions.Pages_MediaTypes)]
    public class MediaTypesAppService : GRCAppServiceBase, IMediaTypesAppService
    {
		 private readonly IRepository<MediaType> _mediaTypeRepository;
		 private readonly IMediaTypesExcelExporter _mediaTypesExcelExporter;
		 

		  public MediaTypesAppService(IRepository<MediaType> mediaTypeRepository, IMediaTypesExcelExporter mediaTypesExcelExporter ) 
		  {
			_mediaTypeRepository = mediaTypeRepository;
			_mediaTypesExcelExporter = mediaTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetMediaTypeForViewDto>> GetAll(GetAllMediaTypesInput input)
         {
			
			var filteredMediaTypes = _mediaTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MediaTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MediaTypeNameFilter),  e => e.MediaTypeName == input.MediaTypeNameFilter);

			var pagedAndFilteredMediaTypes = filteredMediaTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var mediaTypes = from o in pagedAndFilteredMediaTypes
                         select new GetMediaTypeForViewDto() {
							MediaType = new MediaTypeDto
							{
                                MediaTypeName = o.MediaTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredMediaTypes.CountAsync();

            return new PagedResultDto<GetMediaTypeForViewDto>(
                totalCount,
                await mediaTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetMediaTypeForViewDto> GetMediaTypeForView(int id)
         {
            var mediaType = await _mediaTypeRepository.GetAsync(id);

            var output = new GetMediaTypeForViewDto { MediaType = ObjectMapper.Map<MediaTypeDto>(mediaType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_MediaTypes_Edit)]
		 public async Task<GetMediaTypeForEditOutput> GetMediaTypeForEdit(EntityDto input)
         {
            var mediaType = await _mediaTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetMediaTypeForEditOutput {MediaType = ObjectMapper.Map<CreateOrEditMediaTypeDto>(mediaType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditMediaTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_MediaTypes_Create)]
		 protected virtual async Task Create(CreateOrEditMediaTypeDto input)
         {
            var mediaType = ObjectMapper.Map<MediaType>(input);

			
			if (AbpSession.TenantId != null)
			{
				mediaType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _mediaTypeRepository.InsertAsync(mediaType);
         }

		 [AbpAuthorize(AppPermissions.Pages_MediaTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditMediaTypeDto input)
         {
            var mediaType = await _mediaTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, mediaType);
         }

		 [AbpAuthorize(AppPermissions.Pages_MediaTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _mediaTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetMediaTypesToExcel(GetAllMediaTypesForExcelInput input)
         {
			
			var filteredMediaTypes = _mediaTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MediaTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MediaTypeNameFilter),  e => e.MediaTypeName == input.MediaTypeNameFilter);

			var query = (from o in filteredMediaTypes
                         select new GetMediaTypeForViewDto() { 
							MediaType = new MediaTypeDto
							{
                                MediaTypeName = o.MediaTypeName,
                                Id = o.Id
							}
						 });


            var mediaTypeListDtos = await query.ToListAsync();

            return _mediaTypesExcelExporter.ExportToFile(mediaTypeListDtos);
         }


    }
}