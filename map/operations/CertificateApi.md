<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificateApi — operations

Accessor: `client.CertificateApi` · Source: `src/AmazonIotDeviceManagement/Api/CertificateApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RegisterCertificate

- **Auth**: `options.Hmac`
- **Signature**: `RegisterCertificate(RegisterCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `RegisterCertificateResponse`
- **Error**: `ApiException<RegisterCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/CertificateApi/RegisterCertificateRequest.cs` |
| `CertificateRegisterRequest` | `src/AmazonIotDeviceManagement/Models/CertificateRegisterRequest.cs` |
| `RegisterCertificateResponse` | `src/AmazonIotDeviceManagement/Models/RegisterCertificateResponse.cs` |
| `RegisterCertificateError` | `src/AmazonIotDeviceManagement/Errors/RegisterCertificateError.cs` |

### RegisterCertificateWithoutCa

- **Auth**: `options.Hmac`
- **Signature**: `RegisterCertificateWithoutCa(RegisterCertificateWithoutCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RegisterCertificateWithoutCaResponse`
- **Error**: `ApiException<RegisterCertificateWithoutCaError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCertificateWithoutCaRequest` | `src/AmazonIotDeviceManagement/Requests/CertificateApi/RegisterCertificateWithoutCaRequest.cs` |
| `CertificateRegisterNoCaRequest` | `src/AmazonIotDeviceManagement/Models/CertificateRegisterNoCaRequest.cs` |
| `RegisterCertificateWithoutCaResponse` | `src/AmazonIotDeviceManagement/Models/RegisterCertificateWithoutCaResponse.cs` |
| `RegisterCertificateWithoutCaError` | `src/AmazonIotDeviceManagement/Errors/RegisterCertificateWithoutCaError.cs` |

