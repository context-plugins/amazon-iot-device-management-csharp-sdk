<!-- Generated file — do not edit; regenerated with the SDK. -->

# Dimensions — operations

Accessor: `client.Dimensions` · Source: `src/AmazonIotDeviceManagement/Api/Dimensions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDimension

- **Auth**: `options.Hmac`
- **Signature**: `CreateDimension(CreateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `Body`
- **Returns**: `CreateDimensionResponse`
- **Error**: `ApiException<CreateDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDimensionRequest` | `src/AmazonIotDeviceManagement/Requests/Dimensions/CreateDimensionRequest.cs` |
| `DimensionsRequest` | `src/AmazonIotDeviceManagement/Models/DimensionsRequest.cs` |
| `CreateDimensionResponse` | `src/AmazonIotDeviceManagement/Models/CreateDimensionResponse.cs` |
| `CreateDimensionError` | `src/AmazonIotDeviceManagement/Errors/CreateDimensionError.cs` |

### DeleteDimension

- **Auth**: `options.Hmac`
- **Signature**: `DeleteDimension(DeleteDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDimensionRequest` | `src/AmazonIotDeviceManagement/Requests/Dimensions/DeleteDimensionRequest.cs` |
| `DeleteDimensionError` | `src/AmazonIotDeviceManagement/Errors/DeleteDimensionError.cs` |

### DescribeDimension

- **Auth**: `options.Hmac`
- **Signature**: `DescribeDimension(DescribeDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeDimensionResponse`
- **Error**: `ApiException<DescribeDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDimensionRequest` | `src/AmazonIotDeviceManagement/Requests/Dimensions/DescribeDimensionRequest.cs` |
| `DescribeDimensionResponse` | `src/AmazonIotDeviceManagement/Models/DescribeDimensionResponse.cs` |
| `DescribeDimensionError` | `src/AmazonIotDeviceManagement/Errors/DescribeDimensionError.cs` |

### ListDimensions

- **Auth**: `options.Hmac`
- **Signature**: `ListDimensions(ListDimensionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDimensionsResponse`
- **Error**: `ApiException<ListDimensionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDimensionsRequest` | `src/AmazonIotDeviceManagement/Requests/Dimensions/ListDimensionsRequest.cs` |
| `ListDimensionsResponse` | `src/AmazonIotDeviceManagement/Models/ListDimensionsResponse.cs` |
| `ListDimensionsError` | `src/AmazonIotDeviceManagement/Errors/ListDimensionsError.cs` |

### UpdateDimension

- **Auth**: `options.Hmac`
- **Signature**: `UpdateDimension(UpdateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `Body`
- **Returns**: `UpdateDimensionResponse`
- **Error**: `ApiException<UpdateDimensionError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDimensionRequest` | `src/AmazonIotDeviceManagement/Requests/Dimensions/UpdateDimensionRequest.cs` |
| `DimensionsRequestUpdateDimension` | `src/AmazonIotDeviceManagement/Models/DimensionsRequestUpdateDimension.cs` |
| `UpdateDimensionResponse` | `src/AmazonIotDeviceManagement/Models/UpdateDimensionResponse.cs` |
| `UpdateDimensionError` | `src/AmazonIotDeviceManagement/Errors/UpdateDimensionError.cs` |

