<!-- Generated file — do not edit; regenerated with the SDK. -->

# ManagedJobTemplates — operations

Accessor: `client.ManagedJobTemplates` · Source: `src/AmazonIotDeviceManagement/Api/ManagedJobTemplates.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeManagedJobTemplate

- **Auth**: `options.Hmac`
- **Signature**: `DescribeManagedJobTemplate(DescribeManagedJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TemplateName`
- **Query params (wire ← C#)**: `templateVersion` ← `TemplateVersion`
- **Returns**: `DescribeManagedJobTemplateResponse`
- **Error**: `ApiException<DescribeManagedJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeManagedJobTemplateRequest` | `src/AmazonIotDeviceManagement/Requests/ManagedJobTemplates/DescribeManagedJobTemplateRequest.cs` |
| `DescribeManagedJobTemplateResponse` | `src/AmazonIotDeviceManagement/Models/DescribeManagedJobTemplateResponse.cs` |
| `DescribeManagedJobTemplateError` | `src/AmazonIotDeviceManagement/Errors/DescribeManagedJobTemplateError.cs` |

### ListManagedJobTemplates

- **Auth**: `options.Hmac`
- **Signature**: `ListManagedJobTemplates(ListManagedJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `templateName` ← `TemplateName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListManagedJobTemplatesResponse`
- **Error**: `ApiException<ListManagedJobTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListManagedJobTemplatesRequest` | `src/AmazonIotDeviceManagement/Requests/ManagedJobTemplates/ListManagedJobTemplatesRequest.cs` |
| `ListManagedJobTemplatesResponse` | `src/AmazonIotDeviceManagement/Models/ListManagedJobTemplatesResponse.cs` |
| `ListManagedJobTemplatesError` | `src/AmazonIotDeviceManagement/Errors/ListManagedJobTemplatesError.cs` |

