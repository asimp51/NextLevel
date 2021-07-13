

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
//	[AbpAuthorize(AppPermissions.Pages_ObjectiveHints)]
//    public class ObjectiveHintsAppService : GRCAppServiceBase, IObjectiveHintsAppService
//    {
//		 private readonly IRepository<ObjectiveHint> _objectiveHintRepository;
//		 private readonly IObjectiveHintsExcelExporter _objectiveHintsExcelExporter;
		 

//		  public ObjectiveHintsAppService(IRepository<ObjectiveHint> objectiveHintRepository, IObjectiveHintsExcelExporter objectiveHintsExcelExporter ) 
//		  {
//			_objectiveHintRepository = objectiveHintRepository;
//			_objectiveHintsExcelExporter = objectiveHintsExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetObjectiveHintForViewDto>> GetAll(GetAllObjectiveHintsInput input)
//         {
			
//			var filteredObjectiveHints = _objectiveHintRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Hint.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HintFilter),  e => e.Hint == input.HintFilter);

//			var pagedAndFilteredObjectiveHints = filteredObjectiveHints
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var objectiveHints = from o in pagedAndFilteredObjectiveHints
//                         select new GetObjectiveHintForViewDto() {
//							ObjectiveHint = new ObjectiveHintDto
//							{
//                                Hint = o.Hint,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredObjectiveHints.CountAsync();

//            return new PagedResultDto<GetObjectiveHintForViewDto>(
//                totalCount,
//                await objectiveHints.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetObjectiveHintForViewDto> GetObjectiveHintForView(int id)
//         {
//            var objectiveHint = await _objectiveHintRepository.GetAsync(id);

//            var output = new GetObjectiveHintForViewDto { ObjectiveHint = ObjectMapper.Map<ObjectiveHintDto>(objectiveHint) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveHints_Edit)]
//		 public async Task<GetObjectiveHintForEditOutput> GetObjectiveHintForEdit(EntityDto input)
//         {
//            var objectiveHint = await _objectiveHintRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetObjectiveHintForEditOutput {ObjectiveHint = ObjectMapper.Map<CreateOrEditObjectiveHintDto>(objectiveHint)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditObjectiveHintDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveHints_Create)]
//		 protected virtual async Task Create(CreateOrEditObjectiveHintDto input)
//         {
//            var objectiveHint = ObjectMapper.Map<ObjectiveHint>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				objectiveHint.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _objectiveHintRepository.InsertAsync(objectiveHint);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveHints_Edit)]
//		 protected virtual async Task Update(CreateOrEditObjectiveHintDto input)
//         {
//            var objectiveHint = await _objectiveHintRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, objectiveHint);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ObjectiveHints_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _objectiveHintRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetObjectiveHintsToExcel(GetAllObjectiveHintsForExcelInput input)
//         {
			
//			var filteredObjectiveHints = _objectiveHintRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Hint.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HintFilter),  e => e.Hint == input.HintFilter);

//			var query = (from o in filteredObjectiveHints
//                         select new GetObjectiveHintForViewDto() { 
//							ObjectiveHint = new ObjectiveHintDto
//							{
//                                Hint = o.Hint,
//                                Id = o.Id
//							}
//						 });


//            var objectiveHintListDtos = await query.ToListAsync();

//            return _objectiveHintsExcelExporter.ExportToFile(objectiveHintListDtos);
//         }


//    }
//}