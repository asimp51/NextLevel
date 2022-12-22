using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.WorkManagement
{
    public interface IProjectFilesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectFileForViewDto>> GetAll(GetAllProjectFilesInput input);

        Task<GetProjectFileForViewDto> GetProjectFileForView(int id);

		Task<GetProjectFileForEditOutput> GetProjectFileForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectFileDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetProjectFilesToExcel(GetAllProjectFilesForExcelInput input);

		
		Task<List<ProjectFileProjectLookupTableDto>> GetAllProjectForTableDropdown(int id);
		
    }
}