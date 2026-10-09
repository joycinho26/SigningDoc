namespace SigningDoc.Application.Common
{
    public interface IStorageService
    {
        Task<string> UploadAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default);
        Task DeleteAsync(string filePath, CancellationToken cancellationToken = default);
    }
}
