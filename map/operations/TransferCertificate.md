<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransferCertificate — operations

Accessor: `client.TransferCertificate` · Source: `src/AmazonIotDeviceManagement/Api/TransferCertificate.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TransferCertificateInvoke

- **Auth**: `options.Hmac`
- **Signature**: `TransferCertificateInvoke(TransferCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`, `TargetAwsAccount`, `Body`
- **Query params (wire ← C#)**: `targetAwsAccount` ← `TargetAwsAccount`
- **Returns**: `TransferCertificateResponse`
- **Error**: `ApiException<TransferCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TransferCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/TransferCertificate/TransferCertificateRequest.cs` |
| `TransferCertificateTargetAwsAccountRequest` | `src/AmazonIotDeviceManagement/Models/TransferCertificateTargetAwsAccountRequest.cs` |
| `TransferCertificateResponse` | `src/AmazonIotDeviceManagement/Models/TransferCertificateResponse.cs` |
| `TransferCertificateError` | `src/AmazonIotDeviceManagement/Errors/TransferCertificateError.cs` |

