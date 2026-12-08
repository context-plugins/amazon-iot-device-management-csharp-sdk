<!-- Generated file — do not edit; regenerated with the SDK. -->

# Destinations — operations

Accessor: `client.Destinations` · Source: `src/AmazonIotDeviceManagement/Api/Destinations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTopicRuleDestination

- **Auth**: `options.Hmac`
- **Signature**: `CreateTopicRuleDestination(CreateTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CreateTopicRuleDestinationResponse`
- **Error**: `ApiException<CreateTopicRuleDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTopicRuleDestinationRequest` | `src/AmazonIotDeviceManagement/Requests/Destinations/CreateTopicRuleDestinationRequest.cs` |
| `DestinationsRequest` | `src/AmazonIotDeviceManagement/Models/DestinationsRequest.cs` |
| `CreateTopicRuleDestinationResponse` | `src/AmazonIotDeviceManagement/Models/CreateTopicRuleDestinationResponse.cs` |
| `CreateTopicRuleDestinationError` | `src/AmazonIotDeviceManagement/Errors/CreateTopicRuleDestinationError.cs` |

### DeleteTopicRuleDestination

- **Auth**: `options.Hmac`
- **Signature**: `DeleteTopicRuleDestination(DeleteTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteTopicRuleDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTopicRuleDestinationRequest` | `src/AmazonIotDeviceManagement/Requests/Destinations/DeleteTopicRuleDestinationRequest.cs` |
| `DeleteTopicRuleDestinationError` | `src/AmazonIotDeviceManagement/Errors/DeleteTopicRuleDestinationError.cs` |

### GetTopicRuleDestination

- **Auth**: `options.Hmac`
- **Signature**: `GetTopicRuleDestination(GetTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Returns**: `GetTopicRuleDestinationResponse`
- **Error**: `ApiException<GetTopicRuleDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTopicRuleDestinationRequest` | `src/AmazonIotDeviceManagement/Requests/Destinations/GetTopicRuleDestinationRequest.cs` |
| `GetTopicRuleDestinationResponse` | `src/AmazonIotDeviceManagement/Models/GetTopicRuleDestinationResponse.cs` |
| `GetTopicRuleDestinationError` | `src/AmazonIotDeviceManagement/Errors/GetTopicRuleDestinationError.cs` |

### ListTopicRuleDestinations

- **Auth**: `options.Hmac`
- **Signature**: `ListTopicRuleDestinations(ListTopicRuleDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListTopicRuleDestinationsResponse`
- **Error**: `ApiException<ListTopicRuleDestinationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTopicRuleDestinationsRequest` | `src/AmazonIotDeviceManagement/Requests/Destinations/ListTopicRuleDestinationsRequest.cs` |
| `ListTopicRuleDestinationsResponse` | `src/AmazonIotDeviceManagement/Models/ListTopicRuleDestinationsResponse.cs` |
| `ListTopicRuleDestinationsError` | `src/AmazonIotDeviceManagement/Errors/ListTopicRuleDestinationsError.cs` |

### UpdateTopicRuleDestination

- **Auth**: `options.Hmac`
- **Signature**: `UpdateTopicRuleDestination(UpdateTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateTopicRuleDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTopicRuleDestinationRequest` | `src/AmazonIotDeviceManagement/Requests/Destinations/UpdateTopicRuleDestinationRequest.cs` |
| `DestinationsRequestUpdateTopicRuleDestination` | `src/AmazonIotDeviceManagement/Models/DestinationsRequestUpdateTopicRuleDestination.cs` |
| `UpdateTopicRuleDestinationError` | `src/AmazonIotDeviceManagement/Errors/UpdateTopicRuleDestinationError.cs` |

