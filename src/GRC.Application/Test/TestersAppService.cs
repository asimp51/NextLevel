

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Test.Exporting;
using GRC.Test.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Test
{
	[AbpAuthorize(AppPermissions.Pages_Testers)]
    public class TestersAppService : GRCAppServiceBase, ITestersAppService
    {
		 private readonly IRepository<Tester> _testerRepository;
		 private readonly ITestersExcelExporter _testersExcelExporter;
		 

		  public TestersAppService(IRepository<Tester> testerRepository, ITestersExcelExporter testersExcelExporter ) 
		  {
			_testerRepository = testerRepository;
			_testersExcelExporter = testersExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTesterForViewDto>> GetAll(GetAllTestersInput input)
         {
			
			var filteredTesters = _testerRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.Color.Contains(input.Filter) || e.Code.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter),  e => e.Code == input.CodeFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter);

			var pagedAndFilteredTesters = filteredTesters
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var testers = from o in pagedAndFilteredTesters
                         select new GetTesterForViewDto() {
							Tester = new TesterDto
							{
                                Description = o.Description,
                                Color = o.Color,
                                Code = o.Code,
                                ParentId = o.ParentId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTesters.CountAsync();

            return new PagedResultDto<GetTesterForViewDto>(
                totalCount,
                await testers.ToListAsync()
            );
         }
		 
		 public async Task<GetTesterForViewDto> GetTesterForView(int id)
         {
            var tester = await _testerRepository.GetAsync(id);

            var output = new GetTesterForViewDto { Tester = ObjectMapper.Map<TesterDto>(tester) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Testers_Edit)]
		 public async Task<GetTesterForEditOutput> GetTesterForEdit(EntityDto input)
         {
            var tester = await _testerRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTesterForEditOutput {Tester = ObjectMapper.Map<CreateOrEditTesterDto>(tester)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTesterDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Testers_Create)]
		 protected virtual async Task Create(CreateOrEditTesterDto input)
         {
            var tester = ObjectMapper.Map<Tester>(input);

			
			if (AbpSession.TenantId != null)
			{
				tester.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _testerRepository.InsertAsync(tester);
         }

		 [AbpAuthorize(AppPermissions.Pages_Testers_Edit)]
		 protected virtual async Task Update(CreateOrEditTesterDto input)
         {
            var tester = await _testerRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tester);
         }

		 [AbpAuthorize(AppPermissions.Pages_Testers_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _testerRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTestersToExcel(GetAllTestersForExcelInput input)
         {
			
			var filteredTesters = _testerRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.Color.Contains(input.Filter) || e.Code.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter),  e => e.Code == input.CodeFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter);

			var query = (from o in filteredTesters
                         select new GetTesterForViewDto() { 
							Tester = new TesterDto
							{
                                Description = o.Description,
                                Color = o.Color,
                                Code = o.Code,
                                ParentId = o.ParentId,
                                Id = o.Id
							}
						 });


            var testerListDtos = await query.ToListAsync();

            return _testersExcelExporter.ExportToFile(testerListDtos);
         }


    }
}