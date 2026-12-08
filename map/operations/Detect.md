<!-- Generated file — do not edit; regenerated with the SDK. -->

# Detect — operations

Accessor: `client.Detect` · Source: `src/AmazonIotDeviceManagement/Api/Detect.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelDetectMitigationActionsTask

- **Auth**: `options.Hmac`
- **Signature**: `CancelDetectMitigationActionsTask(CancelDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CancelDetectMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelDetectMitigationActionsTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Detect/CancelDetectMitigationActionsTaskRequest.cs` |
| `CancelDetectMitigationActionsTaskError` | `src/AmazonIotDeviceManagement/Errors/CancelDetectMitigationActionsTaskError.cs` |

### DescribeDetectMitigationActionsTask

- **Auth**: `options.Hmac`
- **Signature**: `DescribeDetectMitigationActionsTask(DescribeDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeDetectMitigationActionsTaskResponse`
- **Error**: `ApiException<DescribeDetectMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDetectMitigationActionsTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Detect/DescribeDetectMitigationActionsTaskRequest.cs` |
| `DescribeDetectMitigationActionsTaskResponse` | `src/AmazonIotDeviceManagement/Models/DescribeDetectMitigationActionsTaskResponse.cs` |
| `DescribeDetectMitigationActionsTaskError` | `src/AmazonIotDeviceManagement/Errors/DescribeDetectMitigationActionsTaskError.cs` |

### ListDetectMitigationActionsExecutions

- **Auth**: `options.Hmac`
- **Signature**: `ListDetectMitigationActionsExecutions(ListDetectMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `taskId` ← `TaskId`, `violationId` ← `ViolationId`, `thingName` ← `ThingName`, `startTime` ← `StartTime`, `endTime` ← `EndTime`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDetectMitigationActionsExecutionsResponse`
- **Error**: `ApiException<ListDetectMitigationActionsExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDetectMitigationActionsExecutionsRequest` | `src/AmazonIotDeviceManagement/Requests/Detect/ListDetectMitigationActionsExecutionsRequest.cs` |
| `ListDetectMitigationActionsExecutionsResponse` | `src/AmazonIotDeviceManagement/Models/ListDetectMitigationActionsExecutionsResponse.cs` |
| `ListDetectMitigationActionsExecutionsError` | `src/AmazonIotDeviceManagement/Errors/ListDetectMitigationActionsExecutionsError.cs` |

### ListDetectMitigationActionsTasks

- **Auth**: `options.Hmac`
- **Signature**: `ListDetectMitigationActionsTasks(ListDetectMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDetectMitigationActionsTasksResponse`
- **Error**: `ApiException<ListDetectMitigationActionsTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDetectMitigationActionsTasksRequest` | `src/AmazonIotDeviceManagement/Requests/Detect/ListDetectMitigationActionsTasksRequest.cs` |
| `ListDetectMitigationActionsTasksResponse` | `src/AmazonIotDeviceManagement/Models/ListDetectMitigationActionsTasksResponse.cs` |
| `ListDetectMitigationActionsTasksError` | `src/AmazonIotDeviceManagement/Errors/ListDetectMitigationActionsTasksError.cs` |

### StartDetectMitigationActionsTask

- **Auth**: `options.Hmac`
- **Signature**: `StartDetectMitigationActionsTask(StartDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `Body`
- **Returns**: `StartDetectMitigationActionsTaskResponse`
- **Error**: `ApiException<StartDetectMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDetectMitigationActionsTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Detect/StartDetectMitigationActionsTaskRequest.cs` |
| `DetectMitigationactionsTasksRequest` | `src/AmazonIotDeviceManagement/Models/DetectMitigationactionsTasksRequest.cs` |
| `StartDetectMitigationActionsTaskResponse` | `src/AmazonIotDeviceManagement/Models/StartDetectMitigationActionsTaskResponse.cs` |
| `StartDetectMitigationActionsTaskError` | `src/AmazonIotDeviceManagement/Errors/StartDetectMitigationActionsTaskError.cs` |

