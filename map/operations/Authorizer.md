<!-- Generated file — do not edit; regenerated with the SDK. -->

# Authorizer — operations

Accessor: `client.Authorizer` · Source: `src/AmazonIotDeviceManagement/Api/Authorizer.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `CreateAuthorizer(CreateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`, `Body`
- **Returns**: `CreateAuthorizerResponse`
- **Error**: `ApiException<CreateAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/Authorizer/CreateAuthorizerRequest.cs` |
| `AuthorizerRequest` | `src/AmazonIotDeviceManagement/Models/AuthorizerRequest.cs` |
| `CreateAuthorizerResponse` | `src/AmazonIotDeviceManagement/Models/CreateAuthorizerResponse.cs` |
| `CreateAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/CreateAuthorizerError.cs` |

### DeleteAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `DeleteAuthorizer(DeleteAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/Authorizer/DeleteAuthorizerRequest.cs` |
| `DeleteAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/DeleteAuthorizerError.cs` |

### DescribeAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `DescribeAuthorizer(DescribeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`
- **Returns**: `DescribeAuthorizerResponse`
- **Error**: `ApiException<DescribeAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/Authorizer/DescribeAuthorizerRequest.cs` |
| `DescribeAuthorizerResponse` | `src/AmazonIotDeviceManagement/Models/DescribeAuthorizerResponse.cs` |
| `DescribeAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/DescribeAuthorizerError.cs` |

### TestInvokeAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `TestInvokeAuthorizer(TestInvokeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`, `Body`
- **Returns**: `TestInvokeAuthorizerResponse`
- **Error**: `ApiException<TestInvokeAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestInvokeAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/Authorizer/TestInvokeAuthorizerRequest.cs` |
| `AuthorizerTestRequest` | `src/AmazonIotDeviceManagement/Models/AuthorizerTestRequest.cs` |
| `TestInvokeAuthorizerResponse` | `src/AmazonIotDeviceManagement/Models/TestInvokeAuthorizerResponse.cs` |
| `TestInvokeAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/TestInvokeAuthorizerError.cs` |

### UpdateAuthorizer

- **Auth**: `options.Hmac`
- **Signature**: `UpdateAuthorizer(UpdateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AuthorizerName`, `Body`
- **Returns**: `UpdateAuthorizerResponse`
- **Error**: `ApiException<UpdateAuthorizerError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAuthorizerRequest` | `src/AmazonIotDeviceManagement/Requests/Authorizer/UpdateAuthorizerRequest.cs` |
| `AuthorizerRequestUpdateAuthorizer` | `src/AmazonIotDeviceManagement/Models/AuthorizerRequestUpdateAuthorizer.cs` |
| `UpdateAuthorizerResponse` | `src/AmazonIotDeviceManagement/Models/UpdateAuthorizerResponse.cs` |
| `UpdateAuthorizerError` | `src/AmazonIotDeviceManagement/Errors/UpdateAuthorizerError.cs` |

