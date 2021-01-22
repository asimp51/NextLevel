using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEProposedControlTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEProposedControlTypeForViewDto>> GetAll(GetAllTblHSEProposedControlTypesInput input);

        Task<GetTblHSEProposedControlTypeForViewDto> GetTblHSEProposedControlTypeForView(int id);

		Task<GetTblHSEProposedControlTypeForEditOutput> GetTblHSEProposedControlTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEProposedControlTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEProposedControlTypesToExcel(GetAllTblHSEProposedControlTypesForExcelInput input);

		
    }
}