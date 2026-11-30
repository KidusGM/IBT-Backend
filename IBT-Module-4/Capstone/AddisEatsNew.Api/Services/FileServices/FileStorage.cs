//using System.Runtime.CompilerServices;
//using System.Security.Cryptography.X509Certificates;

//namespace AddisEatsNew.Api.Services.FileServices
//{
//    public class FileStorage : IFileStorage
//    {
//        private readonly string _uploadFolder;
//        public FileStorage(IWebHostEnvironment environment)
//        {
//            _uploadFolder = Path.Combine(environment.ContentRootPath, "Uploads");

//            Directory.CreateDirectory(_uploadFolder);
//        }

//        public async Task SaveAsync(Stream content, string fileName, CancellationToken cancellationToken)
//        {
//            var filePath = Path.Combine(_uploadFolder, fileName);
//            await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
//            await content.CopyToAsync(fileStream, cancellationToken);
//        }

//        public Task<Stream?> OpenAsync(string fileName, CancellationToken cancellationToken)
//        {
//        var filePath = Path.Combine(_uploadFolder, fileName);
//        if(!File.Exists(filePath))
//            {
//            return Task.FromResult<Stream?>(null);
//            }
//    Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Write);
//        return Task.FromResult<Stream?>(stream);


//        }
//    }
//}
