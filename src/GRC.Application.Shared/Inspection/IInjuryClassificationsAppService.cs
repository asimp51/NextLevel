using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IInjuryClassificationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInjuryClassificationForViewDto>> GetAll(GetAllInjuryClassificationsInput input);

        Task<GetInjuryClassificationForViewDto> GetInjuryClassificationForView(int id);

		Task<GetInjuryClassificationForEditOutput> GetInjuryClassificationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInjuryClassificationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInjuryClassificationsToExcel(GetAllInjuryClassificationsForExcelInput input);

		
    }
}