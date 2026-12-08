<!-- Generated file — do not edit; regenerated with the SDK. -->

# BillingGroups — operations

Accessor: `client.BillingGroups` · Source: `src/AmazonIotDeviceManagement/Api/BillingGroups.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddThingToBillingGroup

- **Auth**: `options.Hmac`
- **Signature**: `AddThingToBillingGroup(AddThingToBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AddThingToBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddThingToBillingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/AddThingToBillingGroupRequest.cs` |
| `BillingGroupsAddThingToBillingGroupRequest` | `src/AmazonIotDeviceManagement/Models/BillingGroupsAddThingToBillingGroupRequest.cs` |
| `AddThingToBillingGroupError` | `src/AmazonIotDeviceManagement/Errors/AddThingToBillingGroupError.cs` |

### CreateBillingGroup

- **Auth**: `options.Hmac`
- **Signature**: `CreateBillingGroup(CreateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`, `Body`
- **Returns**: `CreateBillingGroupResponse`
- **Error**: `ApiException<CreateBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBillingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/CreateBillingGroupRequest.cs` |
| `BillingGroupsRequest` | `src/AmazonIotDeviceManagement/Models/BillingGroupsRequest.cs` |
| `CreateBillingGroupResponse` | `src/AmazonIotDeviceManagement/Models/CreateBillingGroupResponse.cs` |
| `CreateBillingGroupError` | `src/AmazonIotDeviceManagement/Errors/CreateBillingGroupError.cs` |

### DeleteBillingGroup

- **Auth**: `options.Hmac`
- **Signature**: `DeleteBillingGroup(DeleteBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBillingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/DeleteBillingGroupRequest.cs` |
| `DeleteBillingGroupError` | `src/AmazonIotDeviceManagement/Errors/DeleteBillingGroupError.cs` |

### DescribeBillingGroup

- **Auth**: `options.Hmac`
- **Signature**: `DescribeBillingGroup(DescribeBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Returns**: `DescribeBillingGroupResponse`
- **Error**: `ApiException<DescribeBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBillingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/DescribeBillingGroupRequest.cs` |
| `DescribeBillingGroupResponse` | `src/AmazonIotDeviceManagement/Models/DescribeBillingGroupResponse.cs` |
| `DescribeBillingGroupError` | `src/AmazonIotDeviceManagement/Errors/DescribeBillingGroupError.cs` |

### ListBillingGroups

- **Auth**: `options.Hmac`
- **Signature**: `ListBillingGroups(ListBillingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `namePrefixFilter` ← `NamePrefixFilter`
- **Returns**: `ListBillingGroupsResponse`
- **Error**: `ApiException<ListBillingGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBillingGroupsRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/ListBillingGroupsRequest.cs` |
| `ListBillingGroupsResponse` | `src/AmazonIotDeviceManagement/Models/ListBillingGroupsResponse.cs` |
| `ListBillingGroupsError` | `src/AmazonIotDeviceManagement/Errors/ListBillingGroupsError.cs` |

### ListThingsInBillingGroup

- **Auth**: `options.Hmac`
- **Signature**: `ListThingsInBillingGroup(ListThingsInBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingsInBillingGroupResponse`
- **Error**: `ApiException<ListThingsInBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsInBillingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/ListThingsInBillingGroupRequest.cs` |
| `ListThingsInBillingGroupResponse` | `src/AmazonIotDeviceManagement/Models/ListThingsInBillingGroupResponse.cs` |
| `ListThingsInBillingGroupError` | `src/AmazonIotDeviceManagement/Errors/ListThingsInBillingGroupError.cs` |

### RemoveThingFromBillingGroup

- **Auth**: `options.Hmac`
- **Signature**: `RemoveThingFromBillingGroup(RemoveThingFromBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RemoveThingFromBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveThingFromBillingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/RemoveThingFromBillingGroupRequest.cs` |
| `BillingGroupsRemoveThingFromBillingGroupRequest` | `src/AmazonIotDeviceManagement/Models/BillingGroupsRemoveThingFromBillingGroupRequest.cs` |
| `RemoveThingFromBillingGroupError` | `src/AmazonIotDeviceManagement/Errors/RemoveThingFromBillingGroupError.cs` |

### UpdateBillingGroup

- **Auth**: `options.Hmac`
- **Signature**: `UpdateBillingGroup(UpdateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BillingGroupName`, `Body`
- **Returns**: `UpdateBillingGroupResponse`
- **Error**: `ApiException<UpdateBillingGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBillingGroupRequest` | `src/AmazonIotDeviceManagement/Requests/BillingGroups/UpdateBillingGroupRequest.cs` |
| `BillingGroupsRequestUpdateBillingGroup` | `src/AmazonIotDeviceManagement/Models/BillingGroupsRequestUpdateBillingGroup.cs` |
| `UpdateBillingGroupResponse` | `src/AmazonIotDeviceManagement/Models/UpdateBillingGroupResponse.cs` |
| `UpdateBillingGroupError` | `src/AmazonIotDeviceManagement/Errors/UpdateBillingGroupError.cs` |

