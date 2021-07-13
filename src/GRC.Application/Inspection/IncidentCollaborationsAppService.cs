//using GRC.Inspection;
//using GRC.Authorization.Users;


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
//	[AbpAuthorize(AppPermissions.Pages_IncidentCollaborations)]
//    public class IncidentCollaborationsAppService : GRCAppServiceBase, IIncidentCollaborationsAppService
//    {
//		 private readonly IRepository<IncidentCollaboration> _incidentCollaborationRepository;
//		 private readonly IIncidentCollaborationsExcelExporter _incidentCollaborationsExcelExporter;
//		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
//		 private readonly IRepository<User,long> _lookup_userRepository;
		 

//		  public IncidentCollaborationsAppService(IRepository<IncidentCollaboration> incidentCollaborationRepository, IIncidentCollaborationsExcelExporter incidentCollaborationsExcelExporter , IRepository<Incident, int> lookup_incidentRepository, IRepository<User, long> lookup_userRepository) 
//		  {
//			_incidentCollaborationRepository = incidentCollaborationRepository;
//			_incidentCollaborationsExcelExporter = incidentCollaborationsExcelExporter;
//			_lookup_incidentRepository = lookup_incidentRepository;
//		_lookup_userRepository = lookup_userRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetIncidentCollaborationForViewDto>> GetAll(GetAllIncidentCollaborationsInput input)
//         {
			
//			var filteredIncidentCollaborations = _incidentCollaborationRepository.GetAll()
//						.Include( e => e.IncidentFk)
//						.Include( e => e.UserFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
//						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

//			var pagedAndFilteredIncidentCollaborations = filteredIncidentCollaborations
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var incidentCollaborations = from o in pagedAndFilteredIncidentCollaborations
//                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetIncidentCollaborationForViewDto() {
//							IncidentCollaboration = new IncidentCollaborationDto
//							{
//                                Id = o.Id
//							},
//                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString(),
//                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
//						};

//            var totalCount = await filteredIncidentCollaborations.CountAsync();

//            return new PagedResultDto<GetIncidentCollaborationForViewDto>(
//                totalCount,
//                await incidentCollaborations.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetIncidentCollaborationForViewDto> GetIncidentCollaborationForView(int id)
//         {
//            var incidentCollaboration = await _incidentCollaborationRepository.GetAsync(id);

//            var output = new GetIncidentCollaborationForViewDto { IncidentCollaboration = ObjectMapper.Map<IncidentCollaborationDto>(incidentCollaboration) };

//		    if (output.IncidentCollaboration.IncidentId != null)
//            {
//                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentCollaboration.IncidentId);
//                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
//            }

//		    if (output.IncidentCollaboration.UserId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentCollaboration.UserId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_IncidentCollaborations_Edit)]
//		 public async Task<GetIncidentCollaborationForEditOutput> GetIncidentCollaborationForEdit(EntityDto input)
//         {
//            var incidentCollaboration = await _incidentCollaborationRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetIncidentCollaborationForEditOutput {IncidentCollaboration = ObjectMapper.Map<CreateOrEditIncidentCollaborationDto>(incidentCollaboration)};

//		    if (output.IncidentCollaboration.IncidentId != null)
//            {
//                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentCollaboration.IncidentId);
//                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
//            }

//		    if (output.IncidentCollaboration.UserId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.IncidentCollaboration.UserId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditIncidentCollaborationDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_IncidentCollaborations_Create)]
//		 protected virtual async Task Create(CreateOrEditIncidentCollaborationDto input)
//         {
//            var incidentCollaboration = ObjectMapper.Map<IncidentCollaboration>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				incidentCollaboration.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _incidentCollaborationRepository.InsertAsync(incidentCollaboration);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_IncidentCollaborations_Edit)]
//		 protected virtual async Task Update(CreateOrEditIncidentCollaborationDto input)
//         {
//            var incidentCollaboration = await _incidentCollaborationRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, incidentCollaboration);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_IncidentCollaborations_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _incidentCollaborationRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetIncidentCollaborationsToExcel(GetAllIncidentCollaborationsForExcelInput input)
//         {
			
//			var filteredIncidentCollaborations = _incidentCollaborationRepository.GetAll()
//						.Include( e => e.IncidentFk)
//						.Include( e => e.UserFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
//						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

//			var query = (from o in filteredIncidentCollaborations
//                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         select new GetIncidentCollaborationForViewDto() { 
//							IncidentCollaboration = new IncidentCollaborationDto
//							{
//                                Id = o.Id
//							},
//                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString(),
//                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
//						 });


//            var incidentCollaborationListDtos = await query.ToListAsync();

//            return _incidentCollaborationsExcelExporter.ExportToFile(incidentCollaborationListDtos);
//         }



//		[AbpAuthorize(AppPermissions.Pages_IncidentCollaborations)]
//         public async Task<PagedResultDto<IncidentCollaborationIncidentLookupTableDto>> GetAllIncidentForLookupTable(GetAllForLookupTableInput input)
//         {
//             var query = _lookup_incidentRepository.GetAll().WhereIf(
//                    !string.IsNullOrWhiteSpace(input.Filter),
//                   e=> e.IncidentName != null && e.IncidentName.Contains(input.Filter)
//                );

//            var totalCount = await query.CountAsync();

//            var incidentList = await query
//                .PageBy(input)
//                .ToListAsync();

//			var lookupTableDtoList = new List<IncidentCollaborationIncidentLookupTableDto>();
//			foreach(var incident in incidentList){
//				lookupTableDtoList.Add(new IncidentCollaborationIncidentLookupTableDto
//				{
//					Id = incident.Id,
//					DisplayName = incident.IncidentName?.ToString()
//				});
//			}

//            return new PagedResultDto<IncidentCollaborationIncidentLookupTableDto>(
//                totalCount,
//                lookupTableDtoList
//            );
//         }

//		[AbpAuthorize(AppPermissions.Pages_IncidentCollaborations)]
//         public async Task<PagedResultDto<IncidentCollaborationUserLookupTableDto>> GetAllUserForLookupTable(GetAllForLookupTableInput input)
//         {
//             var query = _lookup_userRepository.GetAll().WhereIf(
//                    !string.IsNullOrWhiteSpace(input.Filter),
//                   e=> e.Name != null && e.Name.Contains(input.Filter)
//                );

//            var totalCount = await query.CountAsync();

//            var userList = await query
//                .PageBy(input)
//                .ToListAsync();

//			var lookupTableDtoList = new List<IncidentCollaborationUserLookupTableDto>();
//			foreach(var user in userList){
//				lookupTableDtoList.Add(new IncidentCollaborationUserLookupTableDto
//				{
//					Id = user.Id,
//					DisplayName = user.Name?.ToString()
//				});
//			}

//            return new PagedResultDto<IncidentCollaborationUserLookupTableDto>(
//                totalCount,
//                lookupTableDtoList
//            );
//         }
//    }
//}