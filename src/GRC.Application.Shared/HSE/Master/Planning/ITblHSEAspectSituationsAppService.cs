using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEAspectSituationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEAspectSituationForViewDto>> GetAll(GetAllTblHSEAspectSituationsInput input);

        Task<GetTblHSEAspectSituationForViewDto> GetTblHSEAspectSituationForView(int id);

		Task<GetTblHSEAspectSituationForEditOutput> GetTblHSEAspectSituationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEAspectSituationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEAspectSituationsToExcel(GetAllTblHSEAspectSituationsForExcelInput input);

		
    }
}