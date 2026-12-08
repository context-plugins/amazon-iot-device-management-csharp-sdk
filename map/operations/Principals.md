<!-- Generated file — do not edit; regenerated with the SDK. -->

# Principals — operations

Accessor: `client.Principals` · Source: `src/AmazonIotDeviceManagement/Api/Principals.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListPrincipalThings

- **Auth**: `options.Hmac`
- **Signature**: `ListPrincipalThings(ListPrincipalThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznPrincipal`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPrincipalThingsResponse`
- **Error**: `ApiException<ListPrincipalThingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrincipalThingsRequest` | `src/AmazonIotDeviceManagement/Requests/Principals/ListPrincipalThingsRequest.cs` |
| `ListPrincipalThingsResponse` | `src/AmazonIotDeviceManagement/Models/ListPrincipalThingsResponse.cs` |
| `ListPrincipalThingsError` | `src/AmazonIotDeviceManagement/Errors/ListPrincipalThingsError.cs` |

