<!-- Generated file — do not edit; regenerated with the SDK. -->

# FleetMetric — operations

Accessor: `client.FleetMetric` · Source: `src/AmazonIotDeviceManagement/Api/FleetMetric.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFleetMetric

- **Auth**: `options.Hmac`
- **Signature**: `CreateFleetMetric(CreateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`, `Body`
- **Returns**: `CreateFleetMetricResponse`
- **Error**: `ApiException<CreateFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488, 489, 490] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFleetMetricRequest` | `src/AmazonIotDeviceManagement/Requests/FleetMetric/CreateFleetMetricRequest.cs` |
| `FleetMetricRequest` | `src/AmazonIotDeviceManagement/Models/FleetMetricRequest.cs` |
| `CreateFleetMetricResponse` | `src/AmazonIotDeviceManagement/Models/CreateFleetMetricResponse.cs` |
| `CreateFleetMetricError` | `src/AmazonIotDeviceManagement/Errors/CreateFleetMetricError.cs` |

### DeleteFleetMetric

- **Auth**: `options.Hmac`
- **Signature**: `DeleteFleetMetric(DeleteFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFleetMetricRequest` | `src/AmazonIotDeviceManagement/Requests/FleetMetric/DeleteFleetMetricRequest.cs` |
| `DeleteFleetMetricError` | `src/AmazonIotDeviceManagement/Errors/DeleteFleetMetricError.cs` |

### DescribeFleetMetric

- **Auth**: `options.Hmac`
- **Signature**: `DescribeFleetMetric(DescribeFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `DescribeFleetMetricResponse`
- **Error**: `ApiException<DescribeFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFleetMetricRequest` | `src/AmazonIotDeviceManagement/Requests/FleetMetric/DescribeFleetMetricRequest.cs` |
| `DescribeFleetMetricResponse` | `src/AmazonIotDeviceManagement/Models/DescribeFleetMetricResponse.cs` |
| `DescribeFleetMetricError` | `src/AmazonIotDeviceManagement/Errors/DescribeFleetMetricError.cs` |

### UpdateFleetMetric

- **Auth**: `options.Hmac`
- **Signature**: `UpdateFleetMetric(UpdateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateFleetMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488, 489] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFleetMetricRequest` | `src/AmazonIotDeviceManagement/Requests/FleetMetric/UpdateFleetMetricRequest.cs` |
| `FleetMetricRequestUpdateFleetMetric` | `src/AmazonIotDeviceManagement/Models/FleetMetricRequestUpdateFleetMetric.cs` |
| `UpdateFleetMetricError` | `src/AmazonIotDeviceManagement/Errors/UpdateFleetMetricError.cs` |

