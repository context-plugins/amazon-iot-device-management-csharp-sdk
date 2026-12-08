<!-- Generated file — do not edit; regenerated with the SDK. -->

# BehaviorModelTraining — operations

Accessor: `client.BehaviorModelTraining` · Source: `src/AmazonIotDeviceManagement/Api/BehaviorModelTraining.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBehaviorModelTrainingSummaries

- **Auth**: `options.Hmac`
- **Signature**: `GetBehaviorModelTrainingSummaries(GetBehaviorModelTrainingSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `securityProfileName` ← `SecurityProfileName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetBehaviorModelTrainingSummariesResponse`
- **Error**: `ApiException<GetBehaviorModelTrainingSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBehaviorModelTrainingSummariesRequest` | `src/AmazonIotDeviceManagement/Requests/BehaviorModelTraining/GetBehaviorModelTrainingSummariesRequest.cs` |
| `GetBehaviorModelTrainingSummariesResponse` | `src/AmazonIotDeviceManagement/Models/GetBehaviorModelTrainingSummariesResponse.cs` |
| `GetBehaviorModelTrainingSummariesError` | `src/AmazonIotDeviceManagement/Errors/GetBehaviorModelTrainingSummariesError.cs` |

