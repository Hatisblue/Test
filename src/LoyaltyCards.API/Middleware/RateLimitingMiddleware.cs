using Microsoft.Extensions.Caching.Distributed;
using System.Net;

namespace LoyaltyCards.API.Middleware;

/// <summary>
/// Rate Limiting Middleware для защиты от DDoS атак и злоупотреблений
/// Конкурентное преимущество: защита инфраструктуры для российского рынка
/// </summary>
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly IDistributedCache _cache;

    // Лимиты для разных типов запросов
    private const int DEFAULT_REQUESTS_PER_MINUTE = 60;
    private const int AUTH_REQUESTS_PER_MINUTE = 10;
    private const int TRANSACTION_REQUESTS_PER_MINUTE = 30;

    public RateLimitingMiddleware(
        RequestDelegate next,
        ILogger<RateLimitingMiddleware> logger,
        IDistributedCache cache)
    {
        _next = next;
        _logger = logger;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.Request.Path.ToString().ToLower();
        var clientId = GetClientIdentifier(context);

        // Определяем лимит в зависимости от эндпоинта
        var limit = GetRateLimit(endpoint);
        var cacheKey = $"rate_limit:{clientId}:{endpoint}";

        try
        {
            // Получаем текущее количество запросов
            var currentCountStr = await _cache.GetStringAsync(cacheKey);
            var currentCount = string.IsNullOrEmpty(currentCountStr) ? 0 : int.Parse(currentCountStr);

            if (currentCount >= limit)
            {
                _logger.LogWarning(
                    "Rate limit exceeded for client {ClientId} on endpoint {Endpoint}. Count: {Count}/{Limit}",
                    clientId, endpoint, currentCount, limit);

                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                context.Response.Headers.Add("Retry-After", "60");
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Слишком много запросов",
                    message = "Вы превысили лимит запросов. Пожалуйста, подождите минуту.",
                    retryAfter = 60
                });
                return;
            }

            // Увеличиваем счетчик
            await _cache.SetStringAsync(
                cacheKey,
                (currentCount + 1).ToString(),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
                });

            // Добавляем заголовки с информацией о лимитах
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Add("X-RateLimit-Limit", limit.ToString());
                context.Response.Headers.Add("X-RateLimit-Remaining", (limit - currentCount - 1).ToString());
                context.Response.Headers.Add("X-RateLimit-Reset", DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeSeconds().ToString());
                return Task.CompletedTask;
            });

            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in rate limiting middleware");
            await _next(context);
        }
    }

    private string GetClientIdentifier(HttpContext context)
    {
        // Пытаемся получить user ID из токена
        var userId = context.User?.FindFirst("sub")?.Value ??
                     context.User?.FindFirst("userId")?.Value;

        if (!string.IsNullOrEmpty(userId))
        {
            return $"user:{userId}";
        }

        // Используем IP адрес
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Проверяем заголовки для IP за прокси/балансировщиком
        if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
        {
            ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault() ?? ipAddress;
        }

        return $"ip:{ipAddress}";
    }

    private int GetRateLimit(string endpoint)
    {
        // Более строгие лимиты для критичных эндпоинтов
        if (endpoint.Contains("/auth/login") || endpoint.Contains("/auth/register"))
        {
            return AUTH_REQUESTS_PER_MINUTE;
        }

        if (endpoint.Contains("/transaction"))
        {
            return TRANSACTION_REQUESTS_PER_MINUTE;
        }

        return DEFAULT_REQUESTS_PER_MINUTE;
    }
}

public static class RateLimitingMiddlewareExtensions
{
    public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RateLimitingMiddleware>();
    }
}
