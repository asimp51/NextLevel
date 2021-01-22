using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEWorkPermitTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEWorkPermitTypeForViewDto>> GetAll(GetAllTblHSEWorkPermitTypesInput input);

        Task<GetTblHSEWorkPermitTypeForViewDto> GetTblHSEWorkPermitTypeForView(int id);

		Task<GetTblHSEWorkPermitTypeForEditOutput> GetTblHSEWorkPermitTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEWorkPermitTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEWorkPermitTypesToExcel(GetAllTblHSEWorkPermitTypesForExcelInput input);

		
    }
}