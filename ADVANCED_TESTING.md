# Advanced Testing Guide

## Overview

Advanced testing scenarios and integration testing strategies.

## Integration Testing

### Database Integration Tests

```csharp
[Collection("Database Integration")]
public class UserRepositoryIntegrationTests : IDisposable
{
    private readonly IUserRepository repository;
    private readonly TestDatabaseFixture fixture;
    
    public UserRepositoryIntegrationTests()
    {
        fixture = new TestDatabaseFixture();
        repository = new UserRepository(fixture.DbContext);
    }
    
    [Fact]
    public void GetUser_ExistingUser_ReturnsCorrectData()
    {
        // Arrange
        var testUser = fixture.CreateTestUser("John Doe");
        
        // Act
        var result = repository.GetUser(testUser.Id);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal("John Doe", result.Name);
    }
    
    [Fact]
    public void SaveUser_NewUser_PersistsToDatabase()
    {
        // Arrange
        var user = new User { Name = "Jane Doe", Email = "jane@example.com" };
        
        // Act
        repository.Save(user);
        fixture.DbContext.SaveChanges();
        
        // Assert
        var saved = repository.GetUser(user.Id);
        Assert.NotNull(saved);
        Assert.Equal("jane@example.com", saved.Email);
    }
    
    public void Dispose()
    {
        fixture?.Dispose();
    }
}
```

### HTTP Integration Tests

```csharp
[Collection("HTTP Integration")]
public class UserApiIntegrationTests : IDisposable
{
    private readonly HttpClient client;
    private readonly TestServer server;
    
    public UserApiIntegrationTests()
    {
        var builder = new WebHostBuilder()
            .UseStartup<Startup>();
        
        server = new TestServer(builder);
        client = server.CreateClient();
    }
    
    [Fact]
    public async Task GetUser_ValidId_ReturnsOk()
    {
        // Act
        var response = await client.GetAsync("/api/users/1");
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsAsync<User>();
        Assert.NotNull(content);
    }
    
    [Fact]
    public async Task CreateUser_ValidData_ReturnsCreated()
    {
        // Arrange
        var user = new CreateUserRequest { Name = "Test", Email = "test@example.com" };
        var content = new StringContent(
            JsonConvert.SerializeObject(user),
            Encoding.UTF8,
            "application/json");
        
        // Act
        var response = await client.PostAsync("/api/users", content);
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    public void Dispose()
    {
        client?.Dispose();
        server?.Dispose();
    }
}
```

## End-to-End Testing

### Full Workflow Test

```csharp
[Collection("End-to-End")]
public class UserWorkflowTests
{
    [Fact]
    public void CompleteUserWorkflow_AllOperations_Succeed()
    {
        // 1. Create user
        var user = new User { Name = "John", Email = "john@example.com" };
        repository.Save(user);
        Assert.True(user.Id > 0);
        
        // 2. Retrieve user
        var retrieved = repository.GetUser(user.Id);
        Assert.Equal("John", retrieved.Name);
        
        // 3. Update user
        retrieved.Email = "newemail@example.com";
        repository.Update(retrieved);
        
        // 4. Verify update
        var updated = repository.GetUser(user.Id);
        Assert.Equal("newemail@example.com", updated.Email);
        
        // 5. Delete user
        repository.Delete(user.Id);
        
        // 6. Verify deletion
        var deleted = repository.GetUser(user.Id);
        Assert.Null(deleted);
    }
}
```

## Concurrency Testing

### Thread Safety Test

```csharp
[Fact]
public void ConcurrentAccess_MultipleThreads_AllSucceed()
{
    var cache = new ConcurrentCache<string, string>();
    var tasks = new Task[100];
    
    for (int i = 0; i < 100; i++)
    {
        int index = i;
        tasks[i] = Task.Run(() =>
        {
            cache.Set($"key_{index}", $"value_{index}");
            var value = cache.Get($"key_{index}");
            Assert.Equal($"value_{index}", value);
        });
    }
    
    Task.WaitAll(tasks);
    Assert.Equal(100, cache.Count);
}
```

