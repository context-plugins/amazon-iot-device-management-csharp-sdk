<!-- Generated file — do not edit; regenerated with the SDK. -->

# RejectCertificateTransfer — operations

Accessor: `client.RejectCertificateTransfer` · Source: `src/AmazonIotDeviceManagement/Api/RejectCertificateTransfer.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RejectCertificateTransferInvoke

- **Auth**: `options.Hmac`
- **Signature**: `RejectCertificateTransferInvoke(RejectCertificateTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RejectCertificateTransferError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectCertificateTransferOperationRequest` | `src/AmazonIotDeviceManagement/Requests/RejectCertificateTransfer/RejectCertificateTransferOperationRequest.cs` |
| `RejectCertificateTransferRequest` | `src/AmazonIotDeviceManagement/Models/RejectCertificateTransferRequest.cs` |
| `RejectCertificateTransferError` | `src/AmazonIotDeviceManagement/Errors/RejectCertificateTransferError.cs` |

