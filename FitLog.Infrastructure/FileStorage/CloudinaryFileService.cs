using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace FitLog.Infrastructure.FileStorage;

public class CloudinaryFileService : IFileService
{
    private readonly Lazy<Cloudinary> _lazyCloudinary;
    private Cloudinary _cloudinary => _lazyCloudinary.Value;

    public CloudinaryFileService(IConfiguration configuration)
    {
        // Cloudinary istemcisi ilk dosya işleminde oluşturulur. Böylece ayarlar eksik olsa bile
        // dosya yüklemeyle ilgisi olmayan servisler (ör. sıralama işçisi) çökmez.
        _lazyCloudinary = new Lazy<Cloudinary>(() =>
        {
            var settings = configuration.GetSection("CloudinarySettings");
            if (string.IsNullOrWhiteSpace(settings["CloudName"]) || string.IsNullOrWhiteSpace(settings["ApiKey"]) || string.IsNullOrWhiteSpace(settings["ApiSecret"]))
                throw new InvalidOperationException("CloudinarySettings yapılandırılmamış; dosya yüklenemiyor.");
            var account = new Account(settings["CloudName"], settings["ApiKey"], settings["ApiSecret"]);
            return new Cloudinary(account);
        });
    }

    public async Task<string> SaveFileAsync(IFormFile file, string folder)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Geçersiz dosya.");

        // Sadece görsel, video ve ses dosyalarına izin ver (ör. .html / .svg / .exe yüklenmesin)
        var contentType = file.ContentType ?? string.Empty;
        var isAllowed = (contentType.StartsWith("image/") && contentType != "image/svg+xml")
                        || contentType.StartsWith("video/")
                        || contentType.StartsWith("audio/");
        if (!isAllowed)
            throw new FitLog.Domain.Exceptions.ValidationException("Desteklenmeyen dosya türü.");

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
                throw new InvalidOperationException($"Video yükleme hatası: {videoResult.Error.Message}");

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
                throw new InvalidOperationException($"Fotoğraf yükleme hatası: {imageResult.Error.Message}");

            return imageResult.SecureUrl.ToString();
        }
    }

    public void DeleteFile(string filePath)
    {
        // "gradient:sunset" gibi tema değerleri veya Google profil fotoğrafı gibi
        // Cloudinary dışı adresler silinmeye çalışılmaz (önceden UriFormatException → 500 veriyordu).
        if (string.IsNullOrWhiteSpace(filePath)
            || !Uri.TryCreate(filePath, UriKind.Absolute, out var uri)
            || !uri.Host.EndsWith("cloudinary.com", StringComparison.OrdinalIgnoreCase))
            return;

        try
        {
            var publicId = ExtractPublicIdFromUrl(uri);
            if (string.IsNullOrEmpty(publicId))
                return;

            // Video ve ses dosyaları Cloudinary'de "video" kaynak türü altında tutulur;
            // varsayılan (image) türüyle silme isteği bu dosyaları hiç silmiyordu.
            var resourceType = uri.AbsolutePath.Contains("/video/upload/") ? ResourceType.Video : ResourceType.Image;
            var deleteParams = new DeletionParams(publicId) { ResourceType = resourceType };
            _cloudinary.Destroy(deleteParams);
        }
        catch
        {
            // Dosya silinemese bile asıl işlem (profil güncelleme, gönderi silme vb.) başarısız olmamalı.
        }
    }

    private static string? ExtractPublicIdFromUrl(Uri uri)
    {
        // Cloudinary URL'sinden public_id çıkarma (klasör + dosya adı, uzantısız)
        var segments = uri.AbsolutePath.Split('/');
        var uploadIndex = Array.IndexOf(segments, "upload");
        if (uploadIndex < 0)
            return null;

        var relevantSegments = segments.Skip(uploadIndex + 1).ToList();
        // Varsa sürüm parçasını (v1234567) atla
        if (relevantSegments.Count > 1 && relevantSegments[0].Length > 1
            && relevantSegments[0][0] == 'v' && relevantSegments[0].Skip(1).All(char.IsDigit))
            relevantSegments.RemoveAt(0);

        var publicIdWithExtension = string.Join("/", relevantSegments);
        var dotIndex = publicIdWithExtension.LastIndexOf('.');
        return dotIndex > 0 ? publicIdWithExtension[..dotIndex] : publicIdWithExtension;
    }
}
