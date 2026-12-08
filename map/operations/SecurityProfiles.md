<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityProfiles — operations

Accessor: `client.SecurityProfiles` · Source: `src/AmazonIotDeviceManagement/Api/SecurityProfiles.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachSecurityProfile

- **Auth**: `options.Hmac`
- **Signature**: `AttachSecurityProfile(AttachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`, `SecurityProfileTargetArn`
- **Query params (wire ← C#)**: `securityProfileTargetArn` ← `SecurityProfileTargetArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AttachSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484, 485] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachSecurityProfileRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/AttachSecurityProfileRequest.cs` |
| `AttachSecurityProfileError` | `src/AmazonIotDeviceManagement/Errors/AttachSecurityProfileError.cs` |

### CreateSecurityProfile

- **Auth**: `options.Hmac`
- **Signature**: `CreateSecurityProfile(CreateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`, `Body`
- **Returns**: `CreateSecurityProfileResponse`
- **Error**: `ApiException<CreateSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSecurityProfileRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/CreateSecurityProfileRequest.cs` |
| `SecurityProfilesRequest` | `src/AmazonIotDeviceManagement/Models/SecurityProfilesRequest.cs` |
| `CreateSecurityProfileResponse` | `src/AmazonIotDeviceManagement/Models/CreateSecurityProfileResponse.cs` |
| `CreateSecurityProfileError` | `src/AmazonIotDeviceManagement/Errors/CreateSecurityProfileError.cs` |

### DeleteSecurityProfile

- **Auth**: `options.Hmac`
- **Signature**: `DeleteSecurityProfile(DeleteSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSecurityProfileRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/DeleteSecurityProfileRequest.cs` |
| `DeleteSecurityProfileError` | `src/AmazonIotDeviceManagement/Errors/DeleteSecurityProfileError.cs` |

### DescribeSecurityProfile

- **Auth**: `options.Hmac`
- **Signature**: `DescribeSecurityProfile(DescribeSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Returns**: `DescribeSecurityProfileResponse`
- **Error**: `ApiException<DescribeSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSecurityProfileRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/DescribeSecurityProfileRequest.cs` |
| `DescribeSecurityProfileResponse` | `src/AmazonIotDeviceManagement/Models/DescribeSecurityProfileResponse.cs` |
| `DescribeSecurityProfileError` | `src/AmazonIotDeviceManagement/Errors/DescribeSecurityProfileError.cs` |

### DetachSecurityProfile

- **Auth**: `options.Hmac`
- **Signature**: `DetachSecurityProfile(DetachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`, `SecurityProfileTargetArn`
- **Query params (wire ← C#)**: `securityProfileTargetArn` ← `SecurityProfileTargetArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DetachSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachSecurityProfileRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/DetachSecurityProfileRequest.cs` |
| `DetachSecurityProfileError` | `src/AmazonIotDeviceManagement/Errors/DetachSecurityProfileError.cs` |

### ListSecurityProfiles

- **Auth**: `options.Hmac`
- **Signature**: `ListSecurityProfiles(ListSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `dimensionName` ← `DimensionName`, `metricName` ← `MetricName`
- **Returns**: `ListSecurityProfilesResponse`
- **Error**: `ApiException<ListSecurityProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityProfilesRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/ListSecurityProfilesRequest.cs` |
| `ListSecurityProfilesResponse` | `src/AmazonIotDeviceManagement/Models/ListSecurityProfilesResponse.cs` |
| `ListSecurityProfilesError` | `src/AmazonIotDeviceManagement/Errors/ListSecurityProfilesError.cs` |

### ListTargetsForSecurityProfile

- **Auth**: `options.Hmac`
- **Signature**: `ListTargetsForSecurityProfile(ListTargetsForSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTargetsForSecurityProfileResponse`
- **Error**: `ApiException<ListTargetsForSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTargetsForSecurityProfileRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/ListTargetsForSecurityProfileRequest.cs` |
| `ListTargetsForSecurityProfileResponse` | `src/AmazonIotDeviceManagement/Models/ListTargetsForSecurityProfileResponse.cs` |
| `ListTargetsForSecurityProfileError` | `src/AmazonIotDeviceManagement/Errors/ListTargetsForSecurityProfileError.cs` |

### UpdateSecurityProfile

- **Auth**: `options.Hmac`
- **Signature**: `UpdateSecurityProfile(UpdateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SecurityProfileName`, `Body`
- **Query params (wire ← C#)**: `expectedVersion` ← `ExpectedVersion`
- **Returns**: `UpdateSecurityProfileResponse`
- **Error**: `ApiException<UpdateSecurityProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSecurityProfileRequest` | `src/AmazonIotDeviceManagement/Requests/SecurityProfiles/UpdateSecurityProfileRequest.cs` |
| `SecurityProfilesRequestUpdateSecurityProfile` | `src/AmazonIotDeviceManagement/Models/SecurityProfilesRequestUpdateSecurityProfile.cs` |
| `UpdateSecurityProfileResponse` | `src/AmazonIotDeviceManagement/Models/UpdateSecurityProfileResponse.cs` |
| `UpdateSecurityProfileError` | `src/AmazonIotDeviceManagement/Errors/UpdateSecurityProfileError.cs` |

