using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEEnvironmentalImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEnvironmentalImpactForViewDto>> GetAll(GetAllTblHSEEnvironmentalImpactsInput input);

        Task<GetTblHSEEnvironmentalImpactForViewDto> GetTblHSEEnvironmentalImpactForView(int id);

		Task<GetTblHSEEnvironmentalImpactForEditOutput> GetTblHSEEnvironmentalImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEnvironmentalImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEnvironmentalImpactsToExcel(GetAllTblHSEEnvironmentalImpactsForExcelInput input);

		
    }
}