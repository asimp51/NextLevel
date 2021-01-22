using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSESpecialInstructionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSESpecialInstructionForViewDto>> GetAll(GetAllTblHSESpecialInstructionsInput input);

        Task<GetTblHSESpecialInstructionForViewDto> GetTblHSESpecialInstructionForView(int id);

		Task<GetTblHSESpecialInstructionForEditOutput> GetTblHSESpecialInstructionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSESpecialInstructionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSESpecialInstructionsToExcel(GetAllTblHSESpecialInstructionsForExcelInput input);

		
    }
}