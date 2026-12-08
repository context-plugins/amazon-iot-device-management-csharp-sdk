<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetricValues — operations

Accessor: `client.MetricValues` · Source: `src/AmazonIotDeviceManagement/Api/MetricValues.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListMetricValues

- **Auth**: `options.Hmac`
- **Signature**: `ListMetricValues(ListMetricValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingName`, `MetricName`, `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `thingName` ← `ThingName`, `metricName` ← `MetricName`, `startTime` ← `StartTime`, `endTime` ← `EndTime`, `dimensionName` ← `DimensionName`, `dimensionValueOperator` ← `DimensionValueOperator`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMetricValuesResponse`
- **Error**: `ApiException<ListMetricValuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMetricValuesRequest` | `src/AmazonIotDeviceManagement/Requests/MetricValues/ListMetricValuesRequest.cs` |
| `DimensionValueOperator` | `src/AmazonIotDeviceManagement/Models/Enums/DimensionValueOperator.cs` |
| `ListMetricValuesResponse` | `src/AmazonIotDeviceManagement/Models/ListMetricValuesResponse.cs` |
| `ListMetricValuesError` | `src/AmazonIotDeviceManagement/Errors/ListMetricValuesError.cs` |

