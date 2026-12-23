# API Versioning Strategy

## Overview

Best practices for managing API versions without breaking clients.

## Versioning Strategies

### URL Path Versioning

**Approach**: Include version in URL path
```csharp
[ApiVersion("1.0")]
[Route("api/v1/users")]
public class UsersV1Controller : ApiController
{
    [HttpGet("{id}")]
    public IHttpActionResult GetUser(int id)
    {
        return Ok(userService.GetUser(id));
    }
}

[ApiVersion("2.0")]
[Route("api/v2/users")]
public class UsersV2Controller : ApiController
{
    [HttpGet("{id}")]
    public IHttpActionResult GetUser(int id)
    {
        // Returns different data structure
        return Ok(userService.GetUserWithMetadata(id));
    }
}
```

**Pros**: Clear, easy to understand
**Cons**: Code duplication, URL pollution

### Header Versioning

**Approach**: Include version in Accept header
```csharp
[ApiVersion("1.0")]
[Route("api/users")]
public class UsersController : ApiController
{
    [HttpGet("{id}"), MapToApiVersion("1.0")]
    public IHttpActionResult GetUserV1(int id)
    {
        return Ok(userService.GetUser(id));
    }
    
    [HttpGet("{id}"), MapToApiVersion("2.0")]
    public IHttpActionResult GetUserV2(int id)
    {
        return Ok(userService.GetUserWithMetadata(id));
    }
}

// Client usage
GET /api/users/1
Accept: application/vnd.example.v2+json
```

**Pros**: Clean URLs, single endpoint
**Cons**: Less obvious, header-based

### Query String Versioning

**Approach**: Include version as query parameter
```csharp
[Route("api/users")]
public class UsersController : ApiController
{
    [HttpGet("{id}")]
    public IHttpActionResult GetUser(int id, [FromUri] string version = "1.0")
    {
        if (version == "2.0")
            return Ok(userService.GetUserWithMetadata(id));
        
        return Ok(userService.GetUser(id));
    }
}

// Client usage
GET /api/users/1?version=2.0
```

**Pros**: Easy to test, backward compatible
**Cons**: Can be overlooked, pollutes query string

## Version Management

### Deprecation Timeline
```
v1.0: Active (until Dec 31, 2025)
v2.0: Active (until Dec 31, 2026)
v3.0: Current

Timeline:
- v1.0 → Warning in responses (6 months before sunset)
- v2.0 → Warning in responses (6 months before sunset)
- v3.0 → Active, fully supported
```

### Deprecation Headers
```csharp
public IHttpActionResult GetUser(int id, string version = "1.0")
{
    var response = Ok(userService.GetUser(id));
    
    if (version == "1.0")
    {
        Response.Headers.Add("Deprecation", "true");
        Response.Headers.Add("Sunset", "Wed, 31 Dec 2025 23:59:59 GMT");
        Response.Headers.Add("Link", 
            "</api/v2/users/1>; rel=\"successor-version\"");
    }
    
    return response;
}
```

## Backward Compatibility

### Minimal Breaking Changes
```csharp
// GOOD - Add new optional field
{
    "id": 1,
    "name": "John",
    "email": "john@example.com",
    "phone": "555-1234"  // New optional field
}

// BAD - Remove field
{
    "id": 1,
    "name": "John"
    // "email" removed - breaks clients
}

// BAD - Change field type
{
    "id": 1,
    "name": "John",
    "created_date": 1234567890  // Was string, now int - breaks parsing
}
```

### Versioned Contracts
```csharp
public class UserV1
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class UserV2 : UserV1
{
    public string PhoneNumber { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class UserV3 : UserV2
{
    public string[] Tags { get; set; }
    public Dictionary<string, string> Metadata { get; set; }
}
```

## API Evolution Pattern

### Non-Breaking Evolution
```csharp
// v1: Original endpoint
GET /api/users/1
Response: { "id": 1, "name": "John", "email": "john@example.com" }

// v1.1: Add optional fields (backward compatible)
GET /api/users/1?include=metadata
Response: { 
    "id": 1, 
    "name": "John", 
    "email": "john@example.com",
    "metadata": { "created": "2026-01-01" }
}

// v2: Different response structure
GET /api/v2/users/1
Response: {
    "data": {
        "id": 1,
        "attributes": { "name": "John", "email": "john@example.com" }
    }
}
```

## Migration Strategy

### Communicating Changes
```
Announcement (6 months before):
- Blog post
- Email to developers
- Dashboard notification
- API documentation update

Warnings (3 months before):
- Deprecation headers
- Error messages
- Support communications

Enforcement (at sunset):
- Remove deprecated version
- Redirect to new version
- Monitor for failures
```

### Client Migration Path
```
// Step 1: Accept new version (optional)
GET /api/v2/users/1

// Step 2: Optional migration period
GET /api/v1/users/1 → Deprecation warning

// Step 3: Mandatory migration
GET /api/v1/users/1 → 301 Redirect to v2

// Step 4: Version retired
GET /api/v1/users/1 → 410 Gone
```

## Best Practices

### DO
✅ Plan for versioning from the start
✅ Document all versions
✅ Provide deprecation timeline
✅ Support multiple versions during transition
✅ Use semantic versioning (MAJOR.MINOR.PATCH)
✅ Test version compatibility
✅ Communicate changes clearly

### DON'T
❌ Remove versions without warning
❌ Break backward compatibility without versioning
❌ Change URL structure frequently
❌ Mix multiple versioning strategies
❌ Support unlimited versions
❌ Deprecate without migration period
❌ Make breaking changes in minor versions

## Version Lifecycle Example

```
Version Release Timeline:

v1.0 (Jan 2024)
├─ Supported: Jan 2024 - Dec 2024
├─ Deprecated: Jan 2025 - Jun 2025
└─ Retired: Jul 2025

v2.0 (Jul 2024)
├─ Supported: Jul 2024 - Dec 2025
├─ Deprecated: Jan 2026 - Jun 2026
└─ Retired: Jul 2026

v3.0 (Jan 2026)
├─ Current: Jan 2026 - present
├─ Supported: Jan 2026 - Dec 2026
├─ Deprecated: Jan 2027 onwards
└─ Retired: TBD

v4.0 (Jan 2027) - Future
```

---

**Last Updated**: 2026-12-23
