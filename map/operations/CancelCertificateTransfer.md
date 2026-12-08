<!-- Generated file — do not edit; regenerated with the SDK. -->

# CancelCertificateTransfer — operations

Accessor: `client.CancelCertificateTransfer` · Source: `src/AmazonIotDeviceManagement/Api/CancelCertificateTransfer.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelCertificateTransferInvoke

- **Auth**: `options.Hmac`
- **Signature**: `CancelCertificateTransferInvoke(CancelCertificateTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelCertificateTransferError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelCertificateTransferRequest` | `src/AmazonIotDeviceManagement/Requests/CancelCertificateTransfer/CancelCertificateTransferRequest.cs` |
| `CancelCertificateTransferError` | `src/AmazonIotDeviceManagement/Errors/CancelCertificateTransferError.cs` |

