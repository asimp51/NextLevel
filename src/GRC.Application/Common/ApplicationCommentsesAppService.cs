

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Common
{
	[AbpAuthorize(AppPermissions.Pages_ApplicationCommentses)]
    public class ApplicationCommentsesAppService : GRCAppServiceBase, IApplicationCommentsesAppService
    {
		 private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
		 private readonly IApplicationCommentsesExcelExporter _applicationCommentsesExcelExporter;
		 

		  public ApplicationCommentsesAppService(IRepository<ApplicationComments> applicationCommentsRepository, IApplicationCommentsesExcelExporter applicationCommentsesExcelExporter ) 
		  {
			_applicationCommentsRepository = applicationCommentsRepository;
			_applicationCommentsesExcelExporter = applicationCommentsesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetApplicationCommentsForViewDto>> GetAll(GetAllApplicationCommentsesInput input)
         {
			
			var filteredApplicationCommentses = _applicationCommentsRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.ModuleId.Contains(input.Filter) || e.Username.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Coordinates.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter),  e => e.Comment == input.CommentFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter),  e => e.Latitude == input.LatitudeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter),  e => e.Longitude == input.LongitudeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CoordinatesFilter),  e => e.Coordinates == input.CoordinatesFilter);

			var pagedAndFilteredApplicationCommentses = filteredApplicationCommentses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var applicationCommentses = from o in pagedAndFilteredApplicationCommentses
                         select new GetApplicationCommentsForViewDto() {
							ApplicationComments = new ApplicationCommentsDto
							{
                                Comment = o.Comment,
                                MasterRecordId = o.MasterRecordId,
                                ModuleName = o.ModuleName,
                                ModuleId = o.ModuleId,
                                Username = o.Username,
                                FilePath = o.FilePath,
                                ParentId = o.ParentId,
                                Latitude = o.Latitude,
                                Longitude = o.Longitude,
                                Coordinates = o.Coordinates,
                                Id = o.Id
							}
						};

            var totalCount = await filteredApplicationCommentses.CountAsync();

            return new PagedResultDto<GetApplicationCommentsForViewDto>(
                totalCount,
                await applicationCommentses.ToListAsync()
            );
         }
		 
		 public async Task<GetApplicationCommentsForViewDto> GetApplicationCommentsForView(int id)
         {
            var applicationComments = await _applicationCommentsRepository.GetAsync(id);

            var output = new GetApplicationCommentsForViewDto { ApplicationComments = ObjectMapper.Map<ApplicationCommentsDto>(applicationComments) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Edit)]
		 public async Task<GetApplicationCommentsForEditOutput> GetApplicationCommentsForEdit(EntityDto input)
         {
            var applicationComments = await _applicationCommentsRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetApplicationCommentsForEditOutput {ApplicationComments = ObjectMapper.Map<CreateOrEditApplicationCommentsDto>(applicationComments)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditApplicationCommentsDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Create)]
		 protected virtual async Task Create(CreateOrEditApplicationCommentsDto input)
         {
            var applicationComments = ObjectMapper.Map<ApplicationComments>(input);

			
			if (AbpSession.TenantId != null)
			{
				applicationComments.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _applicationCommentsRepository.InsertAsync(applicationComments);
         }

		 [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Edit)]
		 protected virtual async Task Update(CreateOrEditApplicationCommentsDto input)
         {
            var applicationComments = await _applicationCommentsRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, applicationComments);
         }

		 [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _applicationCommentsRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetApplicationCommentsesToExcel(GetAllApplicationCommentsesForExcelInput input)
         {
			
			var filteredApplicationCommentses = _applicationCommentsRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.ModuleId.Contains(input.Filter) || e.Username.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Coordinates.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter),  e => e.Comment == input.CommentFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter),  e => e.Latitude == input.LatitudeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter),  e => e.Longitude == input.LongitudeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CoordinatesFilter),  e => e.Coordinates == input.CoordinatesFilter);

			var query = (from o in filteredApplicationCommentses
                         select new GetApplicationCommentsForViewDto() { 
							ApplicationComments = new ApplicationCommentsDto
							{
                                Comment = o.Comment,
                                MasterRecordId = o.MasterRecordId,
                                ModuleName = o.ModuleName,
                                ModuleId = o.ModuleId,
                                Username = o.Username,
                                FilePath = o.FilePath,
                                ParentId = o.ParentId,
                                Latitude = o.Latitude,
                                Longitude = o.Longitude,
                                Coordinates = o.Coordinates,
                                Id = o.Id
							}
						 });


            var applicationCommentsListDtos = await query.ToListAsync();

            return _applicationCommentsesExcelExporter.ExportToFile(applicationCommentsListDtos);
         }


    }
}