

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
	[AbpAuthorize(AppPermissions.Pages_DisposalMethods)]
    public class DisposalMethodsAppService : GRCAppServiceBase, IDisposalMethodsAppService
    {
		 private readonly IRepository<DisposalMethod> _disposalMethodRepository;
		 private readonly IDisposalMethodsExcelExporter _disposalMethodsExcelExporter;
		 

		  public DisposalMethodsAppService(IRepository<DisposalMethod> disposalMethodRepository, IDisposalMethodsExcelExporter disposalMethodsExcelExporter ) 
		  {
			_disposalMethodRepository = disposalMethodRepository;
			_disposalMethodsExcelExporter = disposalMethodsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetDisposalMethodForViewDto>> GetAll(GetAllDisposalMethodsInput input)
         {
			
			var filteredDisposalMethods = _disposalMethodRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DisposalMethodName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DisposalMethodNameFilter),  e => e.DisposalMethodName == input.DisposalMethodNameFilter);

			var pagedAndFilteredDisposalMethods = filteredDisposalMethods
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var disposalMethods = from o in pagedAndFilteredDisposalMethods
                         select new GetDisposalMethodForViewDto() {
							DisposalMethod = new DisposalMethodDto
							{
                                DisposalMethodName = o.DisposalMethodName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredDisposalMethods.CountAsync();

            return new PagedResultDto<GetDisposalMethodForViewDto>(
                totalCount,
                await disposalMethods.ToListAsync()
            );
         }
		 
		 public async Task<GetDisposalMethodForViewDto> GetDisposalMethodForView(int id)
         {
            var disposalMethod = await _disposalMethodRepository.GetAsync(id);

            var output = new GetDisposalMethodForViewDto { DisposalMethod = ObjectMapper.Map<DisposalMethodDto>(disposalMethod) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DisposalMethods_Edit)]
		 public async Task<GetDisposalMethodForEditOutput> GetDisposalMethodForEdit(EntityDto input)
         {
            var disposalMethod = await _disposalMethodRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDisposalMethodForEditOutput {DisposalMethod = ObjectMapper.Map<CreateOrEditDisposalMethodDto>(disposalMethod)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDisposalMethodDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DisposalMethods_Create)]
		 protected virtual async Task Create(CreateOrEditDisposalMethodDto input)
         {
            var disposalMethod = ObjectMapper.Map<DisposalMethod>(input);

			
			if (AbpSession.TenantId != null)
			{
				disposalMethod.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _disposalMethodRepository.InsertAsync(disposalMethod);
         }

		 [AbpAuthorize(AppPermissions.Pages_DisposalMethods_Edit)]
		 protected virtual async Task Update(CreateOrEditDisposalMethodDto input)
         {
            var disposalMethod = await _disposalMethodRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, disposalMethod);
         }

		 [AbpAuthorize(AppPermissions.Pages_DisposalMethods_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _disposalMethodRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDisposalMethodsToExcel(GetAllDisposalMethodsForExcelInput input)
         {
			
			var filteredDisposalMethods = _disposalMethodRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DisposalMethodName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DisposalMethodNameFilter),  e => e.DisposalMethodName == input.DisposalMethodNameFilter);

			var query = (from o in filteredDisposalMethods
                         select new GetDisposalMethodForViewDto() { 
							DisposalMethod = new DisposalMethodDto
							{
                                DisposalMethodName = o.DisposalMethodName,
                                Id = o.Id
							}
						 });


            var disposalMethodListDtos = await query.ToListAsync();

            return _disposalMethodsExcelExporter.ExportToFile(disposalMethodListDtos);
         }


    }
}