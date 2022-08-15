using GRC.Inspection;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_IncidentFiles)]
    public class IncidentFilesAppService : GRCAppServiceBase, IIncidentFilesAppService
    {
		 private readonly IRepository<IncidentFile> _incidentFileRepository;
		 private readonly IIncidentFilesExcelExporter _incidentFilesExcelExporter;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 

		  public IncidentFilesAppService(IRepository<IncidentFile> incidentFileRepository, IIncidentFilesExcelExporter incidentFilesExcelExporter , IRepository<Incident, int> lookup_incidentRepository) 
		  {
			_incidentFileRepository = incidentFileRepository;
			_incidentFilesExcelExporter = incidentFilesExcelExporter;
			_lookup_incidentRepository = lookup_incidentRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentFileForViewDto>> GetAll(GetAllIncidentFilesInput input)
         {
			
			var filteredIncidentFiles = _incidentFileRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.FilePath.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter),  e => e.FileExtension == input.FileExtensionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter),  e => e.FileName == input.FileNameFilter)
						.WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
						.WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var pagedAndFilteredIncidentFiles = filteredIncidentFiles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentFiles = from o in pagedAndFilteredIncidentFiles
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentFileForViewDto() {
							IncidentFile = new IncidentFileDto
							{
                                FilePath = o.FilePath,
                                Status = o.Status,
                                FileExtension = o.FileExtension,
                                FileName = o.FileName,
                                FileSize = o.FileSize,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						};

            var totalCount = await filteredIncidentFiles.CountAsync();

            return new PagedResultDto<GetIncidentFileForViewDto>(
                totalCount,
                await incidentFiles.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentFileForViewDto> GetIncidentFileForView(int id)
         {
            var incidentFile = await _incidentFileRepository.GetAsync(id);

            var output = new GetIncidentFileForViewDto { IncidentFile = ObjectMapper.Map<IncidentFileDto>(incidentFile) };

		    if (output.IncidentFile.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentFile.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentFiles_Edit)]
		 public async Task<GetIncidentFileForEditOutput> GetIncidentFileForEdit(EntityDto input)
         {
            var incidentFile = await _incidentFileRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentFileForEditOutput {IncidentFile = ObjectMapper.Map<CreateOrEditIncidentFileDto>(incidentFile)};

		    if (output.IncidentFile.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentFile.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentFileDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentFiles_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentFileDto input)
         {
            var incidentFile = ObjectMapper.Map<IncidentFile>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentFile.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentFileRepository.InsertAsync(incidentFile);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentFiles_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentFileDto input)
         {
            var incidentFile = await _incidentFileRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentFile);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentFiles_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentFileRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentFilesToExcel(GetAllIncidentFilesForExcelInput input)
         {
			
			var filteredIncidentFiles = _incidentFileRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.FilePath.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter),  e => e.FileExtension == input.FileExtensionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter),  e => e.FileName == input.FileNameFilter)
						.WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
						.WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var query = (from o in filteredIncidentFiles
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentFileForViewDto() { 
							IncidentFile = new IncidentFileDto
							{
                                FilePath = o.FilePath,
                                Status = o.Status,
                                FileExtension = o.FileExtension,
                                FileName = o.FileName,
                                FileSize = o.FileSize,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						 });


            var incidentFileListDtos = await query.ToListAsync();

            return _incidentFilesExcelExporter.ExportToFile(incidentFileListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentFiles)]
			public async Task<List<IncidentFileIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new IncidentFileIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
					}).ToListAsync();
			}
							
    }
}