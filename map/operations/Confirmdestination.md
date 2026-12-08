<!-- Generated file — do not edit; regenerated with the SDK. -->

# Confirmdestination — operations

Accessor: `client.Confirmdestination` · Source: `src/AmazonIotDeviceManagement/Api/Confirmdestination.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ConfirmTopicRuleDestination

- **Auth**: `options.Hmac`
- **Signature**: `ConfirmTopicRuleDestination(ConfirmTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfirmationToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ConfirmTopicRuleDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmTopicRuleDestinationRequest` | `src/AmazonIotDeviceManagement/Requests/Confirmdestination/ConfirmTopicRuleDestinationRequest.cs` |
| `ConfirmTopicRuleDestinationError` | `src/AmazonIotDeviceManagement/Errors/ConfirmTopicRuleDestinationError.cs` |

