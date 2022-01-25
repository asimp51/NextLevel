using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentUnsafePeoplesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentUnsafePeopleForViewDto>> GetAll(GetAllIncidentUnsafePeoplesInput input);

        Task<GetIncidentUnsafePeopleForViewDto> GetIncidentUnsafePeopleForView(int id);

		Task<GetIncidentUnsafePeopleForEditOutput> GetIncidentUnsafePeopleForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentUnsafePeopleDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentUnsafePeoplesToExcel(GetAllIncidentUnsafePeoplesForExcelInput input);

		
    }
}