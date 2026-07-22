namespace KitTaoBao.Application.Interfaces;

public class UploadResult
{
    public string Url { get; set; } = string.Empty;
    public string PublicId { get; set; } = string.Empty;
}

public interface ICloudinaryService
{
    bool IsConfigured { get; }

    Task<UploadResult> UploadImageAsync(
        Stream fileStream,
        string fileName,
        string folder,
        CancellationToken cancellationToken = default);

    Task DeleteImageAsync(string publicId, CancellationToken cancellationToken = default);

    /// <summary>Validates API credentials against Cloudinary Admin API.</summary>
    Task<bool> PingAsync(CancellationToken cancellationToken = default);
}
