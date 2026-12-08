<!-- Generated file — do not edit; regenerated with the SDK. -->

# ThingGroups — operations

Accessor: `client.ThingGroups` · Source: `src/AmazonIotDeviceManagement/Api/ThingGroups.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddThingToThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `AddThingToThingGroup(AddThingToThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddThingToThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddThingToThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/AddThingToThingGroupRequest.cs` |
| `ThingGroupsAddThingToThingGroupRequest` | `src/AmazonIotDeviceManagement/Models/ThingGroupsAddThingToThingGroupRequest.cs` |
| `AddThingToThingGroupError` | `src/AmazonIotDeviceManagement/Errors/AddThingToThingGroupError.cs` |

### CreateThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `CreateThingGroup(CreateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`, `Body`
- **Returns**: `CreateThingGroupResponse`
- **Error**: `ApiException<CreateThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/CreateThingGroupRequest.cs` |
| `ThingGroupsRequest` | `src/AmazonIotDeviceManagement/Models/ThingGroupsRequest.cs` |
| `CreateThingGroupResponse` | `src/AmazonIotDeviceManagement/Models/CreateThingGroupResponse.cs` |
| `CreateThingGroupError` | `src/AmazonIotDeviceManagement/Errors/CreateThingGroupError.cs` |

### DeleteThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `DeleteThingGroup(DeleteThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/DeleteThingGroupRequest.cs` |
| `DeleteThingGroupError` | `src/AmazonIotDeviceManagement/Errors/DeleteThingGroupError.cs` |

### DescribeThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `DescribeThingGroup(DescribeThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Returns**: `DescribeThingGroupResponse`
- **Error**: `ApiException<DescribeThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/DescribeThingGroupRequest.cs` |
| `DescribeThingGroupResponse` | `src/AmazonIotDeviceManagement/Models/DescribeThingGroupResponse.cs` |
| `DescribeThingGroupError` | `src/AmazonIotDeviceManagement/Errors/DescribeThingGroupError.cs` |

### ListThingGroups

- **Auth**: `options.Hmac`
- **Signature**: `ListThingGroups(ListThingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `parentGroup` ← `ParentGroup`, `namePrefixFilter` ← `NamePrefixFilter`, `recursive` ← `Recursive`
- **Returns**: `ListThingGroupsResponse`
- **Error**: `ApiException<ListThingGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingGroupsRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/ListThingGroupsRequest.cs` |
| `ListThingGroupsResponse` | `src/AmazonIotDeviceManagement/Models/ListThingGroupsResponse.cs` |
| `ListThingGroupsError` | `src/AmazonIotDeviceManagement/Errors/ListThingGroupsError.cs` |

### ListThingsInThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `ListThingsInThingGroup(ListThingsInThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`
- **Query params (wire ← C#)**: `recursive` ← `Recursive`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingsInThingGroupResponse`
- **Error**: `ApiException<ListThingsInThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsInThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/ListThingsInThingGroupRequest.cs` |
| `ListThingsInThingGroupResponse` | `src/AmazonIotDeviceManagement/Models/ListThingsInThingGroupResponse.cs` |
| `ListThingsInThingGroupError` | `src/AmazonIotDeviceManagement/Errors/ListThingsInThingGroupError.cs` |

### RemoveThingFromThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `RemoveThingFromThingGroup(RemoveThingFromThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveThingFromThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveThingFromThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/RemoveThingFromThingGroupRequest.cs` |
| `ThingGroupsRemoveThingFromThingGroupRequest` | `src/AmazonIotDeviceManagement/Models/ThingGroupsRemoveThingFromThingGroupRequest.cs` |
| `RemoveThingFromThingGroupError` | `src/AmazonIotDeviceManagement/Errors/RemoveThingFromThingGroupError.cs` |

### UpdateThingGroup

- **Auth**: `options.Hmac`
- **Signature**: `UpdateThingGroup(UpdateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingGroupName`, `Body`
- **Returns**: `UpdateThingGroupResponse`
- **Error**: `ApiException<UpdateThingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/UpdateThingGroupRequest.cs` |
| `ThingGroupsRequestUpdateThingGroup` | `src/AmazonIotDeviceManagement/Models/ThingGroupsRequestUpdateThingGroup.cs` |
| `UpdateThingGroupResponse` | `src/AmazonIotDeviceManagement/Models/UpdateThingGroupResponse.cs` |
| `UpdateThingGroupError` | `src/AmazonIotDeviceManagement/Errors/UpdateThingGroupError.cs` |

### UpdateThingGroupsForThing

- **Auth**: `options.Hmac`
- **Signature**: `UpdateThingGroupsForThing(UpdateThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateThingGroupsForThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingGroupsForThingRequest` | `src/AmazonIotDeviceManagement/Requests/ThingGroups/UpdateThingGroupsForThingRequest.cs` |
| `ThingGroupsUpdateThingGroupsForThingRequest` | `src/AmazonIotDeviceManagement/Models/ThingGroupsUpdateThingGroupsForThingRequest.cs` |
| `UpdateThingGroupsForThingError` | `src/AmazonIotDeviceManagement/Errors/UpdateThingGroupsForThingError.cs` |

