# MapNests SDK

A .NET SDK for MapNests map data and functionality with modern configuration patterns, validation, retry logic, circuit breaker, and dependency injection support.

## What's new in 3.1.0

- **Runtime environment selection**: choose `DEV`, `STAGE`, `UAT` or `PROD` with `WithEnvironment(EnvironmentType.X)`, `options.Environment`, or the `MapNests:Environment` configuration key. The default is `PROD`, so existing code keeps working unchanged.
- Clients targeting different environments can now live side by side in one process.
- DI: new `AddMapNests(apiKey, origin, environment)` overload.

See [Selecting an Environment](#selecting-an-environment-310) below.

## Installation

Install the package via NuGet ([FoodiMapNests on nuget.org](https://www.nuget.org/packages/FoodiMapNests/3.1.0)):

```bash
dotnet add package FoodiMapNests --version 3.1.0
```

Or via Package Manager Console:

```powershell
Install-Package FoodiMapNests -Version 3.1.0
```

## Getting Started

### API Registration & Authentication

**Step 1: Register for API Access**

- Endpoint: https://mapnests.com/sign-up
- Create an account and register for API access.

**Step 2: Login to Dashboard**

- Endpoint: https://mapnests.com/sign-in
- Use your credentials to log in and manage your projects.

### Project Setup

**Step 1: Create a Project**

1. Log in to the MapNests Dashboard.
2. Navigate to the dashboard.
3. Go to the Projects section.
4. Click on "Create Project".
5. Provide a Project Name and Project Description.
6. After project creation, go to the details section.
7. In the Android Section, add your Package Name and SHA256 fingerprint.
8. Once successfully created, you will receive an API Key.

### Demo Values for Testing

For local development and testing, you can use these demo values:

| Parameter | Demo Value | Description |
|-----------|------------|-------------|
| **ApiKey** | `your-api-key-here` | Placeholder for development; replace with your API key for production |
| **Origin** | `https://myapp.com` | Web app origin (used in Origin header) |
| **Origin** | `com.technonext.sdk` | Android package name (when calling from mobile SDK) |

```csharp
// Quick test with demo values
using var client = new MapNestsClientBuilder()
    .WithApiKey("your-api-key-here")
    .WithOrigin("https://myapp.com")
    .Build();
```

> **Note**: Replace with your actual API key and origin for production. Obtain credentials from your MapNests dashboard.

### Selecting an Environment (3.1.0+)

```csharp
using var client = new MapNestsClientBuilder()
    .WithApiKey("your-api-key")
    .WithOrigin("https://myapp.com")
    .WithEnvironment(EnvironmentType.UAT) // DEV, STAGE, UAT or PROD (default)
    .Build();
```

This sample reads an optional `"Environment"` value from `appsettings.json` (default `PROD`).

### Basic Usage

```csharp
using MapNests.Public.Clients;
using MapNests.Public.Requests;

// Using builder pattern (recommended)
using var client = new MapNestsClientBuilder()
    .WithApiKey("your-api-key")
    .WithOrigin("https://myapp.com")
    .Build();

// GeoMap: search places
var places = await client.GeoMap.SearchAsync(new SearchRequest
{
    Q = "us bangla airlines",
    AcceptLanguage = AcceptLanguages.En.GetValue(),
    Page = 1,
    Limit = 10
});

// RouteMap and Eta clients are exposed the same way
// client.RouteMap.<Method>Async(...)   client.Eta.<Method>Async(...)
```

### Configuration Options

#### Builder Pattern

```csharp
var client = new MapNestsClientBuilder()
    .WithApiKey("your-api-key")
    .WithOrigin("https://myapp.com")
    .WithTimeout(TimeSpan.FromSeconds(60))
    .WithEnvironment(EnvironmentType.PROD) // optional: DEV, STAGE, UAT or PROD (default)
    .WithRetryPolicy(policy =>
    {
        policy.MaxRetries = 3;
        policy.InitialDelay = TimeSpan.FromSeconds(1);
        policy.BackoffMultiplier = 2.0;
        policy.MaxDelay = TimeSpan.FromSeconds(30);
    })
    .WithCircuitBreaker(circuitBreaker =>
    {
        circuitBreaker.FailureThreshold = 5;
        circuitBreaker.DurationOfBreak = TimeSpan.FromSeconds(30);
        circuitBreaker.SamplingDuration = TimeSpan.FromMinutes(1);
    })
    .Build();
```

#### Environment Variables

```csharp
// Set environment variables:
// MAPNESTS_API_KEY=your-api-key
// MAPNESTS_ORIGIN=https://myapp.com

var client = new MapNestsClientBuilder()
    .WithApiKey(Environment.GetEnvironmentVariable("MAPNESTS_API_KEY") ?? "")
    .WithOrigin(Environment.GetEnvironmentVariable("MAPNESTS_ORIGIN") ?? "")
    .Build();
```

#### Dependency Injection

```csharp
using MapNests.Public;
using Microsoft.Extensions.DependencyInjection;

// Option 1: Direct configuration
services.AddMapNests(options =>
{
    options.ApiKey = "your-api-key";
    options.Origin = "https://myapp.com";
    options.Timeout = TimeSpan.FromSeconds(60);
    options.Environment = EnvironmentType.PROD; // optional, default PROD
});

// Option 1b: key, origin and environment
services.AddMapNests("your-api-key", "https://myapp.com", EnvironmentType.UAT);

// Option 2: From configuration (appsettings.json)
services.AddMapNests(configuration);

// Option 3: Using IHttpClientFactory (Recommended for Production)
services.AddMapNestsHttpClient(options =>
{
    options.ApiKey = "your-api-key";
    options.Origin = "https://myapp.com";
    options.RetryPolicy = new RetryPolicyOptions { MaxRetries = 3 };
    options.CircuitBreaker = new CircuitBreakerOptions { FailureThreshold = 5 };
});

// Option 4: IHttpClientFactory with IConfiguration
services.AddMapNestsHttpClient(configuration);

// Option 5: Using IOptions pattern
services.Configure<ApiClientOptions>(configuration.GetSection("MapNests"));
services.AddMapNestsWithOptions();
```

#### Configuration Binding (appsettings.json)

```json
{
  "MapNests": {
    "ApiKey": "your-api-key",
    "Origin": "https://myapp.com",
    "Environment": "PROD",
    "Timeout": "00:01:00",
    "RetryPolicy": {
      "MaxRetries": 3,
      "InitialDelay": "00:00:01",
      "BackoffMultiplier": 2.0,
      "MaxDelay": "00:00:30"
    },
    "CircuitBreaker": {
      "FailureThreshold": 5,
      "DurationOfBreak": "00:00:30",
      "SamplingDuration": "00:01:00",
      "HalfOpenMaxAttempts": 1
    }
  }
}
```

```csharp
// In Startup.cs or Program.cs
services.AddMapNests(configuration);
```

### API Clients

Since 2.0.0 there are no `.V1` / `.V2` segments. All methods live directly on each client:

```csharp
var route = await client.RouteMap.MultiSourceSummaryAsync(routeRequest);
var places = await client.GeoMap.SearchRadiusAsync(radiusRequest);
var eta = await client.Eta.EtaMultiStoppageAsync(etaRequest);
```

### Validation

The SDK uses data annotations for automatic validation:

- `ApiKey` and `Origin` are required (`[Required]`)
- `Timeout` must be between 1 second and 5 minutes (`[Range]`)
- `RetryPolicyOptions` properties have range validations

Validation occurs automatically when using DI extensions or when calling `Build()` on the builder.

### Exceptions

The SDK uses a clear exception hierarchy for error handling:

| Exception | When Thrown |
|-----------|-------------|
| **ApiException** | General API errors (4xx, 5xx status codes) |
| **DeprecatedApiException** | Using deprecated APIs (RFC 8594 headers) |
| **CircuitBreakerOpenException** | Circuit breaker is open (too many failures) |
| **AntiDebuggingException** | SDK internal protection triggered |

```csharp
using MapNests.Public.Exceptions;

try
{
    var result = await client.RouteMap.MultiSourceSummaryAsync(request);
}
catch (ApiException ex)
{
    Console.WriteLine($"API Error: {ex.Message}");
    Console.WriteLine($"Status Code: {ex.StatusCode}");
    Console.WriteLine($"Response: {ex.ResponseBody}");
}
catch (CircuitBreakerOpenException ex)
{
    Console.WriteLine($"Circuit breaker open: {ex.Message}");
}
catch (DeprecatedApiException ex)
{
    Console.WriteLine($"Deprecated API: {ex.Message}");
    Console.WriteLine($"Sunset: {ex.SunsetDate}");
}
```

All API exceptions expose `StatusCode` and `ResponseBody` for debugging. See [Error Handling](./docs/ERROR_HANDLING.md) for details.

## Requirements

This package targets both:
- **.NET Standard 2.1** - For maximum compatibility
- **.NET 8.0** - For modern .NET applications

### Compatibility

The .NET Standard 2.1 target is compatible with:
- .NET Core 3.0+
- .NET Framework 4.8+
- .NET 5+
- .NET 6+
- .NET 7+
- .NET 8+

The .NET 8.0 target provides optimized performance for .NET 8+ applications.

### Dependencies

- `System.ComponentModel.Annotations` (v5.0.0) - For validation attributes
- `System.Text.Json` (v10.0.2) - For JSON serialization
- `Microsoft.Extensions.DependencyInjection.Abstractions` (v10.0.2) - For DI support (optional)
- `Microsoft.Extensions.Options` (v10.0.2) - For configuration binding (optional)
- `Microsoft.Extensions.Configuration.Binder` (v10.0.2) - For configuration binding (optional)
- `Microsoft.Extensions.Logging.Abstractions` (v10.0.2) - For logging integration (optional)
- `Microsoft.Extensions.Http` (v10.0.2) - For `AddMapNestsHttpClient` / IHttpClientFactory (optional)

## Features

- ✅ **Builder Pattern** - Fluent API for configuration (`MapNestsClientBuilder`)
- ✅ **Options Pattern** - Strongly-typed configuration
- ✅ **Environment Variables** - Configuration via builder with env vars
- ✅ **Configuration Binding** - Bind from `appsettings.json`
- ✅ **Validation Attributes** - Automatic validation with data annotations
- ✅ **Retry Logic** - Configurable exponential backoff
- ✅ **Circuit Breaker** - Prevents cascading failures with automatic recovery
- ✅ **Dependency Injection** - Full DI support with validation
- ✅ **IHttpClientFactory** - Connection pooling via `AddMapNestsHttpClient`
- ✅ **Structured Logging** - Integration with `Microsoft.Extensions.Logging`
- ✅ **Type Safety** - Strongly typed APIs throughout
- ✅ **Environment Selection** - `DEV`, `STAGE`, `UAT` or `PROD` (default) per client (3.1.0+)
- ✅ **Clients** - RouteMap, GeoMap and Eta


For more information, visit the [project repository](https://github.com/yourusername/mapnests).

## License

This project is licensed under the MIT License.

## Versioning

This project follows [Semantic Versioning](https://semver.org/) (SemVer).
## [3.1.0] - 2026-12-07

### Added
- `MapNestsClientBuilder.WithEnvironment(EnvironmentType)` and `ApiClientOptions.Environment` (`DEV`, `STAGE`, `UAT`, `PROD`; default `PROD`).
- Public `EnvironmentType` enum.
- DI overload `AddMapNests(apiKey, origin, environment)`; `MapNests:Environment` binds from configuration.

### Changed
- The environment is chosen per client instead of at compile time. `WithEnvironment` must be called before `Build()`.

## [2.0.0] - 2026-09-23

### Removed
- **BREAKING**: `IGeoMapClient.V1` and `IGeoMapClient.V2` properties removed.
- **BREAKING**: `IRouteMapClient.V1` and `IRouteMapClient.V2` properties removed.
- **BREAKING**: `IGeoMapClientV1`, `IGeoMapClientV2`, `IRouteMapClientV1`, `IRouteMapClientV2` interfaces removed.

- **BREAKING**: `GeoMap.SearchAsync(SearchV1Request)` and `GeoMap.ReverseAsync(ReverseV1Request)` V1 overloads removed — `SearchAsync`/`ReverseAsync` are V2-only now (`DetailsAsync`/`GeocodeAsync` remain the SDK's only V1 surface). `SearchV1Request` and `ReverseV1Request` DTOs removed.
- **BREAKING**: `GeoMap.ReverseGeocodeAsync` removed entirely (both overloads). `ReverseGeocodeRequest` DTO removed. Use `ReverseAsync(ReverseRequest)` instead.

### Added
- **Eta Client**: New `IEtaClient`, exposed as `client.Eta`, backed by its own dedicated backend service
  - `EtaWithoutGeometryByModeAsync(EtaWithoutGeometryByModeRequest)`, `EtaWithGeometryByModeAsync(EtaWithGeometryByModeRequest)`, `EtaWithoutStoppageAsync(EtaWithoutStoppageRequest)`, `EtaMultiStoppageAsync(EtaMultiStoppageRequest)`
  - New `EtaTravelMode` enum (`Car`, `Motorcycle`, `Cng`)
- **RouteMap.MultiSourceSummaryWithoutGeometryAsync**: Same result as `MultiSourceSummaryAsync`, without route geometry in the response
  - New standalone `MultiSourceSummaryWithoutGeometryRequest` DTO
- **RouteMap.PairwiseDistanceMatrixAsync**: Batch distance/ETA between origin/destination pairs, sortable by distance or ETA
  - New `PairwiseDistanceMatrixRequest` DTO and `SortOption` enum
- **Client-Side Request Validation**: Every method now validates its request before making a network call, unconditionally
  - New `RequestValidationException` (extends `ApiException`), thrown on the first validation failure — required fields, and coordinates outside Bangladesh (`20.5°–26.7°` latitude, `87.9°–92.8°` longitude)
- **RouteMode**: Extended with `Motorcycle` and `Cng` (existing ordinals unchanged)
- **AcceptLanguages**: Converted from string constants to a public enum with a `GetValue()` extension method (`AcceptLanguages.En.GetValue()`); `AcceptLanguage` request properties remain `string?`, so existing call sites are unaffected

### Changed
- **BREAKING**: All GeoMap and RouteMap methods now live directly on `IGeoMapClient` / `IRouteMapClient`. Callers drop the `.V1` / `.V2` segment: `client.GeoMap.V2.SearchRadiusAsync(...)` → `client.GeoMap.SearchRadiusAsync(...)`.
- GeoMap, RouteMap, and the new ETA client now route to independent backend services internally instead of sharing a single host — transparent to callers, no API changes.
- `GeoMap.ReverseAsync`'s response no longer duplicates `lat`/`lon` in the response data (already available on the request).

### Migration
- `client.GeoMap.V1.<Method>(...)` → `client.GeoMap.<Method>(...)` (unchanged request type; overload resolution keeps V1 callers on the V1 endpoint).
- `client.GeoMap.V2.<Method>(...)` → `client.GeoMap.<Method>(...)`.
- `client.RouteMap.V1.<Method>(...)` → `client.RouteMap.<Method>(...)`.
- `client.RouteMap.V2.PairwiseSummaryAsync(...)` → `client.RouteMap.PairwiseSummaryAsync(...)`.
- `client.RouteMap.V1.PairwiseSummaryAsync(...)` → `client.RouteMap.PairwiseSummaryV1Async(...)`.
- `client.GeoMap.SearchAsync(new SearchV1Request { ... })` / `client.GeoMap.ReverseAsync(new ReverseV1Request { ... })` no longer exist — use `SearchRequest`/`ReverseRequest` instead (method names unchanged).
- `client.GeoMap.ReverseGeocodeAsync(...)` was removed entirely. Use `ReverseAsync(new ReverseRequest { ... })` instead.