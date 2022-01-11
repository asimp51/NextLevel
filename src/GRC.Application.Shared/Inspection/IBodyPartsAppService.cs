using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IBodyPartsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetBodyPartForViewDto>> GetAll(GetAllBodyPartsInput input);

        Task<GetBodyPartForViewDto> GetBodyPartForView(int id);

		Task<GetBodyPartForEditOutput> GetBodyPartForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditBodyPartDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetBodyPartsToExcel(GetAllBodyPartsForExcelInput input);

		
    }
}