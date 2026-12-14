namespace AddisEatsNew.Api.Services.FileServices;
public sealed class FileStorage : IFileStorage
{
    private readonly string _root;
    public FileStorage(IWebHostEnvironment env){_root=Path.Combine(env.ContentRootPath,"App_Data","Uploads");Directory.CreateDirectory(_root);}
    private string PathFor(string name)=>Path.Combine(_root,Path.GetFileName(name));
    public async Task SaveAsync(Stream content,string storedName,CancellationToken ct){content.Position=0;await using var fs=new FileStream(PathFor(storedName),FileMode.CreateNew,FileAccess.Write,FileShare.None,81920,true);await content.CopyToAsync(fs,ct);}
    public Task<Stream?> OpenAsync(string storedName,CancellationToken ct){Stream? s=File.Exists(PathFor(storedName))?new FileStream(PathFor(storedName),FileMode.Open,FileAccess.Read,FileShare.Read):null;return Task.FromResult(s);}
    public Task DeleteAsync(string storedName,CancellationToken ct){var p=PathFor(storedName);if(File.Exists(p))File.Delete(p);return Task.CompletedTask;}
}
