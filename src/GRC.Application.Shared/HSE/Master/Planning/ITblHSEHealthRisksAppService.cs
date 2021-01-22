using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEHealthRisksAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEHealthRiskForViewDto>> GetAll(GetAllTblHSEHealthRisksInput input);

        Task<GetTblHSEHealthRiskForViewDto> GetTblHSEHealthRiskForView(int id);

		Task<GetTblHSEHealthRiskForEditOutput> GetTblHSEHealthRiskForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEHealthRiskDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEHealthRisksToExcel(GetAllTblHSEHealthRisksForExcelInput input);

		
    }
}