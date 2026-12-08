<!-- Generated file — do not edit; regenerated with the SDK. -->

# AttachedPolicies — operations

Accessor: `client.AttachedPolicies` · Source: `src/AmazonIotDeviceManagement/Api/AttachedPolicies.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAttachedPolicies

- **Auth**: `options.Hmac`
- **Signature**: `ListAttachedPolicies(ListAttachedPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Target`
- **Query params (wire ← C#)**: `recursive` ← `Recursive`, `marker` ← `Marker`, `pageSize` ← `PageSize`
- **Returns**: `ListAttachedPoliciesResponse`
- **Error**: `ApiException<ListAttachedPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachedPoliciesRequest` | `src/AmazonIotDeviceManagement/Requests/AttachedPolicies/ListAttachedPoliciesRequest.cs` |
| `ListAttachedPoliciesResponse` | `src/AmazonIotDeviceManagement/Models/ListAttachedPoliciesResponse.cs` |
| `ListAttachedPoliciesError` | `src/AmazonIotDeviceManagement/Errors/ListAttachedPoliciesError.cs` |

