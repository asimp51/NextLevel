using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Authorization.Users.Dto;
using GRC.LookUps.Dtos;

namespace GRC.TrainingManagement
{
    public interface ITrainingsAppService : IApplicationService
    {
        
        Task<PagedResultDto<GetTrainingForViewDto>> GetAll(GetAllTrainingsInput input);
        Task<PagedResultDto<GetTrainingForViewDto>> GetAllUserTraining(GetAllTrainingsInput input);

        Task<PagedResultDto<UserListDto>> GetAllPersonnel(GetUsersInput input);
        //Task<PagedResultDto<GetTrainingForViewDto>> GetAllRole(GetAllTrainingsInput input);

        Task<PagedResultDto<GetLTDesignationForViewDto>> GetAllDesignation(GetAllLTDesignationsInput input);
        Task<PagedResultDto<GetDepartmentForViewDto>> GetAllDepartment(GetAllDepartmentInput input);
        Task<GetTrainingForViewDto> GetTrainingForView(int id);

        Task<dynamic> GetTrainingList(int id);
		Task<dynamic> GetTrainingMatrix();

		Task<GetTrainingForEditOutput> GetTrainingForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditTrainingDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetTrainingsToExcel(GetAllTrainingsForExcelInput input);

    }
}