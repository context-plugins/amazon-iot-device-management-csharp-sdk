<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProvisioningTemplates — operations

Accessor: `client.ProvisioningTemplates` · Source: `src/AmazonIotDeviceManagement/Api/ProvisioningTemplates.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProvisioningClaim

- **Auth**: `options.Hmac`
- **Signature**: `CreateProvisioningClaim(CreateProvisioningClaimRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Returns**: `CreateProvisioningClaimResponse`
- **Error**: `ApiException<CreateProvisioningClaimError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisioningClaimRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/CreateProvisioningClaimRequest.cs` |
| `CreateProvisioningClaimResponse` | `src/AmazonIotDeviceManagement/Models/CreateProvisioningClaimResponse.cs` |
| `CreateProvisioningClaimError` | `src/AmazonIotDeviceManagement/Errors/CreateProvisioningClaimError.cs` |

### CreateProvisioningTemplate

- **Auth**: `options.Hmac`
- **Signature**: `CreateProvisioningTemplate(CreateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateProvisioningTemplateResponse`
- **Error**: `ApiException<CreateProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisioningTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/CreateProvisioningTemplateRequest.cs` |
| `ProvisioningTemplatesRequest` | `src/AmazonIotDeviceManagement/Models/ProvisioningTemplatesRequest.cs` |
| `CreateProvisioningTemplateResponse` | `src/AmazonIotDeviceManagement/Models/CreateProvisioningTemplateResponse.cs` |
| `CreateProvisioningTemplateError` | `src/AmazonIotDeviceManagement/Errors/CreateProvisioningTemplateError.cs` |

### CreateProvisioningTemplateVersion

- **Auth**: `options.Hmac`
- **Signature**: `CreateProvisioningTemplateVersion(CreateProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `Body`
- **Query params (wire ← C#)**: `setAsDefault` ← `SetAsDefault`
- **Returns**: `CreateProvisioningTemplateVersionResponse`
- **Error**: `ApiException<CreateProvisioningTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProvisioningTemplateVersionRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/CreateProvisioningTemplateVersionRequest.cs` |
| `ProvisioningTemplatesVersionsRequest` | `src/AmazonIotDeviceManagement/Models/ProvisioningTemplatesVersionsRequest.cs` |
| `CreateProvisioningTemplateVersionResponse` | `src/AmazonIotDeviceManagement/Models/CreateProvisioningTemplateVersionResponse.cs` |
| `CreateProvisioningTemplateVersionError` | `src/AmazonIotDeviceManagement/Errors/CreateProvisioningTemplateVersionError.cs` |

### DeleteProvisioningTemplate

- **Auth**: `options.Hmac`
- **Signature**: `DeleteProvisioningTemplate(DeleteProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProvisioningTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DeleteProvisioningTemplateRequest.cs` |
| `DeleteProvisioningTemplateError` | `src/AmazonIotDeviceManagement/Errors/DeleteProvisioningTemplateError.cs` |

### DeleteProvisioningTemplateVersion

- **Auth**: `options.Hmac`
- **Signature**: `DeleteProvisioningTemplateVersion(DeleteProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `VersionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteProvisioningTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProvisioningTemplateVersionRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DeleteProvisioningTemplateVersionRequest.cs` |
| `DeleteProvisioningTemplateVersionError` | `src/AmazonIotDeviceManagement/Errors/DeleteProvisioningTemplateVersionError.cs` |

### DescribeProvisioningTemplate

- **Auth**: `options.Hmac`
- **Signature**: `DescribeProvisioningTemplate(DescribeProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Returns**: `DescribeProvisioningTemplateResponse`
- **Error**: `ApiException<DescribeProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProvisioningTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DescribeProvisioningTemplateRequest.cs` |
| `DescribeProvisioningTemplateResponse` | `src/AmazonIotDeviceManagement/Models/DescribeProvisioningTemplateResponse.cs` |
| `DescribeProvisioningTemplateError` | `src/AmazonIotDeviceManagement/Errors/DescribeProvisioningTemplateError.cs` |

### DescribeProvisioningTemplateVersion

- **Auth**: `options.Hmac`
- **Signature**: `DescribeProvisioningTemplateVersion(DescribeProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `VersionId`
- **Returns**: `DescribeProvisioningTemplateVersionResponse`
- **Error**: `ApiException<DescribeProvisioningTemplateVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProvisioningTemplateVersionRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DescribeProvisioningTemplateVersionRequest.cs` |
| `DescribeProvisioningTemplateVersionResponse` | `src/AmazonIotDeviceManagement/Models/DescribeProvisioningTemplateVersionResponse.cs` |
| `DescribeProvisioningTemplateVersionError` | `src/AmazonIotDeviceManagement/Errors/DescribeProvisioningTemplateVersionError.cs` |

### ListProvisioningTemplateVersions

- **Auth**: `options.Hmac`
- **Signature**: `ListProvisioningTemplateVersions(ListProvisioningTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProvisioningTemplateVersionsResponse`
- **Error**: `ApiException<ListProvisioningTemplateVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProvisioningTemplateVersionsRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/ListProvisioningTemplateVersionsRequest.cs` |
| `ListProvisioningTemplateVersionsResponse` | `src/AmazonIotDeviceManagement/Models/ListProvisioningTemplateVersionsResponse.cs` |
| `ListProvisioningTemplateVersionsError` | `src/AmazonIotDeviceManagement/Errors/ListProvisioningTemplateVersionsError.cs` |

### ListProvisioningTemplates

- **Auth**: `options.Hmac`
- **Signature**: `ListProvisioningTemplates(ListProvisioningTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListProvisioningTemplatesResponse`
- **Error**: `ApiException<ListProvisioningTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProvisioningTemplatesRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/ListProvisioningTemplatesRequest.cs` |
| `ListProvisioningTemplatesResponse` | `src/AmazonIotDeviceManagement/Models/ListProvisioningTemplatesResponse.cs` |
| `ListProvisioningTemplatesError` | `src/AmazonIotDeviceManagement/Errors/ListProvisioningTemplatesError.cs` |

### UpdateProvisioningTemplate

- **Auth**: `options.Hmac`
- **Signature**: `UpdateProvisioningTemplate(UpdateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateProvisioningTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProvisioningTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/UpdateProvisioningTemplateRequest.cs` |
| `ProvisioningTemplatesRequestUpdateProvisioningTemplate` | `src/AmazonIotDeviceManagement/Models/ProvisioningTemplatesRequestUpdateProvisioningTemplate.cs` |
| `UpdateProvisioningTemplateError` | `src/AmazonIotDeviceManagement/Errors/UpdateProvisioningTemplateError.cs` |

