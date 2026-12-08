<!-- Generated file — do not edit; regenerated with the SDK. -->

# FleetMetrics — operations

Accessor: `client.FleetMetrics` · Source: `src/AmazonIotDeviceManagement/Api/FleetMetrics.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListFleetMetrics

- **Auth**: `options.Hmac`
- **Signature**: `ListFleetMetrics(ListFleetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListFleetMetricsResponse`
- **Error**: `ApiException<ListFleetMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFleetMetricsRequest` | `src/AmazonIotDeviceManagement/Requests/FleetMetrics/ListFleetMetricsRequest.cs` |
| `ListFleetMetricsResponse` | `src/AmazonIotDeviceManagement/Models/ListFleetMetricsResponse.cs` |
| `ListFleetMetricsError` | `src/AmazonIotDeviceManagement/Errors/ListFleetMetricsError.cs` |

