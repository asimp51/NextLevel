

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
//	[AbpAuthorize(AppPermissions.Pages_ActionPlanResposibilities)]
//    public class ActionPlanResposibilitiesAppService : GRCAppServiceBase, IActionPlanResposibilitiesAppService
//    {
//		 private readonly IRepository<ActionPlanResposibility> _actionPlanResposibilityRepository;
//		 private readonly IActionPlanResposibilitiesExcelExporter _actionPlanResposibilitiesExcelExporter;
		 

//		  public ActionPlanResposibilitiesAppService(IRepository<ActionPlanResposibility> actionPlanResposibilityRepository, IActionPlanResposibilitiesExcelExporter actionPlanResposibilitiesExcelExporter ) 
//		  {
//			_actionPlanResposibilityRepository = actionPlanResposibilityRepository;
//			_actionPlanResposibilitiesExcelExporter = actionPlanResposibilitiesExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetActionPlanResposibilityForViewDto>> GetAll(GetAllActionPlanResposibilitiesInput input)
//         {
			
//			var filteredActionPlanResposibilities = _actionPlanResposibilityRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
//						.WhereIf(input.MinActionPlanIdFilter != null, e => e.ActionPlanId >= input.MinActionPlanIdFilter)
//						.WhereIf(input.MaxActionPlanIdFilter != null, e => e.ActionPlanId <= input.MaxActionPlanIdFilter)
//						.WhereIf(input.MinUserIdFilter != null, e => e.UserId >= input.MinUserIdFilter)
//						.WhereIf(input.MaxUserIdFilter != null, e => e.UserId <= input.MaxUserIdFilter);

//			var pagedAndFilteredActionPlanResposibilities = filteredActionPlanResposibilities
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var actionPlanResposibilities = from o in pagedAndFilteredActionPlanResposibilities
//                         select new GetActionPlanResposibilityForViewDto() {
//							ActionPlanResposibility = new ActionPlanResposibilityDto
//							{
//                                ActionPlanId = o.ActionPlanId,
//                                UserId = o.UserId,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredActionPlanResposibilities.CountAsync();

//            return new PagedResultDto<GetActionPlanResposibilityForViewDto>(
//                totalCount,
//                await actionPlanResposibilities.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetActionPlanResposibilityForViewDto> GetActionPlanResposibilityForView(int id)
//         {
//            var actionPlanResposibility = await _actionPlanResposibilityRepository.GetAsync(id);

//            var output = new GetActionPlanResposibilityForViewDto { ActionPlanResposibility = ObjectMapper.Map<ActionPlanResposibilityDto>(actionPlanResposibility) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_ActionPlanResposibilities_Edit)]
//		 public async Task<GetActionPlanResposibilityForEditOutput> GetActionPlanResposibilityForEdit(EntityDto input)
//         {
//            var actionPlanResposibility = await _actionPlanResposibilityRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetActionPlanResposibilityForEditOutput {ActionPlanResposibility = ObjectMapper.Map<CreateOrEditActionPlanResposibilityDto>(actionPlanResposibility)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditActionPlanResposibilityDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ActionPlanResposibilities_Create)]
//		 protected virtual async Task Create(CreateOrEditActionPlanResposibilityDto input)
//         {
//            var actionPlanResposibility = ObjectMapper.Map<ActionPlanResposibility>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				actionPlanResposibility.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _actionPlanResposibilityRepository.InsertAsync(actionPlanResposibility);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ActionPlanResposibilities_Edit)]
//		 protected virtual async Task Update(CreateOrEditActionPlanResposibilityDto input)
//         {
//            var actionPlanResposibility = await _actionPlanResposibilityRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, actionPlanResposibility);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_ActionPlanResposibilities_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _actionPlanResposibilityRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetActionPlanResposibilitiesToExcel(GetAllActionPlanResposibilitiesForExcelInput input)
//         {
			
//			var filteredActionPlanResposibilities = _actionPlanResposibilityRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
//						.WhereIf(input.MinActionPlanIdFilter != null, e => e.ActionPlanId >= input.MinActionPlanIdFilter)
//						.WhereIf(input.MaxActionPlanIdFilter != null, e => e.ActionPlanId <= input.MaxActionPlanIdFilter)
//						.WhereIf(input.MinUserIdFilter != null, e => e.UserId >= input.MinUserIdFilter)
//						.WhereIf(input.MaxUserIdFilter != null, e => e.UserId <= input.MaxUserIdFilter);

//			var query = (from o in filteredActionPlanResposibilities
//                         select new GetActionPlanResposibilityForViewDto() { 
//							ActionPlanResposibility = new ActionPlanResposibilityDto
//							{
//                                ActionPlanId = o.ActionPlanId,
//                                UserId = o.UserId,
//                                Id = o.Id
//							}
//						 });


//            var actionPlanResposibilityListDtos = await query.ToListAsync();

//            return _actionPlanResposibilitiesExcelExporter.ExportToFile(actionPlanResposibilityListDtos);
//         }


//    }
//}