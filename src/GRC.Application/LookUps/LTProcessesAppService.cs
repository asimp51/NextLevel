

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_LTProcesses)]
    public class LTProcessesAppService : GRCAppServiceBase, ILTProcessesAppService
    {
		 private readonly IRepository<LTProcess> _ltProcessRepository;
		 private readonly ILTProcessesExcelExporter _ltProcessesExcelExporter;
		 

		  public LTProcessesAppService(IRepository<LTProcess> ltProcessRepository, ILTProcessesExcelExporter ltProcessesExcelExporter ) 
		  {
			_ltProcessRepository = ltProcessRepository;
			_ltProcessesExcelExporter = ltProcessesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetLTProcessForViewDto>> GetAll(GetAllLTProcessesInput input)
         {
			
			var filteredLTProcesses = _ltProcessRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProcessName.Contains(input.Filter))
						.WhereIf(input.MinDeparmentIdFilter != null, e => e.DeparmentId >= input.MinDeparmentIdFilter)
						.WhereIf(input.MaxDeparmentIdFilter != null, e => e.DeparmentId <= input.MaxDeparmentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessNameFilter),  e => e.ProcessName == input.ProcessNameFilter);

			var pagedAndFilteredLTProcesses = filteredLTProcesses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var ltProcesses = from o in pagedAndFilteredLTProcesses
                         select new GetLTProcessForViewDto() {
							LTProcess = new LTProcessDto
							{
                                DeparmentId = o.DeparmentId,
                                ProcessName = o.ProcessName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredLTProcesses.CountAsync();

            return new PagedResultDto<GetLTProcessForViewDto>(
                totalCount,
                await ltProcesses.ToListAsync()
            );
         }
		 
		 public async Task<GetLTProcessForViewDto> GetLTProcessForView(int id)
         {
            var ltProcess = await _ltProcessRepository.GetAsync(id);

            var output = new GetLTProcessForViewDto { LTProcess = ObjectMapper.Map<LTProcessDto>(ltProcess) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_LTProcesses_Edit)]
		 public async Task<GetLTProcessForEditOutput> GetLTProcessForEdit(EntityDto input)
         {
            var ltProcess = await _ltProcessRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLTProcessForEditOutput {LTProcess = ObjectMapper.Map<CreateOrEditLTProcessDto>(ltProcess)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLTProcessDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_LTProcesses_Create)]
		 protected virtual async Task Create(CreateOrEditLTProcessDto input)
         {
            var ltProcess = ObjectMapper.Map<LTProcess>(input);

			
			if (AbpSession.TenantId != null)
			{
				ltProcess.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _ltProcessRepository.InsertAsync(ltProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_LTProcesses_Edit)]
		 protected virtual async Task Update(CreateOrEditLTProcessDto input)
         {
            var ltProcess = await _ltProcessRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, ltProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_LTProcesses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _ltProcessRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLTProcessesToExcel(GetAllLTProcessesForExcelInput input)
         {
			
			var filteredLTProcesses = _ltProcessRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProcessName.Contains(input.Filter))
						.WhereIf(input.MinDeparmentIdFilter != null, e => e.DeparmentId >= input.MinDeparmentIdFilter)
						.WhereIf(input.MaxDeparmentIdFilter != null, e => e.DeparmentId <= input.MaxDeparmentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessNameFilter),  e => e.ProcessName == input.ProcessNameFilter);

			var query = (from o in filteredLTProcesses
                         select new GetLTProcessForViewDto() { 
							LTProcess = new LTProcessDto
							{
                                DeparmentId = o.DeparmentId,
                                ProcessName = o.ProcessName,
                                Id = o.Id
							}
						 });


            var ltProcessListDtos = await query.ToListAsync();

            return _ltProcessesExcelExporter.ExportToFile(ltProcessListDtos);
         }


    }
}