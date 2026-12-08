<!-- Generated file — do not edit; regenerated with the SDK. -->

# Indices — operations

Accessor: `client.Indices` · Source: `src/AmazonIotDeviceManagement/Api/Indices.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeIndex

- **Auth**: `options.Hmac`
- **Signature**: `DescribeIndex(DescribeIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IndexName`
- **Returns**: `DescribeIndexResponse`
- **Error**: `ApiException<DescribeIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIndexRequest` | `src/AmazonIotDeviceManagement/Requests/Indices/DescribeIndexRequest.cs` |
| `DescribeIndexResponse` | `src/AmazonIotDeviceManagement/Models/DescribeIndexResponse.cs` |
| `DescribeIndexError` | `src/AmazonIotDeviceManagement/Errors/DescribeIndexError.cs` |

### GetBucketsAggregation

- **Auth**: `options.Hmac`
- **Signature**: `GetBucketsAggregation(GetBucketsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GetBucketsAggregationResponse`
- **Error**: `ApiException<GetBucketsAggregationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBucketsAggregationRequest` | `src/AmazonIotDeviceManagement/Requests/Indices/GetBucketsAggregationRequest.cs` |
| `IndicesBucketsRequest` | `src/AmazonIotDeviceManagement/Models/IndicesBucketsRequest.cs` |
| `GetBucketsAggregationResponse` | `src/AmazonIotDeviceManagement/Models/GetBucketsAggregationResponse.cs` |
| `GetBucketsAggregationError` | `src/AmazonIotDeviceManagement/Errors/GetBucketsAggregationError.cs` |

### GetCardinality

- **Auth**: `options.Hmac`
- **Signature**: `GetCardinality(GetCardinalityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GetCardinalityResponse`
- **Error**: `ApiException<GetCardinalityError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCardinalityRequest` | `src/AmazonIotDeviceManagement/Requests/Indices/GetCardinalityRequest.cs` |
| `IndicesCardinalityRequest` | `src/AmazonIotDeviceManagement/Models/IndicesCardinalityRequest.cs` |
| `GetCardinalityResponse` | `src/AmazonIotDeviceManagement/Models/GetCardinalityResponse.cs` |
| `GetCardinalityError` | `src/AmazonIotDeviceManagement/Errors/GetCardinalityError.cs` |

### GetPercentiles

- **Auth**: `options.Hmac`
- **Signature**: `GetPercentiles(GetPercentilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GetPercentilesResponse`
- **Error**: `ApiException<GetPercentilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPercentilesRequest` | `src/AmazonIotDeviceManagement/Requests/Indices/GetPercentilesRequest.cs` |
| `IndicesPercentilesRequest` | `src/AmazonIotDeviceManagement/Models/IndicesPercentilesRequest.cs` |
| `GetPercentilesResponse` | `src/AmazonIotDeviceManagement/Models/GetPercentilesResponse.cs` |
| `GetPercentilesError` | `src/AmazonIotDeviceManagement/Errors/GetPercentilesError.cs` |

### GetStatistics

- **Auth**: `options.Hmac`
- **Signature**: `GetStatistics(GetStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GetStatisticsResponse`
- **Error**: `ApiException<GetStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487, 488] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStatisticsRequest` | `src/AmazonIotDeviceManagement/Requests/Indices/GetStatisticsRequest.cs` |
| `IndicesStatisticsRequest` | `src/AmazonIotDeviceManagement/Models/IndicesStatisticsRequest.cs` |
| `GetStatisticsResponse` | `src/AmazonIotDeviceManagement/Models/GetStatisticsResponse.cs` |
| `GetStatisticsError` | `src/AmazonIotDeviceManagement/Errors/GetStatisticsError.cs` |

### ListIndices

- **Auth**: `options.Hmac`
- **Signature**: `ListIndices(ListIndicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIndicesResponse`
- **Error**: `ApiException<ListIndicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIndicesRequest` | `src/AmazonIotDeviceManagement/Requests/Indices/ListIndicesRequest.cs` |
| `ListIndicesResponse` | `src/AmazonIotDeviceManagement/Models/ListIndicesResponse.cs` |
| `ListIndicesError` | `src/AmazonIotDeviceManagement/Errors/ListIndicesError.cs` |

### SearchIndex

- **Auth**: `options.Hmac`
- **Signature**: `SearchIndex(SearchIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SearchIndexResponse`
- **Error**: `ApiException<SearchIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchIndexRequest` | `src/AmazonIotDeviceManagement/Requests/Indices/SearchIndexRequest.cs` |
| `IndicesSearchRequest` | `src/AmazonIotDeviceManagement/Models/IndicesSearchRequest.cs` |
| `SearchIndexResponse` | `src/AmazonIotDeviceManagement/Models/SearchIndexResponse.cs` |
| `SearchIndexError` | `src/AmazonIotDeviceManagement/Errors/SearchIndexError.cs` |

