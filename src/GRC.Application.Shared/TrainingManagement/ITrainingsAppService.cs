using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;

namespace GRC.TrainingManagement
{
    public interface ITrainingsAppService : IApplicationService
    {
        Task<PagedResultDto<GetTrainingForViewDto>> GetAll(GetAllTrainingsInput input);
        Task<PagedResultDto<GetTrainingForViewDto>> GetAllPersonnel(GetAllTrainingsInput input);

        Task<GetTrainingForViewDto> GetTrainingForView(int id);

        Task<GetTrainingForEditOutput> GetTrainingForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditTrainingDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetTrainingsToExcel(GetAllTrainingsForExcelInput input);

    }
}