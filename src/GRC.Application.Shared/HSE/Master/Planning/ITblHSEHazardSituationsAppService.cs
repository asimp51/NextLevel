using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEHazardSituationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEHazardSituationForViewDto>> GetAll(GetAllTblHSEHazardSituationsInput input);

        Task<GetTblHSEHazardSituationForViewDto> GetTblHSEHazardSituationForView(int id);

		Task<GetTblHSEHazardSituationForEditOutput> GetTblHSEHazardSituationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEHazardSituationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEHazardSituationsToExcel(GetAllTblHSEHazardSituationsForExcelInput input);

		
    }
}