# Code Quality Standards

## Overview

This document defines code quality standards for skky-libs.NET projects.

## Naming Conventions

### Classes and Types
```csharp
public class ApplicationHelper { }
public interface IValidator { }
public enum StatusType { }
```

### Methods and Properties
```csharp
public string GetApplicationName() { }
public bool IsValid { get; set; }
public const int MaxRetries = 3;
```

### Private Members
```csharp
private string _applicationName;
private int applicationId;
```

## Code Style

### Formatting
- 4-space indentation
- UTF-8 encoding
- CRLF line endings
- Trailing whitespace removal

### Braces
```csharp
// GOOD - Allman style
if (condition)
{
    DoSomething();
}

// BAD
if (condition) { DoSomething(); }
```

### Spacing
```csharp
// GOOD
var result = CalculateValue(param1, param2);
var items = new List<Item>();

// BAD
var result=CalculateValue(param1,param2);
var items=new List<Item>();
```

## Best Practices

### Method Organization
1. Fields (private static, then private instance)
2. Properties (public, protected, private)
3. Constructors
4. Public methods
5. Protected methods
6. Private methods

### Comments
```csharp
// GOOD - Explains WHY
// Allow null during validation for compatibility
if (value == null) { }

// BAD - Explains WHAT (code already does this)
// Check if value is null
if (value == null) { }
```

### Exception Handling
```csharp
// GOOD - Specific exception
try
{
    DoSomething();
}
catch (ArgumentNullException ex)
{
    logger.Error("Invalid argument", ex);
    throw;
}

// BAD - Too broad
catch (Exception ex)
{
    logger.Error("Error", ex);
}
```

## Code Review Checklist

Before submitting a pull request:

- [ ] Code builds without warnings
- [ ] All tests pass
- [ ] No hardcoded values (use constants)
- [ ] Proper exception handling
- [ ] Clear naming conventions followed
- [ ] No code duplication
- [ ] Comments explain WHY not WHAT
- [ ] XML documentation on public APIs
- [ ] Security considerations addressed

## Metrics

| Metric | Threshold |
|--------|-----------|
| Cyclomatic Complexity | < 10 |
| Lines per Method | < 50 |
| Lines per Class | < 300 |
| Nesting Level | < 4 |

---

**Last Updated**: 2026-12-23
