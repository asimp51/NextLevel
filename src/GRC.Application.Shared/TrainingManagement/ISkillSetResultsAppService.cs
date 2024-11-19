using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using GRC.MRM.Dtos;

namespace GRC.TrainingManagement
{
    public interface ISkillSetResultsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSkillSetResultForViewDto>> GetAll(GetAllSkillSetResultsInput input);
        Task<string> UploadDocument(IFormFile files, string documentFolder);
		//Task<string> CopyDeleteDocument(IFormFile files,string destinationDirectoryName, string sourceDirectoryName);
		Task<Tuple<Byte[], string>> DownloadDocument(string url);

		Task<bool> DeleteDocument(string Uri);
		Task<List<SkillSetResultDto>> GetFilesInSubfolder(string directoryName);

		Task<GetSkillSetResultForViewDto> GetSkillSetResultForView(int id);
		Task<long?> GetUserManagerId(long userId);
        Task<IEnumerable<Employee>> UserListWithDepartment();
		Task<GetSkillSetResultForViewDto> GetSkillSetResult(int? id);


		Task<GetSkillSetResultForEditOutput> GetSkillSetResultForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditSkillSetResultDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetSkillSetResultsToExcel(GetAllSkillSetResultsForExcelInput input);

    }
}