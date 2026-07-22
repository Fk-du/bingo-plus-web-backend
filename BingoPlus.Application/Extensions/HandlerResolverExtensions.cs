using BingoPlus.Application.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace BingoPlus.Application.Extensions;

public static class HandlerResolverExtensions
{
    public static IHandler<TRequest, TResponse> ResolveHandler<TRequest, TResponse>(
        this HttpContext context)
    {
        return context.RequestServices.GetRequiredService<IHandler<TRequest, TResponse>>();
    }
}
