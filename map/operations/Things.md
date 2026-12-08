<!-- Generated file — do not edit; regenerated with the SDK. -->

# Things — operations

Accessor: `client.Things` · Source: `src/AmazonIotDeviceManagement/Api/Things.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachThingPrincipal

- **Auth**: `options.Hmac`
- **Signature**: `AttachThingPrincipal(AttachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `XAmznPrincipal`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AttachThingPrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachThingPrincipalRequest` | `src/AmazonIotDeviceManagement/Requests/Things/AttachThingPrincipalRequest.cs` |
| `AttachThingPrincipalError` | `src/AmazonIotDeviceManagement/Errors/AttachThingPrincipalError.cs` |

### CancelJobExecution

- **Auth**: `options.Hmac`
- **Signature**: `CancelJobExecution(CancelJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`, `Body`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelJobExecutionRequest` | `src/AmazonIotDeviceManagement/Requests/Things/CancelJobExecutionRequest.cs` |
| `ThingsJobsCancelRequest` | `src/AmazonIotDeviceManagement/Models/ThingsJobsCancelRequest.cs` |
| `CancelJobExecutionError` | `src/AmazonIotDeviceManagement/Errors/CancelJobExecutionError.cs` |

### CreateThing

- **Auth**: `options.Hmac`
- **Signature**: `CreateThing(CreateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `Body`
- **Returns**: `CreateThingResponse`
- **Error**: `ApiException<CreateThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThingRequest` | `src/AmazonIotDeviceManagement/Requests/Things/CreateThingRequest.cs` |
| `ThingsRequest` | `src/AmazonIotDeviceManagement/Models/ThingsRequest.cs` |
| `CreateThingResponse` | `src/AmazonIotDeviceManagement/Models/CreateThingResponse.cs` |
| `CreateThingError` | `src/AmazonIotDeviceManagement/Errors/CreateThingError.cs` |

### DeleteJobExecution

- **Auth**: `options.Hmac`
- **Signature**: `DeleteJobExecution(DeleteJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`, `ExecutionNumber`
- **Query params (wire ← C#)**: `force` ← `Force`, `namespaceId` ← `NamespaceId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobExecutionRequest` | `src/AmazonIotDeviceManagement/Requests/Things/DeleteJobExecutionRequest.cs` |
| `DeleteJobExecutionError` | `src/AmazonIotDeviceManagement/Errors/DeleteJobExecutionError.cs` |

### DeleteThing

- **Auth**: `options.Hmac`
- **Signature**: `DeleteThing(DeleteThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThingRequest` | `src/AmazonIotDeviceManagement/Requests/Things/DeleteThingRequest.cs` |
| `DeleteThingError` | `src/AmazonIotDeviceManagement/Errors/DeleteThingError.cs` |

### DescribeJobExecution

- **Auth**: `options.Hmac`
- **Signature**: `DescribeJobExecution(DescribeJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `ThingName`
- **Query params (wire ← C#)**: `executionNumber` ← `ExecutionNumber`
- **Returns**: `DescribeJobExecutionResponse`
- **Error**: `ApiException<DescribeJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobExecutionRequest` | `src/AmazonIotDeviceManagement/Requests/Things/DescribeJobExecutionRequest.cs` |
| `DescribeJobExecutionResponse` | `src/AmazonIotDeviceManagement/Models/DescribeJobExecutionResponse.cs` |
| `DescribeJobExecutionError` | `src/AmazonIotDeviceManagement/Errors/DescribeJobExecutionError.cs` |

### DescribeThing

- **Auth**: `options.Hmac`
- **Signature**: `DescribeThing(DescribeThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Returns**: `DescribeThingResponse`
- **Error**: `ApiException<DescribeThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThingRequest` | `src/AmazonIotDeviceManagement/Requests/Things/DescribeThingRequest.cs` |
| `DescribeThingResponse` | `src/AmazonIotDeviceManagement/Models/DescribeThingResponse.cs` |
| `DescribeThingError` | `src/AmazonIotDeviceManagement/Errors/DescribeThingError.cs` |

### DetachThingPrincipal

- **Auth**: `options.Hmac`
- **Signature**: `DetachThingPrincipal(DetachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `XAmznPrincipal`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DetachThingPrincipalError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachThingPrincipalRequest` | `src/AmazonIotDeviceManagement/Requests/Things/DetachThingPrincipalRequest.cs` |
| `DetachThingPrincipalError` | `src/AmazonIotDeviceManagement/Errors/DetachThingPrincipalError.cs` |

### ListJobExecutionsForThing

- **Auth**: `options.Hmac`
- **Signature**: `ListJobExecutionsForThing(ListJobExecutionsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `status` ← `Status`, `namespaceId` ← `NamespaceId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `jobId` ← `JobId`
- **Returns**: `ListJobExecutionsForThingResponse`
- **Error**: `ApiException<ListJobExecutionsForThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobExecutionsForThingRequest` | `src/AmazonIotDeviceManagement/Requests/Things/ListJobExecutionsForThingRequest.cs` |
| `JobExecutionStatus` | `src/AmazonIotDeviceManagement/Models/Enums/JobExecutionStatus.cs` |
| `ListJobExecutionsForThingResponse` | `src/AmazonIotDeviceManagement/Models/ListJobExecutionsForThingResponse.cs` |
| `ListJobExecutionsForThingError` | `src/AmazonIotDeviceManagement/Errors/ListJobExecutionsForThingError.cs` |

### ListThingGroupsForThing

- **Auth**: `options.Hmac`
- **Signature**: `ListThingGroupsForThing(ListThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingGroupsForThingResponse`
- **Error**: `ApiException<ListThingGroupsForThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingGroupsForThingRequest` | `src/AmazonIotDeviceManagement/Requests/Things/ListThingGroupsForThingRequest.cs` |
| `ListThingGroupsForThingResponse` | `src/AmazonIotDeviceManagement/Models/ListThingGroupsForThingResponse.cs` |
| `ListThingGroupsForThingError` | `src/AmazonIotDeviceManagement/Errors/ListThingGroupsForThingError.cs` |

### ListThingPrincipals

- **Auth**: `options.Hmac`
- **Signature**: `ListThingPrincipals(ListThingPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingPrincipalsResponse`
- **Error**: `ApiException<ListThingPrincipalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingPrincipalsRequest` | `src/AmazonIotDeviceManagement/Requests/Things/ListThingPrincipalsRequest.cs` |
| `ListThingPrincipalsResponse` | `src/AmazonIotDeviceManagement/Models/ListThingPrincipalsResponse.cs` |
| `ListThingPrincipalsError` | `src/AmazonIotDeviceManagement/Errors/ListThingPrincipalsError.cs` |

### ListThings

- **Auth**: `options.Hmac`
- **Signature**: `ListThings(ListThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `attributeName` ← `AttributeName`, `attributeValue` ← `AttributeValue`, `thingTypeName` ← `ThingTypeName`, `usePrefixAttributeValue` ← `UsePrefixAttributeValue`
- **Returns**: `ListThingsResponse`
- **Error**: `ApiException<ListThingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingsRequest` | `src/AmazonIotDeviceManagement/Requests/Things/ListThingsRequest.cs` |
| `ListThingsResponse` | `src/AmazonIotDeviceManagement/Models/ListThingsResponse.cs` |
| `ListThingsError` | `src/AmazonIotDeviceManagement/Errors/ListThingsError.cs` |

### RegisterThing

- **Auth**: `options.Hmac`
- **Signature**: `RegisterThing(RegisterThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RegisterThingResponse`
- **Error**: `ApiException<RegisterThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterThingRequest` | `src/AmazonIotDeviceManagement/Requests/Things/RegisterThingRequest.cs` |
| `ThingsRequestRegisterThing` | `src/AmazonIotDeviceManagement/Models/ThingsRequestRegisterThing.cs` |
| `RegisterThingResponse` | `src/AmazonIotDeviceManagement/Models/RegisterThingResponse.cs` |
| `RegisterThingError` | `src/AmazonIotDeviceManagement/Errors/RegisterThingError.cs` |

### UpdateThing

- **Auth**: `options.Hmac`
- **Signature**: `UpdateThing(UpdateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateThingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateThingRequest` | `src/AmazonIotDeviceManagement/Requests/Things/UpdateThingRequest.cs` |
| `ThingsRequestUpdateThing` | `src/AmazonIotDeviceManagement/Models/ThingsRequestUpdateThing.cs` |
| `UpdateThingError` | `src/AmazonIotDeviceManagement/Errors/UpdateThingError.cs` |

