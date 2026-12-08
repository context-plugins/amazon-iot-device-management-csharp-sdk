<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificatesByCa — operations

Accessor: `client.CertificatesByCa` · Source: `src/AmazonIotDeviceManagement/Api/CertificatesByCa.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCertificatesByCa

- **Auth**: `options.Hmac`
- **Signature**: `ListCertificatesByCa(ListCertificatesByCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CaCertificateId`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListCertificatesByCaResponse`
- **Error**: `ApiException<ListCertificatesByCaError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCertificatesByCaRequest` | `src/AmazonIotDeviceManagement/Requests/CertificatesByCa/ListCertificatesByCaRequest.cs` |
| `ListCertificatesByCaResponse` | `src/AmazonIotDeviceManagement/Models/ListCertificatesByCaResponse.cs` |
| `ListCertificatesByCaError` | `src/AmazonIotDeviceManagement/Errors/ListCertificatesByCaError.cs` |

