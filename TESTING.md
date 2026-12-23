# Testing Guide

## Overview

Skky-libs.NET uses xUnit for comprehensive unit testing.

## Test Structure

### Project Organization
```
skky-libs.Tests/
├── skky4Tests/
├── skkyMVCTests/
├── skkyMVC3Tests/
└── skkyWebTests/
```

### Test File Naming
```
ClassNameTests.cs           // Tests for ClassName
FeatureNameTests.cs         // Tests for feature
```

## Writing Tests

### AAA Pattern (Arrange-Act-Assert)
```csharp
[Fact]
public void GetName_ValidInput_ReturnsExpected()
{
    // Arrange
    var helper = new ApplicationHelper();
    
    // Act
    var result = helper.GetName("test");
    
    // Assert
    Assert.Equal("TEST", result);
}
```

### Theory Tests (Parameterized)
```csharp
[Theory]
[InlineData("", false)]
[InlineData(null, false)]
[InlineData("valid", true)]
public void IsValid_VariousInputs_ReturnsExpected(string input, bool expected)
{
    var result = Validator.IsValid(input);
    Assert.Equal(expected, result);
}
```

## Test Coverage

### Target Coverage
- **Core (skky4)**: 80%+
- **MVC/Web**: 70%+
- **Legacy (MVC3)**: 60%+

### Critical Paths
- Always test: null inputs, edge cases, error conditions
- Document: assumptions, preconditions, expected behavior

## Running Tests

### Visual Studio
```
Test → Windows → Test Explorer → Run All Tests
```

### Command Line
```bash
.\scripts\test.bat
```

## Test Categories

### Unit Tests
- Single method/function
- No external dependencies
- Fast execution

### Integration Tests
- Multiple classes
- May use real objects
- Slower than unit tests

### Edge Cases
- Null/empty inputs
- Boundary conditions
- Error scenarios

## Mocking

For external dependencies, use mocking:
```csharp
[Fact]
public void ProcessData_ValidInput_CallsLogger()
{
    // Arrange
    var mockLogger = new Mock<ILogger>();
    var processor = new DataProcessor(mockLogger.Object);
    
    // Act
    processor.Process("data");
    
    // Assert
    mockLogger.Verify(x => x.Info(It.IsAny<string>()), Times.Once);
}
```

## Test Organization

Group related tests:
```csharp
public class HelperTests
{
    public class ValidInputTests
    {
        [Fact]
        public void Method_Input1_Expected() { }
        
        [Fact]
        public void Method_Input2_Expected() { }
    }
    
    public class InvalidInputTests
    {
        [Fact]
        public void Method_NullInput_ThrowsException() { }
    }
}
```

---

**Last Updated**: 2026-12-23
