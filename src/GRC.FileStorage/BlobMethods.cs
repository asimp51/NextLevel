using Abp.Application.Services;
using Abp.Domain.Uow;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using GRC.Configuration;
using GRC.MultiTenancy;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Auth;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage.Shared.Protocol;
using Stripe;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC.FileStorage
{
    //https://github.com/justazure/JustAzure.BlobStorage/blob/master/Part%203%20BlobMethods/BlobMethods/BlobMethods.cs
    //https://www.red-gate.com/simple-talk/author/robin-shahan/
    public class BlobMethods : ApplicationService, IBlobMethods
    {
        //    SimpleStringCipher.Instance.Encrypt()
        //these variables are used throughout the class
        public CloudBlobContainer CloudBlobContainer { get; set; }
        private readonly TenantManager _tenantManager;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        //this is the only public constructor; can't use this class without this info
        public BlobMethods(TenantManager tenantManager, IUnitOfWorkManager unitOfWorkManager)
        {
            _tenantManager = tenantManager;
            _unitOfWorkManager = unitOfWorkManager;
        }

        /// 

        /// set up references to the container, etc.
        /// 

        public async Task<CloudBlobContainer> SetUpContainer()
        {
            string connectionString = string.Empty;
            string containerName = string.Empty;
            var tenant = await _tenantManager.GetByIdAsync(AbpSession.GetTenantId());
            containerName=tenant.TenancyName.ToLower();
            if (tenant.ConnectionString != null)
            {
                connectionString = SimpleStringCipher.Instance.Decrypt(tenant.ConnectionString);
            }
            else
            {
           
                    
                    connectionString = SimpleStringCipher.Instance.Decrypt(await SettingManager.GetSettingValueAsync(AppSettings.HostManagement.ClientKey));

               
            }
                //get a reference to the container where you want to put the files
                CloudStorageAccount cloudStorageAccount = CloudStorageAccount.Parse(connectionString);
            CloudBlobClient cloudBlobClient = cloudStorageAccount.CreateCloudBlobClient();
            //await cloudBlobClient.SetServicePropertiesAsync(new ServiceProperties()
            //{
            //    DefaultServiceVersion = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            //});
            CloudBlobContainer = cloudBlobClient.GetContainerReference(containerName);

            if (await CloudBlobContainer.CreateIfNotExistsAsync())
            {
                await CloudBlobContainer.SetPermissionsAsync(
                    new BlobContainerPermissions
                    {
                        //set access level to "blob", which means user can access the blob but not look through the whole container
                        //this means the user must have a URL to the blob to access it, given the GUID of the resident iis in the path it's almost as good as an SAS but doesn't expire
                        //the alternative is to create an SAS and passing it down to angular so it can be called in the MS widget
                        PublicAccess = BlobContainerPublicAccessType.Blob  //for test
                    }
                );
            }
            return CloudBlobContainer;
        }

        public async Task<Byte[]> DownloadToByteArray(string sourceDirectoryName, string fileName)
        {
            CloudBlobDirectory sourceCloudBlobDirectory = CloudBlobContainer.GetDirectoryReference(sourceDirectoryName);
            CloudBlockBlob blob = sourceCloudBlobDirectory.GetBlockBlobReference(fileName);

            //you have to fetch the attributes to read the length
            await blob.FetchAttributesAsync();
            long fileByteLength = blob.Properties.Length;
            Byte[] myByteArray = new Byte[fileByteLength];
            await blob.DownloadToByteArrayAsync(myByteArray, 0);
            return myByteArray;
        }

        public async Task<Byte[]> DownloadToByteArray(CloudBlobContainer container, string sourceDirectoryName, string fileName)
        {
            CloudBlobDirectory sourceCloudBlobDirectory = container.GetDirectoryReference(sourceDirectoryName);
            CloudBlockBlob blob = sourceCloudBlobDirectory.GetBlockBlobReference(fileName);

            //you have to fetch the attributes to read the length
            await blob.FetchAttributesAsync();

            long fileByteLength = blob.Properties.Length;
            Byte[] myByteArray = new Byte[fileByteLength];
            await blob.DownloadToByteArrayAsync(myByteArray, 0);
            return myByteArray;
        }
		public async Task <Tuple<Byte[], string>> DownloadToByteArray(CloudBlobContainer container, string Uri)
		{
			var blobName = new CloudBlockBlob(new Uri(Uri)).Name;
			CloudBlockBlob blob = container.GetBlockBlobReference(blobName);

			//you have to fetch the attributes to read the length
			await blob.FetchAttributesAsync();

			long fileByteLength = blob.Properties.Length;
			Byte[] myByteArray = new Byte[fileByteLength];
			await blob.DownloadToByteArrayAsync(myByteArray, 0);
			return new Tuple<Byte[], string>(myByteArray, blob.Properties.ContentType); ;
		}

		public async Task<MemoryStream> DownloadToMemoryStream(CloudBlobContainer container, string Uri)
        {
            var blobName = new CloudBlockBlob(new Uri(Uri)).Name;
            CloudBlockBlob blob = container.GetBlockBlobReference(blobName);

            MemoryStream stream = new MemoryStream();
            using (var ms = new MemoryStream())
            {
                await blob.DownloadToStreamAsync(ms);
                ms.Position = 0;
                ms.CopyTo(stream);
                stream.Position = 0;
                return stream;
            }
        }

        // Create a SAS token for the source blob, to enable it to be read by the StartCopyAsync method
        public async Task<string> GetSharedAccessUri(string blobName, CloudBlobContainer container)
        {
            DateTime toDateTime = DateTime.Now.AddMinutes(60);

            SharedAccessBlobPolicy policy = new SharedAccessBlobPolicy
            {
                Permissions = SharedAccessBlobPermissions.Read,
                SharedAccessStartTime = null,
                SharedAccessExpiryTime = new DateTimeOffset(toDateTime)
            };

            CloudBlockBlob blob = container.GetBlockBlobReference(blobName);
            string sas = blob.GetSharedAccessSignature(policy);

            return blob.Uri.AbsoluteUri + sas;
        }


        public async Task<string> GetUri(string blobName, CloudBlobContainer container)
        {
            DateTime toDateTime = DateTime.Now.AddMinutes(60);

            //SharedAccessBlobPolicy policy = new SharedAccessBlobPolicy
            //{
            //    Permissions = SharedAccessBlobPermissions.Read,
            //    SharedAccessStartTime = null,
            //    SharedAccessExpiryTime = new DateTimeOffset(toDateTime)
            //};

            CloudBlockBlob blob = container.GetBlockBlobReference(blobName);
            //string sas = blob.GetSharedAccessSignature(policy);

            return blob.Uri.AbsoluteUri ;
        }

        public async Task<string> CreateSnapshot(string targetFileName)
        {
            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);
            blob.Metadata["NcDocumentHistoryId"] = "";
            await blob.CreateSnapshotAsync();
            return blob.SnapshotQualifiedStorageUri.PrimaryUri.ToString();
        }

        public async Task<CloudBlockBlob> UploadFromByteArray(Byte[] uploadBytes, string targetFileName, string blobContentType)
        {
            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);

            blob.Properties.ContentType = blobContentType;
            await blob.UploadFromByteArrayAsync(uploadBytes, 0, uploadBytes.Length);
            blob.Properties.CacheControl = "no-cache";

            await blob.SetPropertiesAsync();
            return blob;
        }

        public async Task<CloudBlockBlob> UploadFromByteArray(Byte[] uploadBytes, string targetFileName, string blobContentType, Dictionary<string, string> MetaData, string cacheControl)
        {
            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);

            blob.Properties.ContentType = blobContentType;
            foreach (var metadata in MetaData)
            {
                blob.Metadata[metadata.Key] = metadata.Value;
            }
            await blob.UploadFromByteArrayAsync(uploadBytes, 0, uploadBytes.Length);
            blob.Properties.CacheControl = cacheControl;
            if (cacheControl == "no-cache")
            {
                await blob.SetStandardBlobTierAsync(StandardBlobTier.Hot);
            }
            else
            {
                await blob.SetStandardBlobTierAsync(StandardBlobTier.Cool);
            }
            await blob.SetPropertiesAsync();
            return blob;
        }

        public async Task<CloudBlockBlob> UploadFromStream(FileStream stream, string targetFileName)
        {
            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);

            await blob.UploadFromStreamAsync(stream);

            return blob;
        }

        public async Task<CloudBlockBlob> UploadFromStream(FileStream stream, string targetFileName, string blobContentType, Dictionary<string, string> MetaData, string cacheControl)
        {
            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);

            //blob.Properties.ContentType = blobContentType;
            //foreach (var metadata in MetaData)
            //{
            //    blob.Metadata[metadata.Key] = metadata.Value;
            //}
            //await blob.UploadFromByteArrayAsync(uploadBytes, 0, uploadBytes.Length);
            //blob.Properties.CacheControl = cacheControl;
            //if (cacheControl == "no-cache")
            //{
            //    await blob.SetStandardBlobTierAsync(StandardBlobTier.Hot);
            //}
            //else
            //{
            //    await blob.SetStandardBlobTierAsync(StandardBlobTier.Cool);
            //}
            //await blob.SetPropertiesAsync();
            return blob;
        }



        public async Task UpdateMetadata(CloudBlockBlob blob, long NcMediaId)
        {
            blob.Metadata["NcMediaId"] = NcMediaId.ToString();
            await blob.SetMetadataAsync();
            return;
        }

        public async Task<bool> BlobExists(CloudBlobContainer container, string Url)
        {
          //  CloudBlobDirectory sourceCloudBlobDirectory = container.GetDirectoryReference(sourceFolderName);
			var blobName = new CloudBlockBlob(new Uri(Url)).Name;

			return await container.GetBlockBlobReference(blobName).ExistsAsync();
        }


        public async Task<bool> DeleteBlob(CloudBlobContainer container, string sourceDirectoryName, string blobName)
        {
            string status = string.Empty;
			CloudBlobDirectory sourceCloudBlobDirectory = container.GetDirectoryReference(sourceDirectoryName);

			CloudBlockBlob blobSource = sourceCloudBlobDirectory.GetBlockBlobReference(blobName);
           return await blobSource.DeleteIfExistsAsync();
            
        }

		public async Task<bool> DeleteBlob(CloudBlobContainer container, string Uri)
		{
			var blobName = new CloudBlockBlob(new Uri(Uri)).Name;
			CloudBlockBlob blob = container.GetBlockBlobReference(blobName);
			//await blob.UploadFromFileAsync(blobName)
			return await blob.DeleteIfExistsAsync();


		}

