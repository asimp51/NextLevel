using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.QMS.InternalAudit.Question
{
    public interface IAuditQuestionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAuditQuestionForViewDto>> GetAll(GetAllAuditQuestionsInput input);

        Task<GetAuditQuestionForViewDto> GetAuditQuestionForView(int id);
        Task UpdateQuestion(CreateOrEditAuditQuestionDto2 input);


        Task<GetAuditQuestionForEditOutput> GetAuditQuestionForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditAuditQuestionDto1 input);

		Task Delete(EntityDto input);

        Task<string> UploadQuestionEvidenceFile(Microsoft.AspNetCore.Http.IFormFile file, string folderName);

        Task<byte[]> DownloadQuestionEvidenceFile(string fileUrl);

        Task DeleteQuestionEvidenceFile(int questionId);

        // Multiple evidence files methods
        Task<List<string>> UploadMultipleEvidenceFiles(List<Microsoft.AspNetCore.Http.IFormFile> files, UploadMultipleEvidenceFilesInput input);

        Task<GetEvidenceFilesOutput> GetEvidenceFiles(GetEvidenceFilesInput input);

        Task DeleteEvidenceFile(DeleteEvidenceFileInput input);


    }
}