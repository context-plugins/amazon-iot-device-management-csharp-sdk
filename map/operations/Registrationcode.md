<!-- Generated file — do not edit; regenerated with the SDK. -->

# Registrationcode — operations

Accessor: `client.Registrationcode` · Source: `src/AmazonIotDeviceManagement/Api/Registrationcode.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRegistrationCode

- **Auth**: `options.Hmac`
- **Signature**: `DeleteRegistrationCode(DeleteRegistrationCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteRegistrationCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRegistrationCodeRequest` | `src/AmazonIotDeviceManagement/Requests/Registrationcode/DeleteRegistrationCodeRequest.cs` |
| `DeleteRegistrationCodeError` | `src/AmazonIotDeviceManagement/Errors/DeleteRegistrationCodeError.cs` |

### GetRegistrationCode

- **Auth**: `options.Hmac`
- **Signature**: `GetRegistrationCode(GetRegistrationCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetRegistrationCodeResponse`
- **Error**: `ApiException<GetRegistrationCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetJsonElement(out JsonElement value)` [480, 481, 482, 483, 484] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRegistrationCodeRequest` | `src/AmazonIotDeviceManagement/Requests/Registrationcode/GetRegistrationCodeRequest.cs` |
| `GetRegistrationCodeResponse` | `src/AmazonIotDeviceManagement/Models/GetRegistrationCodeResponse.cs` |
| `GetRegistrationCodeError` | `src/AmazonIotDeviceManagement/Errors/GetRegistrationCodeError.cs` |

