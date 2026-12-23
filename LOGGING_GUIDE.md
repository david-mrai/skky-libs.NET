# Logging Guide

## Overview

Skky-libs.NET uses log4net for comprehensive logging and diagnostics.

## Configuration

```xml
<log4net>
  <appender name="FileAppender" type="log4net.Appenders.FileAppender">
    <file value="logs/app.log" />
    <layout type="log4net.Layout.PatternLayout">
      <conversionPattern value="%date [%thread] %-5level %logger - %message%newline" />
    </layout>
  </appender>
  <root>
    <level value="INFO" />
    <appender-ref ref="FileAppender" />
  </root>
</log4net>
```

## Usage

```csharp
private static readonly ILog log = LogManager.GetLogger(typeof(MyClass));

// Log at different levels
log.Debug("Debug information");
log.Info("Informational message");
log.Warn("Warning message");
log.Error("Error message", exception);
log.Fatal("Fatal error", exception);
```

---

**Last Updated**: 2026-12-23
