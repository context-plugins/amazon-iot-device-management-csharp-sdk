<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonIotDeviceManagement/Api/Tags.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Hmac`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Query params (wire ← C#)**: `resourceArn` ← `ResourceArn`, `nextToken` ← `NextToken`
- **Returns**: `ListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonIotDeviceManagement/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonIotDeviceManagement/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonIotDeviceManagement/Errors/ListTagsForResourceError.cs` |

### TagResource

- **Auth**: `options.Hmac`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonIotDeviceManagement/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonIotDeviceManagement/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonIotDeviceManagement/Errors/TagResourceError.cs` |

