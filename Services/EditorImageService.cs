using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

public class EditorImageService : IEditorImageService
{
    public const long MaxBytes = 5 * 1024 * 1024; // same 5 MB limit as the other image uploads

    // extension -> content type; SVG is not allowed (it can carry scripts)
    private static readonly Dictionary<string, string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        [".png"] = "image/png",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".gif"] = "image/gif",
        [".webp"] = "image/webp",
    };

    private readonly IWebHostEnvironment _env;
    private readonly IPrintSettingsRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public EditorImageService(
        IWebHostEnvironment env, IPrintSettingsRepository repository, ICurrentUserService currentUser)
    {
        _env = env;
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<EditorImageResult> SaveAsync(IFormFile file)
    {
        if (file.Length == 0) throw new ArgumentException("The image is empty.");
        if (file.Length > MaxBytes) throw new ArgumentException("The image must be at most 5 MB.");

        var extension = Path.GetExtension(file.FileName);
        if (!Allowed.TryGetValue(extension, out var contentType))
            throw new ArgumentException("Only PNG, JPG, GIF or WebP images can be uploaded.");

        // the content must really be an image of that kind (not just a renamed file)
        var header = new byte[12];
        await using (var stream = file.OpenReadStream())
            _ = await stream.ReadAsync(header);
        if (!MatchesSignature(contentType, header))
            throw new ArgumentException("The file is not a valid image.");

        // wwwroot/uploads/editor/yyyy/MM/<guid>.<ext>, served by UseStaticFiles
        var now = DateTime.Now;
        var relativeDir = Path.Combine("uploads", "editor", now.ToString("yyyy"), now.ToString("MM"));
        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var directory = Path.Combine(webRoot, relativeDir);
        Directory.CreateDirectory(directory);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        await using (var target = File.Create(Path.Combine(directory, fileName)))
            await file.CopyToAsync(target);

        var relativePath = Path.Combine(relativeDir, fileName).Replace('\\', '/');
        var originalName = Path.GetFileName(file.FileName);
        if (originalName.Length > 255) originalName = originalName[..255];

        var imageId = await _repository.SaveEditorImageAsync(
            originalName, relativePath, contentType, (int)file.Length, _currentUser.UserName);
        return new EditorImageResult(imageId, "/" + relativePath);
    }

    private static bool MatchesSignature(string contentType, byte[] h) => contentType switch
    {
        "image/png" => h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47,
        "image/jpeg" => h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF,
        "image/gif" => h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46,
        "image/webp" => h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
                        && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50,
        _ => false
    };
}
