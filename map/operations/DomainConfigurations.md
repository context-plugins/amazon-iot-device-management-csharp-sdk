<!-- Generated file — do not edit; regenerated with the SDK. -->

# DomainConfigurations — operations

Accessor: `client.DomainConfigurations` · Source: `src/AmazonIotDeviceManagement/Api/DomainConfigurations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDomainConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `CreateDomainConfiguration(CreateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`, `Body`
- **Returns**: `CreateDomainConfigurationResponse`
- **Error**: `ApiException<CreateDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/DomainConfigurations/CreateDomainConfigurationRequest.cs` |
| `DomainConfigurationsRequest` | `src/AmazonIotDeviceManagement/Models/DomainConfigurationsRequest.cs` |
| `CreateDomainConfigurationResponse` | `src/AmazonIotDeviceManagement/Models/CreateDomainConfigurationResponse.cs` |
| `CreateDomainConfigurationError` | `src/AmazonIotDeviceManagement/Errors/CreateDomainConfigurationError.cs` |

### DeleteDomainConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `DeleteDomainConfiguration(DeleteDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/DomainConfigurations/DeleteDomainConfigurationRequest.cs` |
| `DeleteDomainConfigurationError` | `src/AmazonIotDeviceManagement/Errors/DeleteDomainConfigurationError.cs` |

### DescribeDomainConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `DescribeDomainConfiguration(DescribeDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`
- **Returns**: `DescribeDomainConfigurationResponse`
- **Error**: `ApiException<DescribeDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/DomainConfigurations/DescribeDomainConfigurationRequest.cs` |
| `DescribeDomainConfigurationResponse` | `src/AmazonIotDeviceManagement/Models/DescribeDomainConfigurationResponse.cs` |
| `DescribeDomainConfigurationError` | `src/AmazonIotDeviceManagement/Errors/DescribeDomainConfigurationError.cs` |

### ListDomainConfigurations

- **Auth**: `options.Hmac`
- **Signature**: `ListDomainConfigurations(ListDomainConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `serviceType` ← `ServiceType`
- **Returns**: `ListDomainConfigurationsResponse`
- **Error**: `ApiException<ListDomainConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainConfigurationsRequest` | `src/AmazonIotDeviceManagement/Requests/DomainConfigurations/ListDomainConfigurationsRequest.cs` |
| `ServiceType` | `src/AmazonIotDeviceManagement/Models/Enums/ServiceType.cs` |
| `ListDomainConfigurationsResponse` | `src/AmazonIotDeviceManagement/Models/ListDomainConfigurationsResponse.cs` |
| `ListDomainConfigurationsError` | `src/AmazonIotDeviceManagement/Errors/ListDomainConfigurationsError.cs` |

### UpdateDomainConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `UpdateDomainConfiguration(UpdateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainConfigurationName`, `Body`
- **Returns**: `UpdateDomainConfigurationResponse`
- **Error**: `ApiException<UpdateDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/DomainConfigurations/UpdateDomainConfigurationRequest.cs` |
| `DomainConfigurationsRequestUpdateDomainConfiguration` | `src/AmazonIotDeviceManagement/Models/DomainConfigurationsRequestUpdateDomainConfiguration.cs` |
| `UpdateDomainConfigurationResponse` | `src/AmazonIotDeviceManagement/Models/UpdateDomainConfigurationResponse.cs` |
| `UpdateDomainConfigurationError` | `src/AmazonIotDeviceManagement/Errors/UpdateDomainConfigurationError.cs` |

