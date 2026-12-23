# Skky-libs.NET Architecture

## Overview

Skky-libs.NET is a suite of professional utility libraries providing common functionality for enterprise .NET applications.

## Project Structure

```
skky-libs.NET/
├── skky4/              Core utilities (.NET Framework 4.8 and .NET 10)
├── skkyMVC/            ASP.NET MVC utilities
├── skkyMVC3/           Legacy MVC 3 compatibility
├── skkyWeb/            Web utilities
├── skky-libs.Tests/    Test suite
└── scripts/            Build & automation scripts
```

## Core Projects

### skky4
Base utility library providing:
- Common interfaces and base classes
- Type utilities and helpers
- Extension methods
- Instrumentation base classes

### skkyMVC
ASP.NET MVC specific utilities:
- Controller helpers
- Model binding utilities
- View utilities
- Attribute helpers

### skkyMVC3
Legacy support for MVC 3:
- Backward compatibility layer
- Migration utilities
- Legacy patterns

### skkyWeb
Web-specific functionality:
- HTTP utilities
- Request/response helpers
- Security utilities
- Cookie management

## Design Patterns

### Layered Architecture
```
Presentation Layer (MVC)
        ↓
Business Logic Layer (skkyMVC/skkyWeb)
        ↓
Data Access Layer (Repositories)
        ↓
Core Utilities (skky4)
```

### Key Patterns Used
- **Extension Methods** - Add functionality without inheritance
- **Static Helpers** - Utility functions for common operations
- **Base Classes** - Shared functionality for controllers, models
- **Interfaces** - Define contracts for implementations

## Dependencies

**Current**:
- log4net 3.6.0 - Logging
- Newtonsoft.Json 13.0.1 - JSON serialization
- System packages (current versions)

**Target frameworks**:
- skky4 and the tests target .NET Framework 4.8 and .NET 10 (`net48;net10.0`)
- skkyWeb and skkyMVC target .NET Framework 4.8 only. They are built on System.Web (Web Forms, charting, MVC 5), which does not exist on .NET 10

### Using skky4 on .NET 10

- .NET 10 refuses to load a config file with an undeclared `system.net` section. Declare it in the .NET 10 copy of the file, which `Mail` still reads its SMTP settings from. .NET Framework rejects this declaration, so the two need separate files:
  ```xml
  <configSections>
    <section name="system.net" type="System.Configuration.IgnoreSection, System.Configuration.ConfigurationManager" />
  </configSections>
  ```
- Binary serialization in `wwUtils` does not work: .NET 10 no longer includes `BinaryFormatter`. `SerializeObject` returns false and `DeSerializeObject` throws. Use XML serialization
- Excel (OLE DB), image and registry helpers only work on Windows

## Best Practices

1. **Minimal Dependencies** - Keep external dependencies minimal
2. **Backward Compatibility** - Maintain compatibility with legacy projects
3. **Extension Methods** - Prefer extensions over utility classes
4. **Interfaces** - Define clear contracts
5. **Documentation** - XML docs on public APIs

## Extension Points

### Adding New Utilities
1. Add to appropriate project (skky4, skkyMVC, skkyWeb)
2. Use extension methods where possible
3. Add unit tests
4. Document with XML comments
5. Add integration tests

## Version Strategy

- **Major**: Breaking changes
- **Minor**: New features (backward compatible)
- **Patch**: Bug fixes

Current: 1.0.0

---

**Last Updated**: 2026-12-23
