<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomMetrics — operations

Accessor: `client.CustomMetrics` · Source: `src/AmazonIotDeviceManagement/Api/CustomMetrics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCustomMetrics

- **Auth**: `options.Hmac`
- **Signature**: `ListCustomMetrics(ListCustomMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCustomMetricsResponse`
- **Error**: `ApiException<ListCustomMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomMetricsRequest` | `src/AmazonIotDeviceManagement/Requests/CustomMetrics/ListCustomMetricsRequest.cs` |
| `ListCustomMetricsResponse` | `src/AmazonIotDeviceManagement/Models/ListCustomMetricsResponse.cs` |
| `ListCustomMetricsError` | `src/AmazonIotDeviceManagement/Errors/ListCustomMetricsError.cs` |

