# API Testing Guide

## Testing Utilities

Comprehensive guide for testing skky-libs.NET APIs.

## Test Categories

### Unit Tests - API Methods

**Example: String Extensions**
```csharp
[Fact]
public void IsEmpty_NullValue_ReturnsTrue()
{
    string value = null;
    Assert.True(value.IsEmpty());
}

[Theory]
[InlineData("", true)]
[InlineData("  ", true)]
[InlineData("text", false)]
public void IsEmpty_VariousInputs_ReturnsExpected(string input, bool expected)
{
    Assert.Equal(expected, input.IsEmpty());
}
```

### Integration Tests - API Usage

**Example: Controller Usage**
```csharp
[Fact]
public void ControllerHelper_GetUserId_ReturnsCorrectId()
{
    var principal = new ClaimsPrincipal(new ClaimsIdentity(new[] {
        new Claim(ClaimTypes.NameIdentifier, "user123")
    }));
    
    var userId = ControllerHelper.GetUserId(principal);
    
    Assert.Equal("user123", userId);
}
```

## HTTP Status Codes Reference

| Code | Usage | Example |
|------|-------|---------|
| 200 | Success | `Assert.Equal(HttpStatusCode.OK, response.StatusCode);` |
| 201 | Created | Resource created successfully |
| 204 | No Content | Delete successful |
| 400 | Bad Request | Invalid input validation |
| 401 | Unauthorized | Authentication failed |
| 403 | Forbidden | Authorization failed |
| 404 | Not Found | Resource doesn't exist |
| 409 | Conflict | Duplicate/state conflict |
| 500 | Server Error | Unhandled exception |

## Request/Response Testing

### Request Validation
```csharp
[Fact]
public void Request_NullEmail_ReturnsBadRequest()
{
    var request = new UpdateRequest { Email = null };
    
    Assert.False(SecurityHelper.IsValidEmail(request.Email));
}
```

### Response Format
```csharp
[Fact]
public void Response_ValidRequest_ReturnsCorrectStructure()
{
    var response = new ApiResponse<Item>
    {
        Success = true,
        Data = new Item { Id = 1, Name = "Test" },
        Message = "Success"
    };
    
    Assert.NotNull(response.Data);
    Assert.True(response.Success);
}
```

## Edge Case Testing

### Null/Empty Inputs
```csharp
[Theory]
[InlineData(null)]
[InlineData("")]
[InlineData("   ")]
public void Helper_NullOrEmptyInput_HandlesGracefully(string input)
{
    Assert.True(input.IsEmpty());
}
```

### Boundary Conditions
```csharp
[Theory]
[InlineData(0)]
[InlineData(1)]
[InlineData(int.MaxValue)]
public void Pagination_VariousPageNumbers_ReturnsCorrectResults(int pageNumber)
{
    var items = GetTestData(100);
    var page = items.GetPage(pageNumber, 10);
    
    Assert.NotNull(page);
}
```

## Security Testing

### Input Validation
```csharp
[Theory]
[InlineData("<script>alert('xss')</script>")]
[InlineData("'; DROP TABLE users; --")]
[InlineData("../../etc/passwd")]
public void Helper_MaliciousInput_SanitizedCorrectly(string input)
{
    var result = HttpHelper.EncodeHtml(input);
    
    Assert.DoesNotContain("<script>", result);
}
```

### Authentication/Authorization
```csharp
[Fact]
public void ControllerHelper_UnauthorizedUser_ReturnsNull()
{
    var principal = new ClaimsPrincipal();
    
    var userId = ControllerHelper.GetUserId(principal);
    
    Assert.Null(userId);
}
```

## Performance Testing

### Throughput
```csharp
[Fact]
public void Performance_StringOperation_CompletesInTimeframe()
{
    var sw = Stopwatch.StartNew();
    
    for (int i = 0; i < 100000; i++)
    {
        var result = $"test{i}".IsEmpty();
    }
    
    sw.Stop();
    Assert.True(sw.ElapsedMilliseconds < 100);
}
```

### Memory Usage
```csharp
[Fact]
public void Performance_CollectionOperation_AllocatesReasonably()
{
    var items = Enumerable.Range(0, 10000).ToList();
    var memBefore = GC.GetTotalMemory(true);
    
    var page = items.GetPage(1, 100).ToList();
    
    var memAfter = GC.GetTotalMemory(false);
    var memUsed = memAfter - memBefore;
    
    Assert.True(memUsed < 1 * 1024 * 1024); // 1 MB
}
```

## Mocking Utilities

### Mocking HttpRequest
```csharp
[Fact]
public void CookieHelper_GetCookie_ReturnsValue()
{
    var mockRequest = new Mock<HttpRequest>();
    mockRequest.Setup(r => r.Cookies["test"])
        .Returns(new HttpCookie("test", "value"));
    
    var value = CookieHelper.GetCookie(mockRequest.Object, "test");
    
    Assert.Equal("value", value);
}
```

### Mocking Principal
```csharp
[Fact]
public void ControllerHelper_GetUserId_WithMockedPrincipal()
{
    var mockPrincipal = new Mock<IPrincipal>();
    mockPrincipal.Setup(p => p.Identity.Name)
        .Returns("user123");
    
    var userId = ControllerHelper.GetUserId(mockPrincipal.Object);
    
    Assert.NotNull(userId);
}
```

## Test Organization

Group related tests:
```csharp
public class StringExtensionTests
{
    public class IsEmptyTests
    {
        [Fact]
        public void NullValue_ReturnsTrue() { }
        
        [Fact]
        public void EmptyString_ReturnsTrue() { }
    }
    
    public class TruncateTests
    {
        [Fact]
        public void LongString_TruncatesCorrectly() { }
    }
}
```

## Continuous Testing

Run tests after each change:
```bash
.\scripts\test.bat
```

## Troubleshooting Tests

### Test Fails Locally but Passes CI
- Check environment variables
- Verify test data setup
- Check thread-safety issues
- Review timing-dependent code

### Mock Setup Issues
- Verify mock configuration
- Check method signatures
- Review parameter values
- Enable verbose output

---

**Last Updated**: 2026-12-23
