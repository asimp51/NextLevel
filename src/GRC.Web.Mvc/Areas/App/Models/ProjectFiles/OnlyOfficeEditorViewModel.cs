using GRC.Wopi.Dtos;

namespace GRC.Web.Areas.App.Models.ProjectFiles
{
    public class OnlyOfficeEditorViewModel
    {
        public int DocumentId { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileType { get; set; }
        public string DocumentType { get; set; }
        public string DocumentKey { get; set; }
        public string DocumentUrl { get; set; }
        public string CallbackUrl { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public bool CanEdit { get; set; }
        public string OnlyOfficeServerUrl { get; set; }

        public static OnlyOfficeEditorViewModel FromDto(OnlyOfficeEditorConfigDto dto, string documentUrl, string callbackUrl, string onlyOfficeServerUrl)
        {
            return new OnlyOfficeEditorViewModel
            {
                DocumentId = dto.DocumentId,
                FileName = dto.FileName,
                FileExtension = dto.FileExtension,
                FileType = dto.FileType,
                DocumentType = dto.DocumentType,
                DocumentKey = dto.DocumentKey,
                DocumentUrl = documentUrl,
                CallbackUrl = callbackUrl,
                UserId = dto.UserId,
                UserName = dto.UserName,
                CanEdit = dto.CanEdit,
                OnlyOfficeServerUrl = onlyOfficeServerUrl
            };
        }
    }
}
