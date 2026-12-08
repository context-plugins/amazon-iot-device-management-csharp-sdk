<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomMetric — operations

Accessor: `client.CustomMetric` · Source: `src/AmazonIotDeviceManagement/Api/CustomMetric.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomMetric

- **Auth**: `options.Hmac`
- **Signature**: `CreateCustomMetric(CreateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`, `Body`
- **Returns**: `CreateCustomMetricResponse`
- **Error**: `ApiException<CreateCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomMetricRequest` | `src/AmazonIotDeviceManagement/Requests/CustomMetric/CreateCustomMetricRequest.cs` |
| `CustomMetricRequest` | `src/AmazonIotDeviceManagement/Models/CustomMetricRequest.cs` |
| `CreateCustomMetricResponse` | `src/AmazonIotDeviceManagement/Models/CreateCustomMetricResponse.cs` |
| `CreateCustomMetricError` | `src/AmazonIotDeviceManagement/Errors/CreateCustomMetricError.cs` |

### DeleteCustomMetric

- **Auth**: `options.Hmac`
- **Signature**: `DeleteCustomMetric(DeleteCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomMetricRequest` | `src/AmazonIotDeviceManagement/Requests/CustomMetric/DeleteCustomMetricRequest.cs` |
| `DeleteCustomMetricError` | `src/AmazonIotDeviceManagement/Errors/DeleteCustomMetricError.cs` |

### DescribeCustomMetric

- **Auth**: `options.Hmac`
- **Signature**: `DescribeCustomMetric(DescribeCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`
- **Returns**: `DescribeCustomMetricResponse`
- **Error**: `ApiException<DescribeCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomMetricRequest` | `src/AmazonIotDeviceManagement/Requests/CustomMetric/DescribeCustomMetricRequest.cs` |
| `DescribeCustomMetricResponse` | `src/AmazonIotDeviceManagement/Models/DescribeCustomMetricResponse.cs` |
| `DescribeCustomMetricError` | `src/AmazonIotDeviceManagement/Errors/DescribeCustomMetricError.cs` |

### UpdateCustomMetric

- **Auth**: `options.Hmac`
- **Signature**: `UpdateCustomMetric(UpdateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MetricName`, `Body`
- **Returns**: `UpdateCustomMetricResponse`
- **Error**: `ApiException<UpdateCustomMetricError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomMetricRequest` | `src/AmazonIotDeviceManagement/Requests/CustomMetric/UpdateCustomMetricRequest.cs` |
| `CustomMetricRequestUpdateCustomMetric` | `src/AmazonIotDeviceManagement/Models/CustomMetricRequestUpdateCustomMetric.cs` |
| `UpdateCustomMetricResponse` | `src/AmazonIotDeviceManagement/Models/UpdateCustomMetricResponse.cs` |
| `UpdateCustomMetricError` | `src/AmazonIotDeviceManagement/Errors/UpdateCustomMetricError.cs` |

