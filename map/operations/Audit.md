<!-- Generated file — do not edit; regenerated with the SDK. -->

# Audit — operations

Accessor: `client.Audit` · Source: `src/AmazonIotDeviceManagement/Api/Audit.cs` · 25 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelAuditMitigationActionsTask

- **Auth**: `options.Hmac`
- **Signature**: `CancelAuditMitigationActionsTask(CancelAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CancelAuditMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelAuditMitigationActionsTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/CancelAuditMitigationActionsTaskRequest.cs` |
| `CancelAuditMitigationActionsTaskError` | `src/AmazonIotDeviceManagement/Errors/CancelAuditMitigationActionsTaskError.cs` |

### CancelAuditTask

- **Auth**: `options.Hmac`
- **Signature**: `CancelAuditTask(CancelAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CancelAuditTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelAuditTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/CancelAuditTaskRequest.cs` |
| `CancelAuditTaskError` | `src/AmazonIotDeviceManagement/Errors/CancelAuditTaskError.cs` |

### CreateAuditSuppression

- **Auth**: `options.Hmac`
- **Signature**: `CreateAuditSuppression(CreateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CreateAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAuditSuppressionRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/CreateAuditSuppressionRequest.cs` |
| `AuditSuppressionsCreateRequest` | `src/AmazonIotDeviceManagement/Models/AuditSuppressionsCreateRequest.cs` |
| `CreateAuditSuppressionError` | `src/AmazonIotDeviceManagement/Errors/CreateAuditSuppressionError.cs` |

### CreateScheduledAudit

- **Auth**: `options.Hmac`
- **Signature**: `CreateScheduledAudit(CreateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`, `Body`
- **Returns**: `CreateScheduledAuditResponse`
- **Error**: `ApiException<CreateScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduledAuditRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/CreateScheduledAuditRequest.cs` |
| `AuditScheduledauditsRequest` | `src/AmazonIotDeviceManagement/Models/AuditScheduledauditsRequest.cs` |
| `CreateScheduledAuditResponse` | `src/AmazonIotDeviceManagement/Models/CreateScheduledAuditResponse.cs` |
| `CreateScheduledAuditError` | `src/AmazonIotDeviceManagement/Errors/CreateScheduledAuditError.cs` |

### DeleteAccountAuditConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `DeleteAccountAuditConfiguration(DeleteAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `deleteScheduledAudits` ← `DeleteScheduledAudits`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAccountAuditConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccountAuditConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DeleteAccountAuditConfigurationRequest.cs` |
| `DeleteAccountAuditConfigurationError` | `src/AmazonIotDeviceManagement/Errors/DeleteAccountAuditConfigurationError.cs` |

### DeleteAuditSuppression

- **Auth**: `options.Hmac`
- **Signature**: `DeleteAuditSuppression(DeleteAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAuditSuppressionRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DeleteAuditSuppressionRequest.cs` |
| `AuditSuppressionsDeleteRequest` | `src/AmazonIotDeviceManagement/Models/AuditSuppressionsDeleteRequest.cs` |
| `DeleteAuditSuppressionError` | `src/AmazonIotDeviceManagement/Errors/DeleteAuditSuppressionError.cs` |

### DeleteScheduledAudit

- **Auth**: `options.Hmac`
- **Signature**: `DeleteScheduledAudit(DeleteScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduledAuditRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DeleteScheduledAuditRequest.cs` |
| `DeleteScheduledAuditError` | `src/AmazonIotDeviceManagement/Errors/DeleteScheduledAuditError.cs` |

### DescribeAccountAuditConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `DescribeAccountAuditConfiguration(DescribeAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeAccountAuditConfigurationResponse`
- **Error**: `ApiException<DescribeAccountAuditConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountAuditConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DescribeAccountAuditConfigurationRequest.cs` |
| `DescribeAccountAuditConfigurationResponse` | `src/AmazonIotDeviceManagement/Models/DescribeAccountAuditConfigurationResponse.cs` |
| `DescribeAccountAuditConfigurationError` | `src/AmazonIotDeviceManagement/Errors/DescribeAccountAuditConfigurationError.cs` |

### DescribeAuditFinding

