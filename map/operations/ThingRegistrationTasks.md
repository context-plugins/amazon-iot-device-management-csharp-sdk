<!-- Generated file — do not edit; regenerated with the SDK. -->

# ThingRegistrationTasks — operations

Accessor: `client.ThingRegistrationTasks` · Source: `src/AmazonIotDeviceManagement/Api/ThingRegistrationTasks.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeThingRegistrationTask

- **Auth**: `options.Hmac`
- **Signature**: `DescribeThingRegistrationTask(DescribeThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeThingRegistrationTaskResponse`
- **Error**: `ApiException<DescribeThingRegistrationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThingRegistrationTaskRequest` | `src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/DescribeThingRegistrationTaskRequest.cs` |
| `DescribeThingRegistrationTaskResponse` | `src/AmazonIotDeviceManagement/Models/DescribeThingRegistrationTaskResponse.cs` |
| `DescribeThingRegistrationTaskError` | `src/AmazonIotDeviceManagement/Errors/DescribeThingRegistrationTaskError.cs` |

### ListThingRegistrationTaskReports

- **Auth**: `options.Hmac`
- **Signature**: `ListThingRegistrationTaskReports(ListThingRegistrationTaskReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `ReportType`
- **Query params (wire ← C#)**: `reportType` ← `ReportType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListThingRegistrationTaskReportsResponse`
- **Error**: `ApiException<ListThingRegistrationTaskReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingRegistrationTaskReportsRequest` | `src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/ListThingRegistrationTaskReportsRequest.cs` |
| `ReportType` | `src/AmazonIotDeviceManagement/Models/Enums/ReportType.cs` |
| `ListThingRegistrationTaskReportsResponse` | `src/AmazonIotDeviceManagement/Models/ListThingRegistrationTaskReportsResponse.cs` |
| `ListThingRegistrationTaskReportsError` | `src/AmazonIotDeviceManagement/Errors/ListThingRegistrationTaskReportsError.cs` |

### ListThingRegistrationTasks

- **Auth**: `options.Hmac`
- **Signature**: `ListThingRegistrationTasks(ListThingRegistrationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `status` ← `Status`
- **Returns**: `ListThingRegistrationTasksResponse`
- **Error**: `ApiException<ListThingRegistrationTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingRegistrationTasksRequest` | `src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/ListThingRegistrationTasksRequest.cs` |
| `StatusAwsIoTThingRegistrationTasksApi` | `src/AmazonIotDeviceManagement/Models/Enums/StatusAwsIoTThingRegistrationTasksApi.cs` |
| `ListThingRegistrationTasksResponse` | `src/AmazonIotDeviceManagement/Models/ListThingRegistrationTasksResponse.cs` |
| `ListThingRegistrationTasksError` | `src/AmazonIotDeviceManagement/Errors/ListThingRegistrationTasksError.cs` |

### StartThingRegistrationTask

- **Auth**: `options.Hmac`
- **Signature**: `StartThingRegistrationTask(StartThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `StartThingRegistrationTaskResponse`
- **Error**: `ApiException<StartThingRegistrationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartThingRegistrationTaskRequest` | `src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/StartThingRegistrationTaskRequest.cs` |
| `ThingRegistrationTasksRequest` | `src/AmazonIotDeviceManagement/Models/ThingRegistrationTasksRequest.cs` |
| `StartThingRegistrationTaskResponse` | `src/AmazonIotDeviceManagement/Models/StartThingRegistrationTaskResponse.cs` |
| `StartThingRegistrationTaskError` | `src/AmazonIotDeviceManagement/Errors/StartThingRegistrationTaskError.cs` |

### StopThingRegistrationTask

- **Auth**: `options.Hmac`
- **Signature**: `StopThingRegistrationTask(StopThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<StopThingRegistrationTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopThingRegistrationTaskRequest` | `src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/StopThingRegistrationTaskRequest.cs` |
| `StopThingRegistrationTaskError` | `src/AmazonIotDeviceManagement/Errors/StopThingRegistrationTaskError.cs` |

