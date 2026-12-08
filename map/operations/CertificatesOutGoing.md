<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificatesOutGoing — operations

Accessor: `client.CertificatesOutGoing` · Source: `src/AmazonIotDeviceManagement/Api/CertificatesOutGoing.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListOutgoingCertificates

- **Auth**: `options.Hmac`
- **Signature**: `ListOutgoingCertificates(ListOutgoingCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListOutgoingCertificatesResponse`
- **Error**: `ApiException<ListOutgoingCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOutgoingCertificatesRequest` | `src/AmazonIotDeviceManagement/Requests/CertificatesOutGoing/ListOutgoingCertificatesRequest.cs` |
| `ListOutgoingCertificatesResponse` | `src/AmazonIotDeviceManagement/Models/ListOutgoingCertificatesResponse.cs` |
| `ListOutgoingCertificatesError` | `src/AmazonIotDeviceManagement/Errors/ListOutgoingCertificatesError.cs` |

