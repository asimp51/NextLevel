

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.ObjectiveManagement.Exporting;
//using GRC.ObjectiveManagement.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.ObjectiveManagement
//{
//	[AbpAuthorize(AppPermissions.Pages_FollowUps)]
//    public class FollowUpsAppService : GRCAppServiceBase, IFollowUpsAppService
//    {
//		 private readonly IRepository<FollowUp> _followUpRepository;
//		 private readonly IFollowUpsExcelExporter _followUpsExcelExporter;
		 

//		  public FollowUpsAppService(IRepository<FollowUp> followUpRepository, IFollowUpsExcelExporter followUpsExcelExporter ) 
//		  {
//			_followUpRepository = followUpRepository;
//			_followUpsExcelExporter = followUpsExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetFollowUpForViewDto>> GetAll(GetAllFollowUpsInput input)
//         {
			
//			var filteredFollowUps = _followUpRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comments.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
//						.WhereIf(input.MinObjectiveIdFilter != null, e => e.ObjectiveId >= input.MinObjectiveIdFilter)
//						.WhereIf(input.MaxObjectiveIdFilter != null, e => e.ObjectiveId <= input.MaxObjectiveIdFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
//						.WhereIf(input.MinNextFollowUpDateFilter != null, e => e.NextFollowUpDate >= input.MinNextFollowUpDateFilter)
//						.WhereIf(input.MaxNextFollowUpDateFilter != null, e => e.NextFollowUpDate <= input.MaxNextFollowUpDateFilter)
//						.WhereIf(input.MinCommentedByFilter != null, e => e.CommentedBy >= input.MinCommentedByFilter)
//						.WhereIf(input.MaxCommentedByFilter != null, e => e.CommentedBy <= input.MaxCommentedByFilter)
//						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
//						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter);

//			var pagedAndFilteredFollowUps = filteredFollowUps
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var followUps = from o in pagedAndFilteredFollowUps
//                         select new GetFollowUpForViewDto() {
//							FollowUp = new FollowUpDto
//							{
//                                ObjectiveId = o.ObjectiveId,
//                                Comments = o.Comments,
//                                FilePath = o.FilePath,
//                                NextFollowUpDate = o.NextFollowUpDate,
//                                CommentedBy = o.CommentedBy,
//                                Progress = o.Progress,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredFollowUps.CountAsync();

//            return new PagedResultDto<GetFollowUpForViewDto>(
//                totalCount,
//                await followUps.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetFollowUpForViewDto> GetFollowUpForView(int id)
//         {
//            var followUp = await _followUpRepository.GetAsync(id);

//            var output = new GetFollowUpForViewDto { FollowUp = ObjectMapper.Map<FollowUpDto>(followUp) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_FollowUps_Edit)]
//		 public async Task<GetFollowUpForEditOutput> GetFollowUpForEdit(EntityDto input)
//         {
//            var followUp = await _followUpRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetFollowUpForEditOutput {FollowUp = ObjectMapper.Map<CreateOrEditFollowUpDto>(followUp)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditFollowUpDto input)
//         {
//			for (int i = 0; i < input.FollowUps.Count; i++)
//			{
//				var followUp = ObjectMapper.Map<FollowUp>(input.FollowUps[i]);
//				if (AbpSession.TenantId != null)
//				{
//					followUp.TenantId = (int?)AbpSession.TenantId;
//				}
//				followUp.ObjectiveId = input.ObjectiveId;
//				 await _followUpRepository.InsertOrUpdateAsync(followUp);
				
//			}

//			//         if(input.Id == null){
//			//	await Create(input);
//			//}
//			//else{
//			//	await Update(input);
//			//}
//		}

//		[AbpAuthorize(AppPermissions.Pages_FollowUps_Create)]
//		 protected virtual async Task Create(CreateOrEditFollowUpDto input)
//         {
//            var followUp = ObjectMapper.Map<FollowUp>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				followUp.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _followUpRepository.InsertAsync(followUp);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_FollowUps_Edit)]
//		 protected virtual async Task Update(CreateOrEditFollowUpDto input)
//         {
//            var followUp = await _followUpRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, followUp);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_FollowUps_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _followUpRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetFollowUpsToExcel(GetAllFollowUpsForExcelInput input)
//         {
			
//			var filteredFollowUps = _followUpRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comments.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
//						.WhereIf(input.MinObjectiveIdFilter != null, e => e.ObjectiveId >= input.MinObjectiveIdFilter)
//						.WhereIf(input.MaxObjectiveIdFilter != null, e => e.ObjectiveId <= input.MaxObjectiveIdFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
//						.WhereIf(input.MinNextFollowUpDateFilter != null, e => e.NextFollowUpDate >= input.MinNextFollowUpDateFilter)
//						.WhereIf(input.MaxNextFollowUpDateFilter != null, e => e.NextFollowUpDate <= input.MaxNextFollowUpDateFilter)
//						.WhereIf(input.MinCommentedByFilter != null, e => e.CommentedBy >= input.MinCommentedByFilter)
//						.WhereIf(input.MaxCommentedByFilter != null, e => e.CommentedBy <= input.MaxCommentedByFilter)
//						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
//						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter);

//			var query = (from o in filteredFollowUps
//                         select new GetFollowUpForViewDto() { 
//							FollowUp = new FollowUpDto
//							{
//                                ObjectiveId = o.ObjectiveId,
//                                Comments = o.Comments,
//                                FilePath = o.FilePath,
//                                NextFollowUpDate = o.NextFollowUpDate,
//                                CommentedBy = o.CommentedBy,
//                                Progress = o.Progress,
//                                Id = o.Id
//							}
//						 });


//            var followUpListDtos = await query.ToListAsync();

//            return _followUpsExcelExporter.ExportToFile(followUpListDtos);
//         }


//    }
//}