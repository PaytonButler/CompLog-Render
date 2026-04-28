using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace BlogApp.Services
{
  public class BlobService
  {
    private readonly BlobContainerClient _container;

    public BlobService(IConfiguration config)
    {
      var connectionString = config["AzureStorage:ConnectionString"];
      var containerName = config["AzureStorage:ContainerName"];
      _container = new BlobContainerClient(connectionString, containerName);
    }

    public async Task<string> UploadAsync(IFormFile file)
    {
      var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
      var blob = _container.GetBlobClient(fileName);

      using var stream = file.OpenReadStream();
      await blob.UploadAsync(stream, new BlobHttpHeaders { ContentType = file.ContentType });

      return blob.Uri.ToString();
    }

    public async Task DeleteAsync(string imageUrl)
    {
      var uri = new Uri(imageUrl);
      var fileName = Path.GetFileName(uri.LocalPath);
      var blob = _container.GetBlobClient(fileName);
      await blob.DeleteIfExistsAsync();
    }
  }
}