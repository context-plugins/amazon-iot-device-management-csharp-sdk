<!-- Generated file — do not edit; regenerated with the SDK. -->

# LoggingOptionsApi — operations

Accessor: `client.LoggingOptionsApi` · Source: `src/AmazonIotDeviceManagement/Api/LoggingOptionsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetLoggingOptions

- **Auth**: `options.Hmac`
- **Signature**: `GetLoggingOptions(GetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLoggingOptionsResponse`
- **Error**: `ApiException<GetLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLoggingOptionsRequest` | `src/AmazonIotDeviceManagement/Requests/LoggingOptionsApi/GetLoggingOptionsRequest.cs` |
| `GetLoggingOptionsResponse` | `src/AmazonIotDeviceManagement/Models/GetLoggingOptionsResponse.cs` |
| `GetLoggingOptionsError` | `src/AmazonIotDeviceManagement/Errors/GetLoggingOptionsError.cs` |

### SetLoggingOptions

- **Auth**: `options.Hmac`
- **Signature**: `SetLoggingOptions(SetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetLoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetLoggingOptionsRequest` | `src/AmazonIotDeviceManagement/Requests/LoggingOptionsApi/SetLoggingOptionsRequest.cs` |
| `LoggingOptionsRequest` | `src/AmazonIotDeviceManagement/Models/LoggingOptionsRequest.cs` |
| `SetLoggingOptionsError` | `src/AmazonIotDeviceManagement/Errors/SetLoggingOptionsError.cs` |

