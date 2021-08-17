using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;


namespace GRC.RiskManagement
{
    public interface ILikelihoodsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLikelihoodForViewDto>> GetAll(GetAllLikelihoodsInput input);

        Task<GetLikelihoodForViewDto> GetLikelihoodForView(int id);

		Task<GetLikelihoodForEditOutput> GetLikelihoodForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLikelihoodDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLikelihoodsToExcel(GetAllLikelihoodsForExcelInput input);

		
    }
}