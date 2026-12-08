<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policies — operations

Accessor: `client.Policies` · Source: `src/AmazonIotDeviceManagement/Api/Policies.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePolicy

- **Auth**: `options.Hmac`
- **Signature**: `CreatePolicy(CreatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `Body`
- **Returns**: `CreatePolicyResponse`
- **Error**: `ApiException<CreatePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/CreatePolicyRequest.cs` |
| `PoliciesRequest` | `src/AmazonIotDeviceManagement/Models/PoliciesRequest.cs` |
| `CreatePolicyResponse` | `src/AmazonIotDeviceManagement/Models/CreatePolicyResponse.cs` |
| `CreatePolicyError` | `src/AmazonIotDeviceManagement/Errors/CreatePolicyError.cs` |

### CreatePolicyVersion

- **Auth**: `options.Hmac`
- **Signature**: `CreatePolicyVersion(CreatePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `Body`
- **Query params (wire ← C#)**: `setAsDefault` ← `SetAsDefault`
- **Returns**: `CreatePolicyVersionResponse`
- **Error**: `ApiException<CreatePolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyVersionRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/CreatePolicyVersionRequest.cs` |
| `PoliciesVersionRequest` | `src/AmazonIotDeviceManagement/Models/PoliciesVersionRequest.cs` |
| `CreatePolicyVersionResponse` | `src/AmazonIotDeviceManagement/Models/CreatePolicyVersionResponse.cs` |
| `CreatePolicyVersionError` | `src/AmazonIotDeviceManagement/Errors/CreatePolicyVersionError.cs` |

### DeletePolicy

- **Auth**: `options.Hmac`
- **Signature**: `DeletePolicy(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/DeletePolicyRequest.cs` |
| `DeletePolicyError` | `src/AmazonIotDeviceManagement/Errors/DeletePolicyError.cs` |

### DeletePolicyVersion

- **Auth**: `options.Hmac`
- **Signature**: `DeletePolicyVersion(DeletePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyVersionRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/DeletePolicyVersionRequest.cs` |
| `DeletePolicyVersionError` | `src/AmazonIotDeviceManagement/Errors/DeletePolicyVersionError.cs` |

### GetPolicy

- **Auth**: `options.Hmac`
- **Signature**: `GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `GetPolicyResponse`
- **Error**: `ApiException<GetPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/GetPolicyRequest.cs` |
| `GetPolicyResponse` | `src/AmazonIotDeviceManagement/Models/GetPolicyResponse.cs` |
| `GetPolicyError` | `src/AmazonIotDeviceManagement/Errors/GetPolicyError.cs` |

### GetPolicyVersion

- **Auth**: `options.Hmac`
- **Signature**: `GetPolicyVersion(GetPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `GetPolicyVersionResponse`
- **Error**: `ApiException<GetPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyVersionRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/GetPolicyVersionRequest.cs` |
| `GetPolicyVersionResponse` | `src/AmazonIotDeviceManagement/Models/GetPolicyVersionResponse.cs` |
| `GetPolicyVersionError` | `src/AmazonIotDeviceManagement/Errors/GetPolicyVersionError.cs` |

### ListPolicies

- **Auth**: `options.Hmac`
- **Signature**: `ListPolicies(ListPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListPoliciesResponse`
- **Error**: `ApiException<ListPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPoliciesRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/ListPoliciesRequest.cs` |
| `ListPoliciesResponse` | `src/AmazonIotDeviceManagement/Models/ListPoliciesResponse.cs` |
| `ListPoliciesError` | `src/AmazonIotDeviceManagement/Errors/ListPoliciesError.cs` |

### ListPolicyVersions

- **Auth**: `options.Hmac`
- **Signature**: `ListPolicyVersions(ListPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`
- **Returns**: `ListPolicyVersionsResponse`
- **Error**: `ApiException<ListPolicyVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyVersionsRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/ListPolicyVersionsRequest.cs` |
| `ListPolicyVersionsResponse` | `src/AmazonIotDeviceManagement/Models/ListPolicyVersionsResponse.cs` |
| `ListPolicyVersionsError` | `src/AmazonIotDeviceManagement/Errors/ListPolicyVersionsError.cs` |

### SetDefaultPolicyVersion

- **Auth**: `options.Hmac`
- **Signature**: `SetDefaultPolicyVersion(SetDefaultPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyName`, `PolicyVersionId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetDefaultPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetDefaultPolicyVersionRequest` | `src/AmazonIotDeviceManagement/Requests/Policies/SetDefaultPolicyVersionRequest.cs` |
| `SetDefaultPolicyVersionError` | `src/AmazonIotDeviceManagement/Errors/SetDefaultPolicyVersionError.cs` |

