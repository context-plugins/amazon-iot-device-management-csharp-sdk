<!-- Generated file — do not edit; regenerated with the SDK. -->

# KeysAndCertificate — operations

Accessor: `client.KeysAndCertificate` · Source: `src/AmazonIotDeviceManagement/Api/KeysAndCertificate.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateKeysAndCertificate

- **Auth**: `options.Hmac`
- **Signature**: `CreateKeysAndCertificate(CreateKeysAndCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `CreateKeysAndCertificateResponse`
- **Error**: `ApiException<CreateKeysAndCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateKeysAndCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/KeysAndCertificate/CreateKeysAndCertificateRequest.cs` |
| `CreateKeysAndCertificateResponse` | `src/AmazonIotDeviceManagement/Models/CreateKeysAndCertificateResponse.cs` |
| `CreateKeysAndCertificateError` | `src/AmazonIotDeviceManagement/Errors/CreateKeysAndCertificateError.cs` |