- **Auth**: `options.Hmac`
- **Signature**: `DescribeAuditFinding(DescribeAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FindingId`
- **Returns**: `DescribeAuditFindingResponse`
- **Error**: `ApiException<DescribeAuditFindingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditFindingRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditFindingRequest.cs` |
| `DescribeAuditFindingResponse` | `src/AmazonIotDeviceManagement/Models/DescribeAuditFindingResponse.cs` |
| `DescribeAuditFindingError` | `src/AmazonIotDeviceManagement/Errors/DescribeAuditFindingError.cs` |

### DescribeAuditMitigationActionsTask

- **Auth**: `options.Hmac`
- **Signature**: `DescribeAuditMitigationActionsTask(DescribeAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeAuditMitigationActionsTaskResponse`
- **Error**: `ApiException<DescribeAuditMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditMitigationActionsTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditMitigationActionsTaskRequest.cs` |
| `DescribeAuditMitigationActionsTaskResponse` | `src/AmazonIotDeviceManagement/Models/DescribeAuditMitigationActionsTaskResponse.cs` |
| `DescribeAuditMitigationActionsTaskError` | `src/AmazonIotDeviceManagement/Errors/DescribeAuditMitigationActionsTaskError.cs` |

### DescribeAuditSuppression

- **Auth**: `options.Hmac`
- **Signature**: `DescribeAuditSuppression(DescribeAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DescribeAuditSuppressionResponse`
- **Error**: `ApiException<DescribeAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditSuppressionRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditSuppressionRequest.cs` |
| `AuditSuppressionsDescribeRequest` | `src/AmazonIotDeviceManagement/Models/AuditSuppressionsDescribeRequest.cs` |
| `DescribeAuditSuppressionResponse` | `src/AmazonIotDeviceManagement/Models/DescribeAuditSuppressionResponse.cs` |
| `DescribeAuditSuppressionError` | `src/AmazonIotDeviceManagement/Errors/DescribeAuditSuppressionError.cs` |

### DescribeAuditTask

