<!-- Generated file — do not edit; regenerated with the SDK. -->

# AcceptCertificateTransfer — operations

Accessor: `client.AcceptCertificateTransfer` · Source: `src/AmazonIotDeviceManagement/Api/AcceptCertificateTransfer.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptCertificateTransferInvoke

- **Auth**: `options.Hmac`
- **Signature**: `AcceptCertificateTransferInvoke(AcceptCertificateTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AcceptCertificateTransferError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptCertificateTransferRequest` | `src/AmazonIotDeviceManagement/Requests/AcceptCertificateTransfer/AcceptCertificateTransferRequest.cs` |
| `AcceptCertificateTransferError` | `src/AmazonIotDeviceManagement/Errors/AcceptCertificateTransferError.cs` |

