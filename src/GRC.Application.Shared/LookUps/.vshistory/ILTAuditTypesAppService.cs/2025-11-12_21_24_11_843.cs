using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface ILTAuditTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<LTAuditTypeListDto>> GetAll(GetAllLTAuditTypesInput input);

        Task<GetLTAuditTypeForViewDto> GetLTAuditTypeForView(int id);

	//	Task<GetLTAuditTypeForEditOutput> GetLTAuditTypeForEdit(EntityDto input);
        Task<LTAuditTypeDto> GetForEdit(EntityDto<int> input);
        Task CreateOrUpdate(LTAuditTypeDto input);

      //  Task CreateOrEdit(CreateOrEditLTAuditTypeDto input);

		Task Delete(EntityDto input);

	//	Task<FileDto> GetLTAuditTypesToExcel(GetAllLTAuditTypesForExcelInput input);

		
    }
}