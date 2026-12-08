<!-- Generated file — do not edit; regenerated with the SDK. -->

# DefaultAuthorizer — operations

Accessor: `client.DefaultAuthorizer` · Source: `src/AmazonIotDeviceManagement/Api/DefaultAuthorizer.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ClearDefaultAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `ClearDefaultAuthorizer(ClearDefaultAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ClearDefaultAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClearDefaultAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/DefaultAuthorizer/ClearDefaultAuthorizerRequest.cs` |
| `ClearDefaultAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/ClearDefaultAuthorizerError.cs` |

### DescribeDefaultAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `DescribeDefaultAuthorizer(DescribeDefaultAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeDefaultAuthorizerResponse`
- **Error**: `ApiException<DescribeDefaultAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDefaultAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/DefaultAuthorizer/DescribeDefaultAuthorizerRequest.cs` |
| `DescribeDefaultAuthorizerResponse` | `src/AmazonIotDeviceManagement/Models/DescribeDefaultAuthorizerResponse.cs` |
| `DescribeDefaultAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/DescribeDefaultAuthorizerError.cs` |

### SetDefaultAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `SetDefaultAuthorizer(SetDefaultAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SetDefaultAuthorizerResponse`
- **Error**: `ApiException<SetDefaultAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetDefaultAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/DefaultAuthorizer/SetDefaultAuthorizerRequest.cs` |
| `DefaultAuthorizerRequest` | `src/AmazonIotDeviceManagement/Models/DefaultAuthorizerRequest.cs` |
| `SetDefaultAuthorizerResponse` | `src/AmazonIotDeviceManagement/Models/SetDefaultAuthorizerResponse.cs` |
| `SetDefaultAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/SetDefaultAuthorizerError.cs` |

