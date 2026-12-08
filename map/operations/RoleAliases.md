<!-- Generated file — do not edit; regenerated with the SDK. -->

# RoleAliases — operations

Accessor: `client.RoleAliases` · Source: `src/AmazonIotDeviceManagement/Api/RoleAliases.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRoleAlias

- **Auth**: `options.Hmac`
- **Signature**: `CreateRoleAlias(CreateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`, `Body`
- **Returns**: `CreateRoleAliasResponse`
- **Error**: `ApiException<CreateRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRoleAliasRequest` | `src/AmazonIotDeviceManagement/Requests/RoleAliases/CreateRoleAliasRequest.cs` |
| `RoleAliasesRequest` | `src/AmazonIotDeviceManagement/Models/RoleAliasesRequest.cs` |
| `CreateRoleAliasResponse` | `src/AmazonIotDeviceManagement/Models/CreateRoleAliasResponse.cs` |
| `CreateRoleAliasError` | `src/AmazonIotDeviceManagement/Errors/CreateRoleAliasError.cs` |

### DeleteRoleAlias

- **Auth**: `options.Hmac`
- **Signature**: `DeleteRoleAlias(DeleteRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRoleAliasRequest` | `src/AmazonIotDeviceManagement/Requests/RoleAliases/DeleteRoleAliasRequest.cs` |
| `DeleteRoleAliasError` | `src/AmazonIotDeviceManagement/Errors/DeleteRoleAliasError.cs` |

### DescribeRoleAlias

- **Auth**: `options.Hmac`
- **Signature**: `DescribeRoleAlias(DescribeRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`
- **Returns**: `DescribeRoleAliasResponse`
- **Error**: `ApiException<DescribeRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRoleAliasRequest` | `src/AmazonIotDeviceManagement/Requests/RoleAliases/DescribeRoleAliasRequest.cs` |
| `DescribeRoleAliasResponse` | `src/AmazonIotDeviceManagement/Models/DescribeRoleAliasResponse.cs` |
| `DescribeRoleAliasError` | `src/AmazonIotDeviceManagement/Errors/DescribeRoleAliasError.cs` |

### ListRoleAliases

- **Auth**: `options.Hmac`
- **Signature**: `ListRoleAliases(ListRoleAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListRoleAliasesResponse`
- **Error**: `ApiException<ListRoleAliasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRoleAliasesRequest` | `src/AmazonIotDeviceManagement/Requests/RoleAliases/ListRoleAliasesRequest.cs` |
| `ListRoleAliasesResponse` | `src/AmazonIotDeviceManagement/Models/ListRoleAliasesResponse.cs` |
| `ListRoleAliasesError` | `src/AmazonIotDeviceManagement/Errors/ListRoleAliasesError.cs` |

### UpdateRoleAlias

- **Auth**: `options.Hmac`
- **Signature**: `UpdateRoleAlias(UpdateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RoleAlias`, `Body`
- **Returns**: `UpdateRoleAliasResponse`
- **Error**: `ApiException<UpdateRoleAliasError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRoleAliasRequest` | `src/AmazonIotDeviceManagement/Requests/RoleAliases/UpdateRoleAliasRequest.cs` |
| `RoleAliasesRequestUpdateRoleAlias` | `src/AmazonIotDeviceManagement/Models/RoleAliasesRequestUpdateRoleAlias.cs` |
| `UpdateRoleAliasResponse` | `src/AmazonIotDeviceManagement/Models/UpdateRoleAliasResponse.cs` |
| `UpdateRoleAliasError` | `src/AmazonIotDeviceManagement/Errors/UpdateRoleAliasError.cs` |

