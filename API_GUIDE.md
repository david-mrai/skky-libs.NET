# API Guide - Skky-libs.NET

## Overview

Complete API reference for skky-libs.NET utility libraries.

## skky4 - Core Utilities

### Class: ApplicationHelper
Base class for application-level utilities.

```csharp
public class ApplicationHelper
{
    /// Get application name
    public static string GetApplicationName();
    
    /// Get application version
    public static Version GetApplicationVersion();
    
    /// Get application directory
    public static string GetApplicationDirectory();
    
    /// Check if application is running in production
    public static bool IsProduction();
}
```

### Extension Methods: StringExtensions
Extensions for string manipulation.

```csharp
public static class StringExtensions
{
    /// Check if string is null, empty, or whitespace
    public static bool IsEmpty(this string value);
    
    /// Remove all whitespace
    public static string RemoveWhitespace(this string value);
    
    /// Truncate string to max length
    public static string Truncate(this string value, int maxLength);
    
    /// Convert to safe SQL string
    public static string ToSql(this string value);
}
```

### Extension Methods: CollectionExtensions
Extensions for collection operations.

```csharp
public static class CollectionExtensions
{
    /// Check if collection is empty
    public static bool IsEmpty<T>(this IEnumerable<T> collection);
    
    /// Get page of items
    public static IEnumerable<T> GetPage<T>(
        this IEnumerable<T> collection, 
        int pageNumber, 
        int pageSize);
    
    /// Convert to dictionary with duplicate key handling
    public static Dictionary<K, V> SafeToDictionary<T, K, V>(
        this IEnumerable<T> collection, 
        Func<T, K> keySelector, 
        Func<T, V> valueSelector);
}
```

## Usage Examples

### String Validation
```csharp
string input = "  test  ";
if (input.IsEmpty())
{
    // Handle empty string
}
```

### Collection Pagination
```csharp
var items = GetAllItems();
var page2 = items.GetPage(2, 10); // Page 2, 10 items per page
```

### MVC Authorization
```csharp
[HttpPost]
public ActionResult Update(Item model)
{
    var userId = ControllerHelper.GetUserId(User);
    
    if (ModelState.IsValid)
    {
        // Process update
    }
    else
    {
        var errors = ModelHelper.GetErrors(ModelState);
        // Handle errors
    }
}
```

### Web Security
```csharp
if (!SecurityHelper.IsValidEmail(email))
{
    ModelState.AddModelError("Email", "Invalid email format");
}

var hashed = SecurityHelper.HashPassword(password);
```

### HTTP Encoding
```csharp
string url = "https://example.com/search?q=hello world";
string encoded = HttpHelper.EncodeUrl(url);
string decoded = HttpHelper.DecodeUrl(encoded);
```

## Error Handling

All utilities return values or throw specific exceptions:

```csharp
try
{
    var result = SomeUtility.DoSomething(param);
}
catch (ArgumentNullException ex)
{
    // Handle null argument
}
catch (InvalidOperationException ex)
{
    // Handle invalid state
}
```

## Performance Considerations

- **Extension Methods**: Zero allocation overhead
- **Static Methods**: No instance creation
- **Caching**: Consider caching repeated calls
- **String Operations**: Avoid in loops; use StringBuilder

## Thread Safety

All utilities are thread-safe and can be called from multiple threads simultaneously.

---

**Last Updated**: 2026-12-23
