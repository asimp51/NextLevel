//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GRC.AzureBlobStorage
//{
//    //https://github.com/justazure/JustAzure.BlobStorage/blob/master/Part%203%20BlobMethods/BlobMethods/BlobMethods.cs
//    //https://www.red-gate.com/simple-talk/author/robin-shahan/
//    public class BlobMethods : IBlobMethods
//    {
//        private static readonly ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

//        //these variables are used throughout the class
//        public CloudBlobContainer CloudBlobContainer { get; set; }

//        //this is the only public constructor; can't use this class without this info
//        public BlobMethods() { }

//        /// 

//        /// set up references to the container, etc.
//        /// 

//        public async Task SetUpContainer(string containerName)
//        {
//            var env = AppDomain.CurrentDomain.GetData("HostingEnvironment") as IHostingEnvironment;
//            string currentDir = Directory.GetCurrentDirectory();

//            var builder = new ConfigurationBuilder()
//                .SetBasePath(currentDir)
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

//            var configuration = builder.Build();
//            string connectionString = configuration.GetConnectionString("AzureStorage");

//            //get a reference to the container where you want to put the files
//            CloudStorageAccount cloudStorageAccount = CloudStorageAccount.Parse(connectionString);
//            CloudBlobClient cloudBlobClient = cloudStorageAccount.CreateCloudBlobClient();
//            await cloudBlobClient.SetServicePropertiesAsync(new ServiceProperties()
//            {
//                DefaultServiceVersion = "2018-03-28"
//            });
//            CloudBlobContainer = cloudBlobClient.GetContainerReference(containerName);

//            if (await CloudBlobContainer.CreateIfNotExistsAsync())
//            {
//                await CloudBlobContainer.SetPermissionsAsync(
//                    new BlobContainerPermissions
//                    {
//                        //set access level to "blob", which means user can access the blob but not look through the whole container
//                        //this means the user must have a URL to the blob to access it, given the GUID of the resident iis in the path it's almost as good as an SAS but doesn't expire
//                        //the alternative is to create an SAS and passing it down to angular so it can be called in the MS widget
//                        PublicAccess = BlobContainerPublicAccessType.Blob  //for test
//                    }
//                );
//            }
//            return CloudBlobContainer;
//        }

//        public async Task DownloadToByteArray(string sourceDirectoryName, string fileName)
//        {
//            CloudBlobDirectory sourceCloudBlobDirectory = CloudBlobContainer.GetDirectoryReference(sourceDirectoryName);
//            CloudBlockBlob blob = sourceCloudBlobDirectory.GetBlockBlobReference(fileName);

//            //you have to fetch the attributes to read the length
//            await blob.FetchAttributesAsync();
//            long fileByteLength = blob.Properties.Length;
//            Byte[] myByteArray = new Byte[fileByteLength];
//            await blob.DownloadToByteArrayAsync(myByteArray, 0);
//            return myByteArray;
//        }

//        public async Task DownloadToByteArray(CloudBlobContainer container, string sourceDirectoryName, string fileName)
//        {
//            CloudBlobDirectory sourceCloudBlobDirectory = container.GetDirectoryReference(sourceDirectoryName);
//            CloudBlockBlob blob = sourceCloudBlobDirectory.GetBlockBlobReference(fileName);

//            //you have to fetch the attributes to read the length
//            await blob.FetchAttributesAsync();

//            long fileByteLength = blob.Properties.Length;
//            Byte[] myByteArray = new Byte[fileByteLength];
//            await blob.DownloadToByteArrayAsync(myByteArray, 0);
//            return myByteArray;
//        }

//        public async Task DownloadToMemoryStream(CloudBlobContainer container, string Uri)
//        {
//            var blobName = new CloudBlockBlob(new Uri(Uri)).Name;
//            CloudBlockBlob blob = container.GetBlockBlobReference(blobName);

//            MemoryStream stream = new MemoryStream();
//            using (var ms = new MemoryStream())
//            {
//                await blob.DownloadToStreamAsync(ms);
//                ms.Position = 0;
//                ms.CopyTo(stream);
//                stream.Position = 0;
//                return stream;
//            }
//        }

//        // Create a SAS token for the source blob, to enable it to be read by the StartCopyAsync method
//        private static string GetSharedAccessUri(string blobName, CloudBlobContainer container)
//        {
//            DateTime toDateTime = DateTime.Now.AddMinutes(60);

//            SharedAccessBlobPolicy policy = new SharedAccessBlobPolicy
//            {
//                Permissions = SharedAccessBlobPermissions.Read,
//                SharedAccessStartTime = null,
//                SharedAccessExpiryTime = new DateTimeOffset(toDateTime)
//            };

//            CloudBlockBlob blob = container.GetBlockBlobReference(blobName);
//            string sas = blob.GetSharedAccessSignature(policy);

//            return blob.Uri.AbsoluteUri + sas;
//        }

//        public async Task CreateSnapshot(string targetFileName)
//        {
//            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);
//            blob.Metadata["NcDocumentHistoryId"] = "";
//            await blob.CreateSnapshotAsync();
//            return blob.SnapshotQualifiedStorageUri.PrimaryUri.ToString();
//        }

//        public async Task UploadFromByteArray(Byte[] uploadBytes, string targetFileName, string blobContentType)
//        {
//            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);

//            blob.Properties.ContentType = blobContentType;
//            await blob.UploadFromByteArrayAsync(uploadBytes, 0, uploadBytes.Length);
//            blob.Properties.CacheControl = "no-cache";

//            await blob.SetPropertiesAsync();
//            return blob;
//        }

//        public async Task UploadFromByteArray(Byte[] uploadBytes, string targetFileName, string blobContentType, IDictionary MetaData, string cacheControl)
//        {
//            CloudBlockBlob blob = CloudBlobContainer.GetBlockBlobReference(targetFileName);

//            blob.Properties.ContentType = blobContentType;
//            foreach (var metadata in MetaData)
//            {
//                blob.Metadata[metadata.Key] = metadata.Value;
//            }
//            await blob.UploadFromByteArrayAsync(uploadBytes, 0, uploadBytes.Length);
//            blob.Properties.CacheControl = cacheControl;
//            if (cacheControl == "no-cache")
//            {
//                await blob.SetStandardBlobTierAsync(StandardBlobTier.Hot);
//            }
//            else
//            {
//                await blob.SetStandardBlobTierAsync(StandardBlobTier.Cool);
//            }
//            await blob.SetPropertiesAsync();
//            return blob;
//        }

//        public async Task UpdateMetadata(CloudBlockBlob blob, long NcMediaId)
//        {
//            blob.Metadata["NcMediaId"] = NcMediaId.ToString();
//            await blob.SetMetadataAsync();
//            return;
//        }

//        public async Task BlobExists(string sourceFolderName, string fileName)
//        {
//            CloudBlobDirectory sourceCloudBlobDirectory = CloudBlobContainer.GetDirectoryReference(sourceFolderName);
//            return await sourceCloudBlobDirectory.GetBlockBlobReference(fileName).ExistsAsync();
//        }
//    }
//}

