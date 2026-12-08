<!-- Generated file — do not edit; regenerated with the SDK. -->

# TestAuthorization — operations

Accessor: `client.TestAuthorization` · Source: `src/AmazonIotDeviceManagement/Api/TestAuthorization.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TestAuthorizationInvoke

- **Auth**: `options.Hmac`
- **Signature**: `TestAuthorizationInvoke(TestAuthorizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `clientId` ← `ClientId`
- **Returns**: `TestAuthorizationResponse`
- **Error**: `ApiException<TestAuthorizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestAuthorizationOperationRequest` | `src/AmazonIotDeviceManagement/Requests/TestAuthorization/TestAuthorizationOperationRequest.cs` |
| `TestAuthorizationRequest` | `src/AmazonIotDeviceManagement/Models/TestAuthorizationRequest.cs` |
| `TestAuthorizationResponse` | `src/AmazonIotDeviceManagement/Models/TestAuthorizationResponse.cs` |
| `TestAuthorizationError` | `src/AmazonIotDeviceManagement/Errors/TestAuthorizationError.cs` |

