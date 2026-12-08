<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyPrincipals — operations

Accessor: `client.PolicyPrincipals` · Source: `src/AmazonIotDeviceManagement/Api/PolicyPrincipals.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListPolicyPrincipals

- **Auth**: `options.Hmac`
- **Signature**: `ListPolicyPrincipals(ListPolicyPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznIotPolicy`
- **Query params (wire ← C#)**: `marker` ← `Marker`, `pageSize` ← `PageSize`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListPolicyPrincipalsResponse`
- **Error**: `ApiException<ListPolicyPrincipalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyPrincipalsRequest` | `src/AmazonIotDeviceManagement/Requests/PolicyPrincipals/ListPolicyPrincipalsRequest.cs` |
| `ListPolicyPrincipalsResponse` | `src/AmazonIotDeviceManagement/Models/ListPolicyPrincipalsResponse.cs` |
| `ListPolicyPrincipalsError` | `src/AmazonIotDeviceManagement/Errors/ListPolicyPrincipalsError.cs` |

