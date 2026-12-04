namespace LisBackend.Services.Interfaces;

/// <summary>Result of an editor image upload: the path the image is served at, e.g. /uploads/editor/2026/12/x.png.</summary>
public record EditorImageResult(int ImageId, string RelativeUrl);

/// <summary>Images uploaded from the rich-text (CKEditor) fields.</summary>
public interface IEditorImageService
{
    /// <summary>
    /// Validates (PNG / JPEG / GIF / WebP, at most 5 MB, checked by its first bytes), stores the file under
    /// wwwroot/uploads/editor/yyyy/MM/ with a new name and records it. Throws ArgumentException when invalid.
    /// </summary>
    Task<EditorImageResult> SaveAsync(IFormFile file);
}
