using MediatR;

namespace MechanicShop.Application.Common.Interfaces;

public interface ICachedQuery
{
    string CacheKey { get; }
    TimeSpan Expiration { get; }
    string[] Tags { get; }

}

public interface ICachedQuery<TResponse> : IRequest<TResponse>, ICachedQuery;