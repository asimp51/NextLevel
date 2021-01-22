using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEOperationControlTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEOperationControlTypeForViewDto>> GetAll(GetAllTblHSEOperationControlTypesInput input);

        Task<GetTblHSEOperationControlTypeForViewDto> GetTblHSEOperationControlTypeForView(int id);

		Task<GetTblHSEOperationControlTypeForEditOutput> GetTblHSEOperationControlTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEOperationControlTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEOperationControlTypesToExcel(GetAllTblHSEOperationControlTypesForExcelInput input);

		
    }
}