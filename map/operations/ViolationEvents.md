<!-- Generated file — do not edit; regenerated with the SDK. -->

# ViolationEvents — operations

Accessor: `client.ViolationEvents` · Source: `src/AmazonIotDeviceManagement/Api/ViolationEvents.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListViolationEvents

- **Auth**: `options.Hmac`
- **Signature**: `ListViolationEvents(ListViolationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `startTime` ← `StartTime`, `endTime` ← `EndTime`, `thingName` ← `ThingName`, `securityProfileName` ← `SecurityProfileName`, `behaviorCriteriaType` ← `BehaviorCriteriaType`, `listSuppressedAlerts` ← `ListSuppressedAlerts`, `verificationState` ← `VerificationState`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListViolationEventsResponse`
- **Error**: `ApiException<ListViolationEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListViolationEventsRequest` | `src/AmazonIotDeviceManagement/Requests/ViolationEvents/ListViolationEventsRequest.cs` |
| `BehaviorCriteriaType` | `src/AmazonIotDeviceManagement/Models/Enums/BehaviorCriteriaType.cs` |
| `VerificationState` | `src/AmazonIotDeviceManagement/Models/Enums/VerificationState.cs` |
| `ListViolationEventsResponse` | `src/AmazonIotDeviceManagement/Models/ListViolationEventsResponse.cs` |
| `ListViolationEventsError` | `src/AmazonIotDeviceManagement/Errors/ListViolationEventsError.cs` |

