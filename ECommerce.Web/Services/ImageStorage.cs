namespace ECommerce.Web.Services;

public interface IImageStorage
{
    Task<string?> SaveAsync(IFormFile file);
    void Delete(string url);
}

public class ImageStorage(IWebHostEnvironment env) : IImageStorage
{
    private const string Folder = "uploads/products";
    private const long MaxSize = 3 * 1024 * 1024;
    private static readonly string[] Allowed = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    public async Task<string?> SaveAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.Length == 0 || file.Length > MaxSize || !Allowed.Contains(ext))
            return null;

        var dir = Path.Combine(env.WebRootPath, Folder);
        Directory.CreateDirectory(dir);

        // Never trust the uploaded name, just keep the extension.
        var name = $"{Guid.NewGuid():N}{ext}";
        await using var stream = File.Create(Path.Combine(dir, name));
        await file.CopyToAsync(stream);

        return $"/{Folder}/{name}";
    }

    public void Delete(string url)
    {
        // Only touch files we uploaded ourselves, not the seeded ones.
        if (!url.StartsWith($"/{Folder}/")) return;

        var path = Path.Combine(env.WebRootPath, url.TrimStart('/'));
        if (File.Exists(path)) File.Delete(path);
    }
}
