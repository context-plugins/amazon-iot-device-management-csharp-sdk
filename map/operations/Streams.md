<!-- Generated file — do not edit; regenerated with the SDK. -->

# Streams — operations

Accessor: `client.Streams` · Source: `src/AmazonIotDeviceManagement/Api/Streams.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStream

- **Auth**: `options.Hmac`
- **Signature**: `CreateStream(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`, `Body`
- **Returns**: `CreateStreamResponse`
- **Error**: `ApiException<CreateStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486, 487] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStreamRequest` | `src/AmazonIotDeviceManagement/Requests/Streams/CreateStreamRequest.cs` |
| `StreamsRequest` | `src/AmazonIotDeviceManagement/Models/StreamsRequest.cs` |
| `CreateStreamResponse` | `src/AmazonIotDeviceManagement/Models/CreateStreamResponse.cs` |
| `CreateStreamError` | `src/AmazonIotDeviceManagement/Errors/CreateStreamError.cs` |

### DeleteStream

- **Auth**: `options.Hmac`
- **Signature**: `DeleteStream(DeleteStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485, 486] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStreamRequest` | `src/AmazonIotDeviceManagement/Requests/Streams/DeleteStreamRequest.cs` |
| `DeleteStreamError` | `src/AmazonIotDeviceManagement/Errors/DeleteStreamError.cs` |

### DescribeStream

- **Auth**: `options.Hmac`
- **Signature**: `DescribeStream(DescribeStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`
- **Returns**: `DescribeStreamResponse`
- **Error**: `ApiException<DescribeStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStreamRequest` | `src/AmazonIotDeviceManagement/Requests/Streams/DescribeStreamRequest.cs` |
| `DescribeStreamResponse` | `src/AmazonIotDeviceManagement/Models/DescribeStreamResponse.cs` |
| `DescribeStreamError` | `src/AmazonIotDeviceManagement/Errors/DescribeStreamError.cs` |

### ListStreams

- **Auth**: `options.Hmac`
- **Signature**: `ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `isAscendingOrder` ← `IsAscendingOrder`
- **Returns**: `ListStreamsResponse`
- **Error**: `ApiException<ListStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamsRequest` | `src/AmazonIotDeviceManagement/Requests/Streams/ListStreamsRequest.cs` |
| `ListStreamsResponse` | `src/AmazonIotDeviceManagement/Models/ListStreamsResponse.cs` |
| `ListStreamsError` | `src/AmazonIotDeviceManagement/Errors/ListStreamsError.cs` |

### UpdateStream

- **Auth**: `options.Hmac`
- **Signature**: `UpdateStream(UpdateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StreamId`, `Body`
- **Returns**: `UpdateStreamResponse`
- **Error**: `ApiException<UpdateStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStreamRequest` | `src/AmazonIotDeviceManagement/Requests/Streams/UpdateStreamRequest.cs` |
| `StreamsRequestUpdateStream` | `src/AmazonIotDeviceManagement/Models/StreamsRequestUpdateStream.cs` |
| `UpdateStreamResponse` | `src/AmazonIotDeviceManagement/Models/UpdateStreamResponse.cs` |
| `UpdateStreamError` | `src/AmazonIotDeviceManagement/Errors/UpdateStreamError.cs` |

