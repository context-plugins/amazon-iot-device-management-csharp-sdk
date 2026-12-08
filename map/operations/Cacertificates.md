<!-- Generated file — do not edit; regenerated with the SDK. -->

# Cacertificates — operations

Accessor: `client.Cacertificates` · Source: `src/AmazonIotDeviceManagement/Api/Cacertificates.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCaCertificates

- **Auth**: `options.Hmac`
- **Signature**: `ListCaCertificates(ListCaCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`, `templateName` ← `TemplateName`
- **Returns**: `ListCaCertificatesResponse`
- **Error**: `ApiException<ListCaCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCaCertificatesRequest` | `src/AmazonIotDeviceManagement/Requests/Cacertificates/ListCaCertificatesRequest.cs` |
| `ListCaCertificatesResponse` | `src/AmazonIotDeviceManagement/Models/ListCaCertificatesResponse.cs` |
| `ListCaCertificatesError` | `src/AmazonIotDeviceManagement/Errors/ListCaCertificatesError.cs` |

