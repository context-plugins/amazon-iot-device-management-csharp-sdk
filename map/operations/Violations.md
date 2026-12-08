<!-- Generated file — do not edit; regenerated with the SDK. -->

# Violations — operations

Accessor: `client.Violations` · Source: `src/AmazonIotDeviceManagement/Api/Violations.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PutVerificationStateOnViolation

- **Auth**: `options.Hmac`
- **Signature**: `PutVerificationStateOnViolation(PutVerificationStateOnViolationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ViolationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<PutVerificationStateOnViolationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutVerificationStateOnViolationRequest` | `src/AmazonIotDeviceManagement/Requests/Violations/PutVerificationStateOnViolationRequest.cs` |
| `ViolationsVerificationStateRequest` | `src/AmazonIotDeviceManagement/Models/ViolationsVerificationStateRequest.cs` |
| `PutVerificationStateOnViolationError` | `src/AmazonIotDeviceManagement/Errors/PutVerificationStateOnViolationError.cs` |

