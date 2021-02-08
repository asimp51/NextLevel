using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentCommentsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentCommentForViewDto>> GetAll(GetAllIncidentCommentsInput input);

        Task<GetIncidentCommentForViewDto> GetIncidentCommentForView(int id);

		Task<GetIncidentCommentForEditOutput> GetIncidentCommentForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentCommentDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentCommentsToExcel(GetAllIncidentCommentsForExcelInput input);

		
		Task<List<IncidentCommentIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}