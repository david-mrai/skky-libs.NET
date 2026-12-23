# Performance Tuning Guide

## Overview

Advanced performance optimization techniques for skky-libs.NET projects.

## Application Performance

### Memory Optimization

**Pooling Pattern**
```csharp
// GOOD - Reuse objects
private static ObjectPool<StringBuilder> pool = new ObjectPool<StringBuilder>();

public string Build()
{
    var sb = pool.Get();
    try
    {
        sb.Append("data");
        return sb.ToString();
    }
    finally
    {
        sb.Clear();
        pool.Return(sb);
    }
}

// BAD - Create new objects
public string Build()
{
    var sb = new StringBuilder();
    sb.Append("data");
    return sb.ToString();
}
```

**String Optimization**
```csharp
// GOOD - Use string interning
string key1 = "ApplicationName";
string key2 = "ApplicationName";
if (ReferenceEquals(key1, key2)) { } // True

// GOOD - Use StringBuilder for loops
var sb = new StringBuilder();
for (int i = 0; i < 10000; i++)
{
    sb.Append(i);
}

// BAD - String concatenation in loops
string result = "";
for (int i = 0; i < 10000; i++)
{
    result += i;
}
```

### Garbage Collection Tuning

**Server GC Mode** (Multi-core servers)
```xml
<configuration>
  <runtime>
    <gcServer enabled="true" />
    <gcConcurrent enabled="true" />
    <gcRetainVM enabled="true" />
  </runtime>
</configuration>
```

**Workstation GC Mode** (Single-core/development)
```xml
<configuration>
  <runtime>
    <gcServer enabled="false" />
  </runtime>
</configuration>
```

### Method Inlining
```csharp
// Mark small methods for aggressive inlining
[MethodImpl(MethodImplOptions.AggressiveInlining)]
public static int GetValue(int x)
{
    return x * 2;
}
```

## Database Performance

### Connection Pooling
```csharp
// Connection string with pooling
"Data Source=server;Initial Catalog=db;Connection Lifetime=300;Max Pool Size=100;"

// Configuration
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="..." 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### Query Optimization

**Lazy Loading vs Eager Loading**
```csharp
// GOOD - Eager load related data
var users = context.Users
    .Include(u => u.Orders)
    .Include(u => u.Orders.Select(o => o.Items))
    .ToList();

// BAD - Lazy load in loop (N+1 problem)
var users = context.Users.ToList();
foreach (var user in users)
{
    var orders = user.Orders.ToList(); // Multiple queries
}
```

**Query Projection**
```csharp
// GOOD - Project only needed columns
var userNames = context.Users
    .Select(u => new { u.Id, u.Name })
    .ToList();

// BAD - Retrieve all columns
var users = context.Users.ToList();
var userNames = users.Select(u => new { u.Id, u.Name }).ToList();
```

**Pagination**
```csharp
// GOOD - Paginate in database
var page = context.Users
    .OrderBy(u => u.Id)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .ToList();

// BAD - Paginate in memory
var page = context.Users.ToList()
    .OrderBy(u => u.Id)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .ToList();
```

### Indexing Strategy

**Primary Key Index**
```sql
-- Automatically created
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255)
);
```

**Single Column Index**
```sql
CREATE INDEX IX_Users_Name ON Users(Name);
CREATE INDEX IX_Users_Email ON Users(Email);
```

**Composite Index**
```sql
-- For queries filtering by both columns
CREATE INDEX IX_Users_Name_Email ON Users(Name, Email);
```

**Covering Index**
```sql
-- Includes non-key columns for query coverage
CREATE INDEX IX_Users_Name_Email_Phone 
ON Users(Name, Email) 
INCLUDE (PhoneNumber);
```

## Caching Strategy

### Application-Level Caching

**In-Memory Cache**
```csharp
using System.Runtime.Caching;

private static MemoryCache cache = MemoryCache.Default;

