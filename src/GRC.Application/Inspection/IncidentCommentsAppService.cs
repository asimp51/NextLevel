//using GRC.Inspection;
//					using System.Collections.Generic;


//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.Inspection.Exporting;
//using GRC.Inspection.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.Inspection
//{
//	[AbpAuthorize(AppPermissions.Pages_IncidentComments)]
//    public class IncidentCommentsAppService : GRCAppServiceBase, IIncidentCommentsAppService
//    {
//		 private readonly IRepository<IncidentComment> _incidentCommentRepository;
//		 private readonly IIncidentCommentsExcelExporter _incidentCommentsExcelExporter;
//		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 

//		  public IncidentCommentsAppService(IRepository<IncidentComment> incidentCommentRepository, IIncidentCommentsExcelExporter incidentCommentsExcelExporter , IRepository<Incident, int> lookup_incidentRepository) 
//		  {
//			_incidentCommentRepository = incidentCommentRepository;
//			_incidentCommentsExcelExporter = incidentCommentsExcelExporter;
//			_lookup_incidentRepository = lookup_incidentRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetIncidentCommentForViewDto>> GetAll(GetAllIncidentCommentsInput input)
//         {
			
//			var filteredIncidentComments = _incidentCommentRepository.GetAll()
//						.Include( e => e.IncidentFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comments.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

//			var pagedAndFilteredIncidentComments = filteredIncidentComments
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var incidentComments = from o in pagedAndFilteredIncidentComments
//                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetIncidentCommentForViewDto() {
//							IncidentComment = new IncidentCommentDto
//							{
//                                Comments = o.Comments,
//                                Id = o.Id
//							},
//                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
//						};

//            var totalCount = await filteredIncidentComments.CountAsync();

//            return new PagedResultDto<GetIncidentCommentForViewDto>(
//                totalCount,
//                await incidentComments.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetIncidentCommentForViewDto> GetIncidentCommentForView(int id)
//         {
//            var incidentComment = await _incidentCommentRepository.GetAsync(id);

//            var output = new GetIncidentCommentForViewDto { IncidentComment = ObjectMapper.Map<IncidentCommentDto>(incidentComment) };

//		    if (output.IncidentComment.IncidentId != null)
//            {
//                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentComment.IncidentId);
//                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_IncidentComments_Edit)]
//		 public async Task<GetIncidentCommentForEditOutput> GetIncidentCommentForEdit(EntityDto input)
//         {
//            var incidentComment = await _incidentCommentRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetIncidentCommentForEditOutput {IncidentComment = ObjectMapper.Map<CreateOrEditIncidentCommentDto>(incidentComment)};

//		    if (output.IncidentComment.IncidentId != null)
//            {
//                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentComment.IncidentId);
//                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditIncidentCommentDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_IncidentComments_Create)]
//		 protected virtual async Task Create(CreateOrEditIncidentCommentDto input)
//         {
//            var incidentComment = ObjectMapper.Map<IncidentComment>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				incidentComment.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _incidentCommentRepository.InsertAsync(incidentComment);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_IncidentComments_Edit)]
//		 protected virtual async Task Update(CreateOrEditIncidentCommentDto input)
//         {
//            var incidentComment = await _incidentCommentRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, incidentComment);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_IncidentComments_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _incidentCommentRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetIncidentCommentsToExcel(GetAllIncidentCommentsForExcelInput input)
//         {
			
//			var filteredIncidentComments = _incidentCommentRepository.GetAll()
//						.Include( e => e.IncidentFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comments.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

//			var query = (from o in filteredIncidentComments
//                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetIncidentCommentForViewDto() { 
//							IncidentComment = new IncidentCommentDto
//							{
//                                Comments = o.Comments,
//                                Id = o.Id
//							},
//                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
//						 });


//            var incidentCommentListDtos = await query.ToListAsync();

//            return _incidentCommentsExcelExporter.ExportToFile(incidentCommentListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_IncidentComments)]
//			public async Task<List<IncidentCommentIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
//			{
//				return await _lookup_incidentRepository.GetAll()
//					.Select(incident => new IncidentCommentIncidentLookupTableDto
//					{
//						Id = incident.Id,
//						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
//					}).ToListAsync();
//			}
							
//    }
//}