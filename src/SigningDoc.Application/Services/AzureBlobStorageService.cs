using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using SigningDoc.Application.Common;

namespace SigningDoc.Application.Services
{
    public class AzureBlobStorageService : IStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private const string ContainerName = "tenant-documents";

        public AzureBlobStorageService(IConfiguration configuration)
        {
            // Fetch the connection string from appsettings.json
            string connectionString = configuration.GetConnectionString("AzureBlobStorage")
                ?? throw new ArgumentNullException("AzureBlobStorage connection string is missing.");

            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default)
        {
            // 1. Get reference to the container and ensure it exists
            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken);

            // 2. Get reference to the specific blob destination path
            var blobClient = containerClient.GetBlobClient(fileName);

            // 3. Upload the stream data
            var uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = "application/pdf" }
            };

            await blobClient.UploadAsync(fileStream, uploadOptions, cancellationToken);

            // 4. Return the unique absolute URI of the file
            return blobClient.Uri.ToString();
        }

        public async Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
        {
            // Extract blob name from full URL if necessary
            var uri = new Uri(filePath);
            var blobName = string.Join("", uri.Segments.Skip(2)); // Skips host and container name

            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: cancellationToken);
        }
    }
}