//        public async Task CopyWithinStorageAccountAsync(string Url)
//{
//			var blobName = new CloudBlockBlob(new Uri(Url)).Name;
//			CloudBlockBlob sourceBlob = CloudBlobContainer.GetBlockBlobReference(blobName);
//			// Get the source blob URI and create the destination blob
//			// overwrite param defaults to false
//			await destinationBlob.SyncUploadFromUriAsync(sourceBlob.Uri/*, overwrite: false*/);
//}

		public async Task<CloudBlockBlob> CopyDeleteBlob(string destinationDirectoryName,string sourceDirectoryName, string Url)
		{
			string fileName = await GetFileNameFromBlobURI(new Uri(Url), sourceDirectoryName);
			var blobName = new CloudBlockBlob(new Uri(Url)).Name;
		//	CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(blobName);
		//	CloudBlobDirectory sourceCloudBlobDirectory = CloudBlobContainer.GetDirectoryReference(sourceDirectoryName);
			CloudBlobDirectory destinationCloudBlobDirectory = CloudBlobContainer.GetDirectoryReference(destinationDirectoryName);

			CloudBlockBlob blobSource = CloudBlobContainer.GetBlockBlobReference(blobName);
			CloudBlockBlob blobTarget = destinationCloudBlobDirectory.GetBlockBlobReference(fileName);
            if (!await blobTarget.ExistsAsync())
            {

               await blobTarget.StartCopyAsync(blobSource);
            }
			 await blobSource.DeleteIfExistsAsync();
            return blobTarget;


        }


		/// <summary>
		/// parse the blob URI to get just the file name of the blob 
		/// after the container. So this will give you /directory1/directory2/filename if it's in a "subfolder"
		/// </summary>
		/// <param name="theUri"></param>
		/// <returns>name of the blob including subfolders (but not container)</returns>
		public async Task<string> GetFileNameFromBlobURI(Uri theUri, string containerName)
        {
            string theFile = theUri.ToString();
            int dirIndex = theFile.IndexOf(containerName);
            string oneFile = theFile.Substring(dirIndex + containerName.Length + 1,
                theFile.Length - (dirIndex + containerName.Length + 1));
            return oneFile;
        }

        public async Task<IEnumerable<IListBlobItem>> GetFilesInSubfolder(string directoryName)
        {
			CloudBlobDirectory directory = CloudBlobContainer.GetDirectoryReference(directoryName);

			var result = await directory.ListBlobsSegmentedAsync(true, BlobListingDetails.None, 500, null, null, null);
            var listOBlobs = result.Results;
            List<string> listOBlob = new List<string>();
            //foreach (IListBlobItem blobItem in listOBlobs)
            //{
            //    string oneFile = GetFileNameFromBlobURI(blobItem.Uri, ContainerName);
            //    listOBlobs.Add(oneFile);
            //}
            return listOBlobs;
        }
    }
}

