
using MicroFinance.Api.Data;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.FileStorage.Services
{
    public class FileUploadService
    {
        private readonly InMemoryDataStore _database;
        private readonly IWebHostEnvironment _environment;

        private readonly string[] _allowedExtensions =
        {
            ".pdf",
            ".jpg",
            ".jpeg",
            ".png"
        };

        private const long MaxFileSize = 5 * 1024 * 1024;

        public FileUploadService(
            InMemoryDataStore database,
            IWebHostEnvironment environment)
        {
            _database = database;
            _environment = environment;
        }

        public async Task<(bool Success, string Message, string? FileName)>
            UploadCollateralDocumentAsync(
                int collateralId,
                IFormFile file)
        {
            if (file == null || file.Length == 0)
                return (false, "Please select a file.", null);

            if (file.Length > MaxFileSize)
                return (false, "File size cannot exceed 5 MB.", null);

            var collateral = _database.Collaterals
                .FirstOrDefault(c => c.Id == collateralId);

            if (collateral == null)
                return (false, "Collateral not found.", null);

            if (collateral.Status != CollateralStatus.Pending)
                return (false, "Documents can only be uploaded for pending collateral.", null);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
                return (false, "Only PDF, JPG, JPEG and PNG files are allowed.", null);

            if (!await HasValidFileSignatureAsync(file, extension))
                return (false, "The uploaded file content does not match its file extension.", null);

            var uploadFolder = Path.Combine(
                _environment.ContentRootPath,
                "FileStorage",
                "Uploads",
                "Collateral");

            Directory.CreateDirectory(uploadFolder);

            var safeFileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadFolder, safeFileName);

            try
            {
                await using (var stream = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    await file.CopyToAsync(stream);
                }

                if (!string.IsNullOrWhiteSpace(collateral.DocumentPath))
                {
                    var oldFilePath = Path.GetFullPath(
                        Path.Combine(
                            _environment.ContentRootPath,
                            collateral.DocumentPath));

                    var storageFolder = Path.GetFullPath(
                        Path.Combine(
                            _environment.ContentRootPath,
                            "FileStorage",
                            "Uploads",
                            "Collateral")) + Path.DirectorySeparatorChar;

                    if (oldFilePath.StartsWith(
                        storageFolder,
                        StringComparison.OrdinalIgnoreCase) &&
                        File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                    }
                }

                collateral.DocumentFileName =
                    Path.GetFileName(file.FileName);

                collateral.DocumentPath = Path.Combine(
                    "FileStorage",
                    "Uploads",
                    "Collateral",
                    safeFileName).Replace("\\", "/");

                return (
                    true,
                    "Collateral document uploaded successfully.",
                    collateral.DocumentFileName);
            }
            catch
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }
        }

        public (bool Success, string Message, string? FilePath, string? FileName)
            GetCollateralDocument(int collateralId)
        {
            var collateral = _database.Collaterals
                .FirstOrDefault(c => c.Id == collateralId);

            if (collateral == null)
                return (false, "Collateral not found.", null, null);

            if (string.IsNullOrWhiteSpace(collateral.DocumentPath))
                return (false, "No document has been uploaded for this collateral.", null, null);

            var storageFolder = Path.GetFullPath(
                Path.Combine(
                    _environment.ContentRootPath,
                    "FileStorage",
                    "Uploads",
                    "Collateral")) + Path.DirectorySeparatorChar;

            var filePath = Path.GetFullPath(
                Path.Combine(
                    _environment.ContentRootPath,
                    collateral.DocumentPath));

            if (!filePath.StartsWith(
                storageFolder,
                StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Invalid document path.", null, null);
            }

            if (!File.Exists(filePath))
                return (false, "Document file was not found on the server.", null, null);

            return (
                true,
                "Document found.",
                filePath,
                collateral.DocumentFileName);
        }

        private static async Task<bool> HasValidFileSignatureAsync(
            IFormFile file,
            string extension)
        {
            byte[] header = new byte[8];

            await using var stream = file.OpenReadStream();

            int bytesRead = await stream.ReadAsync(header, 0, header.Length);

            if (extension == ".pdf")
            {
                return bytesRead >= 5 &&
                    header[0] == 0x25 &&
                    header[1] == 0x50 &&
                    header[2] == 0x44 &&
                    header[3] == 0x46 &&
                    header[4] == 0x2D;
            }

            if (extension == ".jpg" || extension == ".jpeg")
            {
                return bytesRead >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF;
            }

            if (extension == ".png")
            {
                return bytesRead >= 8 &&
                    header[0] == 0x89 &&
                    header[1] == 0x50 &&
                    header[2] == 0x4E &&
                    header[3] == 0x47 &&
                    header[4] == 0x0D &&
                    header[5] == 0x0A &&
                    header[6] == 0x1A &&
                    header[7] == 0x0A;
            }

            return false;
        }
    }
}
