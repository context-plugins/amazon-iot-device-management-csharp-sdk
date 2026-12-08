<!-- Generated file — do not edit; regenerated with the SDK. -->

# Rules — operations

Accessor: `client.Rules` · Source: `src/AmazonIotDeviceManagement/Api/Rules.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTopicRule

- **Auth**: `options.Hmac`
- **Signature**: `CreateTopicRule(CreateTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTopicRuleRequest` | `src/AmazonIotDeviceManagement/Requests/Rules/CreateTopicRuleRequest.cs` |
| `RulesRequest` | `src/AmazonIotDeviceManagement/Models/RulesRequest.cs` |
| `CreateTopicRuleError` | `src/AmazonIotDeviceManagement/Errors/CreateTopicRuleError.cs` |

### DeleteTopicRule

- **Auth**: `options.Hmac`
- **Signature**: `DeleteTopicRule(DeleteTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTopicRuleRequest` | `src/AmazonIotDeviceManagement/Requests/Rules/DeleteTopicRuleRequest.cs` |
| `DeleteTopicRuleError` | `src/AmazonIotDeviceManagement/Errors/DeleteTopicRuleError.cs` |

### DisableTopicRule

- **Auth**: `options.Hmac`
- **Signature**: `DisableTopicRule(DisableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableTopicRuleRequest` | `src/AmazonIotDeviceManagement/Requests/Rules/DisableTopicRuleRequest.cs` |
| `DisableTopicRuleError` | `src/AmazonIotDeviceManagement/Errors/DisableTopicRuleError.cs` |

### EnableTopicRule

- **Auth**: `options.Hmac`
- **Signature**: `EnableTopicRule(EnableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableTopicRuleRequest` | `src/AmazonIotDeviceManagement/Requests/Rules/EnableTopicRuleRequest.cs` |
| `EnableTopicRuleError` | `src/AmazonIotDeviceManagement/Errors/EnableTopicRuleError.cs` |

### GetTopicRule

- **Auth**: `options.Hmac`
- **Signature**: `GetTopicRule(GetTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`
- **Returns**: `GetTopicRuleResponse`
- **Error**: `ApiException<GetTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTopicRuleRequest` | `src/AmazonIotDeviceManagement/Requests/Rules/GetTopicRuleRequest.cs` |
| `GetTopicRuleResponse` | `src/AmazonIotDeviceManagement/Models/GetTopicRuleResponse.cs` |
| `GetTopicRuleError` | `src/AmazonIotDeviceManagement/Errors/GetTopicRuleError.cs` |

### ListTopicRules

- **Auth**: `options.Hmac`
- **Signature**: `ListTopicRules(ListTopicRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `topic` ← `Topic`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `ruleDisabled` ← `RuleDisabled`
- **Returns**: `ListTopicRulesResponse`
- **Error**: `ApiException<ListTopicRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTopicRulesRequest` | `src/AmazonIotDeviceManagement/Requests/Rules/ListTopicRulesRequest.cs` |
| `ListTopicRulesResponse` | `src/AmazonIotDeviceManagement/Models/ListTopicRulesResponse.cs` |
| `ListTopicRulesError` | `src/AmazonIotDeviceManagement/Errors/ListTopicRulesError.cs` |

### ReplaceTopicRule

- **Auth**: `options.Hmac`
- **Signature**: `ReplaceTopicRule(ReplaceTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RuleName`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ReplaceTopicRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReplaceTopicRuleRequest` | `src/AmazonIotDeviceManagement/Requests/Rules/ReplaceTopicRuleRequest.cs` |
| `RulesRequest` | `src/AmazonIotDeviceManagement/Models/RulesRequest.cs` |
| `ReplaceTopicRuleError` | `src/AmazonIotDeviceManagement/Errors/ReplaceTopicRuleError.cs` |

