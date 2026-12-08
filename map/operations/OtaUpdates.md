<!-- Generated file — do not edit; regenerated with the SDK. -->

# OtaUpdates — operations

Accessor: `client.OtaUpdates` · Source: `src/AmazonIotDeviceManagement/Api/OtaUpdates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOtaUpdate

- **Auth**: `options.Hmac`
- **Signature**: `CreateOtaUpdate(CreateOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`, `Body`
- **Returns**: `CreateOtaUpdateResponse`
- **Error**: `ApiException<CreateOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOtaUpdateRequest` | `src/AmazonIotDeviceManagement/Requests/OtaUpdates/CreateOtaUpdateRequest.cs` |
| `OtaUpdatesRequest` | `src/AmazonIotDeviceManagement/Models/OtaUpdatesRequest.cs` |
| `CreateOtaUpdateResponse` | `src/AmazonIotDeviceManagement/Models/CreateOtaUpdateResponse.cs` |
| `CreateOtaUpdateError` | `src/AmazonIotDeviceManagement/Errors/CreateOtaUpdateError.cs` |

### DeleteOtaUpdate

- **Auth**: `options.Hmac`
- **Signature**: `DeleteOtaUpdate(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`
- **Query params (wire ← C#)**: `deleteStream` ← `DeleteStream`, `forceDeleteAWSJob` ← `ForceDeleteAwsJob`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOtaUpdateRequest` | `src/AmazonIotDeviceManagement/Requests/OtaUpdates/DeleteOtaUpdateRequest.cs` |
| `DeleteOtaUpdateError` | `src/AmazonIotDeviceManagement/Errors/DeleteOtaUpdateError.cs` |

### GetOtaUpdate

- **Auth**: `options.Hmac`
- **Signature**: `GetOtaUpdate(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`
- **Returns**: `GetOtaUpdateResponse`
- **Error**: `ApiException<GetOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOtaUpdateRequest` | `src/AmazonIotDeviceManagement/Requests/OtaUpdates/GetOtaUpdateRequest.cs` |
| `GetOtaUpdateResponse` | `src/AmazonIotDeviceManagement/Models/GetOtaUpdateResponse.cs` |
| `GetOtaUpdateError` | `src/AmazonIotDeviceManagement/Errors/GetOtaUpdateError.cs` |

### ListOtaUpdates

- **Auth**: `options.Hmac`
- **Signature**: `ListOtaUpdates(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `otaUpdateStatus` ← `OtaUpdateStatus`
- **Returns**: `ListOtaUpdatesResponse`
- **Error**: `ApiException<ListOtaUpdatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOtaUpdatesRequest` | `src/AmazonIotDeviceManagement/Requests/OtaUpdates/ListOtaUpdatesRequest.cs` |
| `OtaUpdateStatus` | `src/AmazonIotDeviceManagement/Models/Enums/OtaUpdateStatus.cs` |
| `ListOtaUpdatesResponse` | `src/AmazonIotDeviceManagement/Models/ListOtaUpdatesResponse.cs` |
| `ListOtaUpdatesError` | `src/AmazonIotDeviceManagement/Errors/ListOtaUpdatesError.cs` |

