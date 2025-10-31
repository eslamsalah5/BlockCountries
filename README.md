# Blocked Countries API

A .NET Core Web API for managing blocked countries and validating IP addresses using geolocation services.

## Features

- Block/unblock countries permanently or temporarily
- IP geolocation lookup using IPGeolocation.io
- Automatic IP blocking verification
- Comprehensive attempt logging with pagination
- Thread-safe in-memory storage
- Background service for automatic temporal block cleanup
- Complete Swagger/OpenAPI documentation
- Unified response format with validation

## Tech Stack

- .NET 9.0
- FastEndpoints
- FluentValidation
- IPGeolocation.io API
- Polly (HTTP resilience)
- In-memory storage (ConcurrentDictionary)

## Project Structure

```
blockedCountries/
├── BlockedCountries.Domain/         # Core entities and business logic
├── BlockedCountries.Application/    # Interfaces, DTOs, and models
├── BlockedCountries.Infrastructure/ # Services, stores, and background tasks
├── blockedCountries.Api/            # API endpoints and validators
└── BlockedCountries.Tests/          # Unit and integration tests
```

## Quick Start

### Prerequisites

- .NET 9.0 SDK
- IPGeolocation.io API key (free tier: 1,500 requests/day)

### Configuration

1. Sign up for free API key at [IPGeolocation.io](https://app.ipgeolocation.io/signup)

2. Update `appsettings.json`:

```json
{
  "GeoLocation": {
    "Provider": "ipgeolocation",
    "ApiKey": "YOUR_API_KEY_HERE",
    "BaseUrl": "https://api.ipgeolocation.io",
    "TimeoutMs": 5000,
    "MaxRetries": 2
  },
  "UseForwardedHeaders": true
}
```

### Run the API

```powershell
cd blockedCountries.Api
dotnet run
```

- API: `http://localhost:5293`
- Swagger: `http://localhost:5293/swagger`

## API Endpoints

### Countries Management

#### Block a Country

```http
POST /api/countries/block
Content-Type: application/json

{
  "countryCode": "US",
  "countryName": "United States"
}
```

#### Unblock a Country

```http
DELETE /api/countries/block/{countryCode}
```

#### Get Blocked Countries

```http
GET /api/countries/blocked?page=1&pageSize=10&q=US
```

#### Temporarily Block a Country

```http
POST /api/countries/temporal-block
Content-Type: application/json

{
  "countryCode": "EG",
  "countryName": "Egypt",
  "durationMinutes": 120
}
```

### IP Operations

#### Lookup IP Address

```http
GET /api/ip/lookup?ipAddress=8.8.8.8
```

_Omit `ipAddress` parameter to use caller's IP_

#### Check if Blocked

```http
GET /api/ip/check-block
```

### Logs

#### Get Blocked Attempts

```http
GET /api/logs/blocked-attempts?page=1&pageSize=10
```

## Response Format

All endpoints return a consistent response structure:

### Success Response

```json
{
  "success": true,
  "data": {
    "ip": "8.8.8.8",
    "countryCode": "US",
    "countryName": "United States",
    "city": "Mountain View",
    "currencyCode": "USD",
    "currencyName": "US Dollar",
    "currencySymbol": "$"
  },
  "errors": [],
  "message": null
}
```

### Error Response

```json
{
  "success": false,
  "data": null,
  "errors": ["Country code must be a 2-character ISO code"],
  "message": null
}
```

### Paginated Response

```json
{
  "success": true,
  "data": {
    "items": [...],
    "page": 1,
    "pageSize": 10,
    "totalCount": 25,
    "totalPages": 3
  },
  "errors": [],
  "message": null
}
```

## Validation Rules

### Country Code

- Must be exactly 2 characters
- Letters only (A-Z)
- Case-insensitive
- Example: `US`, `EG`, `GB`

### Temporal Block Duration

- Minimum: 1 minute
- Maximum: 1440 minutes (24 hours)
- Integers only

### IP Address

- Valid IPv4 or IPv6 format
- Supports both regular and localhost addresses

### Pagination

- Page: Must be ≥ 1
- PageSize: 1-100

## Architecture

The project follows Clean Architecture principles:

- **Domain Layer**: Core entities with business logic
- **Application Layer**: Interfaces and contracts
- **Infrastructure Layer**: External service implementations
- **API Layer**: HTTP endpoints and presentation logic

### Key Components

- **In-Memory Storage**: Thread-safe `ConcurrentDictionary` and `ConcurrentQueue`
- **Background Service**: Runs every 5 minutes to clean expired temporal blocks
- **HTTP Resilience**: Polly retry policy with exponential backoff
- **Validation**: FluentValidation with custom validators for each endpoint
- **Exception Handling**: Global error handling with consistent response format

## Features Details

### IP Geolocation

- **Provider**: IPGeolocation.io v2 API
- **Data Returned**: Country code, country name, city, currency
- **Free Tier**: 1,500 requests/day, 10 requests/second
- **Localhost Handling**: Automatically detects and returns public IP

### Temporal Blocks

- **Duration**: 1-1440 minutes
- **Auto-Cleanup**: Background service runs every 5 minutes
- **Conflict Detection**: Prevents duplicate temporal blocks
- **Expiration**: Automatic removal after duration expires

### Logging

Each blocked attempt logs:

- IP address (public IP, not localhost)
- Timestamp
- Country code
- Block status (blocked/not blocked)
- User-Agent string

### Thread Safety

All data stores use thread-safe collections:

- `ConcurrentDictionary<TKey, TValue>` for countries
- `ConcurrentQueue<T>` for logs

## Testing

### Test Structure

Tests are organized by responsibility:

```
BlockedCountries.Tests/
├── Entities/                           # Domain entity tests
│   ├── BlockRuleTests.cs              # BlockRule creation and validation
│   └── TemporalBlockTests.cs          # TemporalBlock logic and expiration
├── Stores/                             # In-memory store tests
│   ├── BlockedCountryStoreTests.cs    # Permanent block operations
│   ├── TemporalBlockStoreTests.cs     # Temporal block operations
│   └── BlockAttemptLogStoreTests.cs   # Logging functionality
└── Validators/                         # FluentValidation tests
    ├── BlockCountryValidatorTests.cs  # Country code validation
    └── TemporalBlockValidatorTests.cs # Duration validation
```

### Run Tests

Run all tests:

```powershell
dotnet test
```

Run specific test project:

```powershell
dotnet test BlockedCountries.Tests
```

### Test Coverage

- **28 unit tests** covering:
  - Entity creation and validation
  - Store operations (add, remove, exists, get)
  - FluentValidation rules
  - Thread-safe concurrent operations

### Testing Tools

- **xUnit** - Test framework
- **FluentAssertions** - Assertion library
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing support

## Deployment Notes

- All data is in-memory (lost on restart)
- For production, consider:
  - Adding persistent storage (database)
  - Implementing distributed caching
  - Rate limiting
  - API key management
  - Logging to external service

## Troubleshooting

### Rate Limit Errors (429)

- You've exceeded the API rate limit
- Free tier: 1,500 requests/day
- Solution: Wait a few minutes or upgrade to paid plan

### Localhost IP Issues

- API automatically handles localhost (::1, 127.0.0.1)
- Returns public IP from geolocation service

### Forwarded Headers

- For reverse proxies, set `UseForwardedHeaders: true`
- Supports X-Forwarded-For, X-Real-IP headers

## License

This project was created as a technical assessment.

## Contact

For questions or issues, please refer to the documentation in Swagger UI.
