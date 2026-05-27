using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace BlogApp.Services
{
  public class CloudinaryService
  {
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(IConfiguration config)
    {
      var account = new Account(
          config["Cloudinary:CloudName"],
          config["Cloudinary:ApiKey"],
          config["Cloudinary:ApiSecret"]
      );
      _cloudinary = new Cloudinary(account);
    }

    public async Task<string> UploadAsync(IFormFile file)
    {
      using var stream = file.OpenReadStream();
      var uploadParams = new ImageUploadParams
      {
        File = new FileDescription(file.FileName, stream),
        Folder = "complog"
      };
      var result = await _cloudinary.UploadAsync(uploadParams);
      return result.SecureUrl.ToString();
    }

    public async Task DeleteAsync(string imageUrl)
    {
      var uri = new Uri(imageUrl);
      var segments = uri.Segments;
      var publicId = "complog/" + Path.GetFileNameWithoutExtension(segments.Last());
      var deleteParams = new DeletionParams(publicId);
      await _cloudinary.DestroyAsync(deleteParams);
    }
  }
}