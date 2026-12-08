<!-- Generated file — do not edit; regenerated with the SDK. -->

# CacertificateApi — operations

Accessor: `client.CacertificateApi` · Source: `src/AmazonIotDeviceManagement/Api/CacertificateApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCaCertificate

- **Auth**: `options.Hmac`
- **Signature**: `DeleteCaCertificate(DeleteCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaCertificateId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCaCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/CacertificateApi/DeleteCaCertificateRequest.cs` |
| `DeleteCaCertificateError` | `src/AmazonIotDeviceManagement/Errors/DeleteCaCertificateError.cs` |

### DescribeCaCertificate

- **Auth**: `options.Hmac`
- **Signature**: `DescribeCaCertificate(DescribeCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaCertificateId`
- **Returns**: `DescribeCaCertificateResponse`
- **Error**: `ApiException<DescribeCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCaCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/CacertificateApi/DescribeCaCertificateRequest.cs` |
| `DescribeCaCertificateResponse` | `src/AmazonIotDeviceManagement/Models/DescribeCaCertificateResponse.cs` |
| `DescribeCaCertificateError` | `src/AmazonIotDeviceManagement/Errors/DescribeCaCertificateError.cs` |

### RegisterCaCertificate

- **Auth**: `options.Hmac`
- **Signature**: `RegisterCaCertificate(RegisterCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`, `allowAutoRegistration` ← `AllowAutoRegistration`
- **Returns**: `RegisterCaCertificateResponse`
- **Error**: `ApiException<RegisterCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488, 489] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCaCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/CacertificateApi/RegisterCaCertificateRequest.cs` |
| `CacertificateRequestRegisterCaCertificate` | `src/AmazonIotDeviceManagement/Models/CacertificateRequestRegisterCaCertificate.cs` |
| `RegisterCaCertificateResponse` | `src/AmazonIotDeviceManagement/Models/RegisterCaCertificateResponse.cs` |
| `RegisterCaCertificateError` | `src/AmazonIotDeviceManagement/Errors/RegisterCaCertificateError.cs` |

### UpdateCaCertificate

- **Auth**: `options.Hmac`
- **Signature**: `UpdateCaCertificate(UpdateCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaCertificateId`, `Body`
- **Query params (wire ← C#)**: `newStatus` ← `NewStatus`, `newAutoRegistrationStatus` ← `NewAutoRegistrationStatus`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateCaCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCaCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/CacertificateApi/UpdateCaCertificateRequest.cs` |
| `CaCertificateStatus` | `src/AmazonIotDeviceManagement/Models/Enums/CaCertificateStatus.cs` |
| `AutoRegistrationStatus` | `src/AmazonIotDeviceManagement/Models/Enums/AutoRegistrationStatus.cs` |
| `CacertificateRequest` | `src/AmazonIotDeviceManagement/Models/CacertificateRequest.cs` |
| `UpdateCaCertificateError` | `src/AmazonIotDeviceManagement/Errors/UpdateCaCertificateError.cs` |

