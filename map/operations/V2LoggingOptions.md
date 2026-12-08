<!-- Generated file — do not edit; regenerated with the SDK. -->

# V2LoggingOptions — operations

Accessor: `client.V2LoggingOptions` · Source: `src/AmazonIotDeviceManagement/Api/V2LoggingOptions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV2LoggingOptions

- **Auth**: `options.Hmac`
- **Signature**: `GetV2LoggingOptions(GetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetV2LoggingOptionsResponse`
- **Error**: `ApiException<GetV2LoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2LoggingOptionsRequest` | `src/AmazonIotDeviceManagement/Requests/V2LoggingOptions/GetV2LoggingOptionsRequest.cs` |
| `GetV2LoggingOptionsResponse` | `src/AmazonIotDeviceManagement/Models/GetV2LoggingOptionsResponse.cs` |
| `GetV2LoggingOptionsError` | `src/AmazonIotDeviceManagement/Errors/GetV2LoggingOptionsError.cs` |

### SetV2LoggingOptions

- **Auth**: `options.Hmac`
- **Signature**: `SetV2LoggingOptions(SetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetV2LoggingOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetV2LoggingOptionsRequest` | `src/AmazonIotDeviceManagement/Requests/V2LoggingOptions/SetV2LoggingOptionsRequest.cs` |
| `V2LoggingOptionsRequest` | `src/AmazonIotDeviceManagement/Models/V2LoggingOptionsRequest.cs` |
| `SetV2LoggingOptionsError` | `src/AmazonIotDeviceManagement/Errors/SetV2LoggingOptionsError.cs` |

