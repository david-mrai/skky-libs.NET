# Load Testing Guide

## Overview

Load testing framework and procedures for performance validation.

## Load Testing Tools

### Apache JMeter
```bash
# Run test plan
jmeter -n -t testplan.jmx -l results.jtl -j jmeter.log

# Generate HTML report
jmeter -g results.jtl -o report
```

### Visual Studio Load Testing
```
Test → Load Test → New Load Test
- Configure step load
- Set virtual users
- Run from multiple machines
```

### Custom Load Testing
```csharp
// Simple load test
public class LoadTest
{
    private static readonly HttpClient client = new HttpClient();
    
    [Test]
    public void LoadTest_1000Requests()
    {
        var tasks = new List<Task>();
        
        for (int i = 0; i < 1000; i++)
        {
            tasks.Add(client.GetAsync("https://api.example.com/users/1"));
        }
        
        Task.WaitAll(tasks.ToArray());
        
        Assert.That(tasks.All(t => t.IsCompletedSuccessfully));
    }
}
```

## Load Testing Scenarios

### Spike Test
Sudden increase in load:
```
100 users → 1000 users (instantly) → 100 users
```

### Ramp-Up Test
Gradual increase in load:
```
100 users → 500 users → 1000 users (over 30 minutes)
```

### Endurance Test
Sustained load over time:
```
500 concurrent users for 8 hours
```

### Stress Test
Increase load until failure:
```
100 → 200 → 500 → 1000 → 2000 users
(until system breaks)
```

## Metrics to Measure

### Response Time
```csharp
var sw = Stopwatch.StartNew();
var response = await client.GetAsync(url);
sw.Stop();

Console.WriteLine($"Response time: {sw.ElapsedMilliseconds}ms");
```

**Targets**:
- Average: < 200ms
- p95: < 500ms
- p99: < 1000ms

### Throughput
```csharp
var stopwatch = Stopwatch.StartNew();
var completedRequests = 0;

for (int i = 0; i < 1000; i++)
{
    var response = await client.GetAsync(url);
    if (response.IsSuccessStatusCode)
        completedRequests++;
}

stopwatch.Stop();
var requestsPerSecond = completedRequests / stopwatch.Elapsed.TotalSeconds;
Console.WriteLine($"Throughput: {requestsPerSecond:F2} req/s");
```

### Error Rate
```csharp
var totalRequests = 0;
var failedRequests = 0;

for (int i = 0; i < 1000; i++)
{
    totalRequests++;
    var response = await client.GetAsync(url);
    if (!response.IsSuccessStatusCode)
        failedRequests++;
}

var errorRate = (failedRequests / (double)totalRequests) * 100;
Assert.That(errorRate, Is.LessThan(0.1), "Error rate > 0.1%");
```

### Resource Usage
```csharp
// CPU usage
var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
var cpuUsage = cpuCounter.NextValue();

// Memory usage
var memoryCounter = new PerformanceCounter("Memory", "Available MBytes");
var availableMemory = memoryCounter.NextValue();

// Disk usage
var diskCounter = new PerformanceCounter("PhysicalDisk", "% Disk Time", "_Total");
var diskUsage = diskCounter.NextValue();
```

## Load Test Implementation

### Sequential Load Test
```csharp
[Test]
public void LoadTest_SequentialRequests()
{
    var stopwatch = Stopwatch.StartNew();
    var successCount = 0;
    var errorCount = 0;
    
    for (int i = 0; i < 100; i++)
    {
        try
        {
            var response = client.GetAsync(
                "https://api.example.com/users/1").Result;
            
            if (response.IsSuccessStatusCode)
                successCount++;
            else
                errorCount++;
        }
        catch
        {
            errorCount++;
        }
    }
    
    stopwatch.Stop();
    
    Console.WriteLine($"Duration: {stopwatch.ElapsedMilliseconds}ms");
    Console.WriteLine($"Success: {successCount}, Errors: {errorCount}");
    Console.WriteLine($"Throughput: {100 / stopwatch.Elapsed.TotalSeconds:F2} req/s");
    
    Assert.That(successCount, Is.GreaterThan(95));
}
```

### Parallel Load Test
```csharp
[Test]
public void LoadTest_ParallelRequests()
{
    var stopwatch = Stopwatch.StartNew();
    var tasks = new Task[1000];
    
    for (int i = 0; i < 1000; i++)
    {
        tasks[i] = client.GetAsync("https://api.example.com/users/1");
    }
    
    Task.WaitAll(tasks);
    stopwatch.Stop();
    
    var successCount = tasks.Count(t => 
        t.IsCompletedSuccessfully && 
        ((HttpResponseMessage)t.Result).IsSuccessStatusCode);
    
    Console.WriteLine($"Completed: {stopwatch.ElapsedMilliseconds}ms");
    Console.WriteLine($"Success rate: {(successCount / 1000.0) * 100:F2}%");
}
```

## Analyzing Results

### Response Time Distribution
```
Average:  150ms ✓
p50:      120ms ✓
p95:      450ms ✓
p99:      950ms ⚠️ (target: 1000ms)
Max:      2500ms ⚠️ (investigate outliers)
```

### Success Rate
```
Total Requests:   10,000
Successful:       9,990
Failed:           10
Success Rate:     99.9% ✓
```

### Throughput
```
Duration:         60 seconds
Requests:         10,000
Throughput:       166.67 req/s
```

## Common Bottlenecks

### Database Bottleneck
- Slow queries
- Missing indexes
- Connection pool exhaustion
- Lock contention

### Application Bottleneck
- Algorithm complexity
- Memory allocation
- String concatenation
- Thread pool starvation

### Infrastructure Bottleneck
- Network saturation
- CPU exhaustion
- Memory exhaustion
- Disk I/O bottleneck

## Improvement Strategies

### For Response Times
1. Add caching layer
2. Optimize queries
3. Increase database connection pool
4. Upgrade infrastructure

### For Throughput
1. Increase thread pool size
2. Optimize GC settings
3. Add load balancing
4. Scale horizontally

### For Error Rate
1. Add error handling
2. Increase timeouts
3. Add circuit breakers
4. Implement retry logic

---

**Last Updated**: 2026-12-23