public User GetUser(int id)
{
    string key = $"user_{id}";
    
    if (cache[key] is User cachedUser)
        return cachedUser;
    
    var user = repository.GetUser(id);
    
    var policy = new CacheItemPolicy 
    { 
        AbsoluteExpiration = DateTime.Now.AddMinutes(30) 
    };
    cache.Add(key, user, policy);
    
    return user;
}

public void InvalidateUserCache(int id)
{
    cache.Remove($"user_{id}");
}
```

**Cache Invalidation**
```csharp
// Time-based expiration
cache.Add(key, value, 
    new CacheItemPolicy { AbsoluteExpiration = DateTime.Now.AddHours(1) });

// Dependency-based invalidation
public void UpdateUser(User user)
{
    repository.Update(user);
    InvalidateUserCache(user.Id);
}

// Automatic invalidation on file change
var policy = new CacheItemPolicy();
policy.ChangeMonitors.Add(new HostFileChangeMonitor(new[] { filePath }));
```

### Distributed Caching (Redis)
```csharp
// Connection
var redis = ConnectionMultiplexer.Connect("localhost:6379");
IDatabase db = redis.GetDatabase();

// Get/Set
var user = db.StringGet($"user_{id}");
db.StringSet($"user_{id}", JsonConvert.SerializeObject(user), TimeSpan.FromHours(1));

// Cache invalidation
db.KeyDelete($"user_{id}");
```

## HTTP Performance

### Response Compression
```xml
<system.webServer>
  <httpCompression>
    <dynamicTypes>
      <add mimeType="application/json" enabled="true" />
      <add mimeType="application/xml" enabled="true" />
    </dynamicTypes>
  </httpCompression>
</system.webServer>
```

### Response Caching
```csharp
[OutputCache(Duration = 300, VaryByParam = "id")]
public ActionResult GetUser(int id)
{
    return Json(userService.GetUser(id));
}
```

### Content Delivery Network (CDN)
```html
<!-- Serve static assets from CDN -->
<link rel="stylesheet" href="https://cdn.example.com/css/style.css" />
<script src="https://cdn.example.com/js/app.js"></script>
```

## Infrastructure Tuning

### Application Pool Settings
```xml
<applicationPool>
  <!-- Maximum connections -->
  <processModel maxInstances="4" />
  
  <!-- Recycling -->
  <recycling>
    <periodicRestart time="1800" />
  </recycling>
  
  <!-- Idle timeout -->
  <processModel idleTimeout="00:30:00" />
</applicationPool>
```

### Thread Pool Tuning
```csharp
ThreadPool.GetMinThreads(out int workerThreads, out int completionPortThreads);
ThreadPool.SetMinThreads(
    Math.Max(workerThreads, Environment.ProcessorCount * 2),
    Math.Max(completionPortThreads, Environment.ProcessorCount * 2)
);
```

## Monitoring Performance

### Key Metrics
- Request count and rate
- Response times (avg, p95, p99)
- Error rates
- CPU usage
- Memory usage
- GC pause time
- Database query time

### Performance Counters
```csharp
var processor = new PerformanceCounter("Processor", "% Processor Time", "_Total");
var memory = new PerformanceCounter("Memory", "Available MBytes");
var requests = new PerformanceCounter(".NET CLR Networking", "Bytes Sent");

float cpuUsage = processor.NextValue();
float availableMemory = memory.NextValue();
```

## Performance Troubleshooting

### High CPU Usage
1. Profile application (dotTrace, Profiler)
2. Check algorithm complexity
3. Review GC behavior
4. Optimize hot paths

### High Memory Usage
1. Check for memory leaks
2. Review object allocation
3. Optimize caching strategy
4. Implement pooling

### Slow Queries
1. Analyze execution plans
2. Add indexes
3. Optimize WHERE clauses
4. Consider caching

---

**Last Updated**: 2026-12-23
