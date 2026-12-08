<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityProfileBehaviors — operations

Accessor: `client.SecurityProfileBehaviors` · Source: `src/AmazonIotDeviceManagement/Api/SecurityProfileBehaviors.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ValidateSecurityProfileBehaviors

- **Auth**: `options.Hmac`
- **Signature**: `ValidateSecurityProfileBehaviors(ValidateSecurityProfileBehaviorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ValidateSecurityProfileBehaviorsResponse`
- **Error**: `ApiException<ValidateSecurityProfileBehaviorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateSecurityProfileBehaviorsRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfileBehaviors/ValidateSecurityProfileBehaviorsRequest.cs` |
| `SecurityProfileBehaviorsValidateRequest` | `src/AmazonIotDeviceManagement/Models/SecurityProfileBehaviorsValidateRequest.cs` |
| `ValidateSecurityProfileBehaviorsResponse` | `src/AmazonIotDeviceManagement/Models/ValidateSecurityProfileBehaviorsResponse.cs` |
| `ValidateSecurityProfileBehaviorsError` | `src/AmazonIotDeviceManagement/Errors/ValidateSecurityProfileBehaviorsError.cs` |

