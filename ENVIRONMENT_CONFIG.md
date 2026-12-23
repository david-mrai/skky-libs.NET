# Environment Configuration Guide

## Overview

Managing configuration across development, staging, and production environments.

## Configuration Strategy

### Hierarchy (highest priority first)
1. Environment variables
2. Environment-specific config file
3. User secrets (development only)
4. Base config file

## Development Environment

### Setup
```bash
# Local web.config
<configuration>
  <appSettings>
    <add key="Environment" value="Development" />
    <add key="LogLevel" value="DEBUG" />
    <add key="EnableDetailedErrors" value="true" />
  </appSettings>
  
  <connectionStrings>
    <add name="DefaultConnection" 
         connectionString="Server=.;Database=SkkyDB_Dev;Integrated Security=true;" />
  </connectionStrings>
</configuration>
```

### Local Secrets (secrets.json)
```json
{
  "Database:Password": "dev-password",
  "Api:Key": "dev-api-key"
}
```

## Staging Environment

### Configuration
```xml
<configuration>
  <appSettings>
    <add key="Environment" value="Staging" />
    <add key="LogLevel" value="INFO" />
    <add key="EnableDetailedErrors" value="false" />
  </appSettings>
</configuration>
```

## Production Environment

### Configuration
```xml
<configuration>
  <appSettings>
    <add key="Environment" value="Production" />
    <add key="LogLevel" value="WARN" />
    <add key="EnableDetailedErrors" value="false" />
    <add key="RequireHttps" value="true" />
  </appSettings>
</configuration>
```

### Connection String
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=PROD_SERVER;Database=SkkyDB;uid=appuser;pwd=SECURE_PASSWORD;" />
</connectionStrings>
```

## Environment Variables

### Set Variables
```bash
# Windows Command Prompt
setx SKKY_ENVIRONMENT "Production"
setx SKKY_DATABASE_PASSWORD "password"

# PowerShell
[Environment]::SetEnvironmentVariable("SKKY_ENVIRONMENT", "Production", "Machine")
```

### Read in Application
```csharp
string environment = Environment.GetEnvironmentVariable("SKKY_ENVIRONMENT");
string dbPassword = Environment.GetEnvironmentVariable("SKKY_DATABASE_PASSWORD");
```

## Configuration by Component

### Database
| Component | Dev | Staging | Prod |
|-----------|-----|---------|------|
| Server | localhost | staging-sql | prod-sql |
| Connection Pooling | 10 | 50 | 100 |
| Command Timeout | 30s | 30s | 60s |
| Connection Retry | 3 | 3 | 5 |

### Logging
| Component | Dev | Staging | Prod |
|-----------|-----|---------|------|
| Log Level | DEBUG | INFO | WARN |
| Log File | local | /var/log | /var/log |
| Retention | 7 days | 30 days | 90 days |
| Rotation | Daily | Daily | Weekly |

### Performance
| Component | Dev | Staging | Prod |
|-----------|-----|---------|------|
| Cache Enabled | false | true | true |
| Cache TTL | 1 min | 5 min | 30 min |
| Connection Pool | 10 | 25 | 100 |

## Secrets Management

### Development (Local User Secrets)
```bash
# Use Visual Studio secrets manager
Right-click project → Manage User Secrets
# Or command line
dotnet user-secrets set "Database:Password" "dev-password"
```

### Production (Environment Variables/Key Vault)

**Option 1: Environment Variables**
```bash
setx DATABASE_PASSWORD "production-password"
setx API_KEY "production-api-key"
```

**Option 2: Azure Key Vault (Recommended)**
```csharp
var kvUri = "https://vault.azure.net/";
var client = new SecretClient(new Uri(kvUri), new DefaultAzureCredential());
KeyVaultSecret secret = client.GetSecret("DatabasePassword");
```

## Configuration Validation

### Startup Check
```csharp
public class ConfigurationValidator
{
    public static void Validate()
    {
        // Verify environment
        if (!IsValidEnvironment(Environment.GetEnvironmentVariable("SKKY_ENVIRONMENT")))
            throw new ConfigurationException("Invalid environment");
        
        // Verify database connection
        if (!CanConnectToDatabase())
            throw new ConfigurationException("Database connection failed");
        
        // Verify required settings
        if (string.IsNullOrEmpty(GetSetting("ApiKey")))
            throw new ConfigurationException("API Key not configured");
    }
}
```

## Configuration Transformation

### Build-Time Transformation
```bash
# Release build applies transformations
msbuild skky.sln /p:Configuration=Release /p:TransformWebConfigEnabled=true
```

### Web.Release.config Example
```xml
<?xml version="1.0"?>
<configuration xmlns:xdt="...">
  <appSettings xdt:Transform="Replace">
    <add key="Environment" value="Production" />
  </appSettings>
</configuration>
```

## Troubleshooting

### "Configuration not applying"
- Verify file exists in correct location
- Check file permissions
- Verify XML is valid
- Rebuild solution

### "Database connection fails"
- Verify connection string syntax
- Check server accessibility
- Verify credentials
- Check firewall rules

### "Secrets not found"
- Verify environment variables set
- Check Key Vault access permissions
- Verify secret names match
- Check environment-specific paths

---

**Last Updated**: 2026-12-23
