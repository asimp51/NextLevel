using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;


namespace GRC.RiskManagement
{
    public interface IConsequencesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetConsequenceForViewDto>> GetAll(GetAllConsequencesInput input);

        Task<GetConsequenceForViewDto> GetConsequenceForView(int id);

		Task<GetConsequenceForEditOutput> GetConsequenceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditConsequenceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetConsequencesToExcel(GetAllConsequencesForExcelInput input);

		
    }
}