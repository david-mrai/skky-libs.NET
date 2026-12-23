# Caching Strategy Guide

## Overview

Comprehensive caching strategies for skky-libs.NET applications.

## Cache Types

### 1. In-Memory Cache
**Pros**: Fast, simple, no serialization
**Cons**: Lost on restart, single-machine

```csharp
public class UserService
{
    private static readonly MemoryCache Cache = MemoryCache.Default;
    
    public User GetUser(int id)
    {
        const string key = $"user_{id}";
        
        if (Cache[key] is User user)
            return user;
        
        user = repository.GetUser(id);
        Cache.Add(key, user, new CacheItemPolicy 
        { 
            AbsoluteExpiration = DateTime.Now.AddHours(1) 
        });
        
        return user;
    }
}
```

### 2. Distributed Cache (Redis)
**Pros**: Shared across servers, persistent, TTL support
**Cons**: Network overhead, external dependency

```csharp
public class CachedUserRepository
{
    private readonly IConnectionMultiplexer redis;
    
    public User GetUser(int id)
    {
        var key = $"user_{id}";
        var cached = redis.GetDatabase().StringGet(key);
        
        if (cached.HasValue)
            return JsonConvert.DeserializeObject<User>(cached.ToString());
        
        var user = GetFromDatabase(id);
        redis.GetDatabase().StringSet(key, 
            JsonConvert.SerializeObject(user), 
            TimeSpan.FromHours(1));
        
        return user;
    }
}
```

### 3. HTTP Caching
**Pros**: Browser-side, reduces network traffic
**Cons**: Client-dependent, loses control

```csharp
[OutputCache(Duration = 300, VaryByParam = "id")]
public ActionResult GetUser(int id)
{
    return Json(userService.GetUser(id));
}
```

### 4. Database Query Cache
**Pros**: Transparent to application
**Cons**: Limited control, provider-dependent

```csharp
// Entity Framework query caching
var users = dbContext.Users
    .AsNoTracking()
    .FromSql("SELECT * FROM Users")
    .ToList();
```

## Cache Key Design

**Hierarchical Keys**
```csharp
// User cache
$"users:{userId}"
$"users:{userId}:profile"
$"users:{userId}:permissions"

// Product cache
$"products:{productId}"
$"products:{categoryId}:all"

// Session cache
$"session:{sessionId}"
$"session:{sessionId}:user"
```

**Key Patterns**
```csharp
public static class CacheKeys
{
    public static string User(int id) => $"user_{id}";
    public static string UserOrders(int userId) => $"user_{userId}_orders";
    public static string Product(int id) => $"product_{id}";
    public static string CategoryProducts(int categoryId) => $"cat_{categoryId}_products";
}
```

## Cache Invalidation

### Time-Based Invalidation
```csharp
// Set TTL on cache entry
cache.Add(key, value, TimeSpan.FromMinutes(30));

// Sliding expiration (resets on access)
var policy = new CacheItemPolicy 
{ 
    SlidingExpiration = TimeSpan.FromMinutes(30) 
};
```

### Event-Based Invalidation
```csharp
public void UpdateUser(User user)
{
    repository.Update(user);
    
    // Invalidate related caches
    cache.Remove($"user_{user.Id}");
    cache.Remove($"user_{user.Id}:profile");
    cache.Remove($"user_{user.Id}:permissions");
}
```

### Pattern-Based Invalidation
```csharp
public void ClearUserCache(int userId)
{
    // Clear all user-related cache entries
    var keysToRemove = cache.Where(kvp => 
        kvp.Key.StartsWith($"user_{userId}"))
        .Select(kvp => kvp.Key)
        .ToList();
    
    foreach (var key in keysToRemove)
        cache.Remove(key);
}
```

## Cache Warming

Pre-populate cache on startup:
```csharp
public class CacheWarmer
{
    public static void WarmCache()
    {
        // Load frequently used data
        var users = repository.GetTopUsers(100);
        foreach (var user in users)
        {
            cache.Add($"user_{user.Id}", user, 
                new CacheItemPolicy { AbsoluteExpiration = DateTime.Now.AddHours(1) });
        }
    }
}

// Call on application startup
protected void Application_Start()
{
    CacheWarmer.WarmCache();
}
```

## Cache Stampede Prevention

**Lock Pattern**
```csharp
private static readonly object cacheLock = new object();

public User GetUser(int id)
{
    var key = $"user_{id}";
    
    if (cache[key] is User user)
        return user;
    
    lock (cacheLock)
    {
        // Double-check pattern
        if (cache[key] is User cachedUser)
            return cachedUser;
        
        user = repository.GetUser(id);
        cache.Add(key, user, policy);
    }
    
    return user;
}
```

**Probabilistic Early Expiration**
```csharp
private static Random rand = new Random();

public User GetUser(int id)
{
    var key = $"user_{id}";
    var cached = cache[key] as CachedValue<User>;
    
    if (cached != null)
    {
        // 10% chance to refresh early
        if (DateTime.Now > cached.ExpirationTime.AddSeconds(-rand.Next(0, 60)))
            RefreshCacheAsync(id); // Background refresh
        
        return cached.Value;
    }
    
    return LoadUserAndCache(id);
}
```

## Monitoring Cache

### Cache Hit Rate
```csharp
private static long hits = 0;
private static long misses = 0;

public User GetUser(int id)
{
    var key = $"user_{id}";
    
    if (cache[key] is User user)
    {
        Interlocked.Increment(ref hits);
        return user;
    }
    
    Interlocked.Increment(ref misses);
    return LoadUserAndCache(id);
}

public double GetHitRate()
{
    return hits / (double)(hits + misses);
}
```

### Cache Size Monitoring
```csharp
public long GetCacheSize()
{
    var size = 0L;
    foreach (var item in MemoryCache.Default)
    {
        size += GC.GetTotalMemory(false);
    }
    return size;
}
```

## Cache Best Practices

### DO
✅ Cache frequently accessed data
✅ Set appropriate TTLs
✅ Monitor cache hit rates
✅ Invalidate on updates
✅ Use cache warming
✅ Monitor cache size

### DON'T
❌ Cache sensitive data without encryption
❌ Ignore cache invalidation
❌ Cache database connection strings
❌ Cache large objects unnecessarily
❌ Forget to handle cache misses
❌ Cache data that changes frequently

---

**Last Updated**: 2026-12-23
