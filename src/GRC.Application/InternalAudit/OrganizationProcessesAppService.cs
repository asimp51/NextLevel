

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_OrganizationProcesses)]
    public class OrganizationProcessesAppService : GRCAppServiceBase, IOrganizationProcessesAppService
    {
		 private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
		 private readonly IOrganizationProcessesExcelExporter _organizationProcessesExcelExporter;
		 

		  public OrganizationProcessesAppService(IRepository<OrganizationProcess> organizationProcessRepository, IOrganizationProcessesExcelExporter organizationProcessesExcelExporter ) 
		  {
			_organizationProcessRepository = organizationProcessRepository;
			_organizationProcessesExcelExporter = organizationProcessesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetOrganizationProcessForViewDto>> GetAll(GetAllOrganizationProcessesInput input)
         {
			
			var filteredOrganizationProcesses = _organizationProcessRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.OrganizationProcessName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationProcessNameFilter),  e => e.OrganizationProcessName == input.OrganizationProcessNameFilter);

			var pagedAndFilteredOrganizationProcesses = filteredOrganizationProcesses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var organizationProcesses = from o in pagedAndFilteredOrganizationProcesses
                         select new GetOrganizationProcessForViewDto() {
							OrganizationProcess = new OrganizationProcessDto
							{
                                OrganizationProcessName = o.OrganizationProcessName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredOrganizationProcesses.CountAsync();

            return new PagedResultDto<GetOrganizationProcessForViewDto>(
                totalCount,
                await organizationProcesses.ToListAsync()
            );
         }
		 
		 public async Task<GetOrganizationProcessForViewDto> GetOrganizationProcessForView(int id)
         {
            var organizationProcess = await _organizationProcessRepository.GetAsync(id);

            var output = new GetOrganizationProcessForViewDto { OrganizationProcess = ObjectMapper.Map<OrganizationProcessDto>(organizationProcess) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_OrganizationProcesses_Edit)]
		 public async Task<GetOrganizationProcessForEditOutput> GetOrganizationProcessForEdit(EntityDto input)
         {
            var organizationProcess = await _organizationProcessRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetOrganizationProcessForEditOutput {OrganizationProcess = ObjectMapper.Map<CreateOrEditOrganizationProcessDto>(organizationProcess)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditOrganizationProcessDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_OrganizationProcesses_Create)]
		 protected virtual async Task Create(CreateOrEditOrganizationProcessDto input)
         {
            var organizationProcess = ObjectMapper.Map<OrganizationProcess>(input);

			
			if (AbpSession.TenantId != null)
			{
				organizationProcess.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _organizationProcessRepository.InsertAsync(organizationProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_OrganizationProcesses_Edit)]
		 protected virtual async Task Update(CreateOrEditOrganizationProcessDto input)
         {
            var organizationProcess = await _organizationProcessRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, organizationProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_OrganizationProcesses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _organizationProcessRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetOrganizationProcessesToExcel(GetAllOrganizationProcessesForExcelInput input)
         {
			
			var filteredOrganizationProcesses = _organizationProcessRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.OrganizationProcessName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationProcessNameFilter),  e => e.OrganizationProcessName == input.OrganizationProcessNameFilter);

			var query = (from o in filteredOrganizationProcesses
                         select new GetOrganizationProcessForViewDto() { 
							OrganizationProcess = new OrganizationProcessDto
							{
                                OrganizationProcessName = o.OrganizationProcessName,
                                Id = o.Id
							}
						 });


            var organizationProcessListDtos = await query.ToListAsync();

            return _organizationProcessesExcelExporter.ExportToFile(organizationProcessListDtos);
         }


    }
}