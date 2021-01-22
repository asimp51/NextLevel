using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEMSDSTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEMSDSTypeForViewDto>> GetAll(GetAllTblHSEMSDSTypesInput input);

        Task<GetTblHSEMSDSTypeForViewDto> GetTblHSEMSDSTypeForView(int id);

		Task<GetTblHSEMSDSTypeForEditOutput> GetTblHSEMSDSTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEMSDSTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEMSDSTypesToExcel(GetAllTblHSEMSDSTypesForExcelInput input);

		
    }
}