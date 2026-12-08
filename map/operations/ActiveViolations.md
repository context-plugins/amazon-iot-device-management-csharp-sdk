<!-- Generated file — do not edit; regenerated with the SDK. -->

# ActiveViolations — operations

Accessor: `client.ActiveViolations` · Source: `src/AmazonIotDeviceManagement/Api/ActiveViolations.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListActiveViolations

- **Auth**: `options.Hmac`
- **Signature**: `ListActiveViolations(ListActiveViolationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `thingName` ← `ThingName`, `securityProfileName` ← `SecurityProfileName`, `behaviorCriteriaType` ← `BehaviorCriteriaType`, `listSuppressedAlerts` ← `ListSuppressedAlerts`, `verificationState` ← `VerificationState`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListActiveViolationsResponse`
- **Error**: `ApiException<ListActiveViolationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActiveViolationsRequest` | `src/AmazonIotDeviceManagement/Requests/ActiveViolations/ListActiveViolationsRequest.cs` |
| `BehaviorCriteriaType` | `src/AmazonIotDeviceManagement/Models/Enums/BehaviorCriteriaType.cs` |
| `VerificationState` | `src/AmazonIotDeviceManagement/Models/Enums/VerificationState.cs` |
| `ListActiveViolationsResponse` | `src/AmazonIotDeviceManagement/Models/ListActiveViolationsResponse.cs` |
| `ListActiveViolationsError` | `src/AmazonIotDeviceManagement/Errors/ListActiveViolationsError.cs` |

