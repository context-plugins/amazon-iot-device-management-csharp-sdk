<!-- Generated file — do not edit; regenerated with the SDK. -->

# SDK map — Amazon Iot Device Management (.NET)

> A generated table of contents for this SDK. Consult this map and its sub-pages to learn signatures, error types, and server/auth wiring **by lookup**. Model shapes and enum values are *not* duplicated here — the map names the file declaring each type; read the shape there. The compiler is the backstop: a wrong name fails to build.

|  |  |
| --- | --- |
| SDK display name | Amazon Iot Device Management |
| Root namespace | `AmazonIotDeviceManagement` |
| Target frameworks | `net10.0`, `netstandard2.0` (C# `LangVersion 14`, `Nullable enable`) |
| API spec version | `2015-05-28` |
| Generator | APIMatic |

Staleness check: the API spec version above changes when the SDK is regenerated from a new spec. If a lookup here fails to compile, trust the compiler and re-read the source file named in the row.

All `Source` paths on this map and its sub-pages are relative to the **SDK root** — the directory holding this file — never to the page that carries them; the project file is `src/AmazonIotDeviceManagement/AmazonIotDeviceManagement.csproj`. Open them as-is from the SDK root, from any page; if the SDK sits under a subdirectory of a larger repo, prefix that subdirectory.

---

## Getting a client

```csharp
var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
// TODO: configure more client options here
var options = new AmazonIotDeviceManagementClientOptions
{
    Hmac = "YOUR_API_KEY",
    Environment = ServerEnvironment.Production,
};
var client = new AmazonIotDeviceManagementClient(httpClient, options);
```

DI alternative (`services.AddAmazonIotDeviceManagementClient`):

```csharp
services.AddAmazonIotDeviceManagementClient(options =>
{
    options.Hmac = "YOUR_API_KEY";
    options.Environment = ServerEnvironment.Production;
    // TODO: configure more client options here
});
```

Every API group is a property on the client (e.g. `client.AcceptCertificateTransfer`). Source: `src/AmazonIotDeviceManagement/AmazonIotDeviceManagementClient.cs`. The only constructor is `AmazonIotDeviceManagementClient(HttpClient httpClient, AmazonIotDeviceManagementClientOptions options)`.

All `AmazonIotDeviceManagementClientOptions` properties (source: `src/AmazonIotDeviceManagement/AmazonIotDeviceManagementClientOptions.cs`):

| Property | Type |
| --- | --- |
| `Environment` | `ServerEnvironment` |
| `Retry` | `RetryOptions` |
| `Logging` | `LoggingOptions` |
| `TimeProvider` | `TimeProvider` |
| `Server` | `ServerOptions` |
| `Timeout` | `TimeSpan` |
| `StreamReadTimeout` | `TimeSpan` |
| `Hooks` | `IReadOnlyList<SdkHook>` |
| `Hmac` | `string?` |
| `HmacProvider` | `CredentialProvider<string>?` |

`ServerEnvironment` (source: `src/AmazonIotDeviceManagement/Servers/ServerEnvironment.cs`, namespace `AmazonIotDeviceManagement.Servers`)

`RetryOptions` members (namespace `AmazonIotDeviceManagement.Core.Configuration` — add `using AmazonIotDeviceManagement.Core.Configuration;`; source: `src/AmazonIotDeviceManagement/Core/Configuration/RetryOptions.cs`; every member has a default, so set only what you change, and `RetryOptions.Disabled()` turns retries off):

| Member | Type | Default |
| --- | --- | --- |
| `StatusCodesToRetry` | `IReadOnlyList<HttpStatusCode>` | 408, 425, 429, 500, 502, 503, 504 |
| `IdempotentMethods` | `IReadOnlyList<HttpMethod>` | `GET`, `HEAD`, `PUT`, `DELETE`, `OPTIONS` |
| `MaxRetries` | `int` | 3 |
| `Delay` | `TimeSpan` | 1 s |
| `BackoffFactor` | `double` | 2 |
| `MaxJitter` | `TimeSpan` | 500 ms |

---

## Error-handling model (read once — applies to every operation)

Operations are **throw-based**. On an error status the SDK throws `ApiException<TError>` (`src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs`, namespace `AmazonIotDeviceManagement.Core.Exceptions`) exposing `.Error` of type `TError` beside the `StatusCode`, `Headers` and `ContentType` of the response. There are two cases:

- **Case A — typed error.** `TError` is a generated `…Error : ApiError` class (namespace `AmazonIotDeviceManagement.Errors`) with status-specific `TryGet…(out …)` accessors (each returns `true` when that shape is present) plus the inherited `TryGetRawError([NotNullWhen(true)] out RawError? error)` fallback, and an exhaustive `Match` pair — `Match<TResult>(Func<T, TResult> on{Arm}…, Func<RawError, TResult> otherwise)` and its `Action` twin — with one `on…` arm per accessor, in the ordinal order of their names, and a required `otherwise` that receives the `RawError` of a status the operation does not declare. The operation blocks name the exact `TryGet…` methods and the HTTP status each maps to.
- **Case B — raw error.** `TError` is `RawError` (`src/AmazonIotDeviceManagement/Core/ErrorResponse/RawError.cs`, namespace `AmazonIotDeviceManagement.Core.ErrorResponse`): `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?`.

⚠ Each of the three lives in its own namespace. `src/AmazonIotDeviceManagement/Core/` holds several namespaces, so a catch block naming `ApiException<T>`, a typed `{Operation}Error` and `RawError` together needs a `using` for each.

`ApiException<TError>` is one leaf of the `SdkException` family (`src/AmazonIotDeviceManagement/Core/Exceptions/SdkException.cs`): a request that produced no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match its declared type as `ResponseDeserializationException`, and a required credential that is not configured, or one that could not be applied, as `AuthSchemeException`. Every one of them names the failed call. The full table is in [README → Error Handling](README.md#error-handling).

Core error types (`src/AmazonIotDeviceManagement/Core/ErrorResponse/`) — public members with their **declared types**, verbatim from source:

| Type | Public members | Source |
| --- | --- | --- |
| `ApiError` — abstract base of the 238 typed error classes in `src/AmazonIotDeviceManagement/Errors/` | `TryGetRawError([NotNullWhen(true)] out RawError? error): bool` | `src/AmazonIotDeviceManagement/Core/ErrorResponse/ApiError.cs` |
| `RawError` | `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | `src/AmazonIotDeviceManagement/Core/ErrorResponse/RawError.cs` |

Every accessor over a reference-type payload, on a typed error and on a `OneOf`/`AnyOf` union alike, is `[NotNullWhen(true)] out T?`: read the value inside the `if`, where the compiler has narrowed it; a value-type payload (`long`, `JsonElement`) stays a bare `out`.

Typed-error payload shapes (the `out` types in each operation page's error-accessor cells) are ordinary records/unions — no special handling. The operation's **Type sources** table gives the file that declares each one; read field names, declared types, and JSON wire names there, as for any other model.

```csharp
try
{
    await client.AcceptCertificateTransfer.AcceptCertificateTransferInvoke(new AcceptCertificateTransferRequest
    {
        CertificateId = "some example string",
    });
}
catch (ApiException<AcceptCertificateTransferError> ex)
{
    // Case A — typed error
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // Handle 480, 481, 482, 483, 484, 485, 486
    }
    else if (ex.Error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
catch (ApiException<RawError> ex)
{
    // Case B — raw error
    // ex.Error.StatusCode, ex.Error.ReadAsString(), ex.Error.ReadAsJson<T>()
}
```

**No-throw (`…Result`) variants: absent across this SDK** — every operation is throw-only. Of **238 operations**, **238 are Case A (typed)** and **0 are Case B (raw)**.

---

## Operations — by controller (66 groups, 238 operations)

Each links to a sub-page with one row per operation: signature, the request record's required members, query-param wire names (with the serialization style where the spec declares one), return type, error Case A/B, and Case A's typed accessors with their statuses. Each operation also carries a **Type sources** table — every type it names, with the file that declares it — so resolving a body, return, or error payload to its source is a lookup, never a search. `RawError` is excluded there (its members and path are above); an operation with no table names nothing but primitives and `RawError`.

**Each row states what is specific to its operation. Everything below holds for EVERY operation unless that operation's row says otherwise, so a row silent on one of these points is telling you the default here applies — take it and move on rather than opening the source to confirm it.**

| Applies to every operation | Stated where | A row appears only when |
| --- | --- | --- |
| **Throw-only** — no `…Result`/no-throw variant exists anywhere in this SDK | this page, Error-handling model | a no-throw sibling exists (none do at this SDK version) |
| **No pagination** — the operation returns a single response, not a `Pageable` | here | pagination is offered — the block carries a **Pagination** bullet naming the posture (page-, offset-, cursor- or link-based, or the `page`-without-page-size case) |
| **Case B error accessors are always these four** — `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | the `RawError` row above | never — a `Case B` label always implies exactly these four; Case A rows list their own typed accessors |
| **Server group `Default`** — base URL per Servers & auth below | here | the operation is on another group — its block carries a **Server group** bullet |
| **Inputs are one request record** — an operation that takes input takes a single request record as its first parameter; build it with an object initializer, using the property names in the record's source (its file is in the operation's **Type sources**). A member the row does not list as required is optional or already carries the spec's default | here | never — it always holds |

**The HTTP verb and route live on the operation itself**, in the source file named at the top of its operations page. This map is method-first: the C# method is the interface you call. When something wire-level needs the route — reproducing a raw request, pointing the client at a mock, reading a provider-side log — read it from that file; do not reconstruct it from memory or infer it from the method name.

**The endpoint's behavioural prose lives there too**, as the XML `<remarks>` on the method. Rows here give you the contract — names, types, shapes, errors. Where an operation's *semantics* decide what you must pass — a parameter whose value changes server-side behaviour, an ordering or exclusivity rule between fields — that is what `<remarks>` settles; read it there rather than filling it in from memory.

| Controller (`client.X`) | Ops | Page |
| --- | --- | --- |
| `AcceptCertificateTransfer` | 1 | [map/operations/AcceptCertificateTransfer.md](map/operations/AcceptCertificateTransfer.md) |
| `ActiveViolations` | 1 | [map/operations/ActiveViolations.md](map/operations/ActiveViolations.md) |
| `AttachedPolicies` | 1 | [map/operations/AttachedPolicies.md](map/operations/AttachedPolicies.md) |
| `Audit` | 25 | [map/operations/Audit.md](map/operations/Audit.md) |
| `Authorizer` | 5 | [map/operations/Authorizer.md](map/operations/Authorizer.md) |
| `Authorizers` | 1 | [map/operations/Authorizers.md](map/operations/Authorizers.md) |
| `BehaviorModelTraining` | 1 | [map/operations/BehaviorModelTraining.md](map/operations/BehaviorModelTraining.md) |
| `BillingGroups` | 8 | [map/operations/BillingGroups.md](map/operations/BillingGroups.md) |
| `CacertificateApi` | 4 | [map/operations/CacertificateApi.md](map/operations/CacertificateApi.md) |
| `Cacertificates` | 1 | [map/operations/Cacertificates.md](map/operations/Cacertificates.md) |
| `CancelCertificateTransfer` | 1 | [map/operations/CancelCertificateTransfer.md](map/operations/CancelCertificateTransfer.md) |
| `CertificateApi` | 2 | [map/operations/CertificateApi.md](map/operations/CertificateApi.md) |
| `Certificates` | 5 | [map/operations/Certificates.md](map/operations/Certificates.md) |
| `CertificatesByCa` | 1 | [map/operations/CertificatesByCa.md](map/operations/CertificatesByCa.md) |
| `CertificatesOutGoing` | 1 | [map/operations/CertificatesOutGoing.md](map/operations/CertificatesOutGoing.md) |
| `Confirmdestination` | 1 | [map/operations/Confirmdestination.md](map/operations/Confirmdestination.md) |
| `CustomMetric` | 4 | [map/operations/CustomMetric.md](map/operations/CustomMetric.md) |
| `CustomMetrics` | 1 | [map/operations/CustomMetrics.md](map/operations/CustomMetrics.md) |
| `DefaultAuthorizer` | 3 | [map/operations/DefaultAuthorizer.md](map/operations/DefaultAuthorizer.md) |
| `Destinations` | 5 | [map/operations/Destinations.md](map/operations/Destinations.md) |
| `Detect` | 5 | [map/operations/Detect.md](map/operations/Detect.md) |
| `Dimensions` | 5 | [map/operations/Dimensions.md](map/operations/Dimensions.md) |
| `DomainConfigurations` | 5 | [map/operations/DomainConfigurations.md](map/operations/DomainConfigurations.md) |
| `DynamicThingGroups` | 3 | [map/operations/DynamicThingGroups.md](map/operations/DynamicThingGroups.md) |
| `EffectivePolicies` | 1 | [map/operations/EffectivePolicies.md](map/operations/EffectivePolicies.md) |
| `Endpoint` | 1 | [map/operations/Endpoint.md](map/operations/Endpoint.md) |
| `EventConfigurationsApi` | 2 | [map/operations/EventConfigurationsApi.md](map/operations/EventConfigurationsApi.md) |
| `FleetMetric` | 4 | [map/operations/FleetMetric.md](map/operations/FleetMetric.md) |
| `FleetMetrics` | 1 | [map/operations/FleetMetrics.md](map/operations/FleetMetrics.md) |
| `Indexing` | 2 | [map/operations/Indexing.md](map/operations/Indexing.md) |
| `Indices` | 7 | [map/operations/Indices.md](map/operations/Indices.md) |
| `JobTemplates` | 4 | [map/operations/JobTemplates.md](map/operations/JobTemplates.md) |
| `Jobs` | 9 | [map/operations/Jobs.md](map/operations/Jobs.md) |
| `KeysAndCertificate` | 1 | [map/operations/KeysAndCertificate.md](map/operations/KeysAndCertificate.md) |
| `LoggingOptionsApi` | 2 | [map/operations/LoggingOptionsApi.md](map/operations/LoggingOptionsApi.md) |
| `ManagedJobTemplates` | 2 | [map/operations/ManagedJobTemplates.md](map/operations/ManagedJobTemplates.md) |
| `MetricValues` | 1 | [map/operations/MetricValues.md](map/operations/MetricValues.md) |
| `Mitigationactions` | 5 | [map/operations/Mitigationactions.md](map/operations/Mitigationactions.md) |
| `OtaUpdates` | 4 | [map/operations/OtaUpdates.md](map/operations/OtaUpdates.md) |
| `Policies` | 9 | [map/operations/Policies.md](map/operations/Policies.md) |
| `PolicyPrincipals` | 1 | [map/operations/PolicyPrincipals.md](map/operations/PolicyPrincipals.md) |
| `PolicyTargets` | 1 | [map/operations/PolicyTargets.md](map/operations/PolicyTargets.md) |
| `PrincipalPolicies` | 3 | [map/operations/PrincipalPolicies.md](map/operations/PrincipalPolicies.md) |
| `Principals` | 1 | [map/operations/Principals.md](map/operations/Principals.md) |
| `ProvisioningTemplates` | 10 | [map/operations/ProvisioningTemplates.md](map/operations/ProvisioningTemplates.md) |
| `Registrationcode` | 2 | [map/operations/Registrationcode.md](map/operations/Registrationcode.md) |
| `RejectCertificateTransfer` | 1 | [map/operations/RejectCertificateTransfer.md](map/operations/RejectCertificateTransfer.md) |
| `RoleAliases` | 5 | [map/operations/RoleAliases.md](map/operations/RoleAliases.md) |
| `Rules` | 7 | [map/operations/Rules.md](map/operations/Rules.md) |
| `SecurityProfileBehaviors` | 1 | [map/operations/SecurityProfileBehaviors.md](map/operations/SecurityProfileBehaviors.md) |
| `SecurityProfiles` | 8 | [map/operations/SecurityProfiles.md](map/operations/SecurityProfiles.md) |
| `SecurityProfilesForTarget` | 1 | [map/operations/SecurityProfilesForTarget.md](map/operations/SecurityProfilesForTarget.md) |
| `Streams` | 5 | [map/operations/Streams.md](map/operations/Streams.md) |
| `Tags` | 2 | [map/operations/Tags.md](map/operations/Tags.md) |
| `TargetPolicies` | 2 | [map/operations/TargetPolicies.md](map/operations/TargetPolicies.md) |
| `TestAuthorization` | 1 | [map/operations/TestAuthorization.md](map/operations/TestAuthorization.md) |
| `ThingGroups` | 9 | [map/operations/ThingGroups.md](map/operations/ThingGroups.md) |
| `ThingRegistrationTasks` | 5 | [map/operations/ThingRegistrationTasks.md](map/operations/ThingRegistrationTasks.md) |
| `ThingTypes` | 5 | [map/operations/ThingTypes.md](map/operations/ThingTypes.md) |
| `Things` | 14 | [map/operations/Things.md](map/operations/Things.md) |
| `TransferCertificate` | 1 | [map/operations/TransferCertificate.md](map/operations/TransferCertificate.md) |
| `Untag` | 1 | [map/operations/Untag.md](map/operations/Untag.md) |
| `V2LoggingLevel` | 3 | [map/operations/V2LoggingLevel.md](map/operations/V2LoggingLevel.md) |
| `V2LoggingOptions` | 2 | [map/operations/V2LoggingOptions.md](map/operations/V2LoggingOptions.md) |
| `ViolationEvents` | 1 | [map/operations/ViolationEvents.md](map/operations/ViolationEvents.md) |
| `Violations` | 1 | [map/operations/Violations.md](map/operations/Violations.md) |

---

## Models — where they live, how to build them

**Shapes live only in the source.** Every file under `src/AmazonIotDeviceManagement/Models/`, `src/AmazonIotDeviceManagement/Errors/` and `src/AmazonIotDeviceManagement/Requests/` declares exactly one public type, named after the file, and no two share a name — so a type name *is* its path. Take it from the operation's **Type sources** table, or build it from the kind's directory below. Never grep for a type.

| Group | Count | Directory (file = `<TypeName>.cs`) |
| --- | --- | --- |
| Records (plain `record` data models) | 617 | `src/AmazonIotDeviceManagement/Models/` |
| Enums (`OpenStringEnum<T>` / `OpenIntEnum<T>`) — C# member names + wire values | 237 | `src/AmazonIotDeviceManagement/Models/Enums/` |
| Typed error classes (`: ApiError`, one per Case A operation) | 238 | `src/AmazonIotDeviceManagement/Errors/` |
| Request records (one per operation that takes input; never serialized) | 238 | `src/AmazonIotDeviceManagement/Requests/` — a controller's records sit in a folder named after it (an operation with several tags is filed under the first tag it declares) |

Conventions: records are immutable, `init`-only; `required` properties must be set in the object initializer; `T?` is optional. A field's wire name is its `[JsonPropertyName]` and often differs from the C# name (`AmountInCents` ↔ `amount_in_cents`) — read it off the property, don't derive it. `OneOf`/`AnyOf` unions wrap `Optional<T>` variants — build via static factory or implicit conversion, read one variant via `TryGet…(out …)` or branch over all of them with the generated `Match`, which takes one `on{Variant}` handler per variant in declaration order and then `otherwise`, which receives the raw `JsonElement` of a value the SDK could not place: unions are open on read, so an unrecognised discriminator value or a body no variant accepts lands in `TryGetUnknown(out JsonElement)` and re-serializes verbatim; pass handlers by name, and treat an added or moved variant as a breaking change; `AllOf` compositions are not unions — every constituent is a `required` property, so set them all, and those constituent properties carry no `[JsonPropertyName]` and have no wire name of their own, because the generated converter flattens each constituent's own fields directly into the one parent JSON object. Enums are **not** C# enums — use the static members, whose names are PascalCase even when the wire value isn't (`CollectionMethod.Invoice`, not `.invoice`); there is no public factory, so resolve a raw value with `TryGetKnownValue` and branch with the generated `Match`, whose `otherwise` arm receives any value the SDK does not declare.

Namespaces by content type (add `using` accordingly):

| Contents | Namespace |
| --- | --- |
| Client & options (root) | `AmazonIotDeviceManagement` |
| Operation controllers (`src/AmazonIotDeviceManagement/Api/`) | `AmazonIotDeviceManagement.Api` |
| Records (`src/AmazonIotDeviceManagement/Models/`) | `AmazonIotDeviceManagement.Models` |
| Enums (`src/AmazonIotDeviceManagement/Models/Enums/`) | `AmazonIotDeviceManagement.Models.Enums` |
| Error classes (`src/AmazonIotDeviceManagement/Errors/`) | `AmazonIotDeviceManagement.Errors` |
| Request records (`src/AmazonIotDeviceManagement/Requests/`) | `AmazonIotDeviceManagement.Requests` — plus `.<Controller>` for a controller's records (an operation with several tags is filed under the first tag it declares) |

---

## Servers & auth

**API key (header `Authorization`).** Set `options.Hmac = "<api_key>"`, or `options.HmacProvider` to a delegate asked on every request; sent as the `Authorization` request header. Amazon Signature authorization v4

Operation blocks name their credential in an **Auth** bullet; an operation whose spec declares no scheme carries no such bullet.

- `AND` — every credential listed must be configured; the call fails before anything is sent, naming each one that is not.
- `OR` — the first configured credential that applies is sent, in the order listed; a configured one that fails falls through to the next; when none is configured the call fails before anything is sent, naming all of them.
- `OR anonymous` — the operation accepts anonymous callers: it is authenticated when a whole alternative listed before it is configured (every credential in an AND group), and sent without credentials otherwise.
- `(scopes: …)` — the OAuth2 scopes the operation's token is requested with; a client-credentials scheme mints one token per scope set.

A required credential you never configured fails the call with `AuthSchemeException` before anything is sent, so a `401` on an operation that requires a credential means the server rejected the one that was sent. A credential option left `null` is read from an environment variable when the client is constructed; the README's **Credentials from environment variables** table names them. A value set in code always wins, including the placeholder assignments in the **Getting a client** sample; delete the line for any credential you supply through an environment variable.

**Environments.** `options.Environment` selects the target environment (`src/AmazonIotDeviceManagement/Servers/ServerEnvironment.cs`):

| Environment | Value | Hosting |
| --- | --- | --- |
| `ServerEnvironment.Production` *(default)* | `production` | The AWS IoT multi-region endpoint |

**4 server groups.** Base-URL templates and override points (`options.Server.…`):

| Group | `Production` base URL | Override point |
| --- | --- | --- |
| `Default` | `http://iot.{region}.amazonaws.com` | `options.Server.Default.Production.BaseUrl` |
| `Secondary` | `https://iot.{region}.amazonaws.com` | `options.Server.Secondary.Production.BaseUrl` |
| `Tertiary` | `http://iot.{region}.amazonaws.com.cn` | `options.Server.Tertiary.Production.BaseUrl` |
| `Quaternary` | `https://iot.{region}.amazonaws.com.cn` | `options.Server.Quaternary.Production.BaseUrl` |

`Default` · `Production` template variables: `{region}` defaults to `Region.UsEast1` — override `options.Server.Default.Production.Region`.

`Secondary` · `Production` template variables: `{region}` defaults to `Region.UsEast1` — override `options.Server.Secondary.Production.Region`.

`Tertiary` · `Production` template variables: `{region}` defaults to `RegionAwsIoTAcceptCertificateTransferApi.CnNorth1` — override `options.Server.Tertiary.Production.Region`.

`Quaternary` · `Production` template variables: `{region}` defaults to `RegionAwsIoTAcceptCertificateTransferApi.CnNorth1` — override `options.Server.Quaternary.Production.Region`.

Retry/resilience is configurable via `options.Retry` (`RetryOptions`) and `options.Timeout`, the per-attempt timeout.

