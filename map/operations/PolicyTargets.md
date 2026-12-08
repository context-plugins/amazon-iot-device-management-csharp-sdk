<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyTargets — operations

Accessor: `client.PolicyTargets` · Source: `src/AmazonIotDeviceManagement/Api/PolicyTargets.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTargetsForPolicy

- **Auth**: `options.Hmac`
- **Signature**: `ListTargetsForPolicy(ListTargetsForPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`
- **Returns**: `ListTargetsForPolicyResponse`
- **Error**: `ApiException<ListTargetsForPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTargetsForPolicyRequest` | `src/AmazonIotDeviceManagement/Requests/PolicyTargets/ListTargetsForPolicyRequest.cs` |
| `ListTargetsForPolicyResponse` | `src/AmazonIotDeviceManagement/Models/ListTargetsForPolicyResponse.cs` |
| `ListTargetsForPolicyError` | `src/AmazonIotDeviceManagement/Errors/ListTargetsForPolicyError.cs` |

