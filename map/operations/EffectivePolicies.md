<!-- Generated file — do not edit; regenerated with the SDK. -->

# EffectivePolicies — operations

Accessor: `client.EffectivePolicies` · Source: `src/AmazonIotDeviceManagement/Api/EffectivePolicies.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEffectivePolicies

- **Auth**: `options.Hmac`
- **Signature**: `GetEffectivePolicies(GetEffectivePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `thingName` ← `ThingName`
- **Returns**: `GetEffectivePoliciesResponse`
- **Error**: `ApiException<GetEffectivePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEffectivePoliciesRequest` | `src/AmazonIotDeviceManagement/Requests/EffectivePolicies/GetEffectivePoliciesRequest.cs` |
| `EffectivePoliciesRequest` | `src/AmazonIotDeviceManagement/Models/EffectivePoliciesRequest.cs` |
| `GetEffectivePoliciesResponse` | `src/AmazonIotDeviceManagement/Models/GetEffectivePoliciesResponse.cs` |
| `GetEffectivePoliciesError` | `src/AmazonIotDeviceManagement/Errors/GetEffectivePoliciesError.cs` |

