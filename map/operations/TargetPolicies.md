<!-- Generated file — do not edit; regenerated with the SDK. -->

# TargetPolicies — operations

Accessor: `client.TargetPolicies` · Source: `src/AmazonIotDeviceManagement/Api/TargetPolicies.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachPolicy

- **Auth**: `options.Hmac`
- **Signature**: `AttachPolicy(AttachPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AttachPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachPolicyRequest` | `src/AmazonIotDeviceManagement/Requests/TargetPolicies/AttachPolicyRequest.cs` |
| `TargetPoliciesRequest` | `src/AmazonIotDeviceManagement/Models/TargetPoliciesRequest.cs` |
| `AttachPolicyError` | `src/AmazonIotDeviceManagement/Errors/AttachPolicyError.cs` |

### DetachPolicy

- **Auth**: `options.Hmac`
- **Signature**: `DetachPolicy(DetachPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DetachPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachPolicyRequest` | `src/AmazonIotDeviceManagement/Requests/TargetPolicies/DetachPolicyRequest.cs` |
| `TargetPoliciesRequestDetachPolicy` | `src/AmazonIotDeviceManagement/Models/TargetPoliciesRequestDetachPolicy.cs` |
| `DetachPolicyError` | `src/AmazonIotDeviceManagement/Errors/DetachPolicyError.cs` |

