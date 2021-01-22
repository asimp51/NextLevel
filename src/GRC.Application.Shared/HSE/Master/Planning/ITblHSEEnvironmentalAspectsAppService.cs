using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEEnvironmentalAspectsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEnvironmentalAspectForViewDto>> GetAll(GetAllTblHSEEnvironmentalAspectsInput input);

        Task<GetTblHSEEnvironmentalAspectForViewDto> GetTblHSEEnvironmentalAspectForView(int id);

		Task<GetTblHSEEnvironmentalAspectForEditOutput> GetTblHSEEnvironmentalAspectForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEnvironmentalAspectDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEnvironmentalAspectsToExcel(GetAllTblHSEEnvironmentalAspectsForExcelInput input);

		
    }
}