### Race Condition Detection

```csharp
[Fact]
public void RaceCondition_DetectInconsistency()
{
    var account = new Account { Balance = 1000 };
    var tasks = new Task[10];
    
    for (int i = 0; i < 10; i++)
    {
        tasks[i] = Task.Run(() =>
        {
            // Simulate withdrawal
            account.Withdraw(100);
        });
    }
    
    Task.WaitAll(tasks);
    
    // Without locking, balance would be incorrect
    Assert.Equal(0, account.Balance); // Expected if no race condition
}
```

## Chaos Testing

### Fault Injection

```csharp
[Fact]
public void FaultInjection_DatabaseTimeout_HandledGracefully()
{
    var mockRepository = new Mock<IRepository>();
    mockRepository
        .Setup(r => r.GetUser(It.IsAny<int>()))
        .Throws<TimeoutException>();
    
    var service = new UserService(mockRepository.Object);
    
    var ex = Assert.Throws<TimeoutException>(() => service.GetUser(1));
    Assert.NotNull(ex);
}
```

### Resilience Testing

```csharp
[Fact]
public void Resilience_TransientError_Retries()
{
    var mockClient = new Mock<IHttpClient>();
    var callCount = 0;
    
    mockClient
        .Setup(c => c.GetAsync(It.IsAny<string>()))
        .Returns(() =>
        {
            callCount++;
            if (callCount < 3)
                throw new HttpRequestException();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        });
    
    var service = new ResilientService(mockClient.Object);
    var response = service.GetWithRetry("/api/users/1");
    
    Assert.Equal(3, callCount); // Retried twice
    Assert.NotNull(response);
}
```

## Mutation Testing

### Code Coverage Gaps

```csharp
[Fact]
public void Mutation_GreaterThan_CatchesError()
{
    // This would catch if implementation was >= instead of >
    var result = IsGreater(5, 10);
    Assert.False(result);
    
    var result2 = IsGreater(10, 10);
    Assert.False(result2); // Catches >= mutation
}
```

## Snapshot Testing

### Object Comparison

```csharp
[Fact]
public void Snapshot_UserObject_MatchesExpected()
{
    var user = new User 
    { 
        Id = 1, 
        Name = "John", 
        Email = "john@example.com",
        CreatedDate = new DateTime(2026, 12, 23)
    };
    
    // First run: creates snapshot
    // Subsequent runs: compares against snapshot
    this.MatchSnapshot(user);
}
```

## Property-Based Testing

### Random Input Generation

```csharp
[Property]
public void Property_StringOperation_AlwaysReturnsNonNull(string input)
{
    var result = SomeOperation(input);
    Assert.NotNull(result);
}

[Property]
public void Property_SortAlgorithm_OutputIsOrdered(List<int> numbers)
{
    var sorted = numbers.OrderBy(n => n).ToList();
    
    for (int i = 1; i < sorted.Count; i++)
    {
        Assert.True(sorted[i] >= sorted[i - 1]);
    }
}
```

## Contract Testing

### API Contract Validation

```csharp
[Fact]
public void Contract_ApiResponse_FollowsSchema()
{
    var response = client.Get("/api/users/1");
    var content = JObject.Parse(response.Content);
    
    Assert.True(content["id"].Type == JTokenType.Integer);
    Assert.True(content["name"].Type == JTokenType.String);
    Assert.True(content["email"].Type == JTokenType.String);
}
```

## Performance Testing During Execution

### Timing Assertions

```csharp
[Fact]
public void Performance_Operation_CompletesWithinTimeframe()
{
    var sw = Stopwatch.StartNew();
    
    DoExpensiveOperation();
    
    sw.Stop();
    Assert.True(sw.ElapsedMilliseconds < 100, 
        $"Operation took {sw.ElapsedMilliseconds}ms, expected < 100ms");
}
```

---

**Last Updated**: 2026-12-23
