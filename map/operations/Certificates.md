<!-- Generated file — do not edit; regenerated with the SDK. -->

# Certificates — operations

Accessor: `client.Certificates` · Source: `src/AmazonIotDeviceManagement/Api/Certificates.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCertificateFromCsr

- **Auth**: `options.Hmac`
- **Signature**: `CreateCertificateFromCsr(CreateCertificateFromCsrRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `setAsActive` ← `SetAsActive`
- **Returns**: `CreateCertificateFromCsrResponse`
- **Error**: `ApiException<CreateCertificateFromCsrError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCertificateFromCsrRequest` | `src/AmazonIotDeviceManagement/Requests/Certificates/CreateCertificateFromCsrRequest.cs` |
| `CertificatesRequest` | `src/AmazonIotDeviceManagement/Models/CertificatesRequest.cs` |
| `CreateCertificateFromCsrResponse` | `src/AmazonIotDeviceManagement/Models/CreateCertificateFromCsrResponse.cs` |
| `CreateCertificateFromCsrError` | `src/AmazonIotDeviceManagement/Errors/CreateCertificateFromCsrError.cs` |

### DeleteCertificate

- **Auth**: `options.Hmac`
- **Signature**: `DeleteCertificate(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Query params (wire ← C#)**: `forceDelete` ← `ForceDelete`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/Certificates/DeleteCertificateRequest.cs` |
| `DeleteCertificateError` | `src/AmazonIotDeviceManagement/Errors/DeleteCertificateError.cs` |

### DescribeCertificate

- **Auth**: `options.Hmac`
- **Signature**: `DescribeCertificate(DescribeCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`
- **Returns**: `DescribeCertificateResponse`
- **Error**: `ApiException<DescribeCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/Certificates/DescribeCertificateRequest.cs` |
| `DescribeCertificateResponse` | `src/AmazonIotDeviceManagement/Models/DescribeCertificateResponse.cs` |
| `DescribeCertificateError` | `src/AmazonIotDeviceManagement/Errors/DescribeCertificateError.cs` |

### ListCertificates

- **Auth**: `options.Hmac`
- **Signature**: `ListCertificates(ListCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListCertificatesResponse`
- **Error**: `ApiException<ListCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCertificatesRequest` | `src/AmazonIotDeviceManagement/Requests/Certificates/ListCertificatesRequest.cs` |
| `ListCertificatesResponse` | `src/AmazonIotDeviceManagement/Models/ListCertificatesResponse.cs` |
| `ListCertificatesError` | `src/AmazonIotDeviceManagement/Errors/ListCertificatesError.cs` |

### UpdateCertificate

- **Auth**: `options.Hmac`
- **Signature**: `UpdateCertificate(UpdateCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CertificateId`, `NewStatus`
- **Query params (wire ← C#)**: `newStatus` ← `NewStatus`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCertificateRequest` | `src/AmazonIotDeviceManagement/Requests/Certificates/UpdateCertificateRequest.cs` |
| `CertificateStatus` | `src/AmazonIotDeviceManagement/Models/Enums/CertificateStatus.cs` |
| `UpdateCertificateError` | `src/AmazonIotDeviceManagement/Errors/UpdateCertificateError.cs` |

