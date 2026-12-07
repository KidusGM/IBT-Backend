namespace AddisEats_Day_5_RestaurantService.Services;

public static class UploadValidation
{
    public const long MaxFileBytes = 5 * 1024 * 1024;

    public static string? Validate(IFormFile file, out string extension, out string contentType)
    {
        extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        contentType = file.ContentType.ToLowerInvariant();

        if (file.Length <= 0 || file.Length > MaxFileBytes)
            return "UPLOAD_SIZE_INVALID";

        var allowed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".webp"] = "image/webp"
        };

        if (!allowed.ContainsKey(extension))
            return "UPLOAD_EXTENSION_NOT_ALLOWED";

        if (!allowed.TryGetValue(extension, out var expectedType) ||
            !string.Equals(contentType, expectedType, StringComparison.OrdinalIgnoreCase))
            return "UPLOAD_CONTENT_TYPE_MISMATCH";

        return null;
    }

    public static bool HasValidSignature(Stream stream, string contentType)
    {
        Span<byte> header = stackalloc byte[12];
        var read = stream.Read(header);
        stream.Position = 0;

        return contentType switch
        {
            "image/jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            "image/png" => read >= 8 &&
                header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            "image/webp" => read >= 12 &&
                header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' &&
                header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P',
            _ => false
        };
    }
}
