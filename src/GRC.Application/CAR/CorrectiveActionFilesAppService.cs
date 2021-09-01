using GRC.CAR;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CAR.Exporting;
using GRC.CAR.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.CAR
{
	[AbpAuthorize(AppPermissions.Pages_CorrectiveActionFiles)]
    public class CorrectiveActionFilesAppService : GRCAppServiceBase, ICorrectiveActionFilesAppService
    {
		 private readonly IRepository<CorrectiveActionFile> _correctiveActionFileRepository;
		 private readonly ICorrectiveActionFilesExcelExporter _correctiveActionFilesExcelExporter;
		 private readonly IRepository<CorrectiveAction,int> _lookup_correctiveActionRepository;
		 

		  public CorrectiveActionFilesAppService(IRepository<CorrectiveActionFile> correctiveActionFileRepository, ICorrectiveActionFilesExcelExporter correctiveActionFilesExcelExporter , IRepository<CorrectiveAction, int> lookup_correctiveActionRepository) 
		  {
			_correctiveActionFileRepository = correctiveActionFileRepository;
			_correctiveActionFilesExcelExporter = correctiveActionFilesExcelExporter;
			_lookup_correctiveActionRepository = lookup_correctiveActionRepository;
		
		  }

		 public async Task<PagedResultDto<GetCorrectiveActionFileForViewDto>> GetAll(GetAllCorrectiveActionFilesInput input)
         {
			
			var filteredCorrectiveActionFiles = _correctiveActionFileRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCSubjectFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCSubject == input.CorrectiveActionNCSubjectFilter);

			var pagedAndFilteredCorrectiveActionFiles = filteredCorrectiveActionFiles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var correctiveActionFiles = from o in pagedAndFilteredCorrectiveActionFiles
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetCorrectiveActionFileForViewDto() {
							CorrectiveActionFile = new CorrectiveActionFileDto
							{
                                FilePath = o.FilePath,
                                Status = o.Status,
                                Id = o.Id
							},
                         	CorrectiveActionNCSubject = s1 == null || s1.NCSubject == null ? "" : s1.NCSubject.ToString()
						};

            var totalCount = await filteredCorrectiveActionFiles.CountAsync();

            return new PagedResultDto<GetCorrectiveActionFileForViewDto>(
                totalCount,
                await correctiveActionFiles.ToListAsync()
            );
         }
		 
		 public async Task<GetCorrectiveActionFileForViewDto> GetCorrectiveActionFileForView(int id)
         {
            var correctiveActionFile = await _correctiveActionFileRepository.GetAsync(id);

            var output = new GetCorrectiveActionFileForViewDto { CorrectiveActionFile = ObjectMapper.Map<CorrectiveActionFileDto>(correctiveActionFile) };

		    if (output.CorrectiveActionFile.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.CorrectiveActionFile.CorrectiveActionId);
                output.CorrectiveActionNCSubject = _lookupCorrectiveAction?.NCSubject?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionFiles_Edit)]
		 public async Task<GetCorrectiveActionFileForEditOutput> GetCorrectiveActionFileForEdit(EntityDto input)
         {
            var correctiveActionFile = await _correctiveActionFileRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetCorrectiveActionFileForEditOutput {CorrectiveActionFile = ObjectMapper.Map<CreateOrEditCorrectiveActionFileDto>(correctiveActionFile)};

		    if (output.CorrectiveActionFile.CorrectiveActionId != null)
            {
                var _lookupCorrectiveAction = await _lookup_correctiveActionRepository.FirstOrDefaultAsync((int)output.CorrectiveActionFile.CorrectiveActionId);
                output.CorrectiveActionNCSubject = _lookupCorrectiveAction?.NCSubject?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditCorrectiveActionFileDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionFiles_Create)]
		 protected virtual async Task Create(CreateOrEditCorrectiveActionFileDto input)
         {
            var correctiveActionFile = ObjectMapper.Map<CorrectiveActionFile>(input);

			
			if (AbpSession.TenantId != null)
			{
				correctiveActionFile.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _correctiveActionFileRepository.InsertAsync(correctiveActionFile);
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionFiles_Edit)]
		 protected virtual async Task Update(CreateOrEditCorrectiveActionFileDto input)
         {
            var correctiveActionFile = await _correctiveActionFileRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, correctiveActionFile);
         }

		 [AbpAuthorize(AppPermissions.Pages_CorrectiveActionFiles_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _correctiveActionFileRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetCorrectiveActionFilesToExcel(GetAllCorrectiveActionFilesForExcelInput input)
         {
			
			var filteredCorrectiveActionFiles = _correctiveActionFileRepository.GetAll()
						.Include( e => e.CorrectiveActionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CorrectiveActionNCSubjectFilter), e => e.CorrectiveActionFk != null && e.CorrectiveActionFk.NCSubject == input.CorrectiveActionNCSubjectFilter);

			var query = (from o in filteredCorrectiveActionFiles
                         join o1 in _lookup_correctiveActionRepository.GetAll() on o.CorrectiveActionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetCorrectiveActionFileForViewDto() { 
							CorrectiveActionFile = new CorrectiveActionFileDto
							{
                                FilePath = o.FilePath,
                                Status = o.Status,
                                Id = o.Id
							},
                         	CorrectiveActionNCSubject = s1 == null || s1.NCSubject == null ? "" : s1.NCSubject.ToString()
						 });


            var correctiveActionFileListDtos = await query.ToListAsync();

            return _correctiveActionFilesExcelExporter.ExportToFile(correctiveActionFileListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_CorrectiveActionFiles)]
			public async Task<List<CorrectiveActionFileCorrectiveActionLookupTableDto>> GetAllCorrectiveActionForTableDropdown()
			{
				return await _lookup_correctiveActionRepository.GetAll()
					.Select(correctiveAction => new CorrectiveActionFileCorrectiveActionLookupTableDto
					{
						Id = correctiveAction.Id,
						DisplayName = correctiveAction == null || correctiveAction.NCSubject == null ? "" : correctiveAction.NCSubject.ToString()
					}).ToListAsync();
			}
							
    }
}