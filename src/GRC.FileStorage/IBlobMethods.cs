using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Microsoft.WindowsAzure.Storage.Blob;
using System.Collections;
using System.IO;

namespace GRC.FileStorage
{
   public  interface IBlobMethods : IApplicationService
    {
          Task<CloudBlobContainer> SetUpContainer();
        Task<Byte[]> DownloadToByteArray(CloudBlobContainer container, string sourceDirectoryName, string fileName);

        Task<Byte[]> DownloadToByteArray(string sourceDirectoryName, string fileName);
		Task<Tuple<Byte[], string>> DownloadToByteArray(CloudBlobContainer container, string Uri);

		Task<MemoryStream> DownloadToMemoryStream(CloudBlobContainer container, string Uri);
        Task<string> GetSharedAccessUri(string blobName, CloudBlobContainer container);
         Task<string> CreateSnapshot(string targetFileName);

        Task<string> GetUri(string blobName, CloudBlobContainer container);

        Task<CloudBlockBlob> UploadFromByteArray(Byte[] uploadBytes, string targetFileName, string blobContentType);
        Task<CloudBlockBlob> UploadFromByteArray(Byte[] uploadBytes, string targetFileName, string blobContentType, Dictionary<string, string> MetaData, string cacheControl);
      //  Task<CloudBlockBlob> UploadFromStream(FileStream stream, string targetFileName, string blobContentType, Dictionary<string, string> MetaData, string cacheControl);
        Task<CloudBlockBlob> UploadFromStream(FileStream stream, string targetFileName);
       
        Task UpdateMetadata(CloudBlockBlob blob, long NcMediaId);
        Task<bool> BlobExists(CloudBlobContainer container, string fileName);
        Task<string> GetFileNameFromBlobURI(Uri theUri, string containerName);
        Task<IEnumerable<IListBlobItem>> GetFilesInSubfolder(string directoryName);
        Task<bool> DeleteBlob(CloudBlobContainer container, string sourceDirectoryName, string blobName);
        Task<bool> DeleteBlob(CloudBlobContainer container, string Uri);
		Task<CloudBlockBlob> CopyDeleteBlob(string destinationDirectoryName, string sourceDirectoryName, string Url);


    }
}
