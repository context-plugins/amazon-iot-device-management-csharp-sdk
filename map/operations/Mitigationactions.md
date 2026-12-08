<!-- Generated file — do not edit; regenerated with the SDK. -->

# Mitigationactions — operations

Accessor: `client.Mitigationactions` · Source: `src/AmazonIotDeviceManagement/Api/Mitigationactions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMitigationAction

- **Auth**: `options.Hmac`
- **Signature**: `CreateMitigationAction(CreateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`, `Body`
- **Returns**: `CreateMitigationActionResponse`
- **Error**: `ApiException<CreateMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMitigationActionRequest` | `src/AmazonIotDeviceManagement/Requests/Mitigationactions/CreateMitigationActionRequest.cs` |
| `MitigationactionsActionsRequest` | `src/AmazonIotDeviceManagement/Models/MitigationactionsActionsRequest.cs` |
| `CreateMitigationActionResponse` | `src/AmazonIotDeviceManagement/Models/CreateMitigationActionResponse.cs` |
| `CreateMitigationActionError` | `src/AmazonIotDeviceManagement/Errors/CreateMitigationActionError.cs` |

### DeleteMitigationAction

- **Auth**: `options.Hmac`
- **Signature**: `DeleteMitigationAction(DeleteMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMitigationActionRequest` | `src/AmazonIotDeviceManagement/Requests/Mitigationactions/DeleteMitigationActionRequest.cs` |
| `DeleteMitigationActionError` | `src/AmazonIotDeviceManagement/Errors/DeleteMitigationActionError.cs` |

### DescribeMitigationAction

- **Auth**: `options.Hmac`
- **Signature**: `DescribeMitigationAction(DescribeMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`
- **Returns**: `DescribeMitigationActionResponse`
- **Error**: `ApiException<DescribeMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMitigationActionRequest` | `src/AmazonIotDeviceManagement/Requests/Mitigationactions/DescribeMitigationActionRequest.cs` |
| `DescribeMitigationActionResponse` | `src/AmazonIotDeviceManagement/Models/DescribeMitigationActionResponse.cs` |
| `DescribeMitigationActionError` | `src/AmazonIotDeviceManagement/Errors/DescribeMitigationActionError.cs` |

### ListMitigationActions

- **Auth**: `options.Hmac`
- **Signature**: `ListMitigationActions(ListMitigationActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `actionType` ← `ActionType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMitigationActionsResponse`
- **Error**: `ApiException<ListMitigationActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMitigationActionsRequest` | `src/AmazonIotDeviceManagement/Requests/Mitigationactions/ListMitigationActionsRequest.cs` |
| `MitigationActionType` | `src/AmazonIotDeviceManagement/Models/Enums/MitigationActionType.cs` |
| `ListMitigationActionsResponse` | `src/AmazonIotDeviceManagement/Models/ListMitigationActionsResponse.cs` |
| `ListMitigationActionsError` | `src/AmazonIotDeviceManagement/Errors/ListMitigationActionsError.cs` |

### UpdateMitigationAction

- **Auth**: `options.Hmac`
- **Signature**: `UpdateMitigationAction(UpdateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActionName`, `Body`
- **Returns**: `UpdateMitigationActionResponse`
- **Error**: `ApiException<UpdateMitigationActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMitigationActionRequest` | `src/AmazonIotDeviceManagement/Requests/Mitigationactions/UpdateMitigationActionRequest.cs` |
| `MitigationactionsActionsRequestUpdateMitigationAction` | `src/AmazonIotDeviceManagement/Models/MitigationactionsActionsRequestUpdateMitigationAction.cs` |
| `UpdateMitigationActionResponse` | `src/AmazonIotDeviceManagement/Models/UpdateMitigationActionResponse.cs` |
| `UpdateMitigationActionError` | `src/AmazonIotDeviceManagement/Errors/UpdateMitigationActionError.cs` |

