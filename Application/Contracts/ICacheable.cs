namespace Application.Contracts;

public interface ICacheable
{
    string CacheKey { get; }
    TimeSpan CacheDuration { get; }
}