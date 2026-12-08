<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonIotDeviceManagement/Api/Jobs.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateTargetsWithJob

- **Auth**: `options.Hmac`
- **Signature**: `AssociateTargetsWithJob(AssociateTargetsWithJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Query params (wire ← C#)**: `namespaceId` ← `NamespaceId`
- **Returns**: `AssociateTargetsWithJobResponse`
- **Error**: `ApiException<AssociateTargetsWithJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateTargetsWithJobRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/AssociateTargetsWithJobRequest.cs` |
| `JobsTargetsRequest` | `src/AmazonIotDeviceManagement/Models/JobsTargetsRequest.cs` |
| `AssociateTargetsWithJobResponse` | `src/AmazonIotDeviceManagement/Models/AssociateTargetsWithJobResponse.cs` |
| `AssociateTargetsWithJobError` | `src/AmazonIotDeviceManagement/Errors/AssociateTargetsWithJobError.cs` |

### CancelJob

- **Auth**: `options.Hmac`
- **Signature**: `CancelJob(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `CancelJobResponse`
- **Error**: `ApiException<CancelJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelJobRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/CancelJobRequest.cs` |
| `JobsCancelRequest` | `src/AmazonIotDeviceManagement/Models/JobsCancelRequest.cs` |
| `CancelJobResponse` | `src/AmazonIotDeviceManagement/Models/CancelJobResponse.cs` |
| `CancelJobError` | `src/AmazonIotDeviceManagement/Errors/CancelJobError.cs` |

### CreateJob

- **Auth**: `options.Hmac`
- **Signature**: `CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Returns**: `CreateJobResponse`
- **Error**: `ApiException<CreateJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateJobRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/CreateJobRequest.cs` |
| `JobsRequest` | `src/AmazonIotDeviceManagement/Models/JobsRequest.cs` |
| `CreateJobResponse` | `src/AmazonIotDeviceManagement/Models/CreateJobResponse.cs` |
| `CreateJobError` | `src/AmazonIotDeviceManagement/Errors/CreateJobError.cs` |

### DeleteJob

- **Auth**: `options.Hmac`
- **Signature**: `DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `force` ← `Force`, `namespaceId` ← `NamespaceId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/DeleteJobRequest.cs` |
| `DeleteJobError` | `src/AmazonIotDeviceManagement/Errors/DeleteJobError.cs` |

### DescribeJob

- **Auth**: `options.Hmac`
- **Signature**: `DescribeJob(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `DescribeJobResponse`
- **Error**: `ApiException<DescribeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/DescribeJobRequest.cs` |
| `DescribeJobResponse` | `src/AmazonIotDeviceManagement/Models/DescribeJobResponse.cs` |
| `DescribeJobError` | `src/AmazonIotDeviceManagement/Errors/DescribeJobError.cs` |

### GetJobDocument

- **Auth**: `options.Hmac`
- **Signature**: `GetJobDocument(GetJobDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `GetJobDocumentResponse`
- **Error**: `ApiException<GetJobDocumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobDocumentRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/GetJobDocumentRequest.cs` |
| `GetJobDocumentResponse` | `src/AmazonIotDeviceManagement/Models/GetJobDocumentResponse.cs` |
| `GetJobDocumentError` | `src/AmazonIotDeviceManagement/Errors/GetJobDocumentError.cs` |

### ListJobExecutionsForJob

- **Auth**: `options.Hmac`
- **Signature**: `ListJobExecutionsForJob(ListJobExecutionsForJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Query params (wire ← C#)**: `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobExecutionsForJobResponse`
- **Error**: `ApiException<ListJobExecutionsForJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobExecutionsForJobRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/ListJobExecutionsForJobRequest.cs` |
| `JobExecutionStatus` | `src/AmazonIotDeviceManagement/Models/Enums/JobExecutionStatus.cs` |
| `ListJobExecutionsForJobResponse` | `src/AmazonIotDeviceManagement/Models/ListJobExecutionsForJobResponse.cs` |
| `ListJobExecutionsForJobError` | `src/AmazonIotDeviceManagement/Errors/ListJobExecutionsForJobError.cs` |

### ListJobs

- **Auth**: `options.Hmac`
- **Signature**: `ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `targetSelection` ← `TargetSelection`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `thingGroupName` ← `ThingGroupName`, `thingGroupId` ← `ThingGroupId`, `namespaceId` ← `NamespaceId`
- **Returns**: `ListJobsResponse`
- **Error**: `ApiException<ListJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobsRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/ListJobsRequest.cs` |
| `JobStatus` | `src/AmazonIotDeviceManagement/Models/Enums/JobStatus.cs` |
| `TargetSelection` | `src/AmazonIotDeviceManagement/Models/Enums/TargetSelection.cs` |
| `ListJobsResponse` | `src/AmazonIotDeviceManagement/Models/ListJobsResponse.cs` |
| `ListJobsError` | `src/AmazonIotDeviceManagement/Errors/ListJobsError.cs` |

### UpdateJob

- **Auth**: `options.Hmac`
- **Signature**: `UpdateJob(UpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`, `Body`
- **Query params (wire ← C#)**: `namespaceId` ← `NamespaceId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateJobRequest` | `src/AmazonIotDeviceManagement/Requests/Jobs/UpdateJobRequest.cs` |
| `JobsRequestUpdateJob` | `src/AmazonIotDeviceManagement/Models/JobsRequestUpdateJob.cs` |
| `UpdateJobError` | `src/AmazonIotDeviceManagement/Errors/UpdateJobError.cs` |