- **Auth**: `options.Hmac`
- **Signature**: `DescribeAuditTask(DescribeAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `DescribeAuditTaskResponse`
- **Error**: `ApiException<DescribeAuditTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuditTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditTaskRequest.cs` |
| `DescribeAuditTaskResponse` | `src/AmazonIotDeviceManagement/Models/DescribeAuditTaskResponse.cs` |
| `DescribeAuditTaskError` | `src/AmazonIotDeviceManagement/Errors/DescribeAuditTaskError.cs` |

### DescribeScheduledAudit

- **Auth**: `options.Hmac`
- **Signature**: `DescribeScheduledAudit(DescribeScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`
- **Returns**: `DescribeScheduledAuditResponse`
- **Error**: `ApiException<DescribeScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScheduledAuditRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/DescribeScheduledAuditRequest.cs` |
| `DescribeScheduledAuditResponse` | `src/AmazonIotDeviceManagement/Models/DescribeScheduledAuditResponse.cs` |
| `DescribeScheduledAuditError` | `src/AmazonIotDeviceManagement/Errors/DescribeScheduledAuditError.cs` |

### ListAuditFindings

- **Auth**: `options.Hmac`
- **Signature**: `ListAuditFindings(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAuditFindingsResponse`
- **Error**: `ApiException<ListAuditFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditFindingsRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/ListAuditFindingsRequest.cs` |
| `AuditFindingsRequest` | `src/AmazonIotDeviceManagement/Models/AuditFindingsRequest.cs` |
| `ListAuditFindingsResponse` | `src/AmazonIotDeviceManagement/Models/ListAuditFindingsResponse.cs` |
| `ListAuditFindingsError` | `src/AmazonIotDeviceManagement/Errors/ListAuditFindingsError.cs` |

### ListAuditMitigationActionsExecutions

- **Auth**: `options.Hmac`
- **Signature**: `ListAuditMitigationActionsExecutions(ListAuditMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `FindingId`
- **Query params (wire ← C#)**: `taskId` ← `TaskId`, `findingId` ← `FindingId`, `actionStatus` ← `ActionStatus`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAuditMitigationActionsExecutionsResponse`
- **Error**: `ApiException<ListAuditMitigationActionsExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditMitigationActionsExecutionsRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/ListAuditMitigationActionsExecutionsRequest.cs` |
| `AuditMitigationActionsExecutionStatus` | `src/AmazonIotDeviceManagement/Models/Enums/AuditMitigationActionsExecutionStatus.cs` |
| `ListAuditMitigationActionsExecutionsResponse` | `src/AmazonIotDeviceManagement/Models/ListAuditMitigationActionsExecutionsResponse.cs` |
| `ListAuditMitigationActionsExecutionsError` | `src/AmazonIotDeviceManagement/Errors/ListAuditMitigationActionsExecutionsError.cs` |

### ListAuditMitigationActionsTasks

- **Auth**: `options.Hmac`
- **Signature**: `ListAuditMitigationActionsTasks(ListAuditMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `auditTaskId` ← `AuditTaskId`, `findingId` ← `FindingId`, `taskStatus` ← `TaskStatus`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAuditMitigationActionsTasksResponse`
- **Error**: `ApiException<ListAuditMitigationActionsTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditMitigationActionsTasksRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/ListAuditMitigationActionsTasksRequest.cs` |
| `AuditMitigationActionsTaskStatus` | `src/AmazonIotDeviceManagement/Models/Enums/AuditMitigationActionsTaskStatus.cs` |
| `ListAuditMitigationActionsTasksResponse` | `src/AmazonIotDeviceManagement/Models/ListAuditMitigationActionsTasksResponse.cs` |
| `ListAuditMitigationActionsTasksError` | `src/AmazonIotDeviceManagement/Errors/ListAuditMitigationActionsTasksError.cs` |

### ListAuditSuppressions

- **Auth**: `options.Hmac`
- **Signature**: `ListAuditSuppressions(ListAuditSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAuditSuppressionsResponse`
- **Error**: `ApiException<ListAuditSuppressionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditSuppressionsRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/ListAuditSuppressionsRequest.cs` |
| `AuditSuppressionsListRequest` | `src/AmazonIotDeviceManagement/Models/AuditSuppressionsListRequest.cs` |
| `ListAuditSuppressionsResponse` | `src/AmazonIotDeviceManagement/Models/ListAuditSuppressionsResponse.cs` |
| `ListAuditSuppressionsError` | `src/AmazonIotDeviceManagement/Errors/ListAuditSuppressionsError.cs` |

### ListAuditTasks

- **Auth**: `options.Hmac`
- **Signature**: `ListAuditTasks(ListAuditTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `taskType` ← `TaskType`, `taskStatus` ← `TaskStatus`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAuditTasksResponse`
- **Error**: `ApiException<ListAuditTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditTasksRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/ListAuditTasksRequest.cs` |
| `AuditTaskType` | `src/AmazonIotDeviceManagement/Models/Enums/AuditTaskType.cs` |
| `AuditMitigationActionsTaskStatus` | `src/AmazonIotDeviceManagement/Models/Enums/AuditMitigationActionsTaskStatus.cs` |
| `ListAuditTasksResponse` | `src/AmazonIotDeviceManagement/Models/ListAuditTasksResponse.cs` |
| `ListAuditTasksError` | `src/AmazonIotDeviceManagement/Errors/ListAuditTasksError.cs` |

### ListRelatedResourcesForAuditFinding

- **Auth**: `options.Hmac`
- **Signature**: `ListRelatedResourcesForAuditFinding(ListRelatedResourcesForAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FindingId`
- **Query params (wire ← C#)**: `findingId` ← `FindingId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListRelatedResourcesForAuditFindingResponse`
- **Error**: `ApiException<ListRelatedResourcesForAuditFindingError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRelatedResourcesForAuditFindingRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/ListRelatedResourcesForAuditFindingRequest.cs` |
| `ListRelatedResourcesForAuditFindingResponse` | `src/AmazonIotDeviceManagement/Models/ListRelatedResourcesForAuditFindingResponse.cs` |
| `ListRelatedResourcesForAuditFindingError` | `src/AmazonIotDeviceManagement/Errors/ListRelatedResourcesForAuditFindingError.cs` |

### ListScheduledAudits

- **Auth**: `options.Hmac`
- **Signature**: `ListScheduledAudits(ListScheduledAuditsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListScheduledAuditsResponse`
- **Error**: `ApiException<ListScheduledAuditsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScheduledAuditsRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/ListScheduledAuditsRequest.cs` |
| `ListScheduledAuditsResponse` | `src/AmazonIotDeviceManagement/Models/ListScheduledAuditsResponse.cs` |
| `ListScheduledAuditsError` | `src/AmazonIotDeviceManagement/Errors/ListScheduledAuditsError.cs` |

### StartAuditMitigationActionsTask

- **Auth**: `options.Hmac`
- **Signature**: `StartAuditMitigationActionsTask(StartAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `Body`
- **Returns**: `StartAuditMitigationActionsTaskResponse`
- **Error**: `ApiException<StartAuditMitigationActionsTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAuditMitigationActionsTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/StartAuditMitigationActionsTaskRequest.cs` |
| `AuditMitigationactionsTasksRequest` | `src/AmazonIotDeviceManagement/Models/AuditMitigationactionsTasksRequest.cs` |
| `StartAuditMitigationActionsTaskResponse` | `src/AmazonIotDeviceManagement/Models/StartAuditMitigationActionsTaskResponse.cs` |
| `StartAuditMitigationActionsTaskError` | `src/AmazonIotDeviceManagement/Errors/StartAuditMitigationActionsTaskError.cs` |

### StartOnDemandAuditTask

- **Auth**: `options.Hmac`
- **Signature**: `StartOnDemandAuditTask(StartOnDemandAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `StartOnDemandAuditTaskResponse`
- **Error**: `ApiException<StartOnDemandAuditTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOnDemandAuditTaskRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/StartOnDemandAuditTaskRequest.cs` |
| `AuditTasksRequest` | `src/AmazonIotDeviceManagement/Models/AuditTasksRequest.cs` |
| `StartOnDemandAuditTaskResponse` | `src/AmazonIotDeviceManagement/Models/StartOnDemandAuditTaskResponse.cs` |
| `StartOnDemandAuditTaskError` | `src/AmazonIotDeviceManagement/Errors/StartOnDemandAuditTaskError.cs` |

### UpdateAccountAuditConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `UpdateAccountAuditConfiguration(UpdateAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateAccountAuditConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccountAuditConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/UpdateAccountAuditConfigurationRequest.cs` |
| `AuditConfigurationRequest` | `src/AmazonIotDeviceManagement/Models/AuditConfigurationRequest.cs` |
| `UpdateAccountAuditConfigurationError` | `src/AmazonIotDeviceManagement/Errors/UpdateAccountAuditConfigurationError.cs` |

### UpdateAuditSuppression

- **Auth**: `options.Hmac`
- **Signature**: `UpdateAuditSuppression(UpdateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateAuditSuppressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAuditSuppressionRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/UpdateAuditSuppressionRequest.cs` |
| `AuditSuppressionsUpdateRequest` | `src/AmazonIotDeviceManagement/Models/AuditSuppressionsUpdateRequest.cs` |
| `UpdateAuditSuppressionError` | `src/AmazonIotDeviceManagement/Errors/UpdateAuditSuppressionError.cs` |

### UpdateScheduledAudit

- **Auth**: `options.Hmac`
- **Signature**: `UpdateScheduledAudit(UpdateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScheduledAuditName`, `Body`
- **Returns**: `UpdateScheduledAuditResponse`
- **Error**: `ApiException<UpdateScheduledAuditError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduledAuditRequest` | `src/AmazonIotDeviceManagement/Requests/Audit/UpdateScheduledAuditRequest.cs` |
| `AuditScheduledauditsRequestUpdateScheduledAudit` | `src/AmazonIotDeviceManagement/Models/AuditScheduledauditsRequestUpdateScheduledAudit.cs` |
| `UpdateScheduledAuditResponse` | `src/AmazonIotDeviceManagement/Models/UpdateScheduledAuditResponse.cs` |
| `UpdateScheduledAuditError` | `src/AmazonIotDeviceManagement/Errors/UpdateScheduledAuditError.cs` |

