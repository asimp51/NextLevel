using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.Common
{
    public interface IApplicationCommentsesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetApplicationCommentsForViewDto>> GetAll(GetAllApplicationCommentsesInput input);

        Task<GetApplicationCommentsForViewDto> GetApplicationCommentsForView(int id);
		Task<object> GetAllComments(int? MasterRecordId, int ModuleId);

		Task<GetApplicationCommentsForEditOutput> GetApplicationCommentsForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditApplicationCommentsDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetApplicationCommentsesToExcel(GetAllApplicationCommentsesForExcelInput input);

		
		Task<List<ApplicationCommentsUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}