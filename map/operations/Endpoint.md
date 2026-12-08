<!-- Generated file — do not edit; regenerated with the SDK. -->

# Endpoint — operations

Accessor: `client.Endpoint` · Source: `src/AmazonIotDeviceManagement/Api/Endpoint.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeEndpoint

- **Auth**: `options.Hmac`
- **Signature**: `DescribeEndpoint(DescribeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `endpointType` ← `EndpointType`
- **Returns**: `DescribeEndpointResponse`
- **Error**: `ApiException<DescribeEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEndpointRequest` | `src/AmazonIotDeviceManagement/Requests/Endpoint/DescribeEndpointRequest.cs` |
| `DescribeEndpointResponse` | `src/AmazonIotDeviceManagement/Models/DescribeEndpointResponse.cs` |
| `DescribeEndpointError` | `src/AmazonIotDeviceManagement/Errors/DescribeEndpointError.cs` |

