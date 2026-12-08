<!-- Generated file — do not edit; regenerated with the SDK. -->

# PrincipalPolicies — operations

Accessor: `client.PrincipalPolicies` · Source: `src/AmazonIotDeviceManagement/Api/PrincipalPolicies.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachPrincipalPolicy

- **Auth**: `options.Hmac`
- **Signature**: `AttachPrincipalPolicy(AttachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `XAmznIotPrincipal`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AttachPrincipalPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachPrincipalPolicyRequest` | `src/AmazonIotDeviceManagement/Requests/PrincipalPolicies/AttachPrincipalPolicyRequest.cs` |
| `AttachPrincipalPolicyError` | `src/AmazonIotDeviceManagement/Errors/AttachPrincipalPolicyError.cs` |

### DetachPrincipalPolicy

- **Auth**: `options.Hmac`
- **Signature**: `DetachPrincipalPolicy(DetachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `XAmznIotPrincipal`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DetachPrincipalPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachPrincipalPolicyRequest` | `src/AmazonIotDeviceManagement/Requests/PrincipalPolicies/DetachPrincipalPolicyRequest.cs` |
| `DetachPrincipalPolicyError` | `src/AmazonIotDeviceManagement/Errors/DetachPrincipalPolicyError.cs` |

### ListPrincipalPolicies

- **Auth**: `options.Hmac`
- **Signature**: `ListPrincipalPolicies(ListPrincipalPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznIotPrincipal`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListPrincipalPoliciesResponse`
- **Error**: `ApiException<ListPrincipalPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrincipalPoliciesRequest` | `src/AmazonIotDeviceManagement/Requests/PrincipalPolicies/ListPrincipalPoliciesRequest.cs` |
| `ListPrincipalPoliciesResponse` | `src/AmazonIotDeviceManagement/Models/ListPrincipalPoliciesResponse.cs` |
| `ListPrincipalPoliciesError` | `src/AmazonIotDeviceManagement/Errors/ListPrincipalPoliciesError.cs` |

