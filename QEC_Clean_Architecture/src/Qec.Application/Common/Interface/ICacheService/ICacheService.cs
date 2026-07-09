
namespace Qec.Application.Common.Interface.ICacheService;

public interface ICacheService
{
    Task<T?> GetTAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;

    Task<T?> GetTAsync<T>(string key, Func<Task<T>> factory, CancellationToken cancellationToken = default) where T : class;

    Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default, TimeSpan? ttl = null) where T : class;
    Task RemoveAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;


}