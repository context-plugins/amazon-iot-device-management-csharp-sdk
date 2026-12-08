<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventConfigurationsApi — operations

Accessor: `client.EventConfigurationsApi` · Source: `src/AmazonIotDeviceManagement/Api/EventConfigurationsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeEventConfigurations

- **Auth**: `options.Hmac`
- **Signature**: `DescribeEventConfigurations(DescribeEventConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeEventConfigurationsResponse`
- **Error**: `ApiException<DescribeEventConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventConfigurationsRequest` | `src/AmazonIotDeviceManagement/Requests/EventConfigurationsApi/DescribeEventConfigurationsRequest.cs` |
| `DescribeEventConfigurationsResponse` | `src/AmazonIotDeviceManagement/Models/DescribeEventConfigurationsResponse.cs` |
| `DescribeEventConfigurationsError` | `src/AmazonIotDeviceManagement/Errors/DescribeEventConfigurationsError.cs` |

### UpdateEventConfigurations

- **Auth**: `options.Hmac`
- **Signature**: `UpdateEventConfigurations(UpdateEventConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateEventConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventConfigurationsRequest` | `src/AmazonIotDeviceManagement/Requests/EventConfigurationsApi/UpdateEventConfigurationsRequest.cs` |
| `EventConfigurationsRequest` | `src/AmazonIotDeviceManagement/Models/EventConfigurationsRequest.cs` |
| `UpdateEventConfigurationsError` | `src/AmazonIotDeviceManagement/Errors/UpdateEventConfigurationsError.cs` |

