<!-- Generated file — do not edit; regenerated with the SDK. -->

# V2LoggingLevel — operations

Accessor: `client.V2LoggingLevel` · Source: `src/AmazonIotDeviceManagement/Api/V2LoggingLevel.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV2LoggingLevel

- **Auth**: `options.Hmac`
- **Signature**: `DeleteV2LoggingLevel(DeleteV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TargetType`, `TargetName`
- **Query params (wire ← C#)**: `targetType` ← `TargetType`, `targetName` ← `TargetName`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteV2LoggingLevelError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV2LoggingLevelRequest` | `src/AmazonIotDeviceManagement/Requests/V2LoggingLevel/DeleteV2LoggingLevelRequest.cs` |
| `LogTargetType` | `src/AmazonIotDeviceManagement/Models/Enums/LogTargetType.cs` |
| `DeleteV2LoggingLevelError` | `src/AmazonIotDeviceManagement/Errors/DeleteV2LoggingLevelError.cs` |

### ListV2LoggingLevels

- **Auth**: `options.Hmac`
- **Signature**: `ListV2LoggingLevels(ListV2LoggingLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `targetType` ← `TargetType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListV2LoggingLevelsResponse`
- **Error**: `ApiException<ListV2LoggingLevelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListV2LoggingLevelsRequest` | `src/AmazonIotDeviceManagement/Requests/V2LoggingLevel/ListV2LoggingLevelsRequest.cs` |
| `LogTargetType` | `src/AmazonIotDeviceManagement/Models/Enums/LogTargetType.cs` |
| `ListV2LoggingLevelsResponse` | `src/AmazonIotDeviceManagement/Models/ListV2LoggingLevelsResponse.cs` |
| `ListV2LoggingLevelsError` | `src/AmazonIotDeviceManagement/Errors/ListV2LoggingLevelsError.cs` |

### SetV2LoggingLevel

- **Auth**: `options.Hmac`
- **Signature**: `SetV2LoggingLevel(SetV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetV2LoggingLevelError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetV2LoggingLevelRequest` | `src/AmazonIotDeviceManagement/Requests/V2LoggingLevel/SetV2LoggingLevelRequest.cs` |
| `V2LoggingLevelRequest` | `src/AmazonIotDeviceManagement/Models/V2LoggingLevelRequest.cs` |
| `SetV2LoggingLevelError` | `src/AmazonIotDeviceManagement/Errors/SetV2LoggingLevelError.cs` |

