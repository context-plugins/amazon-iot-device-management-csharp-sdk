<!-- Generated file — do not edit; regenerated with the SDK. -->

# ThingTypes — operations

Accessor: `client.ThingTypes` · Source: `src/AmazonIotDeviceManagement/Api/ThingTypes.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateThingType

- **Auth**: `options.Hmac`
- **Signature**: `CreateThingType(CreateThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingTypeName`, `Body`
- **Returns**: `CreateThingTypeResponse`
- **Error**: `ApiException<CreateThingTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateThingTypeRequest` | `src/AmazonIotDeviceManagement/Requests/ThingTypes/CreateThingTypeRequest.cs` |
| `ThingTypesRequest` | `src/AmazonIotDeviceManagement/Models/ThingTypesRequest.cs` |
| `CreateThingTypeResponse` | `src/AmazonIotDeviceManagement/Models/CreateThingTypeResponse.cs` |
| `CreateThingTypeError` | `src/AmazonIotDeviceManagement/Errors/CreateThingTypeError.cs` |

### DeleteThingType

- **Auth**: `options.Hmac`
- **Signature**: `DeleteThingType(DeleteThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingTypeName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteThingTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThingTypeRequest` | `src/AmazonIotDeviceManagement/Requests/ThingTypes/DeleteThingTypeRequest.cs` |
| `DeleteThingTypeError` | `src/AmazonIotDeviceManagement/Errors/DeleteThingTypeError.cs` |

### DeprecateThingType

- **Auth**: `options.Hmac`
- **Signature**: `DeprecateThingType(DeprecateThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingTypeName`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeprecateThingTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeprecateThingTypeRequest` | `src/AmazonIotDeviceManagement/Requests/ThingTypes/DeprecateThingTypeRequest.cs` |
| `ThingTypesDeprecateRequest` | `src/AmazonIotDeviceManagement/Models/ThingTypesDeprecateRequest.cs` |
| `DeprecateThingTypeError` | `src/AmazonIotDeviceManagement/Errors/DeprecateThingTypeError.cs` |

### DescribeThingType

- **Auth**: `options.Hmac`
- **Signature**: `DescribeThingType(DescribeThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ThingTypeName`
- **Returns**: `DescribeThingTypeResponse`
- **Error**: `ApiException<DescribeThingTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeThingTypeRequest` | `src/AmazonIotDeviceManagement/Requests/ThingTypes/DescribeThingTypeRequest.cs` |
| `DescribeThingTypeResponse` | `src/AmazonIotDeviceManagement/Models/DescribeThingTypeResponse.cs` |
| `DescribeThingTypeError` | `src/AmazonIotDeviceManagement/Errors/DescribeThingTypeError.cs` |

### ListThingTypes

- **Auth**: `options.Hmac`
- **Signature**: `ListThingTypes(ListThingTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `thingTypeName` ← `ThingTypeName`
- **Returns**: `ListThingTypesResponse`
- **Error**: `ApiException<ListThingTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThingTypesRequest` | `src/AmazonIotDeviceManagement/Requests/ThingTypes/ListThingTypesRequest.cs` |
| `ListThingTypesResponse` | `src/AmazonIotDeviceManagement/Models/ListThingTypesResponse.cs` |
| `ListThingTypesError` | `src/AmazonIotDeviceManagement/Errors/ListThingTypesError.cs` |

