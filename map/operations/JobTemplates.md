<!-- Generated file — do not edit; regenerated with the SDK. -->

# JobTemplates — operations

Accessor: `client.JobTemplates` · Source: `src/AmazonIotDeviceManagement/Api/JobTemplates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateJobTemplate

- **Auth**: `options.Hmac`
- **Signature**: `CreateJobTemplate(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobTemplateId`, `Body`
- **Returns**: `CreateJobTemplateResponse`
- **Error**: `ApiException<CreateJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateJobTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/JobTemplates/CreateJobTemplateRequest.cs` |
| `JobTemplatesRequest` | `src/AmazonIotDeviceManagement/Models/JobTemplatesRequest.cs` |
| `CreateJobTemplateResponse` | `src/AmazonIotDeviceManagement/Models/CreateJobTemplateResponse.cs` |
| `CreateJobTemplateError` | `src/AmazonIotDeviceManagement/Errors/CreateJobTemplateError.cs` |

### DeleteJobTemplate

- **Auth**: `options.Hmac`
- **Signature**: `DeleteJobTemplate(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobTemplateId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/JobTemplates/DeleteJobTemplateRequest.cs` |
| `DeleteJobTemplateError` | `src/AmazonIotDeviceManagement/Errors/DeleteJobTemplateError.cs` |

### DescribeJobTemplate

- **Auth**: `options.Hmac`
- **Signature**: `DescribeJobTemplate(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobTemplateId`
- **Returns**: `DescribeJobTemplateResponse`
- **Error**: `ApiException<DescribeJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/JobTemplates/DescribeJobTemplateRequest.cs` |
| `DescribeJobTemplateResponse` | `src/AmazonIotDeviceManagement/Models/DescribeJobTemplateResponse.cs` |
| `DescribeJobTemplateError` | `src/AmazonIotDeviceManagement/Errors/DescribeJobTemplateError.cs` |

### ListJobTemplates

- **Auth**: `options.Hmac`
- **Signature**: `ListJobTemplates(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobTemplatesResponse`
- **Error**: `ApiException<ListJobTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobTemplatesRequest` | `src/AmazonIotDeviceManagement/Requests/JobTemplates/ListJobTemplatesRequest.cs` |
| `ListJobTemplatesResponse` | `src/AmazonIotDeviceManagement/Models/ListJobTemplatesResponse.cs` |
| `ListJobTemplatesError` | `src/AmazonIotDeviceManagement/Errors/ListJobTemplatesError.cs` |

