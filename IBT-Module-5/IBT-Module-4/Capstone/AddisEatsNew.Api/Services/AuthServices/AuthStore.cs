using System.Collections.Concurrent;
using AddisEatsNew.Api.Models;
namespace AddisEatsNew.Api.Services.AuthServices;
public sealed class AuthStore
{
    public ConcurrentDictionary<int, User> Users { get; } = new();
    public ConcurrentDictionary<string, RefreshToken> RefreshTokens { get; } = new();
    private int _nextId;
    public int NextUserId() => Interlocked.Increment(ref _nextId);
}
