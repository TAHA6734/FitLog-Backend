using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace FitLog.Infrastructure.FileStorage;

public class CloudinaryFileService : IFileService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryFileService(IConfiguration configuration)
    {
        var settings = configuration.GetSection("CloudinarySettings");

        var account = new Account(
        settings["CloudName"],
        settings["ApiKey"],
        settings["ApiSecret"]
        );

        _cloudinary = new Cloudinary(account);
    }

    public async Task<string> SaveFileAsync(IFormFile file, string folder)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Geçersiz dosya.");

        await using var stream = file.OpenReadStream();

        var isVideo = file.ContentType.StartsWith("video/") || file.ContentType.StartsWith("audio/");

        if (isVideo)
        {
            var videoParams = new VideoUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder
            };

            var videoResult = await _cloudinary.UploadAsync(videoParams);

            if (videoResult.Error != null)
                throw new Exception($"Video yükleme hatası: {videoResult.Error.Message}");

            return videoResult.SecureUrl.ToString();
        }
        else
        {
            var imageParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder,
                Transformation = new Transformation().Quality("auto").FetchFormat("auto")
            };

            var imageResult = await _cloudinary.UploadAsync(imageParams);

            if (imageResult.Error != null)
                throw new Exception($"Fotoğraf yükleme hatası: {imageResult.Error.Message}");

            return imageResult.SecureUrl.ToString();
        }
    }

    public void DeleteFile(string filePath)
    {
        var publicId = ExtractPublicIdFromUrl(filePath);

        var deleteParams = new DeletionParams(publicId);
        _cloudinary.Destroy(deleteParams);
    }

    private string ExtractPublicIdFromUrl(string url)
    {
        // Cloudinary URL'sinden public_id çıkarma (klasör + dosya adı, uzantısız)
        var uri = new Uri(url);
        var segments = uri.AbsolutePath.Split('/');

        var uploadIndex = Array.IndexOf(segments, "upload");
        var relevantSegments = segments.Skip(uploadIndex + 2); // version numarasını atla (v1234567)

        var publicIdWithExtension = string.Join("/", relevantSegments);
        var publicId = publicIdWithExtension.Substring(0, publicIdWithExtension.LastIndexOf('.'));

        return publicId;
    }
}
