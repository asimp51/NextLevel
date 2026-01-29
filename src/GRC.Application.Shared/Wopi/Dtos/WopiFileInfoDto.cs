using System;

namespace GRC.Wopi.Dtos
{
    /// <summary>
    /// WOPI CheckFileInfo response DTO
    /// https://docs.microsoft.com/en-us/microsoft-365/cloud-storage-partner-program/rest/files/checkfileinfo
    /// </summary>
    public class WopiFileInfoDto
    {
        // Required properties
        public string BaseFileName { get; set; }
        public long Size { get; set; }
        public string Version { get; set; }

        // User info
        public string OwnerId { get; set; }
        public string UserId { get; set; }
        public string UserFriendlyName { get; set; }

        // Permissions
        public bool UserCanWrite { get; set; }
        public bool UserCanNotWriteRelative { get; set; } = true;
        public bool ReadOnly { get; set; }
        public bool UserCanRename { get; set; }

        // Features
        public bool SupportsUpdate { get; set; } = true;
        public bool SupportsLocks { get; set; } = true;
        public bool SupportsGetLock { get; set; } = true;
        public bool SupportsExtendedLockLength { get; set; } = true;
        public bool SupportsFolders { get; set; }
        public bool SupportsDeleteFile { get; set; }
        public bool SupportsRename { get; set; }

        // Timestamps
        public string LastModifiedTime { get; set; }

        // For ONLYOFFICE specific
        public string SHA256 { get; set; }
    }

    /// <summary>
    /// WOPI callback DTO for ONLYOFFICE save callback
    /// </summary>
    public class OnlyOfficeCallbackDto
    {
        /// <summary>
        /// Document key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Status: 0=no doc, 1=editing, 2=ready for save, 3=saving error, 4=closed no changes, 6=force save, 7=force save error
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// URL to download the modified document
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// List of user IDs who edited the document
        /// </summary>
        public string[] Users { get; set; }

        /// <summary>
        /// Document changes history
        /// </summary>
        public object History { get; set; }

        /// <summary>
        /// Custom data passed during editor initialization
        /// </summary>
        public string UserData { get; set; }

        /// <summary>
        /// Actions performed by users
        /// </summary>
        public OnlyOfficeAction[] Actions { get; set; }
    }

    /// <summary>
    /// ONLYOFFICE user action
    /// </summary>
    public class OnlyOfficeAction
    {
        public int Type { get; set; }
        public string UserId { get; set; }
    }

    /// <summary>
    /// ONLYOFFICE callback response
    /// </summary>
    public class OnlyOfficeCallbackResponseDto
    {
        public int Error { get; set; } // 0 = success
    }

    /// <summary>
    /// DTO for editor configuration
    /// </summary>
    public class OnlyOfficeEditorConfigDto
    {
        public int DocumentId { get; set; }
        public string FileName { get; set; }
        public string FileExtension { get; set; }
        public string FileType { get; set; }
        public string DocumentType { get; set; } // word, cell, slide
        public string DocumentKey { get; set; }
        public string DocumentUrl { get; set; }
        public string CallbackUrl { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public bool CanEdit { get; set; }
        public string OnlyOfficeServerUrl { get; set; }
    }
}
