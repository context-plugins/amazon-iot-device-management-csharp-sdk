<!-- Generated file — do not edit; regenerated with the SDK. -->

# DynamicThingGroups — operations

Accessor: `client.DynamicThingGroups` · Source: `src/AmazonIotDeviceManagement/Api/DynamicThingGroups.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDynamicThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `CreateDynamicThingGroup(CreateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`, `Body`
- **Returns**: `CreateDynamicThingGroupResponse`
- **Error**: `ApiException<CreateDynamicThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDynamicThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/DynamicThingGroups/CreateDynamicThingGroupRequest.cs` |
| `DynamicThingGroupsRequest` | `src/AmazonIotDeviceManagement/Models/DynamicThingGroupsRequest.cs` |
| `CreateDynamicThingGroupResponse` | `src/AmazonIotDeviceManagement/Models/CreateDynamicThingGroupResponse.cs` |
| `CreateDynamicThingGroupError` | `src/AmazonIotDeviceManagement/Errors/CreateDynamicThingGroupError.cs` |

### DeleteDynamicThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `DeleteDynamicThingGroup(DeleteDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteDynamicThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDynamicThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/DynamicThingGroups/DeleteDynamicThingGroupRequest.cs` |
| `DeleteDynamicThingGroupError` | `src/AmazonIotDeviceManagement/Errors/DeleteDynamicThingGroupError.cs` |

### UpdateDynamicThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `UpdateDynamicThingGroup(UpdateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`, `Body`
- **Returns**: `UpdateDynamicThingGroupResponse`
- **Error**: `ApiException<UpdateDynamicThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDynamicThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/DynamicThingGroups/UpdateDynamicThingGroupRequest.cs` |
| `DynamicThingGroupsRequestUpdateDynamicThingGroup` | `src/AmazonIotDeviceManagement/Models/DynamicThingGroupsRequestUpdateDynamicThingGroup.cs` |
| `UpdateDynamicThingGroupResponse` | `src/AmazonIotDeviceManagement/Models/UpdateDynamicThingGroupResponse.cs` |
| `UpdateDynamicThingGroupError` | `src/AmazonIotDeviceManagement/Errors/UpdateDynamicThingGroupError.cs` |

