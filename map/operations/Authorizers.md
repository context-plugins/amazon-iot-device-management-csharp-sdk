<!-- Generated file — do not edit; regenerated with the SDK. -->

# Authorizers — operations

Accessor: `client.Authorizers` · Source: `src/AmazonIotDeviceManagement/Api/Authorizers.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAuthorizers

- **Auth**: `options.Hmac`
- **Signature**: `ListAuthorizers(ListAuthorizersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `marker` ← `Marker`, `isAscendingOrder` ← `IsAscendingOrder`, `status` ← `Status`
- **Returns**: `ListAuthorizersResponse`
- **Error**: `ApiException<ListAuthorizersError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuthorizersRequest` | `src/AmazonIotDeviceManagement/Requests/Authorizers/ListAuthorizersRequest.cs` |
| `StatusAwsIoTAuthorizersApi` | `src/AmazonIotDeviceManagement/Models/Enums/StatusAwsIoTAuthorizersApi.cs` |
| `ListAuthorizersResponse` | `src/AmazonIotDeviceManagement/Models/ListAuthorizersResponse.cs` |
| `ListAuthorizersError` | `src/AmazonIotDeviceManagement/Errors/ListAuthorizersError.cs` |

