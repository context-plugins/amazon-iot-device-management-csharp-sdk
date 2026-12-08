<!-- Generated file — do not edit; regenerated with the SDK. -->

# Indexing — operations

Accessor: `client.Indexing` · Source: `src/AmazonIotDeviceManagement/Api/Indexing.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetIndexingConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `GetIndexingConfiguration(GetIndexingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetIndexingConfigurationResponse`
- **Error**: `ApiException<GetIndexingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIndexingConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/Indexing/GetIndexingConfigurationRequest.cs` |
| `GetIndexingConfigurationResponse` | `src/AmazonIotDeviceManagement/Models/GetIndexingConfigurationResponse.cs` |
| `GetIndexingConfigurationError` | `src/AmazonIotDeviceManagement/Errors/GetIndexingConfigurationError.cs` |

### UpdateIndexingConfiguration

- **Auth**: `options.Hmac`
- **Signature**: `UpdateIndexingConfiguration(UpdateIndexingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateIndexingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIndexingConfigurationRequest` | `src/AmazonIotDeviceManagement/Requests/Indexing/UpdateIndexingConfigurationRequest.cs` |
| `IndexingConfigRequest` | `src/AmazonIotDeviceManagement/Models/IndexingConfigRequest.cs` |
| `UpdateIndexingConfigurationError` | `src/AmazonIotDeviceManagement/Errors/UpdateIndexingConfigurationError.cs` |

