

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
//	[AbpAuthorize(AppPermissions.Pages_Quarters)]
//    public class QuartersAppService : GRCAppServiceBase, IQuartersAppService
//    {
//		 private readonly IRepository<Quarter> _quarterRepository;
//		 private readonly IQuartersExcelExporter _quartersExcelExporter;
		 

//		  public QuartersAppService(IRepository<Quarter> quarterRepository, IQuartersExcelExporter quartersExcelExporter ) 
//		  {
//			_quarterRepository = quarterRepository;
//			_quartersExcelExporter = quartersExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetQuarterForViewDto>> GetAll(GetAllQuartersInput input)
//         {
			
//			var filteredQuarters = _quarterRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

//			var pagedAndFilteredQuarters = filteredQuarters
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var quarters = from o in pagedAndFilteredQuarters
//                         select new GetQuarterForViewDto() {
//							Quarter = new QuarterDto
//							{
//                                Name = o.Name,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredQuarters.CountAsync();

//            return new PagedResultDto<GetQuarterForViewDto>(
//                totalCount,
//                await quarters.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetQuarterForViewDto> GetQuarterForView(int id)
//         {
//            var quarter = await _quarterRepository.GetAsync(id);

//            var output = new GetQuarterForViewDto { Quarter = ObjectMapper.Map<QuarterDto>(quarter) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_Quarters_Edit)]
//		 public async Task<GetQuarterForEditOutput> GetQuarterForEdit(EntityDto input)
//         {
//            var quarter = await _quarterRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetQuarterForEditOutput {Quarter = ObjectMapper.Map<CreateOrEditQuarterDto>(quarter)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditQuarterDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Quarters_Create)]
//		 protected virtual async Task Create(CreateOrEditQuarterDto input)
//         {
//            var quarter = ObjectMapper.Map<Quarter>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				quarter.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _quarterRepository.InsertAsync(quarter);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Quarters_Edit)]
//		 protected virtual async Task Update(CreateOrEditQuarterDto input)
//         {
//            var quarter = await _quarterRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, quarter);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Quarters_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _quarterRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetQuartersToExcel(GetAllQuartersForExcelInput input)
//         {
			
//			var filteredQuarters = _quarterRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

//			var query = (from o in filteredQuarters
//                         select new GetQuarterForViewDto() { 
//							Quarter = new QuarterDto
//							{
//                                Name = o.Name,
//                                Id = o.Id
//							}
//						 });


//            var quarterListDtos = await query.ToListAsync();

//            return _quartersExcelExporter.ExportToFile(quarterListDtos);
//         }


//    }
//}