<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityProfilesForTarget — operations

Accessor: `client.SecurityProfilesForTarget` · Source: `src/AmazonIotDeviceManagement/Api/SecurityProfilesForTarget.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListSecurityProfilesForTarget

- **Auth**: `options.Hmac`
- **Signature**: `ListSecurityProfilesForTarget(ListSecurityProfilesForTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileTargetArn`
- **Query params (wire ← C#)**: `securityProfileTargetArn` ← `SecurityProfileTargetArn`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `recursive` ← `Recursive`
- **Returns**: `ListSecurityProfilesForTargetResponse`
- **Error**: `ApiException<ListSecurityProfilesForTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfilesForTargetRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfilesForTarget/ListSecurityProfilesForTargetRequest.cs` |
| `ListSecurityProfilesForTargetResponse` | `src/AmazonIotDeviceManagement/Models/ListSecurityProfilesForTargetResponse.cs` |
| `ListSecurityProfilesForTargetError` | `src/AmazonIotDeviceManagement/Errors/ListSecurityProfilesForTargetError.cs` |

