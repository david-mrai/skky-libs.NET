# Skky-libs.NET Development Setup

## Prerequisites

- Visual Studio 2026 or later (Visual Studio 2022 cannot build .NET 11 projects)
- .NET Framework 4.8
- .NET SDK 11 or later, and the .NET 11 runtime to run the tests
- Git

## Quick Start

### 1. Clone Repository
```bash
git clone https://github.com/[your-org]/skky-libs.NET.git
cd skky-libs.NET
```

### 2. Open Solution
```bash
# Option 1: Visual Studio
start skky.sln

# Option 2: Command line build
.\scripts\build.bat Debug
```

### 3. Run Tests
```bash
.\scripts\test.bat
```

### 4. Format Code
```bash
.\scripts\format.bat
```

## Project Organization

### skky4 (Core Library)
- Base classes and interfaces
- Build first - other projects depend on it

### skkyMVC / skkyWeb
- MVC and web utilities
- Depend on skky4

### skkyMVC3
- Legacy MVC 3 support
- Independent project for compatibility

### skky-libs.Tests
- Unit tests for all projects
- xUnit framework
- 50+ test cases per project

## Build Configuration

### Debug Build
```bash
msbuild skky.sln /p:Configuration=Debug /p:Platform="Any CPU"
```

### Release Build
```bash
msbuild skky.sln /p:Configuration=Release /p:Platform="Any CPU"
```

## NuGet Packages

Current dependencies (all up-to-date):
- log4net 3.6.0
- Newtonsoft.Json 13.0.1
- System packages (4.3+)

Restore packages:
```bash
nuget restore skky.sln
```

## Development Workflow

### 1. Create Feature Branch
```bash
git checkout -b feature/your-feature
```

### 2. Make Changes
- Edit code
- Add/update tests
- Update documentation

### 3. Run Tests
```bash
.\scripts\test.bat
```

### 4. Format Code
```bash
.\scripts\format.bat
```

### 5. Commit Changes
```bash
git commit -m "feat: Add your feature description"
```

### 6. Push to Remote
```bash
git push origin feature/your-feature
```

## Troubleshooting

### "Build failed: Project not found"
- Verify .csproj files exist
- Check solution file paths
- Run `nuget restore skky.sln`

### "Tests not running"
- Build test project: `msbuild skky-libs.Tests\skky-libs.Tests.csproj`
- Verify xUnit packages installed
- Run tests: `.\scripts\test.bat`

### "Package restore failed"
- Clear NuGet cache: `nuget locals all -clear`
- Restore: `nuget restore skky.sln`
- Rebuild: `.\scripts\build.bat`

## Documentation

- [Architecture](ARCHITECTURE.md) - System design
- [Code Quality](CODE_QUALITY.md) - Standards
- [Testing](TESTING.md) - Test framework
- [Contributing](CONTRIBUTING.md) - Contribution guidelines

## Resources

- NuGet: https://www.nuget.org/
- log4net: https://logging.apache.org/log4net/
- Newtonsoft.Json: https://www.newtonsoft.com/json
- xUnit: https://xunit.net/

---

**Last Updated**: 2026-12-23
