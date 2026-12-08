<!-- Generated file — do not edit; regenerated with the SDK. -->

# Untag — operations

Accessor: `client.Untag` · Source: `src/AmazonIotDeviceManagement/Api/Untag.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UntagResource

- **Auth**: `options.Hmac`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonIotDeviceManagement/Requests/Untag/UntagResourceRequest.cs` |
| `UntagRequest` | `src/AmazonIotDeviceManagement/Models/UntagRequest.cs` |
| `UntagResourceError` | `src/AmazonIotDeviceManagement/Errors/UntagResourceError.cs` |

