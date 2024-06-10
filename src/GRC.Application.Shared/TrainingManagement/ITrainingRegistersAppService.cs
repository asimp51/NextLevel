using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;

namespace GRC.TrainingManagement
{
    public interface ITrainingRegistersAppService : IApplicationService
    {
        Task<PagedResultDto<GetTrainingRegisterForViewDto>> GetAll(GetAllTrainingRegistersInput input);
		Task<IEnumerable<SelectListItem>> UserListWithDepartment();
		Task<string> UploadDocument(IFormFile files, string documentFolder);
		//Task<string> CopyDeleteDocument(IFormFile files,string destinationDirectoryName, string sourceDirectoryName);
		Task<Tuple<Byte[], string>> DownloadDocument(string url);

		Task<bool> DeleteDocument(string Uri);
		Task<List<TrainingRegisterDto>> GetFilesInSubfolder(string directoryName);

		Task<GetTrainingRegisterForViewDto> GetTrainingRegisterForView(int id);

        Task<GetTrainingRegisterForEditOutput> GetTrainingRegisterForEdit(EntityDto input);

        Task<object> CreateOrEdit(CreateOrEditTrainingRegisterDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetTrainingRegistersToExcel(GetAllTrainingRegistersForExcelInput input);

        Task<List<TrainingRegisterTrainingLookupTableDto>> GetAllTrainingForTableDropdown();

    }
}