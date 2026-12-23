# Rate Limiting and Throttling Guide

## Overview

Protecting APIs from abuse and overload through rate limiting.

## Rate Limiting Strategies

### Time-Window Based

**Fixed Window**
```csharp
public class RateLimiter
{
    private Dictionary<string, (int count, DateTime window)> requests = new();
    private readonly int maxRequests = 100;
    private readonly TimeSpan window = TimeSpan.FromMinutes(1);
    
    public bool IsAllowed(string clientId)
    {
        if (!requests.ContainsKey(clientId))
        {
            requests[clientId] = (1, DateTime.UtcNow);
            return true;
        }
        
        var (count, windowStart) = requests[clientId];
        
        if (DateTime.UtcNow - windowStart > window)
        {
            requests[clientId] = (1, DateTime.UtcNow);
            return true;
        }
        
        if (count >= maxRequests)
            return false;
        
        requests[clientId] = (count + 1, windowStart);
        return true;
    }
}
```

**Sliding Window**
```csharp
public class SlidingWindowRateLimiter
{
    private Dictionary<string, Queue<DateTime>> requests = new();
    private readonly int maxRequests = 100;
    private readonly TimeSpan window = TimeSpan.FromMinutes(1);
    
    public bool IsAllowed(string clientId)
    {
        if (!requests.ContainsKey(clientId))
            requests[clientId] = new Queue<DateTime>();
        
        var queue = requests[clientId];
        var now = DateTime.UtcNow;
        
        // Remove old requests outside window
        while (queue.Count > 0 && now - queue.Peek() > window)
            queue.Dequeue();
        
        if (queue.Count >= maxRequests)
            return false;
        
        queue.Enqueue(now);
        return true;
    }
}
```

### Token Bucket Algorithm

```csharp
public class TokenBucket
{
    private readonly int capacity;
    private double tokens;
    private DateTime lastRefill;
    private readonly double refillRate; // tokens per second
    
    public TokenBucket(int capacity, double refillRate)
    {
        this.capacity = capacity;
        this.tokens = capacity;
        this.refillRate = refillRate;
        this.lastRefill = DateTime.UtcNow;
    }
    
    public bool TryConsume(int tokenCount = 1)
    {
        Refill();
        
        if (tokens >= tokenCount)
        {
            tokens -= tokenCount;
            return true;
        }
        
        return false;
    }
    
    private void Refill()
    {
        var now = DateTime.UtcNow;
        var timePassed = (now - lastRefill).TotalSeconds;
        var tokensToAdd = timePassed * refillRate;
        
        tokens = Math.Min(capacity, tokens + tokensToAdd);
        lastRefill = now;
    }
}
```

## Implementation in Web API

### ASP.NET Middleware
```csharp
public class RateLimitingMiddleware
{
    private readonly RequestDelegate next;
    private readonly RateLimiter rateLimiter;
    
    public RateLimitingMiddleware(RequestDelegate next)
    {
        this.next = next;
        this.rateLimiter = new RateLimiter();
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        var clientId = context.Request.HttpContext.Connection.RemoteIpAddress?.ToString() 
            ?? "unknown";
        
        if (!rateLimiter.IsAllowed(clientId))
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.Add("Retry-After", "60");
            await context.Response.WriteAsync("Rate limit exceeded");
            return;
        }
        
        await next(context);
    }
}

// Register in Startup
app.UseMiddleware<RateLimitingMiddleware>();
```

### Attribute-Based Limiting
```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RateLimitAttribute : Attribute
{
    public int Requests { get; set; }
    public int WindowSeconds { get; set; }
}

[RateLimit(Requests = 10, WindowSeconds = 60)]
[HttpGet("{id}")]
public IActionResult GetUser(int id)
{
    return Ok(userService.GetUser(id));
}
```

## Client Identification

### By IP Address
```csharp
var clientId = context.Request.HttpContext.Connection.RemoteIpAddress?.ToString();
```

### By API Key
```csharp
var apiKey = context.Request.Headers["X-API-Key"];
var clientId = apiKeyService.GetClientId(apiKey);
```

### By User ID
```csharp
var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
```

### By Custom Header
```csharp
var clientId = context.Request.Headers["X-Client-Id"];
```

## Response Headers

**Rate Limit Information**
```
HTTP/1.1 200 OK
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 50
X-RateLimit-Reset: 1234567890
```

**When Limited**
```
HTTP/1.1 429 Too Many Requests
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 0
X-RateLimit-Reset: 1234567890
Retry-After: 60
```

## Tiered Rate Limiting

### Different Limits by Tier
```csharp
public class TieredRateLimiter
{
    private Dictionary<string, int> limits = new()
    {
        ["free"] = 100,      // 100 requests/hour
        ["basic"] = 1000,    // 1000 requests/hour
        ["premium"] = 10000, // 10000 requests/hour
        ["enterprise"] = -1  // Unlimited
    };
    
    public bool IsAllowed(string clientId, string tier)
    {
        var limit = limits[tier];
        if (limit == -1)
            return true; // Unlimited
        
        // Apply rate limiting based on tier
        return rateLimiter.IsAllowed(clientId);
    }
}
```

## Distributed Rate Limiting (Redis)

```csharp
public class DistributedRateLimiter
{
    private readonly IConnectionMultiplexer redis;
    private readonly int maxRequests = 100;
    private readonly TimeSpan window = TimeSpan.FromMinutes(1);
    
    public bool IsAllowed(string clientId)
    {
        var db = redis.GetDatabase();
        var key = $"ratelimit:{clientId}";
        
        var count = db.StringIncrement(key);
        
        if (count == 1)
            db.KeyExpire(key, window);
        
        return count <= maxRequests;
    }
}
```

## Monitoring and Alerting

### Track Rate Limit Violations
```csharp
public class RateLimitMonitor
{
    private long violationCount = 0;
    
    public void RecordViolation(string clientId)
    {
        Interlocked.Increment(ref violationCount);
        
        logger.Warn($"Rate limit exceeded for {clientId}");
        
        if (violationCount > 1000)
            AlertOperations($"High rate limit violation rate: {violationCount}");
    }
}
```

## Best Practices

### DO
✅ Implement rate limiting for all public APIs
✅ Document rate limit policy clearly
✅ Provide clear error messages
✅ Use distributed rate limiting in multi-instance
✅ Monitor for suspicious patterns
✅ Implement tiered limits for different users
✅ Provide upgrade path for limited users

### DON'T
❌ Rate limit critical operations
❌ Make limits too restrictive
❌ Ignore legitimate traffic spikes
❌ Use only IP-based identification
❌ Fail silently
❌ Implement without monitoring
❌ Block indefinitely

---

**Last Updated**: 2026-12-23
