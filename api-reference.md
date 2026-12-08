# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonIotDeviceManagementClient](src/AmazonIotDeviceManagement/AmazonIotDeviceManagementClient.cs)

## AcceptCertificateTransfer

> Source: [AcceptCertificateTransfer](src/AmazonIotDeviceManagement/Api/AcceptCertificateTransfer.cs)

<details>
<summary><code>Task AcceptCertificateTransferInvoke(AcceptCertificateTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts a pending certificate transfer. The default state of the certificate is INACTIVE.

To check for pending certificate transfers, call ListCertificates to enumerate your certificates.

Requires permission to access the AcceptCertificateTransfer action.

</dd>
</dl>

### Usage

<dl>
<dd>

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
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptCertificateTransferRequest](src/AmazonIotDeviceManagement/Requests/AcceptCertificateTransfer/AcceptCertificateTransferRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AcceptCertificateTransferError](src/AmazonIotDeviceManagement/Errors/AcceptCertificateTransferError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ActiveViolations

> Source: [ActiveViolations](src/AmazonIotDeviceManagement/Api/ActiveViolations.cs)

<details>
<summary><code>Task&lt;ListActiveViolationsResponse&gt; ListActiveViolations(ListActiveViolationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the active violations for a given Device Defender security profile.

Requires permission to access the ListActiveViolations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActiveViolations.ListActiveViolations(new ListActiveViolationsRequest());
    // TODO: Handle 'response' of type ListActiveViolationsResponse
}
catch (ApiException<ListActiveViolationsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListActiveViolationsRequest](src/AmazonIotDeviceManagement/Requests/ActiveViolations/ListActiveViolationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListActiveViolationsResponse](src/AmazonIotDeviceManagement/Models/ListActiveViolationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListActiveViolationsError](src/AmazonIotDeviceManagement/Errors/ListActiveViolationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AttachedPolicies

> Source: [AttachedPolicies](src/AmazonIotDeviceManagement/Api/AttachedPolicies.cs)

<details>
<summary><code>Task&lt;ListAttachedPoliciesResponse&gt; ListAttachedPolicies(ListAttachedPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the policies attached to the specified thing group.

Requires permission to access the ListAttachedPolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AttachedPolicies.ListAttachedPolicies(new ListAttachedPoliciesRequest
    {
        Target = "some example string",
    });
    // TODO: Handle 'response' of type ListAttachedPoliciesResponse
}
catch (ApiException<ListAttachedPoliciesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachedPoliciesRequest](src/AmazonIotDeviceManagement/Requests/AttachedPolicies/ListAttachedPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAttachedPoliciesResponse](src/AmazonIotDeviceManagement/Models/ListAttachedPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListAttachedPoliciesError](src/AmazonIotDeviceManagement/Errors/ListAttachedPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Audit

> Source: [Audit](src/AmazonIotDeviceManagement/Api/Audit.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelAuditMitigationActionsTask(CancelAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a mitigation action task that is in progress. If the task is not in progress, an InvalidRequestException occurs.

Requires permission to access the CancelAuditMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CancelAuditMitigationActionsTask(new CancelAuditMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelAuditMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelAuditMitigationActionsTaskRequest](src/AmazonIotDeviceManagement/Requests/Audit/CancelAuditMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CancelAuditMitigationActionsTaskError](src/AmazonIotDeviceManagement/Errors/CancelAuditMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelAuditTask(CancelAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an audit that is in progress. The audit can be either scheduled or on demand. If the audit isn't in progress, an "InvalidRequestException" occurs.

Requires permission to access the CancelAuditTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CancelAuditTask(new CancelAuditTaskRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelAuditTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelAuditTaskRequest](src/AmazonIotDeviceManagement/Requests/Audit/CancelAuditTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CancelAuditTaskError](src/AmazonIotDeviceManagement/Errors/CancelAuditTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateAuditSuppression(CreateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Device Defender audit suppression.

Requires permission to access the CreateAuditSuppression action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CreateAuditSuppression(new CreateAuditSuppressionRequest
    {
        Body = new AuditSuppressionsCreateRequest
        {
            CheckName = "some example string",
            ResourceIdentifier = new ResourceIdentifier(),
            ClientRequestToken = "some example string",
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateAuditSuppressionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAuditSuppressionRequest](src/AmazonIotDeviceManagement/Requests/Audit/CreateAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateAuditSuppressionError](src/AmazonIotDeviceManagement/Errors/CreateAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateScheduledAuditResponse&gt; CreateScheduledAudit(CreateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a scheduled audit that is run at a specified time interval.

Requires permission to access the CreateScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.CreateScheduledAudit(new CreateScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
        Body = new AuditScheduledauditsRequest
        {
            Frequency = Frequency.Daily,
            TargetCheckNames = ["some example string"],
        },
    });
    // TODO: Handle 'response' of type CreateScheduledAuditResponse
}
catch (ApiException<CreateScheduledAuditError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScheduledAuditRequest](src/AmazonIotDeviceManagement/Requests/Audit/CreateScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateScheduledAuditResponse](src/AmazonIotDeviceManagement/Models/CreateScheduledAuditResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateScheduledAuditError](src/AmazonIotDeviceManagement/Errors/CreateScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccountAuditConfiguration(DeleteAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores the default settings for Device Defender audits for this account. Any configuration data you entered is deleted and all audit checks are reset to disabled.

Requires permission to access the DeleteAccountAuditConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DeleteAccountAuditConfiguration(new DeleteAccountAuditConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAccountAuditConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountAuditConfigurationRequest](src/AmazonIotDeviceManagement/Requests/Audit/DeleteAccountAuditConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountAuditConfigurationError](src/AmazonIotDeviceManagement/Errors/DeleteAccountAuditConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAuditSuppression(DeleteAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Device Defender audit suppression.

Requires permission to access the DeleteAuditSuppression action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DeleteAuditSuppression(new DeleteAuditSuppressionRequest
    {
        Body = new AuditSuppressionsDeleteRequest
        {
            CheckName = "some example string",
            ResourceIdentifier = new ResourceIdentifier(),
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAuditSuppressionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAuditSuppressionRequest](src/AmazonIotDeviceManagement/Requests/Audit/DeleteAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteAuditSuppressionError](src/AmazonIotDeviceManagement/Errors/DeleteAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteScheduledAudit(DeleteScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a scheduled audit.

Requires permission to access the DeleteScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DeleteScheduledAudit(new DeleteScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteScheduledAuditError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScheduledAuditRequest](src/AmazonIotDeviceManagement/Requests/Audit/DeleteScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteScheduledAuditError](src/AmazonIotDeviceManagement/Errors/DeleteScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAccountAuditConfigurationResponse&gt; DescribeAccountAuditConfiguration(DescribeAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the Device Defender audit settings for this account. Settings include how audit notifications are sent and which audit checks are enabled or disabled.

Requires permission to access the DescribeAccountAuditConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAccountAuditConfiguration(new DescribeAccountAuditConfigurationRequest());
    // TODO: Handle 'response' of type DescribeAccountAuditConfigurationResponse
}
catch (ApiException<DescribeAccountAuditConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountAuditConfigurationRequest](src/AmazonIotDeviceManagement/Requests/Audit/DescribeAccountAuditConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAccountAuditConfigurationResponse](src/AmazonIotDeviceManagement/Models/DescribeAccountAuditConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountAuditConfigurationError](src/AmazonIotDeviceManagement/Errors/DescribeAccountAuditConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditFindingResponse&gt; DescribeAuditFinding(DescribeAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a single audit finding. Properties include the reason for noncompliance, the severity of the issue, and the start time when the audit that returned the finding.

Requires permission to access the DescribeAuditFinding action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditFinding(new DescribeAuditFindingRequest
    {
        FindingId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuditFindingResponse
}
catch (ApiException<DescribeAuditFindingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditFindingRequest](src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditFindingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditFindingResponse](src/AmazonIotDeviceManagement/Models/DescribeAuditFindingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditFindingError](src/AmazonIotDeviceManagement/Errors/DescribeAuditFindingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditMitigationActionsTaskResponse&gt; DescribeAuditMitigationActionsTask(DescribeAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an audit mitigation task that is used to apply mitigation actions to a set of audit findings. Properties include the actions being applied, the audit checks to which they're being applied, the task status, and aggregated task statistics.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditMitigationActionsTask(new DescribeAuditMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuditMitigationActionsTaskResponse
}
catch (ApiException<DescribeAuditMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditMitigationActionsTaskRequest](src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditMitigationActionsTaskResponse](src/AmazonIotDeviceManagement/Models/DescribeAuditMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditMitigationActionsTaskError](src/AmazonIotDeviceManagement/Errors/DescribeAuditMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditSuppressionResponse&gt; DescribeAuditSuppression(DescribeAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Defender audit suppression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditSuppression(new DescribeAuditSuppressionRequest
    {
        Body = new AuditSuppressionsDescribeRequest
        {
            CheckName = "some example string",
            ResourceIdentifier = new ResourceIdentifier(),
        },
    });
    // TODO: Handle 'response' of type DescribeAuditSuppressionResponse
}
catch (ApiException<DescribeAuditSuppressionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditSuppressionRequest](src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditSuppressionResponse](src/AmazonIotDeviceManagement/Models/DescribeAuditSuppressionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditSuppressionError](src/AmazonIotDeviceManagement/Errors/DescribeAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuditTaskResponse&gt; DescribeAuditTask(DescribeAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Defender audit.

Requires permission to access the DescribeAuditTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeAuditTask(new DescribeAuditTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuditTaskResponse
}
catch (ApiException<DescribeAuditTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuditTaskRequest](src/AmazonIotDeviceManagement/Requests/Audit/DescribeAuditTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuditTaskResponse](src/AmazonIotDeviceManagement/Models/DescribeAuditTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeAuditTaskError](src/AmazonIotDeviceManagement/Errors/DescribeAuditTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeScheduledAuditResponse&gt; DescribeScheduledAudit(DescribeScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a scheduled audit.

Requires permission to access the DescribeScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.DescribeScheduledAudit(new DescribeScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeScheduledAuditResponse
}
catch (ApiException<DescribeScheduledAuditError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScheduledAuditRequest](src/AmazonIotDeviceManagement/Requests/Audit/DescribeScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeScheduledAuditResponse](src/AmazonIotDeviceManagement/Models/DescribeScheduledAuditResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeScheduledAuditError](src/AmazonIotDeviceManagement/Errors/DescribeScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditFindingsResponse&gt; ListAuditFindings(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the findings (results) of a Device Defender audit or of the audits performed during a specified time period. (Findings are retained for 90 days.)

Requires permission to access the ListAuditFindings action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditFindings(new ListAuditFindingsRequest
    {
        Body = new AuditFindingsRequest(),
    });
    // TODO: Handle 'response' of type ListAuditFindingsResponse
}
catch (ApiException<ListAuditFindingsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditFindingsRequest](src/AmazonIotDeviceManagement/Requests/Audit/ListAuditFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditFindingsResponse](src/AmazonIotDeviceManagement/Models/ListAuditFindingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListAuditFindingsError](src/AmazonIotDeviceManagement/Errors/ListAuditFindingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditMitigationActionsExecutionsResponse&gt; ListAuditMitigationActionsExecutions(ListAuditMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of audit mitigation action tasks that were executed.

Requires permission to access the ListAuditMitigationActionsExecutions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditMitigationActionsExecutions(
        new ListAuditMitigationActionsExecutionsRequest
        {
            TaskId = "some example string",
            FindingId = "some example string",
        });
    // TODO: Handle 'response' of type ListAuditMitigationActionsExecutionsResponse
}
catch (ApiException<ListAuditMitigationActionsExecutionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditMitigationActionsExecutionsRequest](src/AmazonIotDeviceManagement/Requests/Audit/ListAuditMitigationActionsExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditMitigationActionsExecutionsResponse](src/AmazonIotDeviceManagement/Models/ListAuditMitigationActionsExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListAuditMitigationActionsExecutionsError](src/AmazonIotDeviceManagement/Errors/ListAuditMitigationActionsExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditMitigationActionsTasksResponse&gt; ListAuditMitigationActionsTasks(ListAuditMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of audit mitigation action tasks that match the specified filters.

Requires permission to access the ListAuditMitigationActionsTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditMitigationActionsTasks(new ListAuditMitigationActionsTasksRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListAuditMitigationActionsTasksResponse
}
catch (ApiException<ListAuditMitigationActionsTasksError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditMitigationActionsTasksRequest](src/AmazonIotDeviceManagement/Requests/Audit/ListAuditMitigationActionsTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditMitigationActionsTasksResponse](src/AmazonIotDeviceManagement/Models/ListAuditMitigationActionsTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListAuditMitigationActionsTasksError](src/AmazonIotDeviceManagement/Errors/ListAuditMitigationActionsTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditSuppressionsResponse&gt; ListAuditSuppressions(ListAuditSuppressionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your Device Defender audit listings.

Requires permission to access the ListAuditSuppressions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditSuppressions(new ListAuditSuppressionsRequest
    {
        Body = new AuditSuppressionsListRequest(),
    });
    // TODO: Handle 'response' of type ListAuditSuppressionsResponse
}
catch (ApiException<ListAuditSuppressionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditSuppressionsRequest](src/AmazonIotDeviceManagement/Requests/Audit/ListAuditSuppressionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditSuppressionsResponse](src/AmazonIotDeviceManagement/Models/ListAuditSuppressionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListAuditSuppressionsError](src/AmazonIotDeviceManagement/Errors/ListAuditSuppressionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditTasksResponse&gt; ListAuditTasks(ListAuditTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Device Defender audits that have been performed during a given time period.

Requires permission to access the ListAuditTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListAuditTasks(new ListAuditTasksRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListAuditTasksResponse
}
catch (ApiException<ListAuditTasksError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditTasksRequest](src/AmazonIotDeviceManagement/Requests/Audit/ListAuditTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditTasksResponse](src/AmazonIotDeviceManagement/Models/ListAuditTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListAuditTasksError](src/AmazonIotDeviceManagement/Errors/ListAuditTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRelatedResourcesForAuditFindingResponse&gt; ListRelatedResourcesForAuditFinding(ListRelatedResourcesForAuditFindingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The related resources of an Audit finding. The following resources can be returned from calling this API:

DEVICE_CERTIFICATE

CA_CERTIFICATE

IOT_POLICY

COGNITO_IDENTITY_POOL

CLIENT_ID

ACCOUNT_SETTINGS

ROLE_ALIAS

IAM_ROLE

ISSUER_CERTIFICATE

This API is similar to DescribeAuditFinding's RelatedResources but provides pagination and is not limited to 10 resources. When calling DescribeAuditFinding for the intermediate CA revoked for active device certificates check, RelatedResources will not be populated. You must use this API, ListRelatedResourcesForAuditFinding, to list the certificates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListRelatedResourcesForAuditFinding(new ListRelatedResourcesForAuditFindingRequest
    {
        FindingId = "some example string",
    });
    // TODO: Handle 'response' of type ListRelatedResourcesForAuditFindingResponse
}
catch (ApiException<ListRelatedResourcesForAuditFindingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRelatedResourcesForAuditFindingRequest](src/AmazonIotDeviceManagement/Requests/Audit/ListRelatedResourcesForAuditFindingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRelatedResourcesForAuditFindingResponse](src/AmazonIotDeviceManagement/Models/ListRelatedResourcesForAuditFindingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListRelatedResourcesForAuditFindingError](src/AmazonIotDeviceManagement/Errors/ListRelatedResourcesForAuditFindingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListScheduledAuditsResponse&gt; ListScheduledAudits(ListScheduledAuditsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of your scheduled audits.

Requires permission to access the ListScheduledAudits action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.ListScheduledAudits(new ListScheduledAuditsRequest());
    // TODO: Handle 'response' of type ListScheduledAuditsResponse
}
catch (ApiException<ListScheduledAuditsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScheduledAuditsRequest](src/AmazonIotDeviceManagement/Requests/Audit/ListScheduledAuditsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListScheduledAuditsResponse](src/AmazonIotDeviceManagement/Models/ListScheduledAuditsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListScheduledAuditsError](src/AmazonIotDeviceManagement/Errors/ListScheduledAuditsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAuditMitigationActionsTaskResponse&gt; StartAuditMitigationActionsTask(StartAuditMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a task that applies a set of mitigation actions to the specified target.

Requires permission to access the StartAuditMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.StartAuditMitigationActionsTask(new StartAuditMitigationActionsTaskRequest
    {
        TaskId = "some example string",
        Body = new AuditMitigationactionsTasksRequest
        {
            Target = new AuditMitigationActionsTaskTarget(),
            AuditCheckToActionsMapping = new Dictionary<string, JsonElement>(),
            ClientRequestToken = "some example string",
        },
    });
    // TODO: Handle 'response' of type StartAuditMitigationActionsTaskResponse
}
catch (ApiException<StartAuditMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAuditMitigationActionsTaskRequest](src/AmazonIotDeviceManagement/Requests/Audit/StartAuditMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAuditMitigationActionsTaskResponse](src/AmazonIotDeviceManagement/Models/StartAuditMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[StartAuditMitigationActionsTaskError](src/AmazonIotDeviceManagement/Errors/StartAuditMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartOnDemandAuditTaskResponse&gt; StartOnDemandAuditTask(StartOnDemandAuditTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an on-demand Device Defender audit.

Requires permission to access the StartOnDemandAuditTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.StartOnDemandAuditTask(new StartOnDemandAuditTaskRequest
    {
        Body = new AuditTasksRequest { TargetCheckNames = ["some example string"] },
    });
    // TODO: Handle 'response' of type StartOnDemandAuditTaskResponse
}
catch (ApiException<StartOnDemandAuditTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartOnDemandAuditTaskRequest](src/AmazonIotDeviceManagement/Requests/Audit/StartOnDemandAuditTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartOnDemandAuditTaskResponse](src/AmazonIotDeviceManagement/Models/StartOnDemandAuditTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[StartOnDemandAuditTaskError](src/AmazonIotDeviceManagement/Errors/StartOnDemandAuditTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAccountAuditConfiguration(UpdateAccountAuditConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures or reconfigures the Device Defender audit settings for this account. Settings include how audit notifications are sent and which audit checks are enabled or disabled.

Requires permission to access the UpdateAccountAuditConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.UpdateAccountAuditConfiguration(new UpdateAccountAuditConfigurationRequest
    {
        Body = new AuditConfigurationRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateAccountAuditConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccountAuditConfigurationRequest](src/AmazonIotDeviceManagement/Requests/Audit/UpdateAccountAuditConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateAccountAuditConfigurationError](src/AmazonIotDeviceManagement/Errors/UpdateAccountAuditConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAuditSuppression(UpdateAuditSuppressionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Device Defender audit suppression.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.UpdateAuditSuppression(new UpdateAuditSuppressionRequest
    {
        Body = new AuditSuppressionsUpdateRequest
        {
            CheckName = "some example string",
            ResourceIdentifier = new ResourceIdentifier(),
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateAuditSuppressionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAuditSuppressionRequest](src/AmazonIotDeviceManagement/Requests/Audit/UpdateAuditSuppressionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateAuditSuppressionError](src/AmazonIotDeviceManagement/Errors/UpdateAuditSuppressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateScheduledAuditResponse&gt; UpdateScheduledAudit(UpdateScheduledAuditRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a scheduled audit, including which checks are performed and how often the audit takes place.

Requires permission to access the UpdateScheduledAudit action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audit.UpdateScheduledAudit(new UpdateScheduledAuditRequest
    {
        ScheduledAuditName = "some example string",
        Body = new AuditScheduledauditsRequestUpdateScheduledAudit(),
    });
    // TODO: Handle 'response' of type UpdateScheduledAuditResponse
}
catch (ApiException<UpdateScheduledAuditError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScheduledAuditRequest](src/AmazonIotDeviceManagement/Requests/Audit/UpdateScheduledAuditRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateScheduledAuditResponse](src/AmazonIotDeviceManagement/Models/UpdateScheduledAuditResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateScheduledAuditError](src/AmazonIotDeviceManagement/Errors/UpdateScheduledAuditError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Authorizer

> Source: [Authorizer](src/AmazonIotDeviceManagement/Api/Authorizer.cs)

<details>
<summary><code>Task&lt;CreateAuthorizerResponse&gt; CreateAuthorizer(CreateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an authorizer.

Requires permission to access the CreateAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.CreateAuthorizer(new CreateAuthorizerRequest
    {
        AuthorizerName = "some example string",
        Body = new AuthorizerRequest { AuthorizerFunctionArn = "some example string" },
    });
    // TODO: Handle 'response' of type CreateAuthorizerResponse
}
catch (ApiException<CreateAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/Authorizer/CreateAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAuthorizerResponse](src/AmazonIotDeviceManagement/Models/CreateAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateAuthorizerError](src/AmazonIotDeviceManagement/Errors/CreateAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAuthorizer(DeleteAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an authorizer.

Requires permission to access the DeleteAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.DeleteAuthorizer(new DeleteAuthorizerRequest
    {
        AuthorizerName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/Authorizer/DeleteAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteAuthorizerError](src/AmazonIotDeviceManagement/Errors/DeleteAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAuthorizerResponse&gt; DescribeAuthorizer(DescribeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an authorizer.

Requires permission to access the DescribeAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.DescribeAuthorizer(new DescribeAuthorizerRequest
    {
        AuthorizerName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAuthorizerResponse
}
catch (ApiException<DescribeAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/Authorizer/DescribeAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAuthorizerResponse](src/AmazonIotDeviceManagement/Models/DescribeAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeAuthorizerError](src/AmazonIotDeviceManagement/Errors/DescribeAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TestInvokeAuthorizerResponse&gt; TestInvokeAuthorizer(TestInvokeAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests a custom authorization behavior by invoking a specified custom authorizer. Use this to test and debug the custom authorization behavior of devices that connect to the IoT device gateway.

Requires permission to access the TestInvokeAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.TestInvokeAuthorizer(new TestInvokeAuthorizerRequest
    {
        AuthorizerName = "some example string",
        Body = new AuthorizerTestRequest(),
    });
    // TODO: Handle 'response' of type TestInvokeAuthorizerResponse
}
catch (ApiException<TestInvokeAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestInvokeAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/Authorizer/TestInvokeAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TestInvokeAuthorizerResponse](src/AmazonIotDeviceManagement/Models/TestInvokeAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[TestInvokeAuthorizerError](src/AmazonIotDeviceManagement/Errors/TestInvokeAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAuthorizerResponse&gt; UpdateAuthorizer(UpdateAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an authorizer.

Requires permission to access the UpdateAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizer.UpdateAuthorizer(new UpdateAuthorizerRequest
    {
        AuthorizerName = "some example string",
        Body = new AuthorizerRequestUpdateAuthorizer(),
    });
    // TODO: Handle 'response' of type UpdateAuthorizerResponse
}
catch (ApiException<UpdateAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/Authorizer/UpdateAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAuthorizerResponse](src/AmazonIotDeviceManagement/Models/UpdateAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateAuthorizerError](src/AmazonIotDeviceManagement/Errors/UpdateAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Authorizers

> Source: [Authorizers](src/AmazonIotDeviceManagement/Api/Authorizers.cs)

<details>
<summary><code>Task&lt;ListAuthorizersResponse&gt; ListAuthorizers(ListAuthorizersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the authorizers registered in your account.

Requires permission to access the ListAuthorizers action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Authorizers.ListAuthorizers(new ListAuthorizersRequest());
    // TODO: Handle 'response' of type ListAuthorizersResponse
}
catch (ApiException<ListAuthorizersError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuthorizersRequest](src/AmazonIotDeviceManagement/Requests/Authorizers/ListAuthorizersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuthorizersResponse](src/AmazonIotDeviceManagement/Models/ListAuthorizersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListAuthorizersError](src/AmazonIotDeviceManagement/Errors/ListAuthorizersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BehaviorModelTraining

> Source: [BehaviorModelTraining](src/AmazonIotDeviceManagement/Api/BehaviorModelTraining.cs)

<details>
<summary><code>Task&lt;GetBehaviorModelTrainingSummariesResponse&gt; GetBehaviorModelTrainingSummaries(GetBehaviorModelTrainingSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a Device Defender's ML Detect Security Profile training model's status.

Requires permission to access the GetBehaviorModelTrainingSummaries action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BehaviorModelTraining.GetBehaviorModelTrainingSummaries(
        new GetBehaviorModelTrainingSummariesRequest());
    // TODO: Handle 'response' of type GetBehaviorModelTrainingSummariesResponse
}
catch (ApiException<GetBehaviorModelTrainingSummariesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBehaviorModelTrainingSummariesRequest](src/AmazonIotDeviceManagement/Requests/BehaviorModelTraining/GetBehaviorModelTrainingSummariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBehaviorModelTrainingSummariesResponse](src/AmazonIotDeviceManagement/Models/GetBehaviorModelTrainingSummariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetBehaviorModelTrainingSummariesError](src/AmazonIotDeviceManagement/Errors/GetBehaviorModelTrainingSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BillingGroups

> Source: [BillingGroups](src/AmazonIotDeviceManagement/Api/BillingGroups.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddThingToBillingGroup(AddThingToBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a thing to a billing group.

Requires permission to access the AddThingToBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.AddThingToBillingGroup(new AddThingToBillingGroupRequest
    {
        Body = new BillingGroupsAddThingToBillingGroupRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddThingToBillingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddThingToBillingGroupRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/AddThingToBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AddThingToBillingGroupError](src/AmazonIotDeviceManagement/Errors/AddThingToBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateBillingGroupResponse&gt; CreateBillingGroup(CreateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a billing group.

Requires permission to access the CreateBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.CreateBillingGroup(new CreateBillingGroupRequest
    {
        BillingGroupName = "some example string",
        Body = new BillingGroupsRequest(),
    });
    // TODO: Handle 'response' of type CreateBillingGroupResponse
}
catch (ApiException<CreateBillingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBillingGroupRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/CreateBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBillingGroupResponse](src/AmazonIotDeviceManagement/Models/CreateBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateBillingGroupError](src/AmazonIotDeviceManagement/Errors/CreateBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteBillingGroup(DeleteBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the billing group.

Requires permission to access the DeleteBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.DeleteBillingGroup(new DeleteBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteBillingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBillingGroupRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/DeleteBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteBillingGroupError](src/AmazonIotDeviceManagement/Errors/DeleteBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeBillingGroupResponse&gt; DescribeBillingGroup(DescribeBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a billing group.

Requires permission to access the DescribeBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.DescribeBillingGroup(new DescribeBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeBillingGroupResponse
}
catch (ApiException<DescribeBillingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBillingGroupRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/DescribeBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeBillingGroupResponse](src/AmazonIotDeviceManagement/Models/DescribeBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeBillingGroupError](src/AmazonIotDeviceManagement/Errors/DescribeBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBillingGroupsResponse&gt; ListBillingGroups(ListBillingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the billing groups you have created.

Requires permission to access the ListBillingGroups action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.ListBillingGroups(new ListBillingGroupsRequest());
    // TODO: Handle 'response' of type ListBillingGroupsResponse
}
catch (ApiException<ListBillingGroupsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBillingGroupsRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/ListBillingGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBillingGroupsResponse](src/AmazonIotDeviceManagement/Models/ListBillingGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListBillingGroupsError](src/AmazonIotDeviceManagement/Errors/ListBillingGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsInBillingGroupResponse&gt; ListThingsInBillingGroup(ListThingsInBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things you have added to the given billing group.

Requires permission to access the ListThingsInBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.ListThingsInBillingGroup(new ListThingsInBillingGroupRequest
    {
        BillingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingsInBillingGroupResponse
}
catch (ApiException<ListThingsInBillingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsInBillingGroupRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/ListThingsInBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsInBillingGroupResponse](src/AmazonIotDeviceManagement/Models/ListThingsInBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingsInBillingGroupError](src/AmazonIotDeviceManagement/Errors/ListThingsInBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveThingFromBillingGroup(RemoveThingFromBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the given thing from the billing group.

Requires permission to access the RemoveThingFromBillingGroup action.

This call is asynchronous. It might take several seconds for the detachment to propagate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.RemoveThingFromBillingGroup(new RemoveThingFromBillingGroupRequest
    {
        Body = new BillingGroupsRemoveThingFromBillingGroupRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveThingFromBillingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveThingFromBillingGroupRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/RemoveThingFromBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[RemoveThingFromBillingGroupError](src/AmazonIotDeviceManagement/Errors/RemoveThingFromBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBillingGroupResponse&gt; UpdateBillingGroup(UpdateBillingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates information about the billing group.

Requires permission to access the UpdateBillingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BillingGroups.UpdateBillingGroup(new UpdateBillingGroupRequest
    {
        BillingGroupName = "some example string",
        Body = new BillingGroupsRequestUpdateBillingGroup { BillingGroupProperties = new BillingGroupProperties() },
    });
    // TODO: Handle 'response' of type UpdateBillingGroupResponse
}
catch (ApiException<UpdateBillingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBillingGroupRequest](src/AmazonIotDeviceManagement/Requests/BillingGroups/UpdateBillingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBillingGroupResponse](src/AmazonIotDeviceManagement/Models/UpdateBillingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateBillingGroupError](src/AmazonIotDeviceManagement/Errors/UpdateBillingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CacertificateApi

> Source: [CacertificateApi](src/AmazonIotDeviceManagement/Api/CacertificateApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCaCertificate(DeleteCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a registered CA certificate.

Requires permission to access the DeleteCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CacertificateApi.DeleteCaCertificate(new DeleteCaCertificateRequest
    {
        CaCertificateId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCaCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCaCertificateRequest](src/AmazonIotDeviceManagement/Requests/CacertificateApi/DeleteCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteCaCertificateError](src/AmazonIotDeviceManagement/Errors/DeleteCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCaCertificateResponse&gt; DescribeCaCertificate(DescribeCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a registered CA certificate.

Requires permission to access the DescribeCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CacertificateApi.DescribeCaCertificate(new DescribeCaCertificateRequest
    {
        CaCertificateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCaCertificateResponse
}
catch (ApiException<DescribeCaCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCaCertificateRequest](src/AmazonIotDeviceManagement/Requests/CacertificateApi/DescribeCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCaCertificateResponse](src/AmazonIotDeviceManagement/Models/DescribeCaCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeCaCertificateError](src/AmazonIotDeviceManagement/Errors/DescribeCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCaCertificateResponse&gt; RegisterCaCertificate(RegisterCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a CA certificate with Amazon Web Services IoT Core. There is no limit to the number of CA certificates you can register in your Amazon Web Services account. You can register up to 10 CA certificates with the same CA subject field per Amazon Web Services account.

Requires permission to access the RegisterCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CacertificateApi.RegisterCaCertificate(new RegisterCaCertificateRequest
    {
        Body = new CacertificateRequestRegisterCaCertificate { CaCertificate = "some example string" },
    });
    // TODO: Handle 'response' of type RegisterCaCertificateResponse
}
catch (ApiException<RegisterCaCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCaCertificateRequest](src/AmazonIotDeviceManagement/Requests/CacertificateApi/RegisterCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCaCertificateResponse](src/AmazonIotDeviceManagement/Models/RegisterCaCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[RegisterCaCertificateError](src/AmazonIotDeviceManagement/Errors/RegisterCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCaCertificate(UpdateCaCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a registered CA certificate.

Requires permission to access the UpdateCACertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacertificateApi.UpdateCaCertificate(new UpdateCaCertificateRequest
    {
        CaCertificateId = "some example string",
        Body = new CacertificateRequest(),
    });
}
catch (ApiException<UpdateCaCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCaCertificateRequest](src/AmazonIotDeviceManagement/Requests/CacertificateApi/UpdateCaCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateCaCertificateError](src/AmazonIotDeviceManagement/Errors/UpdateCaCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Cacertificates

> Source: [Cacertificates](src/AmazonIotDeviceManagement/Api/Cacertificates.cs)

<details>
<summary><code>Task&lt;ListCaCertificatesResponse&gt; ListCaCertificates(ListCaCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the CA certificates registered for your Amazon Web Services account.

The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results.

Requires permission to access the ListCACertificates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cacertificates.ListCaCertificates(new ListCaCertificatesRequest());
    // TODO: Handle 'response' of type ListCaCertificatesResponse
}
catch (ApiException<ListCaCertificatesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCaCertificatesRequest](src/AmazonIotDeviceManagement/Requests/Cacertificates/ListCaCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCaCertificatesResponse](src/AmazonIotDeviceManagement/Models/ListCaCertificatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListCaCertificatesError](src/AmazonIotDeviceManagement/Errors/ListCaCertificatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CancelCertificateTransfer

> Source: [CancelCertificateTransfer](src/AmazonIotDeviceManagement/Api/CancelCertificateTransfer.cs)

<details>
<summary><code>Task CancelCertificateTransferInvoke(CancelCertificateTransferRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a pending transfer for the specified certificate.

Note Only the transfer source account can use this operation to cancel a transfer. (Transfer destinations can use RejectCertificateTransfer instead.) After transfer, IoT returns the certificate to the source account in the INACTIVE state. After the destination account has accepted the transfer, the transfer cannot be cancelled.

After a certificate transfer is cancelled, the status of the certificate changes from PENDING_TRANSFER to INACTIVE.

Requires permission to access the CancelCertificateTransfer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CancelCertificateTransfer.CancelCertificateTransferInvoke(new CancelCertificateTransferRequest
    {
        CertificateId = "some example string",
    });
}
catch (ApiException<CancelCertificateTransferError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelCertificateTransferRequest](src/AmazonIotDeviceManagement/Requests/CancelCertificateTransfer/CancelCertificateTransferRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CancelCertificateTransferError](src/AmazonIotDeviceManagement/Errors/CancelCertificateTransferError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificateApi

> Source: [CertificateApi](src/AmazonIotDeviceManagement/Api/CertificateApi.cs)

<details>
<summary><code>Task&lt;RegisterCertificateResponse&gt; RegisterCertificate(RegisterCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a device certificate with IoT in the same certificate mode as the signing CA. If you have more than one CA certificate that has the same subject field, you must specify the CA certificate that was used to sign the device certificate being registered.

Requires permission to access the RegisterCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateApi.RegisterCertificate(new RegisterCertificateRequest
    {
        Body = new CertificateRegisterRequest { CertificatePem = "some example string" },
    });
    // TODO: Handle 'response' of type RegisterCertificateResponse
}
catch (ApiException<RegisterCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCertificateRequest](src/AmazonIotDeviceManagement/Requests/CertificateApi/RegisterCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCertificateResponse](src/AmazonIotDeviceManagement/Models/RegisterCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[RegisterCertificateError](src/AmazonIotDeviceManagement/Errors/RegisterCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCertificateWithoutCaResponse&gt; RegisterCertificateWithoutCa(RegisterCertificateWithoutCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Register a certificate that does not have a certificate authority (CA). For supported certificates, consult Certificate signing algorithms supported by IoT.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateApi.RegisterCertificateWithoutCa(new RegisterCertificateWithoutCaRequest
    {
        Body = new CertificateRegisterNoCaRequest { CertificatePem = "some example string" },
    });
    // TODO: Handle 'response' of type RegisterCertificateWithoutCaResponse
}
catch (ApiException<RegisterCertificateWithoutCaError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCertificateWithoutCaRequest](src/AmazonIotDeviceManagement/Requests/CertificateApi/RegisterCertificateWithoutCaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCertificateWithoutCaResponse](src/AmazonIotDeviceManagement/Models/RegisterCertificateWithoutCaResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[RegisterCertificateWithoutCaError](src/AmazonIotDeviceManagement/Errors/RegisterCertificateWithoutCaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Certificates

> Source: [Certificates](src/AmazonIotDeviceManagement/Api/Certificates.cs)

<details>
<summary><code>Task&lt;CreateCertificateFromCsrResponse&gt; CreateCertificateFromCsr(CreateCertificateFromCsrRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an X.509 certificate using the specified certificate signing request.

Requires permission to access the CreateCertificateFromCsr action.

The CSR must include a public key that is either an RSA key with a length of at least 2048 bits or an ECC key from NIST P-25 or NIST P-384 curves. For supported certificates, consult Certificate signing algorithms supported by IoT.

Reusing the same certificate signing request (CSR) results in a distinct certificate.

You can create multiple certificates in a batch by creating a directory, copying multiple .csr files into that directory, and then specifying that directory on the command line. The following commands show how to create a batch of certificates given a batch of CSRs. In the following commands, we assume that a set of CSRs are located inside of the directory my-csr-directory:

On Linux and OS X, the command is:

$ ls my-csr-directory/ | xargs -I {} aws iot create-certificate-from-csr --certificate-signing-request file://my-csr-directory/{}

This command lists all of the CSRs in my-csr-directory and pipes each CSR file name to the aws iot create-certificate-from-csr Amazon Web Services CLI command to create a certificate for the corresponding CSR.

You can also run the aws iot create-certificate-from-csr part of the command in parallel to speed up the certificate creation process:

$ ls my-csr-directory/ | xargs -P 10 -I {} aws iot create-certificate-from-csr --certificate-signing-request file://my-csr-directory/{}

On Windows PowerShell, the command to create certificates for all CSRs in my-csr-directory is:

> ls -Name my-csr-directory | %{aws iot create-certificate-from-csr --certificate-signing-request file://my-csr-directory/$_}

On a Windows command prompt, the command to create certificates for all CSRs in my-csr-directory is:

> forfiles /p my-csr-directory /c "cmd /c aws iot create-certificate-from-csr --certificate-signing-request file://@path"

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.CreateCertificateFromCsr(new CreateCertificateFromCsrRequest
    {
        Body = new CertificatesRequest { CertificateSigningRequest = "some example string" },
    });
    // TODO: Handle 'response' of type CreateCertificateFromCsrResponse
}
catch (ApiException<CreateCertificateFromCsrError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCertificateFromCsrRequest](src/AmazonIotDeviceManagement/Requests/Certificates/CreateCertificateFromCsrRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCertificateFromCsrResponse](src/AmazonIotDeviceManagement/Models/CreateCertificateFromCsrResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateCertificateFromCsrError](src/AmazonIotDeviceManagement/Errors/CreateCertificateFromCsrError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCertificate(DeleteCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified certificate.

A certificate cannot be deleted if it has a policy or IoT thing attached to it or if its status is set to ACTIVE. To delete a certificate, first use the DetachPolicy action to detach all policies. Next, use the UpdateCertificate action to set the certificate to the INACTIVE status.

Requires permission to access the DeleteCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Certificates.DeleteCertificate(new DeleteCertificateRequest { CertificateId = "some example string" });
}
catch (ApiException<DeleteCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCertificateRequest](src/AmazonIotDeviceManagement/Requests/Certificates/DeleteCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteCertificateError](src/AmazonIotDeviceManagement/Errors/DeleteCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCertificateResponse&gt; DescribeCertificate(DescribeCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified certificate.

Requires permission to access the DescribeCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.DescribeCertificate(new DescribeCertificateRequest
    {
        CertificateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCertificateResponse
}
catch (ApiException<DescribeCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCertificateRequest](src/AmazonIotDeviceManagement/Requests/Certificates/DescribeCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCertificateResponse](src/AmazonIotDeviceManagement/Models/DescribeCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeCertificateError](src/AmazonIotDeviceManagement/Errors/DescribeCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCertificatesResponse&gt; ListCertificates(ListCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the certificates registered in your Amazon Web Services account.

The results are paginated with a default page size of 25. You can use the returned marker to retrieve additional results.

Requires permission to access the ListCertificates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Certificates.ListCertificates(new ListCertificatesRequest());
    // TODO: Handle 'response' of type ListCertificatesResponse
}
catch (ApiException<ListCertificatesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCertificatesRequest](src/AmazonIotDeviceManagement/Requests/Certificates/ListCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCertificatesResponse](src/AmazonIotDeviceManagement/Models/ListCertificatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListCertificatesError](src/AmazonIotDeviceManagement/Errors/ListCertificatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCertificate(UpdateCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of the specified certificate. This operation is idempotent.

Requires permission to access the UpdateCertificate action.

Certificates must be in the ACTIVE state to authenticate devices that use a certificate to connect to IoT.

Within a few minutes of updating a certificate from the ACTIVE state to any other state, IoT disconnects all devices that used that certificate to connect. Devices cannot use a certificate that is not in the ACTIVE state to reconnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Certificates.UpdateCertificate(new UpdateCertificateRequest
    {
        CertificateId = "some example string",
        NewStatus = CertificateStatus.Active,
    });
}
catch (ApiException<UpdateCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCertificateRequest](src/AmazonIotDeviceManagement/Requests/Certificates/UpdateCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateCertificateError](src/AmazonIotDeviceManagement/Errors/UpdateCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificatesByCa

> Source: [CertificatesByCa](src/AmazonIotDeviceManagement/Api/CertificatesByCa.cs)

<details>
<summary><code>Task&lt;ListCertificatesByCaResponse&gt; ListCertificatesByCa(ListCertificatesByCaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the device certificates signed by the specified CA certificate.

Requires permission to access the ListCertificatesByCA action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificatesByCa.ListCertificatesByCa(new ListCertificatesByCaRequest
    {
        CaCertificateId = "some example string",
    });
    // TODO: Handle 'response' of type ListCertificatesByCaResponse
}
catch (ApiException<ListCertificatesByCaError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCertificatesByCaRequest](src/AmazonIotDeviceManagement/Requests/CertificatesByCa/ListCertificatesByCaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCertificatesByCaResponse](src/AmazonIotDeviceManagement/Models/ListCertificatesByCaResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListCertificatesByCaError](src/AmazonIotDeviceManagement/Errors/ListCertificatesByCaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificatesOutGoing

> Source: [CertificatesOutGoing](src/AmazonIotDeviceManagement/Api/CertificatesOutGoing.cs)

<details>
<summary><code>Task&lt;ListOutgoingCertificatesResponse&gt; ListOutgoingCertificates(ListOutgoingCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists certificates that are being transferred but not yet accepted.

Requires permission to access the ListOutgoingCertificates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificatesOutGoing.ListOutgoingCertificates(new ListOutgoingCertificatesRequest());
    // TODO: Handle 'response' of type ListOutgoingCertificatesResponse
}
catch (ApiException<ListOutgoingCertificatesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOutgoingCertificatesRequest](src/AmazonIotDeviceManagement/Requests/CertificatesOutGoing/ListOutgoingCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOutgoingCertificatesResponse](src/AmazonIotDeviceManagement/Models/ListOutgoingCertificatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListOutgoingCertificatesError](src/AmazonIotDeviceManagement/Errors/ListOutgoingCertificatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Confirmdestination

> Source: [Confirmdestination](src/AmazonIotDeviceManagement/Api/Confirmdestination.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfirmTopicRuleDestination(ConfirmTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms a topic rule destination. When you create a rule requiring a destination, IoT sends a confirmation message to the endpoint or base address you specify. The message includes a token which you pass back when calling ConfirmTopicRuleDestination to confirm that you own or have access to the endpoint.

Requires permission to access the ConfirmTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Confirmdestination.ConfirmTopicRuleDestination(new ConfirmTopicRuleDestinationRequest
    {
        ConfirmationToken = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfirmTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmTopicRuleDestinationRequest](src/AmazonIotDeviceManagement/Requests/Confirmdestination/ConfirmTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ConfirmTopicRuleDestinationError](src/AmazonIotDeviceManagement/Errors/ConfirmTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomMetric

> Source: [CustomMetric](src/AmazonIotDeviceManagement/Api/CustomMetric.cs)

<details>
<summary><code>Task&lt;CreateCustomMetricResponse&gt; CreateCustomMetric(CreateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this API to define a Custom Metric published by your devices to Device Defender.

Requires permission to access the CreateCustomMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.CreateCustomMetric(new CreateCustomMetricRequest
    {
        MetricName = "some example string",
        Body = new CustomMetricRequest
        {
            MetricType = MetricType.StringList,
            ClientRequestToken = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreateCustomMetricResponse
}
catch (ApiException<CreateCustomMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomMetricRequest](src/AmazonIotDeviceManagement/Requests/CustomMetric/CreateCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCustomMetricResponse](src/AmazonIotDeviceManagement/Models/CreateCustomMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateCustomMetricError](src/AmazonIotDeviceManagement/Errors/CreateCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomMetric(DeleteCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Device Defender detect custom metric.

Requires permission to access the DeleteCustomMetric action.

Before you can delete a custom metric, you must first remove the custom metric from all security profiles it's a part of. The security profile associated with the custom metric can be found using the ListSecurityProfiles API with metricName set to your custom metric name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.DeleteCustomMetric(new DeleteCustomMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomMetricRequest](src/AmazonIotDeviceManagement/Requests/CustomMetric/DeleteCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomMetricError](src/AmazonIotDeviceManagement/Errors/DeleteCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCustomMetricResponse&gt; DescribeCustomMetric(DescribeCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Defender detect custom metric.

Requires permission to access the DescribeCustomMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.DescribeCustomMetric(new DescribeCustomMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCustomMetricResponse
}
catch (ApiException<DescribeCustomMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomMetricRequest](src/AmazonIotDeviceManagement/Requests/CustomMetric/DescribeCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCustomMetricResponse](src/AmazonIotDeviceManagement/Models/DescribeCustomMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomMetricError](src/AmazonIotDeviceManagement/Errors/DescribeCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCustomMetricResponse&gt; UpdateCustomMetric(UpdateCustomMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Device Defender detect custom metric.

Requires permission to access the UpdateCustomMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetric.UpdateCustomMetric(new UpdateCustomMetricRequest
    {
        MetricName = "some example string",
        Body = new CustomMetricRequestUpdateCustomMetric { DisplayName = "some example string" },
    });
    // TODO: Handle 'response' of type UpdateCustomMetricResponse
}
catch (ApiException<UpdateCustomMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomMetricRequest](src/AmazonIotDeviceManagement/Requests/CustomMetric/UpdateCustomMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCustomMetricResponse](src/AmazonIotDeviceManagement/Models/UpdateCustomMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomMetricError](src/AmazonIotDeviceManagement/Errors/UpdateCustomMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomMetrics

> Source: [CustomMetrics](src/AmazonIotDeviceManagement/Api/CustomMetrics.cs)

<details>
<summary><code>Task&lt;ListCustomMetricsResponse&gt; ListCustomMetrics(ListCustomMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your Device Defender detect custom metrics.

Requires permission to access the ListCustomMetrics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomMetrics.ListCustomMetrics(new ListCustomMetricsRequest());
    // TODO: Handle 'response' of type ListCustomMetricsResponse
}
catch (ApiException<ListCustomMetricsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomMetricsRequest](src/AmazonIotDeviceManagement/Requests/CustomMetrics/ListCustomMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomMetricsResponse](src/AmazonIotDeviceManagement/Models/ListCustomMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListCustomMetricsError](src/AmazonIotDeviceManagement/Errors/ListCustomMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DefaultAuthorizer

> Source: [DefaultAuthorizer](src/AmazonIotDeviceManagement/Api/DefaultAuthorizer.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ClearDefaultAuthorizer(ClearDefaultAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clears the default authorizer.

Requires permission to access the ClearDefaultAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DefaultAuthorizer.ClearDefaultAuthorizer(new ClearDefaultAuthorizerRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ClearDefaultAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ClearDefaultAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/DefaultAuthorizer/ClearDefaultAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ClearDefaultAuthorizerError](src/AmazonIotDeviceManagement/Errors/ClearDefaultAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDefaultAuthorizerResponse&gt; DescribeDefaultAuthorizer(DescribeDefaultAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the default authorizer.

Requires permission to access the DescribeDefaultAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DefaultAuthorizer.DescribeDefaultAuthorizer(new DescribeDefaultAuthorizerRequest());
    // TODO: Handle 'response' of type DescribeDefaultAuthorizerResponse
}
catch (ApiException<DescribeDefaultAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDefaultAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/DefaultAuthorizer/DescribeDefaultAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDefaultAuthorizerResponse](src/AmazonIotDeviceManagement/Models/DescribeDefaultAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeDefaultAuthorizerError](src/AmazonIotDeviceManagement/Errors/DescribeDefaultAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SetDefaultAuthorizerResponse&gt; SetDefaultAuthorizer(SetDefaultAuthorizerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the default authorizer. This will be used if a websocket connection is made without specifying an authorizer.

Requires permission to access the SetDefaultAuthorizer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DefaultAuthorizer.SetDefaultAuthorizer(new SetDefaultAuthorizerRequest
    {
        Body = new DefaultAuthorizerRequest { AuthorizerName = "some example string" },
    });
    // TODO: Handle 'response' of type SetDefaultAuthorizerResponse
}
catch (ApiException<SetDefaultAuthorizerError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetDefaultAuthorizerRequest](src/AmazonIotDeviceManagement/Requests/DefaultAuthorizer/SetDefaultAuthorizerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SetDefaultAuthorizerResponse](src/AmazonIotDeviceManagement/Models/SetDefaultAuthorizerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[SetDefaultAuthorizerError](src/AmazonIotDeviceManagement/Errors/SetDefaultAuthorizerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Destinations

> Source: [Destinations](src/AmazonIotDeviceManagement/Api/Destinations.cs)

<details>
<summary><code>Task&lt;CreateTopicRuleDestinationResponse&gt; CreateTopicRuleDestination(CreateTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a topic rule destination. The destination must be confirmed prior to use.

Requires permission to access the CreateTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.CreateTopicRuleDestination(new CreateTopicRuleDestinationRequest
    {
        Body = new DestinationsRequest { DestinationConfiguration = new DestinationConfiguration() },
    });
    // TODO: Handle 'response' of type CreateTopicRuleDestinationResponse
}
catch (ApiException<CreateTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTopicRuleDestinationRequest](src/AmazonIotDeviceManagement/Requests/Destinations/CreateTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateTopicRuleDestinationResponse](src/AmazonIotDeviceManagement/Models/CreateTopicRuleDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateTopicRuleDestinationError](src/AmazonIotDeviceManagement/Errors/CreateTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteTopicRuleDestination(DeleteTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a topic rule destination.

Requires permission to access the DeleteTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.DeleteTopicRuleDestination(new DeleteTopicRuleDestinationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTopicRuleDestinationRequest](src/AmazonIotDeviceManagement/Requests/Destinations/DeleteTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteTopicRuleDestinationError](src/AmazonIotDeviceManagement/Errors/DeleteTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTopicRuleDestinationResponse&gt; GetTopicRuleDestination(GetTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a topic rule destination.

Requires permission to access the GetTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.GetTopicRuleDestination(new GetTopicRuleDestinationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type GetTopicRuleDestinationResponse
}
catch (ApiException<GetTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTopicRuleDestinationRequest](src/AmazonIotDeviceManagement/Requests/Destinations/GetTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTopicRuleDestinationResponse](src/AmazonIotDeviceManagement/Models/GetTopicRuleDestinationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetTopicRuleDestinationError](src/AmazonIotDeviceManagement/Errors/GetTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTopicRuleDestinationsResponse&gt; ListTopicRuleDestinations(ListTopicRuleDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the topic rule destinations in your Amazon Web Services account.

Requires permission to access the ListTopicRuleDestinations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.ListTopicRuleDestinations(new ListTopicRuleDestinationsRequest());
    // TODO: Handle 'response' of type ListTopicRuleDestinationsResponse
}
catch (ApiException<ListTopicRuleDestinationsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTopicRuleDestinationsRequest](src/AmazonIotDeviceManagement/Requests/Destinations/ListTopicRuleDestinationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTopicRuleDestinationsResponse](src/AmazonIotDeviceManagement/Models/ListTopicRuleDestinationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListTopicRuleDestinationsError](src/AmazonIotDeviceManagement/Errors/ListTopicRuleDestinationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateTopicRuleDestination(UpdateTopicRuleDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a topic rule destination. You use this to change the status, endpoint URL, or confirmation URL of the destination.

Requires permission to access the UpdateTopicRuleDestination action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Destinations.UpdateTopicRuleDestination(new UpdateTopicRuleDestinationRequest
    {
        Body = new DestinationsRequestUpdateTopicRuleDestination
        {
            Arn = "some example string",
            Status = StatusAwsIoTDestinationsApi.Enabled,
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateTopicRuleDestinationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTopicRuleDestinationRequest](src/AmazonIotDeviceManagement/Requests/Destinations/UpdateTopicRuleDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateTopicRuleDestinationError](src/AmazonIotDeviceManagement/Errors/UpdateTopicRuleDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Detect

> Source: [Detect](src/AmazonIotDeviceManagement/Api/Detect.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelDetectMitigationActionsTask(CancelDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a Device Defender ML Detect mitigation action.

Requires permission to access the CancelDetectMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.CancelDetectMitigationActionsTask(new CancelDetectMitigationActionsTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelDetectMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelDetectMitigationActionsTaskRequest](src/AmazonIotDeviceManagement/Requests/Detect/CancelDetectMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CancelDetectMitigationActionsTaskError](src/AmazonIotDeviceManagement/Errors/CancelDetectMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDetectMitigationActionsTaskResponse&gt; DescribeDetectMitigationActionsTask(DescribeDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Defender ML Detect mitigation action.

Requires permission to access the DescribeDetectMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.DescribeDetectMitigationActionsTask(
        new DescribeDetectMitigationActionsTaskRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type DescribeDetectMitigationActionsTaskResponse
}
catch (ApiException<DescribeDetectMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDetectMitigationActionsTaskRequest](src/AmazonIotDeviceManagement/Requests/Detect/DescribeDetectMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDetectMitigationActionsTaskResponse](src/AmazonIotDeviceManagement/Models/DescribeDetectMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeDetectMitigationActionsTaskError](src/AmazonIotDeviceManagement/Errors/DescribeDetectMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDetectMitigationActionsExecutionsResponse&gt; ListDetectMitigationActionsExecutions(ListDetectMitigationActionsExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists mitigation actions executions for a Device Defender ML Detect Security Profile.

Requires permission to access the ListDetectMitigationActionsExecutions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.ListDetectMitigationActionsExecutions(
        new ListDetectMitigationActionsExecutionsRequest());
    // TODO: Handle 'response' of type ListDetectMitigationActionsExecutionsResponse
}
catch (ApiException<ListDetectMitigationActionsExecutionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDetectMitigationActionsExecutionsRequest](src/AmazonIotDeviceManagement/Requests/Detect/ListDetectMitigationActionsExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDetectMitigationActionsExecutionsResponse](src/AmazonIotDeviceManagement/Models/ListDetectMitigationActionsExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListDetectMitigationActionsExecutionsError](src/AmazonIotDeviceManagement/Errors/ListDetectMitigationActionsExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDetectMitigationActionsTasksResponse&gt; ListDetectMitigationActionsTasks(ListDetectMitigationActionsTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List of Device Defender ML Detect mitigation actions tasks.

Requires permission to access the ListDetectMitigationActionsTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.ListDetectMitigationActionsTasks(new ListDetectMitigationActionsTasksRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListDetectMitigationActionsTasksResponse
}
catch (ApiException<ListDetectMitigationActionsTasksError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDetectMitigationActionsTasksRequest](src/AmazonIotDeviceManagement/Requests/Detect/ListDetectMitigationActionsTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDetectMitigationActionsTasksResponse](src/AmazonIotDeviceManagement/Models/ListDetectMitigationActionsTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListDetectMitigationActionsTasksError](src/AmazonIotDeviceManagement/Errors/ListDetectMitigationActionsTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDetectMitigationActionsTaskResponse&gt; StartDetectMitigationActionsTask(StartDetectMitigationActionsTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a Device Defender ML Detect mitigation actions task.

Requires permission to access the StartDetectMitigationActionsTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Detect.StartDetectMitigationActionsTask(new StartDetectMitigationActionsTaskRequest
    {
        TaskId = "some example string",
        Body = new DetectMitigationactionsTasksRequest
        {
            Target = new DetectMitigationActionsTaskTarget(),
            Actions = ["some example string"],
            ClientRequestToken = "some example string",
        },
    });
    // TODO: Handle 'response' of type StartDetectMitigationActionsTaskResponse
}
catch (ApiException<StartDetectMitigationActionsTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDetectMitigationActionsTaskRequest](src/AmazonIotDeviceManagement/Requests/Detect/StartDetectMitigationActionsTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDetectMitigationActionsTaskResponse](src/AmazonIotDeviceManagement/Models/StartDetectMitigationActionsTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[StartDetectMitigationActionsTaskError](src/AmazonIotDeviceManagement/Errors/StartDetectMitigationActionsTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Dimensions

> Source: [Dimensions](src/AmazonIotDeviceManagement/Api/Dimensions.cs)

<details>
<summary><code>Task&lt;CreateDimensionResponse&gt; CreateDimension(CreateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a dimension that you can use to limit the scope of a metric used in a security profile for IoT Device Defender. For example, using a TOPIC_FILTER dimension, you can narrow down the scope of the metric only to MQTT topics whose name match the pattern specified in the dimension.

Requires permission to access the CreateDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.CreateDimension(new CreateDimensionRequest
    {
        Name = "some example string",
        Body = new DimensionsRequest
        {
            StringValues = ["some example string"],
            ClientRequestToken = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreateDimensionResponse
}
catch (ApiException<CreateDimensionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDimensionRequest](src/AmazonIotDeviceManagement/Requests/Dimensions/CreateDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDimensionResponse](src/AmazonIotDeviceManagement/Models/CreateDimensionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateDimensionError](src/AmazonIotDeviceManagement/Errors/CreateDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDimension(DeleteDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified dimension from your Amazon Web Services accounts.

Requires permission to access the DeleteDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.DeleteDimension(new DeleteDimensionRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDimensionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDimensionRequest](src/AmazonIotDeviceManagement/Requests/Dimensions/DeleteDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteDimensionError](src/AmazonIotDeviceManagement/Errors/DeleteDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDimensionResponse&gt; DescribeDimension(DescribeDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about a dimension that is defined in your Amazon Web Services accounts.

Requires permission to access the DescribeDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.DescribeDimension(new DescribeDimensionRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDimensionResponse
}
catch (ApiException<DescribeDimensionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDimensionRequest](src/AmazonIotDeviceManagement/Requests/Dimensions/DescribeDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDimensionResponse](src/AmazonIotDeviceManagement/Models/DescribeDimensionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeDimensionError](src/AmazonIotDeviceManagement/Errors/DescribeDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDimensionsResponse&gt; ListDimensions(ListDimensionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the set of dimensions that are defined for your Amazon Web Services accounts.

Requires permission to access the ListDimensions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.ListDimensions(new ListDimensionsRequest());
    // TODO: Handle 'response' of type ListDimensionsResponse
}
catch (ApiException<ListDimensionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDimensionsRequest](src/AmazonIotDeviceManagement/Requests/Dimensions/ListDimensionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDimensionsResponse](src/AmazonIotDeviceManagement/Models/ListDimensionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListDimensionsError](src/AmazonIotDeviceManagement/Errors/ListDimensionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDimensionResponse&gt; UpdateDimension(UpdateDimensionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the definition for a dimension. You cannot change the type of a dimension after it is created (you can delete it and recreate it).

Requires permission to access the UpdateDimension action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Dimensions.UpdateDimension(new UpdateDimensionRequest
    {
        Name = "some example string",
        Body = new DimensionsRequestUpdateDimension { StringValues = ["some example string"] },
    });
    // TODO: Handle 'response' of type UpdateDimensionResponse
}
catch (ApiException<UpdateDimensionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDimensionRequest](src/AmazonIotDeviceManagement/Requests/Dimensions/UpdateDimensionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDimensionResponse](src/AmazonIotDeviceManagement/Models/UpdateDimensionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateDimensionError](src/AmazonIotDeviceManagement/Errors/UpdateDimensionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DomainConfigurations

> Source: [DomainConfigurations](src/AmazonIotDeviceManagement/Api/DomainConfigurations.cs)

<details>
<summary><code>Task&lt;CreateDomainConfigurationResponse&gt; CreateDomainConfiguration(CreateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a domain configuration.

Requires permission to access the CreateDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.CreateDomainConfiguration(new CreateDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
        Body = new DomainConfigurationsRequest(),
    });
    // TODO: Handle 'response' of type CreateDomainConfigurationResponse
}
catch (ApiException<CreateDomainConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainConfigurationRequest](src/AmazonIotDeviceManagement/Requests/DomainConfigurations/CreateDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDomainConfigurationResponse](src/AmazonIotDeviceManagement/Models/CreateDomainConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateDomainConfigurationError](src/AmazonIotDeviceManagement/Errors/CreateDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDomainConfiguration(DeleteDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified domain configuration.

Requires permission to access the DeleteDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.DeleteDomainConfiguration(new DeleteDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDomainConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainConfigurationRequest](src/AmazonIotDeviceManagement/Requests/DomainConfigurations/DeleteDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainConfigurationError](src/AmazonIotDeviceManagement/Errors/DeleteDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainConfigurationResponse&gt; DescribeDomainConfiguration(DescribeDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets summary information about a domain configuration.

Requires permission to access the DescribeDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.DescribeDomainConfiguration(new DescribeDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainConfigurationResponse
}
catch (ApiException<DescribeDomainConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainConfigurationRequest](src/AmazonIotDeviceManagement/Requests/DomainConfigurations/DescribeDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainConfigurationResponse](src/AmazonIotDeviceManagement/Models/DescribeDomainConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainConfigurationError](src/AmazonIotDeviceManagement/Errors/DescribeDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainConfigurationsResponse&gt; ListDomainConfigurations(ListDomainConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of domain configurations for the user. This list is sorted alphabetically by domain configuration name.

Requires permission to access the ListDomainConfigurations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.ListDomainConfigurations(new ListDomainConfigurationsRequest());
    // TODO: Handle 'response' of type ListDomainConfigurationsResponse
}
catch (ApiException<ListDomainConfigurationsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainConfigurationsRequest](src/AmazonIotDeviceManagement/Requests/DomainConfigurations/ListDomainConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainConfigurationsResponse](src/AmazonIotDeviceManagement/Models/ListDomainConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListDomainConfigurationsError](src/AmazonIotDeviceManagement/Errors/ListDomainConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDomainConfigurationResponse&gt; UpdateDomainConfiguration(UpdateDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates values stored in the domain configuration. Domain configurations for default endpoints can't be updated.

Requires permission to access the UpdateDomainConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DomainConfigurations.UpdateDomainConfiguration(new UpdateDomainConfigurationRequest
    {
        DomainConfigurationName = "some example string",
        Body = new DomainConfigurationsRequestUpdateDomainConfiguration(),
    });
    // TODO: Handle 'response' of type UpdateDomainConfigurationResponse
}
catch (ApiException<UpdateDomainConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainConfigurationRequest](src/AmazonIotDeviceManagement/Requests/DomainConfigurations/UpdateDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDomainConfigurationResponse](src/AmazonIotDeviceManagement/Models/UpdateDomainConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainConfigurationError](src/AmazonIotDeviceManagement/Errors/UpdateDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DynamicThingGroups

> Source: [DynamicThingGroups](src/AmazonIotDeviceManagement/Api/DynamicThingGroups.cs)

<details>
<summary><code>Task&lt;CreateDynamicThingGroupResponse&gt; CreateDynamicThingGroup(CreateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a dynamic thing group.

Requires permission to access the CreateDynamicThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DynamicThingGroups.CreateDynamicThingGroup(new CreateDynamicThingGroupRequest
    {
        ThingGroupName = "some example string",
        Body = new DynamicThingGroupsRequest { QueryString = "some example string" },
    });
    // TODO: Handle 'response' of type CreateDynamicThingGroupResponse
}
catch (ApiException<CreateDynamicThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDynamicThingGroupRequest](src/AmazonIotDeviceManagement/Requests/DynamicThingGroups/CreateDynamicThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDynamicThingGroupResponse](src/AmazonIotDeviceManagement/Models/CreateDynamicThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateDynamicThingGroupError](src/AmazonIotDeviceManagement/Errors/CreateDynamicThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDynamicThingGroup(DeleteDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a dynamic thing group.

Requires permission to access the DeleteDynamicThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DynamicThingGroups.DeleteDynamicThingGroup(new DeleteDynamicThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDynamicThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDynamicThingGroupRequest](src/AmazonIotDeviceManagement/Requests/DynamicThingGroups/DeleteDynamicThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteDynamicThingGroupError](src/AmazonIotDeviceManagement/Errors/DeleteDynamicThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDynamicThingGroupResponse&gt; UpdateDynamicThingGroup(UpdateDynamicThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a dynamic thing group.

Requires permission to access the UpdateDynamicThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DynamicThingGroups.UpdateDynamicThingGroup(new UpdateDynamicThingGroupRequest
    {
        ThingGroupName = "some example string",
        Body = new DynamicThingGroupsRequestUpdateDynamicThingGroup
        {
            ThingGroupProperties = new ThingGroupProperties(),
        },
    });
    // TODO: Handle 'response' of type UpdateDynamicThingGroupResponse
}
catch (ApiException<UpdateDynamicThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDynamicThingGroupRequest](src/AmazonIotDeviceManagement/Requests/DynamicThingGroups/UpdateDynamicThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDynamicThingGroupResponse](src/AmazonIotDeviceManagement/Models/UpdateDynamicThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateDynamicThingGroupError](src/AmazonIotDeviceManagement/Errors/UpdateDynamicThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EffectivePolicies

> Source: [EffectivePolicies](src/AmazonIotDeviceManagement/Api/EffectivePolicies.cs)

<details>
<summary><code>Task&lt;GetEffectivePoliciesResponse&gt; GetEffectivePolicies(GetEffectivePoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of the policies that have an effect on the authorization behavior of the specified device when it connects to the IoT device gateway.

Requires permission to access the GetEffectivePolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EffectivePolicies.GetEffectivePolicies(new GetEffectivePoliciesRequest
    {
        Body = new EffectivePoliciesRequest(),
    });
    // TODO: Handle 'response' of type GetEffectivePoliciesResponse
}
catch (ApiException<GetEffectivePoliciesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEffectivePoliciesRequest](src/AmazonIotDeviceManagement/Requests/EffectivePolicies/GetEffectivePoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEffectivePoliciesResponse](src/AmazonIotDeviceManagement/Models/GetEffectivePoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetEffectivePoliciesError](src/AmazonIotDeviceManagement/Errors/GetEffectivePoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Endpoint

> Source: [Endpoint](src/AmazonIotDeviceManagement/Api/Endpoint.cs)

<details>
<summary><code>Task&lt;DescribeEndpointResponse&gt; DescribeEndpoint(DescribeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a unique endpoint specific to the Amazon Web Services account making the call.

Requires permission to access the DescribeEndpoint action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoint.DescribeEndpoint(new DescribeEndpointRequest());
    // TODO: Handle 'response' of type DescribeEndpointResponse
}
catch (ApiException<DescribeEndpointError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointRequest](src/AmazonIotDeviceManagement/Requests/Endpoint/DescribeEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEndpointResponse](src/AmazonIotDeviceManagement/Models/DescribeEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeEndpointError](src/AmazonIotDeviceManagement/Errors/DescribeEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventConfigurationsApi

> Source: [EventConfigurationsApi](src/AmazonIotDeviceManagement/Api/EventConfigurationsApi.cs)

<details>
<summary><code>Task&lt;DescribeEventConfigurationsResponse&gt; DescribeEventConfigurations(DescribeEventConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes event configurations.

Requires permission to access the DescribeEventConfigurations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventConfigurationsApi.DescribeEventConfigurations(
        new DescribeEventConfigurationsRequest());
    // TODO: Handle 'response' of type DescribeEventConfigurationsResponse
}
catch (ApiException<DescribeEventConfigurationsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventConfigurationsRequest](src/AmazonIotDeviceManagement/Requests/EventConfigurationsApi/DescribeEventConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEventConfigurationsResponse](src/AmazonIotDeviceManagement/Models/DescribeEventConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeEventConfigurationsError](src/AmazonIotDeviceManagement/Errors/DescribeEventConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateEventConfigurations(UpdateEventConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the event configurations.

Requires permission to access the UpdateEventConfigurations action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventConfigurationsApi.UpdateEventConfigurations(new UpdateEventConfigurationsRequest
    {
        Body = new EventConfigurationsRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateEventConfigurationsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventConfigurationsRequest](src/AmazonIotDeviceManagement/Requests/EventConfigurationsApi/UpdateEventConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateEventConfigurationsError](src/AmazonIotDeviceManagement/Errors/UpdateEventConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FleetMetric

> Source: [FleetMetric](src/AmazonIotDeviceManagement/Api/FleetMetric.cs)

<details>
<summary><code>Task&lt;CreateFleetMetricResponse&gt; CreateFleetMetric(CreateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a fleet metric.

Requires permission to access the CreateFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetric.CreateFleetMetric(new CreateFleetMetricRequest
    {
        MetricName = "some example string",
        Body = new FleetMetricRequest
        {
            QueryString = "some example string",
            AggregationType = new AggregationTypeFleetMetricRequest(),
            Period = 1,
            AggregationField = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreateFleetMetricResponse
}
catch (ApiException<CreateFleetMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFleetMetricRequest](src/AmazonIotDeviceManagement/Requests/FleetMetric/CreateFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFleetMetricResponse](src/AmazonIotDeviceManagement/Models/CreateFleetMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateFleetMetricError](src/AmazonIotDeviceManagement/Errors/CreateFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteFleetMetric(DeleteFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified fleet metric. Returns successfully with no error if the deletion is successful or you specify a fleet metric that doesn't exist.

Requires permission to access the DeleteFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FleetMetric.DeleteFleetMetric(new DeleteFleetMetricRequest { MetricName = "some example string" });
}
catch (ApiException<DeleteFleetMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetMetricRequest](src/AmazonIotDeviceManagement/Requests/FleetMetric/DeleteFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetMetricError](src/AmazonIotDeviceManagement/Errors/DeleteFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFleetMetricResponse&gt; DescribeFleetMetric(DescribeFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified fleet metric.

Requires permission to access the DescribeFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetric.DescribeFleetMetric(new DescribeFleetMetricRequest
    {
        MetricName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeFleetMetricResponse
}
catch (ApiException<DescribeFleetMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFleetMetricRequest](src/AmazonIotDeviceManagement/Requests/FleetMetric/DescribeFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFleetMetricResponse](src/AmazonIotDeviceManagement/Models/DescribeFleetMetricResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeFleetMetricError](src/AmazonIotDeviceManagement/Errors/DescribeFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateFleetMetric(UpdateFleetMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the data for a fleet metric.

Requires permission to access the UpdateFleetMetric action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.FleetMetric.UpdateFleetMetric(new UpdateFleetMetricRequest
    {
        MetricName = "some example string",
        Body = new FleetMetricRequestUpdateFleetMetric { IndexName = "some example string" },
    });
}
catch (ApiException<UpdateFleetMetricError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFleetMetricRequest](src/AmazonIotDeviceManagement/Requests/FleetMetric/UpdateFleetMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateFleetMetricError](src/AmazonIotDeviceManagement/Errors/UpdateFleetMetricError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FleetMetrics

> Source: [FleetMetrics](src/AmazonIotDeviceManagement/Api/FleetMetrics.cs)

<details>
<summary><code>Task&lt;ListFleetMetricsResponse&gt; ListFleetMetrics(ListFleetMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all your fleet metrics.

Requires permission to access the ListFleetMetrics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FleetMetrics.ListFleetMetrics(new ListFleetMetricsRequest());
    // TODO: Handle 'response' of type ListFleetMetricsResponse
}
catch (ApiException<ListFleetMetricsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetMetricsRequest](src/AmazonIotDeviceManagement/Requests/FleetMetrics/ListFleetMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFleetMetricsResponse](src/AmazonIotDeviceManagement/Models/ListFleetMetricsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListFleetMetricsError](src/AmazonIotDeviceManagement/Errors/ListFleetMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Indexing

> Source: [Indexing](src/AmazonIotDeviceManagement/Api/Indexing.cs)

<details>
<summary><code>Task&lt;GetIndexingConfigurationResponse&gt; GetIndexingConfiguration(GetIndexingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the indexing configuration.

Requires permission to access the GetIndexingConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indexing.GetIndexingConfiguration(new GetIndexingConfigurationRequest());
    // TODO: Handle 'response' of type GetIndexingConfigurationResponse
}
catch (ApiException<GetIndexingConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIndexingConfigurationRequest](src/AmazonIotDeviceManagement/Requests/Indexing/GetIndexingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIndexingConfigurationResponse](src/AmazonIotDeviceManagement/Models/GetIndexingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetIndexingConfigurationError](src/AmazonIotDeviceManagement/Errors/GetIndexingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateIndexingConfiguration(UpdateIndexingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the search configuration.

Requires permission to access the UpdateIndexingConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indexing.UpdateIndexingConfiguration(new UpdateIndexingConfigurationRequest
    {
        Body = new IndexingConfigRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateIndexingConfigurationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIndexingConfigurationRequest](src/AmazonIotDeviceManagement/Requests/Indexing/UpdateIndexingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateIndexingConfigurationError](src/AmazonIotDeviceManagement/Errors/UpdateIndexingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Indices

> Source: [Indices](src/AmazonIotDeviceManagement/Api/Indices.cs)

<details>
<summary><code>Task&lt;DescribeIndexResponse&gt; DescribeIndex(DescribeIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a search index.

Requires permission to access the DescribeIndex action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.DescribeIndex(new DescribeIndexRequest { IndexName = "some example string" });
    // TODO: Handle 'response' of type DescribeIndexResponse
}
catch (ApiException<DescribeIndexError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIndexRequest](src/AmazonIotDeviceManagement/Requests/Indices/DescribeIndexRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeIndexResponse](src/AmazonIotDeviceManagement/Models/DescribeIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeIndexError](src/AmazonIotDeviceManagement/Errors/DescribeIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBucketsAggregationResponse&gt; GetBucketsAggregation(GetBucketsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Aggregates on indexed data with search queries pertaining to particular fields.

Requires permission to access the GetBucketsAggregation action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetBucketsAggregation(new GetBucketsAggregationRequest
    {
        Body = new IndicesBucketsRequest
        {
            QueryString = "some example string",
            AggregationField = "some example string",
            BucketsAggregationType = new BucketsAggregationType(),
        },
    });
    // TODO: Handle 'response' of type GetBucketsAggregationResponse
}
catch (ApiException<GetBucketsAggregationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBucketsAggregationRequest](src/AmazonIotDeviceManagement/Requests/Indices/GetBucketsAggregationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBucketsAggregationResponse](src/AmazonIotDeviceManagement/Models/GetBucketsAggregationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetBucketsAggregationError](src/AmazonIotDeviceManagement/Errors/GetBucketsAggregationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCardinalityResponse&gt; GetCardinality(GetCardinalityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the approximate count of unique values that match the query.

Requires permission to access the GetCardinality action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetCardinality(new GetCardinalityRequest
    {
        Body = new IndicesCardinalityRequest { QueryString = "some example string" },
    });
    // TODO: Handle 'response' of type GetCardinalityResponse
}
catch (ApiException<GetCardinalityError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCardinalityRequest](src/AmazonIotDeviceManagement/Requests/Indices/GetCardinalityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCardinalityResponse](src/AmazonIotDeviceManagement/Models/GetCardinalityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetCardinalityError](src/AmazonIotDeviceManagement/Errors/GetCardinalityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPercentilesResponse&gt; GetPercentiles(GetPercentilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Groups the aggregated values that match the query into percentile groupings. The default percentile groupings are: 1,5,25,50,75,95,99, although you can specify your own when you call GetPercentiles. This function returns a value for each percentile group specified (or the default percentile groupings). The percentile group "1" contains the aggregated field value that occurs in approximately one percent of the values that match the query. The percentile group "5" contains the aggregated field value that occurs in approximately five percent of the values that match the query, and so on. The result is an approximation, the more values that match the query, the more accurate the percentile values.

Requires permission to access the GetPercentiles action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetPercentiles(new GetPercentilesRequest
    {
        Body = new IndicesPercentilesRequest { QueryString = "some example string" },
    });
    // TODO: Handle 'response' of type GetPercentilesResponse
}
catch (ApiException<GetPercentilesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPercentilesRequest](src/AmazonIotDeviceManagement/Requests/Indices/GetPercentilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPercentilesResponse](src/AmazonIotDeviceManagement/Models/GetPercentilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetPercentilesError](src/AmazonIotDeviceManagement/Errors/GetPercentilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStatisticsResponse&gt; GetStatistics(GetStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the count, average, sum, minimum, maximum, sum of squares, variance, and standard deviation for the specified aggregated field. If the aggregation field is of type String, only the count statistic is returned.

Requires permission to access the GetStatistics action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.GetStatistics(new GetStatisticsRequest
    {
        Body = new IndicesStatisticsRequest { QueryString = "some example string" },
    });
    // TODO: Handle 'response' of type GetStatisticsResponse
}
catch (ApiException<GetStatisticsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStatisticsRequest](src/AmazonIotDeviceManagement/Requests/Indices/GetStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStatisticsResponse](src/AmazonIotDeviceManagement/Models/GetStatisticsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetStatisticsError](src/AmazonIotDeviceManagement/Errors/GetStatisticsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIndicesResponse&gt; ListIndices(ListIndicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the search indices.

Requires permission to access the ListIndices action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.ListIndices(new ListIndicesRequest());
    // TODO: Handle 'response' of type ListIndicesResponse
}
catch (ApiException<ListIndicesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIndicesRequest](src/AmazonIotDeviceManagement/Requests/Indices/ListIndicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIndicesResponse](src/AmazonIotDeviceManagement/Models/ListIndicesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListIndicesError](src/AmazonIotDeviceManagement/Errors/ListIndicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchIndexResponse&gt; SearchIndex(SearchIndexRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The query search index.

Requires permission to access the SearchIndex action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Indices.SearchIndex(new SearchIndexRequest
    {
        Body = new IndicesSearchRequest { QueryString = "some example string" },
    });
    // TODO: Handle 'response' of type SearchIndexResponse
}
catch (ApiException<SearchIndexError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchIndexRequest](src/AmazonIotDeviceManagement/Requests/Indices/SearchIndexRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchIndexResponse](src/AmazonIotDeviceManagement/Models/SearchIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[SearchIndexError](src/AmazonIotDeviceManagement/Errors/SearchIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## JobTemplates

> Source: [JobTemplates](src/AmazonIotDeviceManagement/Api/JobTemplates.cs)

<details>
<summary><code>Task&lt;CreateJobTemplateResponse&gt; CreateJobTemplate(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a job template.

Requires permission to access the CreateJobTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.CreateJobTemplate(new CreateJobTemplateRequest
    {
        JobTemplateId = "some example string",
        Body = new JobTemplatesRequest { Description = "some example string" },
    });
    // TODO: Handle 'response' of type CreateJobTemplateResponse
}
catch (ApiException<CreateJobTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobTemplateRequest](src/AmazonIotDeviceManagement/Requests/JobTemplates/CreateJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobTemplateResponse](src/AmazonIotDeviceManagement/Models/CreateJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateJobTemplateError](src/AmazonIotDeviceManagement/Errors/CreateJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteJobTemplate(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified job template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.JobTemplates.DeleteJobTemplate(new DeleteJobTemplateRequest { JobTemplateId = "some example string" });
}
catch (ApiException<DeleteJobTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobTemplateRequest](src/AmazonIotDeviceManagement/Requests/JobTemplates/DeleteJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteJobTemplateError](src/AmazonIotDeviceManagement/Errors/DeleteJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobTemplateResponse&gt; DescribeJobTemplate(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a job template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.DescribeJobTemplate(new DescribeJobTemplateRequest
    {
        JobTemplateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobTemplateResponse
}
catch (ApiException<DescribeJobTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobTemplateRequest](src/AmazonIotDeviceManagement/Requests/JobTemplates/DescribeJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobTemplateResponse](src/AmazonIotDeviceManagement/Models/DescribeJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeJobTemplateError](src/AmazonIotDeviceManagement/Errors/DescribeJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobTemplatesResponse&gt; ListJobTemplates(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of job templates.

Requires permission to access the ListJobTemplates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.JobTemplates.ListJobTemplates(new ListJobTemplatesRequest());
    // TODO: Handle 'response' of type ListJobTemplatesResponse
}
catch (ApiException<ListJobTemplatesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobTemplatesRequest](src/AmazonIotDeviceManagement/Requests/JobTemplates/ListJobTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobTemplatesResponse](src/AmazonIotDeviceManagement/Models/ListJobTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListJobTemplatesError](src/AmazonIotDeviceManagement/Errors/ListJobTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonIotDeviceManagement/Api/Jobs.cs)

<details>
<summary><code>Task&lt;AssociateTargetsWithJobResponse&gt; AssociateTargetsWithJob(AssociateTargetsWithJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a group with a continuous job. The following criteria must be met:

The job must have been created with the targetSelection field set to "CONTINUOUS".

The job status must currently be "IN_PROGRESS".

The total number of targets associated with a job must not exceed 100.

Requires permission to access the AssociateTargetsWithJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.AssociateTargetsWithJob(new AssociateTargetsWithJobRequest
    {
        JobId = "some example string",
        Body = new JobsTargetsRequest { Targets = ["some example string"] },
    });
    // TODO: Handle 'response' of type AssociateTargetsWithJobResponse
}
catch (ApiException<AssociateTargetsWithJobError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateTargetsWithJobRequest](src/AmazonIotDeviceManagement/Requests/Jobs/AssociateTargetsWithJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateTargetsWithJobResponse](src/AmazonIotDeviceManagement/Models/AssociateTargetsWithJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AssociateTargetsWithJobError](src/AmazonIotDeviceManagement/Errors/AssociateTargetsWithJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelJobResponse&gt; CancelJob(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a job.

Requires permission to access the CancelJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CancelJob(new CancelJobRequest
    {
        JobId = "some example string",
        Body = new JobsCancelRequest(),
    });
    // TODO: Handle 'response' of type CancelJobResponse
}
catch (ApiException<CancelJobError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobRequest](src/AmazonIotDeviceManagement/Requests/Jobs/CancelJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelJobResponse](src/AmazonIotDeviceManagement/Models/CancelJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CancelJobError](src/AmazonIotDeviceManagement/Errors/CancelJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateJobResponse&gt; CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a job.

Requires permission to access the CreateJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CreateJob(new CreateJobRequest
    {
        JobId = "some example string",
        Body = new JobsRequest { Targets = ["some example string"] },
    });
    // TODO: Handle 'response' of type CreateJobResponse
}
catch (ApiException<CreateJobError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobRequest](src/AmazonIotDeviceManagement/Requests/Jobs/CreateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobResponse](src/AmazonIotDeviceManagement/Models/CreateJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateJobError](src/AmazonIotDeviceManagement/Errors/CreateJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a job and its related job executions.

Deleting a job may take time, depending on the number of job executions created for the job and various other factors. While the job is being deleted, the status of the job will be shown as "DELETION_IN_PROGRESS". Attempting to delete or cancel a job whose status is already "DELETION_IN_PROGRESS" will result in an error.

Only 10 jobs may have status "DELETION_IN_PROGRESS" at the same time, or a LimitExceededException will occur.

Requires permission to access the DeleteJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Jobs.DeleteJob(new DeleteJobRequest { JobId = "some example string" });
}
catch (ApiException<DeleteJobError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobRequest](src/AmazonIotDeviceManagement/Requests/Jobs/DeleteJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteJobError](src/AmazonIotDeviceManagement/Errors/DeleteJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobResponse&gt; DescribeJob(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a job.

Requires permission to access the DescribeJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeJob(new DescribeJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type DescribeJobResponse
}
catch (ApiException<DescribeJobError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobRequest](src/AmazonIotDeviceManagement/Requests/Jobs/DescribeJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobResponse](src/AmazonIotDeviceManagement/Models/DescribeJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeJobError](src/AmazonIotDeviceManagement/Errors/DescribeJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobDocumentResponse&gt; GetJobDocument(GetJobDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a job document.

Requires permission to access the GetJobDocument action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetJobDocument(new GetJobDocumentRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type GetJobDocumentResponse
}
catch (ApiException<GetJobDocumentError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobDocumentRequest](src/AmazonIotDeviceManagement/Requests/Jobs/GetJobDocumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobDocumentResponse](src/AmazonIotDeviceManagement/Models/GetJobDocumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetJobDocumentError](src/AmazonIotDeviceManagement/Errors/GetJobDocumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobExecutionsForJobResponse&gt; ListJobExecutionsForJob(ListJobExecutionsForJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the job executions for a job.

Requires permission to access the ListJobExecutionsForJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobExecutionsForJob(new ListJobExecutionsForJobRequest
    {
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobExecutionsForJobResponse
}
catch (ApiException<ListJobExecutionsForJobError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobExecutionsForJobRequest](src/AmazonIotDeviceManagement/Requests/Jobs/ListJobExecutionsForJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobExecutionsForJobResponse](src/AmazonIotDeviceManagement/Models/ListJobExecutionsForJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListJobExecutionsForJobError](src/AmazonIotDeviceManagement/Errors/ListJobExecutionsForJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobsResponse&gt; ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists jobs.

Requires permission to access the ListJobs action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobs(new ListJobsRequest());
    // TODO: Handle 'response' of type ListJobsResponse
}
catch (ApiException<ListJobsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobsRequest](src/AmazonIotDeviceManagement/Requests/Jobs/ListJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobsResponse](src/AmazonIotDeviceManagement/Models/ListJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListJobsError](src/AmazonIotDeviceManagement/Errors/ListJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateJob(UpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates supported fields of the specified job.

Requires permission to access the UpdateJob action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Jobs.UpdateJob(new UpdateJobRequest
    {
        JobId = "some example string",
        Body = new JobsRequestUpdateJob(),
    });
}
catch (ApiException<UpdateJobError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateJobRequest](src/AmazonIotDeviceManagement/Requests/Jobs/UpdateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateJobError](src/AmazonIotDeviceManagement/Errors/UpdateJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## KeysAndCertificate

> Source: [KeysAndCertificate](src/AmazonIotDeviceManagement/Api/KeysAndCertificate.cs)

<details>
<summary><code>Task&lt;CreateKeysAndCertificateResponse&gt; CreateKeysAndCertificate(CreateKeysAndCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a 2048-bit RSA key pair and issues an X.509 certificate using the issued public key. You can also call CreateKeysAndCertificate over MQTT from a device, for more information, see Provisioning MQTT API.

Note This is the only time IoT issues the private key for this certificate, so it is important to keep it in a secure location.

Requires permission to access the CreateKeysAndCertificate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KeysAndCertificate.CreateKeysAndCertificate(new CreateKeysAndCertificateRequest());
    // TODO: Handle 'response' of type CreateKeysAndCertificateResponse
}
catch (ApiException<CreateKeysAndCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateKeysAndCertificateRequest](src/AmazonIotDeviceManagement/Requests/KeysAndCertificate/CreateKeysAndCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateKeysAndCertificateResponse](src/AmazonIotDeviceManagement/Models/CreateKeysAndCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateKeysAndCertificateError](src/AmazonIotDeviceManagement/Errors/CreateKeysAndCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoggingOptionsApi

> Source: [LoggingOptionsApi](src/AmazonIotDeviceManagement/Api/LoggingOptionsApi.cs)

<details>
<summary><code>Task&lt;GetLoggingOptionsResponse&gt; GetLoggingOptions(GetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the logging options.

NOTE: use of this command is not recommended. Use GetV2LoggingOptions instead.

Requires permission to access the GetLoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingOptionsApi.GetLoggingOptions(new GetLoggingOptionsRequest());
    // TODO: Handle 'response' of type GetLoggingOptionsResponse
}
catch (ApiException<GetLoggingOptionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLoggingOptionsRequest](src/AmazonIotDeviceManagement/Requests/LoggingOptionsApi/GetLoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLoggingOptionsResponse](src/AmazonIotDeviceManagement/Models/GetLoggingOptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetLoggingOptionsError](src/AmazonIotDeviceManagement/Errors/GetLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetLoggingOptions(SetLoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging options.

NOTE: use of this command is not recommended. Use SetV2LoggingOptions instead.

Requires permission to access the SetLoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LoggingOptionsApi.SetLoggingOptions(new SetLoggingOptionsRequest
    {
        Body = new LoggingOptionsRequest { LoggingOptionsPayload = new LoggingOptionsPayload() },
    });
}
catch (ApiException<SetLoggingOptionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetLoggingOptionsRequest](src/AmazonIotDeviceManagement/Requests/LoggingOptionsApi/SetLoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[SetLoggingOptionsError](src/AmazonIotDeviceManagement/Errors/SetLoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ManagedJobTemplates

> Source: [ManagedJobTemplates](src/AmazonIotDeviceManagement/Api/ManagedJobTemplates.cs)

<details>
<summary><code>Task&lt;DescribeManagedJobTemplateResponse&gt; DescribeManagedJobTemplate(DescribeManagedJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

View details of a managed job template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ManagedJobTemplates.DescribeManagedJobTemplate(new DescribeManagedJobTemplateRequest
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeManagedJobTemplateResponse
}
catch (ApiException<DescribeManagedJobTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeManagedJobTemplateRequest](src/AmazonIotDeviceManagement/Requests/ManagedJobTemplates/DescribeManagedJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeManagedJobTemplateResponse](src/AmazonIotDeviceManagement/Models/DescribeManagedJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeManagedJobTemplateError](src/AmazonIotDeviceManagement/Errors/DescribeManagedJobTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListManagedJobTemplatesResponse&gt; ListManagedJobTemplates(ListManagedJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of managed job templates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ManagedJobTemplates.ListManagedJobTemplates(new ListManagedJobTemplatesRequest());
    // TODO: Handle 'response' of type ListManagedJobTemplatesResponse
}
catch (ApiException<ListManagedJobTemplatesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListManagedJobTemplatesRequest](src/AmazonIotDeviceManagement/Requests/ManagedJobTemplates/ListManagedJobTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListManagedJobTemplatesResponse](src/AmazonIotDeviceManagement/Models/ListManagedJobTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListManagedJobTemplatesError](src/AmazonIotDeviceManagement/Errors/ListManagedJobTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetricValues

> Source: [MetricValues](src/AmazonIotDeviceManagement/Api/MetricValues.cs)

<details>
<summary><code>Task&lt;ListMetricValuesResponse&gt; ListMetricValues(ListMetricValuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the values reported for an IoT Device Defender metric (device-side metric, cloud-side metric, or custom metric) by the given thing during the specified time period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetricValues.ListMetricValues(new ListMetricValuesRequest
    {
        ThingName = "some example string",
        MetricName = "some example string",
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListMetricValuesResponse
}
catch (ApiException<ListMetricValuesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMetricValuesRequest](src/AmazonIotDeviceManagement/Requests/MetricValues/ListMetricValuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMetricValuesResponse](src/AmazonIotDeviceManagement/Models/ListMetricValuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListMetricValuesError](src/AmazonIotDeviceManagement/Errors/ListMetricValuesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Mitigationactions

> Source: [Mitigationactions](src/AmazonIotDeviceManagement/Api/Mitigationactions.cs)

<details>
<summary><code>Task&lt;CreateMitigationActionResponse&gt; CreateMitigationAction(CreateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Defines an action that can be applied to audit findings by using StartAuditMitigationActionsTask. Only certain types of mitigation actions can be applied to specific check names. For more information, see Mitigation actions. Each mitigation action can apply only one type of change.

Requires permission to access the CreateMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.CreateMitigationAction(new CreateMitigationActionRequest
    {
        ActionName = "some example string",
        Body = new MitigationactionsActionsRequest
        {
            RoleArn = "some example string",
            ActionParams = new MitigationActionParams(),
        },
    });
    // TODO: Handle 'response' of type CreateMitigationActionResponse
}
catch (ApiException<CreateMitigationActionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMitigationActionRequest](src/AmazonIotDeviceManagement/Requests/Mitigationactions/CreateMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMitigationActionResponse](src/AmazonIotDeviceManagement/Models/CreateMitigationActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateMitigationActionError](src/AmazonIotDeviceManagement/Errors/CreateMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMitigationAction(DeleteMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a defined mitigation action from your Amazon Web Services accounts.

Requires permission to access the DeleteMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.DeleteMitigationAction(new DeleteMitigationActionRequest
    {
        ActionName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMitigationActionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMitigationActionRequest](src/AmazonIotDeviceManagement/Requests/Mitigationactions/DeleteMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteMitigationActionError](src/AmazonIotDeviceManagement/Errors/DeleteMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeMitigationActionResponse&gt; DescribeMitigationAction(DescribeMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a mitigation action.

Requires permission to access the DescribeMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.DescribeMitigationAction(new DescribeMitigationActionRequest
    {
        ActionName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeMitigationActionResponse
}
catch (ApiException<DescribeMitigationActionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMitigationActionRequest](src/AmazonIotDeviceManagement/Requests/Mitigationactions/DescribeMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeMitigationActionResponse](src/AmazonIotDeviceManagement/Models/DescribeMitigationActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeMitigationActionError](src/AmazonIotDeviceManagement/Errors/DescribeMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMitigationActionsResponse&gt; ListMitigationActions(ListMitigationActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of all mitigation actions that match the specified filter criteria.

Requires permission to access the ListMitigationActions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.ListMitigationActions(new ListMitigationActionsRequest());
    // TODO: Handle 'response' of type ListMitigationActionsResponse
}
catch (ApiException<ListMitigationActionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMitigationActionsRequest](src/AmazonIotDeviceManagement/Requests/Mitigationactions/ListMitigationActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMitigationActionsResponse](src/AmazonIotDeviceManagement/Models/ListMitigationActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListMitigationActionsError](src/AmazonIotDeviceManagement/Errors/ListMitigationActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMitigationActionResponse&gt; UpdateMitigationAction(UpdateMitigationActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the definition for the specified mitigation action.

Requires permission to access the UpdateMitigationAction action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Mitigationactions.UpdateMitigationAction(new UpdateMitigationActionRequest
    {
        ActionName = "some example string",
        Body = new MitigationactionsActionsRequestUpdateMitigationAction(),
    });
    // TODO: Handle 'response' of type UpdateMitigationActionResponse
}
catch (ApiException<UpdateMitigationActionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMitigationActionRequest](src/AmazonIotDeviceManagement/Requests/Mitigationactions/UpdateMitigationActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMitigationActionResponse](src/AmazonIotDeviceManagement/Models/UpdateMitigationActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateMitigationActionError](src/AmazonIotDeviceManagement/Errors/UpdateMitigationActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OtaUpdates

> Source: [OtaUpdates](src/AmazonIotDeviceManagement/Api/OtaUpdates.cs)

<details>
<summary><code>Task&lt;CreateOtaUpdateResponse&gt; CreateOtaUpdate(CreateOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IoT OTA update on a target group of things or groups.

Requires permission to access the CreateOTAUpdate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.CreateOtaUpdate(new CreateOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
        Body = new OtaUpdatesRequest
        {
            Targets = ["some example string"],
            Files = [new OtaUpdateFile()],
            RoleArn = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreateOtaUpdateResponse
}
catch (ApiException<CreateOtaUpdateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOtaUpdateRequest](src/AmazonIotDeviceManagement/Requests/OtaUpdates/CreateOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOtaUpdateResponse](src/AmazonIotDeviceManagement/Models/CreateOtaUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateOtaUpdateError](src/AmazonIotDeviceManagement/Errors/CreateOtaUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteOtaUpdate(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an OTA update.

Requires permission to access the DeleteOTAUpdate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.DeleteOtaUpdate(new DeleteOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteOtaUpdateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOtaUpdateRequest](src/AmazonIotDeviceManagement/Requests/OtaUpdates/DeleteOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteOtaUpdateError](src/AmazonIotDeviceManagement/Errors/DeleteOtaUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOtaUpdateResponse&gt; GetOtaUpdate(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an OTA update.

Requires permission to access the GetOTAUpdate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.GetOtaUpdate(new GetOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
    });
    // TODO: Handle 'response' of type GetOtaUpdateResponse
}
catch (ApiException<GetOtaUpdateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOtaUpdateRequest](src/AmazonIotDeviceManagement/Requests/OtaUpdates/GetOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOtaUpdateResponse](src/AmazonIotDeviceManagement/Models/GetOtaUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetOtaUpdateError](src/AmazonIotDeviceManagement/Errors/GetOtaUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOtaUpdatesResponse&gt; ListOtaUpdates(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists OTA updates.

Requires permission to access the ListOTAUpdates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.ListOtaUpdates(new ListOtaUpdatesRequest());
    // TODO: Handle 'response' of type ListOtaUpdatesResponse
}
catch (ApiException<ListOtaUpdatesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOtaUpdatesRequest](src/AmazonIotDeviceManagement/Requests/OtaUpdates/ListOtaUpdatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOtaUpdatesResponse](src/AmazonIotDeviceManagement/Models/ListOtaUpdatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListOtaUpdatesError](src/AmazonIotDeviceManagement/Errors/ListOtaUpdatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policies

> Source: [Policies](src/AmazonIotDeviceManagement/Api/Policies.cs)

<details>
<summary><code>Task&lt;CreatePolicyResponse&gt; CreatePolicy(CreatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an IoT policy.

The created policy is the default version for the policy. This operation creates a policy version with a version identifier of 1 and sets 1 as the policy's default version.

Requires permission to access the CreatePolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.CreatePolicy(new CreatePolicyRequest
    {
        PolicyName = "some example string",
        Body = new PoliciesRequest { PolicyDocument = "some example string" },
    });
    // TODO: Handle 'response' of type CreatePolicyResponse
}
catch (ApiException<CreatePolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyRequest](src/AmazonIotDeviceManagement/Requests/Policies/CreatePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyResponse](src/AmazonIotDeviceManagement/Models/CreatePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyError](src/AmazonIotDeviceManagement/Errors/CreatePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePolicyVersionResponse&gt; CreatePolicyVersion(CreatePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of the specified IoT policy. To update a policy, create a new policy version. A managed policy can have up to five versions. If the policy has five versions, you must use DeletePolicyVersion to delete an existing version before you create a new one.

Optionally, you can set the new version as the policy's default version. The default version is the operative version (that is, the version that is in effect for the certificates to which the policy is attached).

Requires permission to access the CreatePolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.CreatePolicyVersion(new CreatePolicyVersionRequest
    {
        PolicyName = "some example string",
        Body = new PoliciesVersionRequest { PolicyDocument = "some example string" },
    });
    // TODO: Handle 'response' of type CreatePolicyVersionResponse
}
catch (ApiException<CreatePolicyVersionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyVersionRequest](src/AmazonIotDeviceManagement/Requests/Policies/CreatePolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyVersionResponse](src/AmazonIotDeviceManagement/Models/CreatePolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyVersionError](src/AmazonIotDeviceManagement/Errors/CreatePolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePolicy(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified policy.

A policy cannot be deleted if it has non-default versions or it is attached to any certificate.

To delete a policy, use the DeletePolicyVersion action to delete all non-default versions of the policy; use the DetachPolicy action to detach the policy from any certificate; and then use the DeletePolicy action to delete the policy.

When a policy is deleted using DeletePolicy, its default version is deleted with it.

Because of the distributed nature of Amazon Web Services, it can take up to five minutes after a policy is detached before it's ready to be deleted.

Requires permission to access the DeletePolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.DeletePolicy(new DeletePolicyRequest { PolicyName = "some example string" });
}
catch (ApiException<DeletePolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyRequest](src/AmazonIotDeviceManagement/Requests/Policies/DeletePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyError](src/AmazonIotDeviceManagement/Errors/DeletePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePolicyVersion(DeletePolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified version of the specified policy. You cannot delete the default version of a policy using this action. To delete the default version of a policy, use DeletePolicy. To find out which version of a policy is marked as the default version, use ListPolicyVersions.

Requires permission to access the DeletePolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.DeletePolicyVersion(new DeletePolicyVersionRequest
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
}
catch (ApiException<DeletePolicyVersionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyVersionRequest](src/AmazonIotDeviceManagement/Requests/Policies/DeletePolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyVersionError](src/AmazonIotDeviceManagement/Errors/DeletePolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyResponse&gt; GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified policy with the policy document of the default version.

Requires permission to access the GetPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.GetPolicy(new GetPolicyRequest { PolicyName = "some example string" });
    // TODO: Handle 'response' of type GetPolicyResponse
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyRequest](src/AmazonIotDeviceManagement/Requests/Policies/GetPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyResponse](src/AmazonIotDeviceManagement/Models/GetPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonIotDeviceManagement/Errors/GetPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyVersionResponse&gt; GetPolicyVersion(GetPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified policy version.

Requires permission to access the GetPolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.GetPolicyVersion(new GetPolicyVersionRequest
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyVersionResponse
}
catch (ApiException<GetPolicyVersionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyVersionRequest](src/AmazonIotDeviceManagement/Requests/Policies/GetPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyVersionResponse](src/AmazonIotDeviceManagement/Models/GetPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetPolicyVersionError](src/AmazonIotDeviceManagement/Errors/GetPolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPoliciesResponse&gt; ListPolicies(ListPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your policies.

Requires permission to access the ListPolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.ListPolicies(new ListPoliciesRequest());
    // TODO: Handle 'response' of type ListPoliciesResponse
}
catch (ApiException<ListPoliciesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPoliciesRequest](src/AmazonIotDeviceManagement/Requests/Policies/ListPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPoliciesResponse](src/AmazonIotDeviceManagement/Models/ListPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListPoliciesError](src/AmazonIotDeviceManagement/Errors/ListPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyVersionsResponse&gt; ListPolicyVersions(ListPolicyVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of the specified policy and identifies the default version.

Requires permission to access the ListPolicyVersions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.ListPolicyVersions(new ListPolicyVersionsRequest
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyVersionsResponse
}
catch (ApiException<ListPolicyVersionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyVersionsRequest](src/AmazonIotDeviceManagement/Requests/Policies/ListPolicyVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyVersionsResponse](src/AmazonIotDeviceManagement/Models/ListPolicyVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListPolicyVersionsError](src/AmazonIotDeviceManagement/Errors/ListPolicyVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetDefaultPolicyVersion(SetDefaultPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the specified version of the specified policy as the policy's default (operative) version. This action affects all certificates to which the policy is attached. To list the principals the policy is attached to, use the ListPrincipalPolicies action.

Requires permission to access the SetDefaultPolicyVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.SetDefaultPolicyVersion(new SetDefaultPolicyVersionRequest
    {
        PolicyName = "some example string",
        PolicyVersionId = "some example string",
    });
}
catch (ApiException<SetDefaultPolicyVersionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetDefaultPolicyVersionRequest](src/AmazonIotDeviceManagement/Requests/Policies/SetDefaultPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[SetDefaultPolicyVersionError](src/AmazonIotDeviceManagement/Errors/SetDefaultPolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyPrincipals

> Source: [PolicyPrincipals](src/AmazonIotDeviceManagement/Api/PolicyPrincipals.cs)

<details>
<summary><code>Task&lt;ListPolicyPrincipalsResponse&gt; ListPolicyPrincipals(ListPolicyPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the principals associated with the specified policy.

Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListTargetsForPolicy instead.

Requires permission to access the ListPolicyPrincipals action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyPrincipals.ListPolicyPrincipals(new ListPolicyPrincipalsRequest
    {
        XAmznIotPolicy = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyPrincipalsResponse
}
catch (ApiException<ListPolicyPrincipalsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyPrincipalsRequest](src/AmazonIotDeviceManagement/Requests/PolicyPrincipals/ListPolicyPrincipalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyPrincipalsResponse](src/AmazonIotDeviceManagement/Models/ListPolicyPrincipalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListPolicyPrincipalsError](src/AmazonIotDeviceManagement/Errors/ListPolicyPrincipalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyTargets

> Source: [PolicyTargets](src/AmazonIotDeviceManagement/Api/PolicyTargets.cs)

<details>
<summary><code>Task&lt;ListTargetsForPolicyResponse&gt; ListTargetsForPolicy(ListTargetsForPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List targets for the specified policy.

Requires permission to access the ListTargetsForPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyTargets.ListTargetsForPolicy(new ListTargetsForPolicyRequest
    {
        PolicyName = "some example string",
    });
    // TODO: Handle 'response' of type ListTargetsForPolicyResponse
}
catch (ApiException<ListTargetsForPolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTargetsForPolicyRequest](src/AmazonIotDeviceManagement/Requests/PolicyTargets/ListTargetsForPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTargetsForPolicyResponse](src/AmazonIotDeviceManagement/Models/ListTargetsForPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListTargetsForPolicyError](src/AmazonIotDeviceManagement/Errors/ListTargetsForPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PrincipalPolicies

> Source: [PrincipalPolicies](src/AmazonIotDeviceManagement/Api/PrincipalPolicies.cs)

<details>
<summary><code>Task AttachPrincipalPolicy(AttachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified policy to the specified principal (certificate or other credential).

Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use AttachPolicy instead.

Requires permission to access the AttachPrincipalPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PrincipalPolicies.AttachPrincipalPolicy(new AttachPrincipalPolicyRequest
    {
        PolicyName = "some example string",
        XAmznIotPrincipal = "some example string",
    });
}
catch (ApiException<AttachPrincipalPolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachPrincipalPolicyRequest](src/AmazonIotDeviceManagement/Requests/PrincipalPolicies/AttachPrincipalPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AttachPrincipalPolicyError](src/AmazonIotDeviceManagement/Errors/AttachPrincipalPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachPrincipalPolicy(DetachPrincipalPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified policy from the specified certificate.

Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use DetachPolicy instead.

Requires permission to access the DetachPrincipalPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PrincipalPolicies.DetachPrincipalPolicy(new DetachPrincipalPolicyRequest
    {
        PolicyName = "some example string",
        XAmznIotPrincipal = "some example string",
    });
}
catch (ApiException<DetachPrincipalPolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachPrincipalPolicyRequest](src/AmazonIotDeviceManagement/Requests/PrincipalPolicies/DetachPrincipalPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DetachPrincipalPolicyError](src/AmazonIotDeviceManagement/Errors/DetachPrincipalPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPrincipalPoliciesResponse&gt; ListPrincipalPolicies(ListPrincipalPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the policies attached to the specified principal. If you use an Cognito identity, the ID must be in AmazonCognito Identity format.

Note: This action is deprecated and works as expected for backward compatibility, but we won't add enhancements. Use ListAttachedPolicies instead.

Requires permission to access the ListPrincipalPolicies action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PrincipalPolicies.ListPrincipalPolicies(new ListPrincipalPoliciesRequest
    {
        XAmznIotPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type ListPrincipalPoliciesResponse
}
catch (ApiException<ListPrincipalPoliciesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrincipalPoliciesRequest](src/AmazonIotDeviceManagement/Requests/PrincipalPolicies/ListPrincipalPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPrincipalPoliciesResponse](src/AmazonIotDeviceManagement/Models/ListPrincipalPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListPrincipalPoliciesError](src/AmazonIotDeviceManagement/Errors/ListPrincipalPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Principals

> Source: [Principals](src/AmazonIotDeviceManagement/Api/Principals.cs)

<details>
<summary><code>Task&lt;ListPrincipalThingsResponse&gt; ListPrincipalThings(ListPrincipalThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things associated with the specified principal. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities.

Requires permission to access the ListPrincipalThings action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.ListPrincipalThings(new ListPrincipalThingsRequest
    {
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type ListPrincipalThingsResponse
}
catch (ApiException<ListPrincipalThingsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrincipalThingsRequest](src/AmazonIotDeviceManagement/Requests/Principals/ListPrincipalThingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPrincipalThingsResponse](src/AmazonIotDeviceManagement/Models/ListPrincipalThingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListPrincipalThingsError](src/AmazonIotDeviceManagement/Errors/ListPrincipalThingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProvisioningTemplates

> Source: [ProvisioningTemplates](src/AmazonIotDeviceManagement/Api/ProvisioningTemplates.cs)

<details>
<summary><code>Task&lt;CreateProvisioningClaimResponse&gt; CreateProvisioningClaim(CreateProvisioningClaimRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a provisioning claim.

Requires permission to access the CreateProvisioningClaim action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.CreateProvisioningClaim(new CreateProvisioningClaimRequest
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type CreateProvisioningClaimResponse
}
catch (ApiException<CreateProvisioningClaimError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisioningClaimRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/CreateProvisioningClaimRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisioningClaimResponse](src/AmazonIotDeviceManagement/Models/CreateProvisioningClaimResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateProvisioningClaimError](src/AmazonIotDeviceManagement/Errors/CreateProvisioningClaimError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProvisioningTemplateResponse&gt; CreateProvisioningTemplate(CreateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a provisioning template.

Requires permission to access the CreateProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.CreateProvisioningTemplate(new CreateProvisioningTemplateRequest
    {
        Body = new ProvisioningTemplatesRequest
        {
            TemplateName = "some example string",
            TemplateBody = "some example string",
            ProvisioningRoleArn = "some example string",
        },
    });
    // TODO: Handle 'response' of type CreateProvisioningTemplateResponse
}
catch (ApiException<CreateProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisioningTemplateRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/CreateProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisioningTemplateResponse](src/AmazonIotDeviceManagement/Models/CreateProvisioningTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateProvisioningTemplateError](src/AmazonIotDeviceManagement/Errors/CreateProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProvisioningTemplateVersionResponse&gt; CreateProvisioningTemplateVersion(CreateProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of a provisioning template.

Requires permission to access the CreateProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.CreateProvisioningTemplateVersion(
        new CreateProvisioningTemplateVersionRequest
        {
            TemplateName = "some example string",
            Body = new ProvisioningTemplatesVersionsRequest { TemplateBody = "some example string" },
        });
    // TODO: Handle 'response' of type CreateProvisioningTemplateVersionResponse
}
catch (ApiException<CreateProvisioningTemplateVersionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisioningTemplateVersionRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/CreateProvisioningTemplateVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisioningTemplateVersionResponse](src/AmazonIotDeviceManagement/Models/CreateProvisioningTemplateVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateProvisioningTemplateVersionError](src/AmazonIotDeviceManagement/Errors/CreateProvisioningTemplateVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProvisioningTemplate(DeleteProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a provisioning template.

Requires permission to access the DeleteProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DeleteProvisioningTemplate(new DeleteProvisioningTemplateRequest
    {
        TemplateName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProvisioningTemplateRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DeleteProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteProvisioningTemplateError](src/AmazonIotDeviceManagement/Errors/DeleteProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProvisioningTemplateVersion(DeleteProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a provisioning template version.

Requires permission to access the DeleteProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DeleteProvisioningTemplateVersion(
        new DeleteProvisioningTemplateVersionRequest { TemplateName = "some example string", VersionId = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProvisioningTemplateVersionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProvisioningTemplateVersionRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DeleteProvisioningTemplateVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteProvisioningTemplateVersionError](src/AmazonIotDeviceManagement/Errors/DeleteProvisioningTemplateVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProvisioningTemplateResponse&gt; DescribeProvisioningTemplate(DescribeProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a provisioning template.

Requires permission to access the DescribeProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DescribeProvisioningTemplate(
        new DescribeProvisioningTemplateRequest { TemplateName = "some example string" });
    // TODO: Handle 'response' of type DescribeProvisioningTemplateResponse
}
catch (ApiException<DescribeProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProvisioningTemplateRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DescribeProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProvisioningTemplateResponse](src/AmazonIotDeviceManagement/Models/DescribeProvisioningTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeProvisioningTemplateError](src/AmazonIotDeviceManagement/Errors/DescribeProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProvisioningTemplateVersionResponse&gt; DescribeProvisioningTemplateVersion(DescribeProvisioningTemplateVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a provisioning template version.

Requires permission to access the DescribeProvisioningTemplateVersion action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.DescribeProvisioningTemplateVersion(
        new DescribeProvisioningTemplateVersionRequest { TemplateName = "some example string", VersionId = 1 });
    // TODO: Handle 'response' of type DescribeProvisioningTemplateVersionResponse
}
catch (ApiException<DescribeProvisioningTemplateVersionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProvisioningTemplateVersionRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/DescribeProvisioningTemplateVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProvisioningTemplateVersionResponse](src/AmazonIotDeviceManagement/Models/DescribeProvisioningTemplateVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeProvisioningTemplateVersionError](src/AmazonIotDeviceManagement/Errors/DescribeProvisioningTemplateVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProvisioningTemplateVersionsResponse&gt; ListProvisioningTemplateVersions(ListProvisioningTemplateVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of provisioning template versions.

Requires permission to access the ListProvisioningTemplateVersions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.ListProvisioningTemplateVersions(
        new ListProvisioningTemplateVersionsRequest { TemplateName = "some example string" });
    // TODO: Handle 'response' of type ListProvisioningTemplateVersionsResponse
}
catch (ApiException<ListProvisioningTemplateVersionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProvisioningTemplateVersionsRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/ListProvisioningTemplateVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProvisioningTemplateVersionsResponse](src/AmazonIotDeviceManagement/Models/ListProvisioningTemplateVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListProvisioningTemplateVersionsError](src/AmazonIotDeviceManagement/Errors/ListProvisioningTemplateVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProvisioningTemplatesResponse&gt; ListProvisioningTemplates(ListProvisioningTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the provisioning templates in your Amazon Web Services account.

Requires permission to access the ListProvisioningTemplates action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.ListProvisioningTemplates(new ListProvisioningTemplatesRequest());
    // TODO: Handle 'response' of type ListProvisioningTemplatesResponse
}
catch (ApiException<ListProvisioningTemplatesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProvisioningTemplatesRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/ListProvisioningTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProvisioningTemplatesResponse](src/AmazonIotDeviceManagement/Models/ListProvisioningTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListProvisioningTemplatesError](src/AmazonIotDeviceManagement/Errors/ListProvisioningTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateProvisioningTemplate(UpdateProvisioningTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a provisioning template.

Requires permission to access the UpdateProvisioningTemplate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisioningTemplates.UpdateProvisioningTemplate(new UpdateProvisioningTemplateRequest
    {
        TemplateName = "some example string",
        Body = new ProvisioningTemplatesRequestUpdateProvisioningTemplate(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateProvisioningTemplateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProvisioningTemplateRequest](src/AmazonIotDeviceManagement/Requests/ProvisioningTemplates/UpdateProvisioningTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateProvisioningTemplateError](src/AmazonIotDeviceManagement/Errors/UpdateProvisioningTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Registrationcode

> Source: [Registrationcode](src/AmazonIotDeviceManagement/Api/Registrationcode.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRegistrationCode(DeleteRegistrationCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a CA certificate registration code.

Requires permission to access the DeleteRegistrationCode action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registrationcode.DeleteRegistrationCode(new DeleteRegistrationCodeRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRegistrationCodeError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRegistrationCodeRequest](src/AmazonIotDeviceManagement/Requests/Registrationcode/DeleteRegistrationCodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteRegistrationCodeError](src/AmazonIotDeviceManagement/Errors/DeleteRegistrationCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRegistrationCodeResponse&gt; GetRegistrationCode(GetRegistrationCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a registration code used to register a CA certificate with IoT.

Requires permission to access the GetRegistrationCode action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registrationcode.GetRegistrationCode(new GetRegistrationCodeRequest());
    // TODO: Handle 'response' of type GetRegistrationCodeResponse
}
catch (ApiException<GetRegistrationCodeError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRegistrationCodeRequest](src/AmazonIotDeviceManagement/Requests/Registrationcode/GetRegistrationCodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRegistrationCodeResponse](src/AmazonIotDeviceManagement/Models/GetRegistrationCodeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetRegistrationCodeError](src/AmazonIotDeviceManagement/Errors/GetRegistrationCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RejectCertificateTransfer

> Source: [RejectCertificateTransfer](src/AmazonIotDeviceManagement/Api/RejectCertificateTransfer.cs)

<details>
<summary><code>Task RejectCertificateTransferInvoke(RejectCertificateTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rejects a pending certificate transfer. After IoT rejects a certificate transfer, the certificate status changes from PENDING_TRANSFER to INACTIVE.

To check for pending certificate transfers, call ListCertificates to enumerate your certificates.

This operation can only be called by the transfer destination. After it is called, the certificate will be returned to the source's account in the INACTIVE state.

Requires permission to access the RejectCertificateTransfer action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.RejectCertificateTransfer.RejectCertificateTransferInvoke(new RejectCertificateTransferOperationRequest
    {
        CertificateId = "some example string",
        Body = new RejectCertificateTransferRequest(),
    });
}
catch (ApiException<RejectCertificateTransferError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectCertificateTransferOperationRequest](src/AmazonIotDeviceManagement/Requests/RejectCertificateTransfer/RejectCertificateTransferOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[RejectCertificateTransferError](src/AmazonIotDeviceManagement/Errors/RejectCertificateTransferError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RoleAliases

> Source: [RoleAliases](src/AmazonIotDeviceManagement/Api/RoleAliases.cs)

<details>
<summary><code>Task&lt;CreateRoleAliasResponse&gt; CreateRoleAlias(CreateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a role alias.

Requires permission to access the CreateRoleAlias action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.CreateRoleAlias(new CreateRoleAliasRequest
    {
        RoleAlias = "some example string",
        Body = new RoleAliasesRequest { RoleArn = "some example string" },
    });
    // TODO: Handle 'response' of type CreateRoleAliasResponse
}
catch (ApiException<CreateRoleAliasError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRoleAliasRequest](src/AmazonIotDeviceManagement/Requests/RoleAliases/CreateRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRoleAliasResponse](src/AmazonIotDeviceManagement/Models/CreateRoleAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateRoleAliasError](src/AmazonIotDeviceManagement/Errors/CreateRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRoleAlias(DeleteRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a role alias

Requires permission to access the DeleteRoleAlias action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.DeleteRoleAlias(new DeleteRoleAliasRequest
    {
        RoleAlias = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRoleAliasError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRoleAliasRequest](src/AmazonIotDeviceManagement/Requests/RoleAliases/DeleteRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteRoleAliasError](src/AmazonIotDeviceManagement/Errors/DeleteRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeRoleAliasResponse&gt; DescribeRoleAlias(DescribeRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a role alias.

Requires permission to access the DescribeRoleAlias action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.DescribeRoleAlias(new DescribeRoleAliasRequest
    {
        RoleAlias = "some example string",
    });
    // TODO: Handle 'response' of type DescribeRoleAliasResponse
}
catch (ApiException<DescribeRoleAliasError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRoleAliasRequest](src/AmazonIotDeviceManagement/Requests/RoleAliases/DescribeRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeRoleAliasResponse](src/AmazonIotDeviceManagement/Models/DescribeRoleAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeRoleAliasError](src/AmazonIotDeviceManagement/Errors/DescribeRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRoleAliasesResponse&gt; ListRoleAliases(ListRoleAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the role aliases registered in your account.

Requires permission to access the ListRoleAliases action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.ListRoleAliases(new ListRoleAliasesRequest());
    // TODO: Handle 'response' of type ListRoleAliasesResponse
}
catch (ApiException<ListRoleAliasesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRoleAliasesRequest](src/AmazonIotDeviceManagement/Requests/RoleAliases/ListRoleAliasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRoleAliasesResponse](src/AmazonIotDeviceManagement/Models/ListRoleAliasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListRoleAliasesError](src/AmazonIotDeviceManagement/Errors/ListRoleAliasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRoleAliasResponse&gt; UpdateRoleAlias(UpdateRoleAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a role alias.

Requires permission to access the UpdateRoleAlias action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RoleAliases.UpdateRoleAlias(new UpdateRoleAliasRequest
    {
        RoleAlias = "some example string",
        Body = new RoleAliasesRequestUpdateRoleAlias(),
    });
    // TODO: Handle 'response' of type UpdateRoleAliasResponse
}
catch (ApiException<UpdateRoleAliasError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRoleAliasRequest](src/AmazonIotDeviceManagement/Requests/RoleAliases/UpdateRoleAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRoleAliasResponse](src/AmazonIotDeviceManagement/Models/UpdateRoleAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateRoleAliasError](src/AmazonIotDeviceManagement/Errors/UpdateRoleAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Rules

> Source: [Rules](src/AmazonIotDeviceManagement/Api/Rules.cs)

<details>
<summary><code>Task CreateTopicRule(CreateTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule.

Requires permission to access the CreateTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.CreateTopicRule(new CreateTopicRuleRequest
    {
        RuleName = "some example string",
        Body = new RulesRequest { TopicRulePayload = new TopicRulePayload() },
    });
}
catch (ApiException<CreateTopicRuleError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTopicRuleRequest](src/AmazonIotDeviceManagement/Requests/Rules/CreateTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateTopicRuleError](src/AmazonIotDeviceManagement/Errors/CreateTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTopicRule(DeleteTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the rule.

Requires permission to access the DeleteTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.DeleteTopicRule(new DeleteTopicRuleRequest { RuleName = "some example string" });
}
catch (ApiException<DeleteTopicRuleError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTopicRuleRequest](src/AmazonIotDeviceManagement/Requests/Rules/DeleteTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteTopicRuleError](src/AmazonIotDeviceManagement/Errors/DeleteTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableTopicRule(DisableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the rule.

Requires permission to access the DisableTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.DisableTopicRule(new DisableTopicRuleRequest { RuleName = "some example string" });
}
catch (ApiException<DisableTopicRuleError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableTopicRuleRequest](src/AmazonIotDeviceManagement/Requests/Rules/DisableTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DisableTopicRuleError](src/AmazonIotDeviceManagement/Errors/DisableTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableTopicRule(EnableTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the rule.

Requires permission to access the EnableTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.EnableTopicRule(new EnableTopicRuleRequest { RuleName = "some example string" });
}
catch (ApiException<EnableTopicRuleError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableTopicRuleRequest](src/AmazonIotDeviceManagement/Requests/Rules/EnableTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[EnableTopicRuleError](src/AmazonIotDeviceManagement/Errors/EnableTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTopicRuleResponse&gt; GetTopicRule(GetTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the rule.

Requires permission to access the GetTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.GetTopicRule(new GetTopicRuleRequest { RuleName = "some example string" });
    // TODO: Handle 'response' of type GetTopicRuleResponse
}
catch (ApiException<GetTopicRuleError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTopicRuleRequest](src/AmazonIotDeviceManagement/Requests/Rules/GetTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTopicRuleResponse](src/AmazonIotDeviceManagement/Models/GetTopicRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetTopicRuleError](src/AmazonIotDeviceManagement/Errors/GetTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTopicRulesResponse&gt; ListTopicRules(ListTopicRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the rules for the specific topic.

Requires permission to access the ListTopicRules action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.ListTopicRules(new ListTopicRulesRequest());
    // TODO: Handle 'response' of type ListTopicRulesResponse
}
catch (ApiException<ListTopicRulesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTopicRulesRequest](src/AmazonIotDeviceManagement/Requests/Rules/ListTopicRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTopicRulesResponse](src/AmazonIotDeviceManagement/Models/ListTopicRulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListTopicRulesError](src/AmazonIotDeviceManagement/Errors/ListTopicRulesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ReplaceTopicRule(ReplaceTopicRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the rule. You must specify all parameters for the new rule. Creating rules is an administrator-level action. Any user who has permission to create rules will be able to access data processed by the rule.

Requires permission to access the ReplaceTopicRule action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.ReplaceTopicRule(new ReplaceTopicRuleRequest
    {
        RuleName = "some example string",
        Body = new RulesRequest { TopicRulePayload = new TopicRulePayload() },
    });
}
catch (ApiException<ReplaceTopicRuleError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReplaceTopicRuleRequest](src/AmazonIotDeviceManagement/Requests/Rules/ReplaceTopicRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ReplaceTopicRuleError](src/AmazonIotDeviceManagement/Errors/ReplaceTopicRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityProfileBehaviors

> Source: [SecurityProfileBehaviors](src/AmazonIotDeviceManagement/Api/SecurityProfileBehaviors.cs)

<details>
<summary><code>Task&lt;ValidateSecurityProfileBehaviorsResponse&gt; ValidateSecurityProfileBehaviors(ValidateSecurityProfileBehaviorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Validates a Device Defender security profile behaviors specification.

Requires permission to access the ValidateSecurityProfileBehaviors action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfileBehaviors.ValidateSecurityProfileBehaviors(
        new ValidateSecurityProfileBehaviorsRequest
        {
            Body = new SecurityProfileBehaviorsValidateRequest
            {
                Behaviors = [new Behavior { Name = "some example string" }],
            },
        });
    // TODO: Handle 'response' of type ValidateSecurityProfileBehaviorsResponse
}
catch (ApiException<ValidateSecurityProfileBehaviorsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidateSecurityProfileBehaviorsRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfileBehaviors/ValidateSecurityProfileBehaviorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ValidateSecurityProfileBehaviorsResponse](src/AmazonIotDeviceManagement/Models/ValidateSecurityProfileBehaviorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ValidateSecurityProfileBehaviorsError](src/AmazonIotDeviceManagement/Errors/ValidateSecurityProfileBehaviorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityProfiles

> Source: [SecurityProfiles](src/AmazonIotDeviceManagement/Api/SecurityProfiles.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AttachSecurityProfile(AttachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a Device Defender security profile with a thing group or this account. Each thing group or account can have up to five security profiles associated with it.

Requires permission to access the AttachSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.AttachSecurityProfile(new AttachSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
        SecurityProfileTargetArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AttachSecurityProfileError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachSecurityProfileRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/AttachSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AttachSecurityProfileError](src/AmazonIotDeviceManagement/Errors/AttachSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSecurityProfileResponse&gt; CreateSecurityProfile(CreateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Device Defender security profile.

Requires permission to access the CreateSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.CreateSecurityProfile(new CreateSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
        Body = new SecurityProfilesRequest(),
    });
    // TODO: Handle 'response' of type CreateSecurityProfileResponse
}
catch (ApiException<CreateSecurityProfileError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSecurityProfileRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/CreateSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSecurityProfileResponse](src/AmazonIotDeviceManagement/Models/CreateSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateSecurityProfileError](src/AmazonIotDeviceManagement/Errors/CreateSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSecurityProfile(DeleteSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Device Defender security profile.

Requires permission to access the DeleteSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.DeleteSecurityProfile(new DeleteSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSecurityProfileError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSecurityProfileRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/DeleteSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteSecurityProfileError](src/AmazonIotDeviceManagement/Errors/DeleteSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeSecurityProfileResponse&gt; DescribeSecurityProfile(DescribeSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a Device Defender security profile.

Requires permission to access the DescribeSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.DescribeSecurityProfile(new DescribeSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeSecurityProfileResponse
}
catch (ApiException<DescribeSecurityProfileError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSecurityProfileRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/DescribeSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeSecurityProfileResponse](src/AmazonIotDeviceManagement/Models/DescribeSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeSecurityProfileError](src/AmazonIotDeviceManagement/Errors/DescribeSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DetachSecurityProfile(DetachSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a Device Defender security profile from a thing group or from this account.

Requires permission to access the DetachSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.DetachSecurityProfile(new DetachSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
        SecurityProfileTargetArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DetachSecurityProfileError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachSecurityProfileRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/DetachSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DetachSecurityProfileError](src/AmazonIotDeviceManagement/Errors/DetachSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSecurityProfilesResponse&gt; ListSecurityProfiles(ListSecurityProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Device Defender security profiles you've created. You can filter security profiles by dimension or custom metric.

Requires permission to access the ListSecurityProfiles action.

dimensionName and metricName cannot be used in the same request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.ListSecurityProfiles(new ListSecurityProfilesRequest());
    // TODO: Handle 'response' of type ListSecurityProfilesResponse
}
catch (ApiException<ListSecurityProfilesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityProfilesRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/ListSecurityProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSecurityProfilesResponse](src/AmazonIotDeviceManagement/Models/ListSecurityProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListSecurityProfilesError](src/AmazonIotDeviceManagement/Errors/ListSecurityProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTargetsForSecurityProfileResponse&gt; ListTargetsForSecurityProfile(ListTargetsForSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the targets (thing groups) associated with a given Device Defender security profile.

Requires permission to access the ListTargetsForSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.ListTargetsForSecurityProfile(new ListTargetsForSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
    });
    // TODO: Handle 'response' of type ListTargetsForSecurityProfileResponse
}
catch (ApiException<ListTargetsForSecurityProfileError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTargetsForSecurityProfileRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/ListTargetsForSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTargetsForSecurityProfileResponse](src/AmazonIotDeviceManagement/Models/ListTargetsForSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListTargetsForSecurityProfileError](src/AmazonIotDeviceManagement/Errors/ListTargetsForSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSecurityProfileResponse&gt; UpdateSecurityProfile(UpdateSecurityProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Device Defender security profile.

Requires permission to access the UpdateSecurityProfile action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfiles.UpdateSecurityProfile(new UpdateSecurityProfileRequest
    {
        SecurityProfileName = "some example string",
        Body = new SecurityProfilesRequestUpdateSecurityProfile(),
    });
    // TODO: Handle 'response' of type UpdateSecurityProfileResponse
}
catch (ApiException<UpdateSecurityProfileError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSecurityProfileRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfiles/UpdateSecurityProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSecurityProfileResponse](src/AmazonIotDeviceManagement/Models/UpdateSecurityProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateSecurityProfileError](src/AmazonIotDeviceManagement/Errors/UpdateSecurityProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityProfilesForTarget

> Source: [SecurityProfilesForTarget](src/AmazonIotDeviceManagement/Api/SecurityProfilesForTarget.cs)

<details>
<summary><code>Task&lt;ListSecurityProfilesForTargetResponse&gt; ListSecurityProfilesForTarget(ListSecurityProfilesForTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Device Defender security profiles attached to a target (thing group).

Requires permission to access the ListSecurityProfilesForTarget action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecurityProfilesForTarget.ListSecurityProfilesForTarget(
        new ListSecurityProfilesForTargetRequest { SecurityProfileTargetArn = "some example string" });
    // TODO: Handle 'response' of type ListSecurityProfilesForTargetResponse
}
catch (ApiException<ListSecurityProfilesForTargetError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityProfilesForTargetRequest](src/AmazonIotDeviceManagement/Requests/SecurityProfilesForTarget/ListSecurityProfilesForTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSecurityProfilesForTargetResponse](src/AmazonIotDeviceManagement/Models/ListSecurityProfilesForTargetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListSecurityProfilesForTargetError](src/AmazonIotDeviceManagement/Errors/ListSecurityProfilesForTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Streams

> Source: [Streams](src/AmazonIotDeviceManagement/Api/Streams.cs)

<details>
<summary><code>Task&lt;CreateStreamResponse&gt; CreateStream(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a stream for delivering one or more large files in chunks over MQTT. A stream transports data bytes in chunks or blocks packaged as MQTT messages from a source like S3. You can have one or more files associated with a stream.

Requires permission to access the CreateStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.CreateStream(new CreateStreamRequest
    {
        StreamId = "some example string",
        Body = new StreamsRequest { Files = [new StreamFile()], RoleArn = "some example string" },
    });
    // TODO: Handle 'response' of type CreateStreamResponse
}
catch (ApiException<CreateStreamError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamRequest](src/AmazonIotDeviceManagement/Requests/Streams/CreateStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamResponse](src/AmazonIotDeviceManagement/Models/CreateStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateStreamError](src/AmazonIotDeviceManagement/Errors/CreateStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteStream(DeleteStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a stream.

Requires permission to access the DeleteStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.DeleteStream(new DeleteStreamRequest { StreamId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteStreamError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStreamRequest](src/AmazonIotDeviceManagement/Requests/Streams/DeleteStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteStreamError](src/AmazonIotDeviceManagement/Errors/DeleteStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeStreamResponse&gt; DescribeStream(DescribeStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a stream.

Requires permission to access the DescribeStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.DescribeStream(new DescribeStreamRequest { StreamId = "some example string" });
    // TODO: Handle 'response' of type DescribeStreamResponse
}
catch (ApiException<DescribeStreamError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStreamRequest](src/AmazonIotDeviceManagement/Requests/Streams/DescribeStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeStreamResponse](src/AmazonIotDeviceManagement/Models/DescribeStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeStreamError](src/AmazonIotDeviceManagement/Errors/DescribeStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStreamsResponse&gt; ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the streams in your Amazon Web Services account.

Requires permission to access the ListStreams action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.ListStreams(new ListStreamsRequest());
    // TODO: Handle 'response' of type ListStreamsResponse
}
catch (ApiException<ListStreamsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamsRequest](src/AmazonIotDeviceManagement/Requests/Streams/ListStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamsResponse](src/AmazonIotDeviceManagement/Models/ListStreamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListStreamsError](src/AmazonIotDeviceManagement/Errors/ListStreamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateStreamResponse&gt; UpdateStream(UpdateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing stream. The stream version will be incremented by one.

Requires permission to access the UpdateStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Streams.UpdateStream(new UpdateStreamRequest
    {
        StreamId = "some example string",
        Body = new StreamsRequestUpdateStream(),
    });
    // TODO: Handle 'response' of type UpdateStreamResponse
}
catch (ApiException<UpdateStreamError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStreamRequest](src/AmazonIotDeviceManagement/Requests/Streams/UpdateStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateStreamResponse](src/AmazonIotDeviceManagement/Models/UpdateStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateStreamError](src/AmazonIotDeviceManagement/Errors/UpdateStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonIotDeviceManagement/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags (metadata) you have assigned to the resource.

Requires permission to access the ListTagsForResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonIotDeviceManagement/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonIotDeviceManagement/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonIotDeviceManagement/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds to or modifies the tags of the given resource. Tags are metadata which can be used to manage a resource.

Requires permission to access the TagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest
    {
        Body = new TagsRequest
        {
            ResourceArn = "some example string",
            Tags = [new Tag { Key = "some example string" }],
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonIotDeviceManagement/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonIotDeviceManagement/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TargetPolicies

> Source: [TargetPolicies](src/AmazonIotDeviceManagement/Api/TargetPolicies.cs)

<details>
<summary><code>Task AttachPolicy(AttachPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified policy to the specified principal (certificate or other credential).

Requires permission to access the AttachPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TargetPolicies.AttachPolicy(new AttachPolicyRequest
    {
        PolicyName = "some example string",
        Body = new TargetPoliciesRequest { Target = "some example string" },
    });
}
catch (ApiException<AttachPolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachPolicyRequest](src/AmazonIotDeviceManagement/Requests/TargetPolicies/AttachPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AttachPolicyError](src/AmazonIotDeviceManagement/Errors/AttachPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetachPolicy(DetachPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches a policy from the specified target.

Because of the distributed nature of Amazon Web Services, it can take up to five minutes after a policy is detached before it's ready to be deleted.

Requires permission to access the DetachPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TargetPolicies.DetachPolicy(new DetachPolicyRequest
    {
        PolicyName = "some example string",
        Body = new TargetPoliciesRequestDetachPolicy { Target = "some example string" },
    });
}
catch (ApiException<DetachPolicyError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachPolicyRequest](src/AmazonIotDeviceManagement/Requests/TargetPolicies/DetachPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DetachPolicyError](src/AmazonIotDeviceManagement/Errors/DetachPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TestAuthorization

> Source: [TestAuthorization](src/AmazonIotDeviceManagement/Api/TestAuthorization.cs)

<details>
<summary><code>Task&lt;TestAuthorizationResponse&gt; TestAuthorizationInvoke(TestAuthorizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests if a specified principal is authorized to perform an IoT action on a specified resource. Use this to test and debug the authorization behavior of devices that connect to the IoT device gateway.

Requires permission to access the TestAuthorization action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TestAuthorization.TestAuthorizationInvoke(new TestAuthorizationOperationRequest
    {
        Body = new TestAuthorizationRequest { AuthInfos = [new AuthInfo { Resources = ["some example string"] }] },
    });
    // TODO: Handle 'response' of type TestAuthorizationResponse
}
catch (ApiException<TestAuthorizationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestAuthorizationOperationRequest](src/AmazonIotDeviceManagement/Requests/TestAuthorization/TestAuthorizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TestAuthorizationResponse](src/AmazonIotDeviceManagement/Models/TestAuthorizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[TestAuthorizationError](src/AmazonIotDeviceManagement/Errors/TestAuthorizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ThingGroups

> Source: [ThingGroups](src/AmazonIotDeviceManagement/Api/ThingGroups.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddThingToThingGroup(AddThingToThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a thing to a thing group.

Requires permission to access the AddThingToThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.AddThingToThingGroup(new AddThingToThingGroupRequest
    {
        Body = new ThingGroupsAddThingToThingGroupRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddThingToThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddThingToThingGroupRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/AddThingToThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AddThingToThingGroupError](src/AmazonIotDeviceManagement/Errors/AddThingToThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateThingGroupResponse&gt; CreateThingGroup(CreateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a thing group.

This is a control plane operation. See Authorization for information about authorizing control plane actions.

Requires permission to access the CreateThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.CreateThingGroup(new CreateThingGroupRequest
    {
        ThingGroupName = "some example string",
        Body = new ThingGroupsRequest(),
    });
    // TODO: Handle 'response' of type CreateThingGroupResponse
}
catch (ApiException<CreateThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThingGroupRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/CreateThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThingGroupResponse](src/AmazonIotDeviceManagement/Models/CreateThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateThingGroupError](src/AmazonIotDeviceManagement/Errors/CreateThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThingGroup(DeleteThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a thing group.

Requires permission to access the DeleteThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.DeleteThingGroup(new DeleteThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThingGroupRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/DeleteThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteThingGroupError](src/AmazonIotDeviceManagement/Errors/DeleteThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeThingGroupResponse&gt; DescribeThingGroup(DescribeThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe a thing group.

Requires permission to access the DescribeThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.DescribeThingGroup(new DescribeThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeThingGroupResponse
}
catch (ApiException<DescribeThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingGroupRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/DescribeThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingGroupResponse](src/AmazonIotDeviceManagement/Models/DescribeThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeThingGroupError](src/AmazonIotDeviceManagement/Errors/DescribeThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingGroupsResponse&gt; ListThingGroups(ListThingGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the thing groups in your account.

Requires permission to access the ListThingGroups action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.ListThingGroups(new ListThingGroupsRequest());
    // TODO: Handle 'response' of type ListThingGroupsResponse
}
catch (ApiException<ListThingGroupsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingGroupsRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/ListThingGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingGroupsResponse](src/AmazonIotDeviceManagement/Models/ListThingGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingGroupsError](src/AmazonIotDeviceManagement/Errors/ListThingGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsInThingGroupResponse&gt; ListThingsInThingGroup(ListThingsInThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the things in the specified group.

Requires permission to access the ListThingsInThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.ListThingsInThingGroup(new ListThingsInThingGroupRequest
    {
        ThingGroupName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingsInThingGroupResponse
}
catch (ApiException<ListThingsInThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsInThingGroupRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/ListThingsInThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsInThingGroupResponse](src/AmazonIotDeviceManagement/Models/ListThingsInThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingsInThingGroupError](src/AmazonIotDeviceManagement/Errors/ListThingsInThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveThingFromThingGroup(RemoveThingFromThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the specified thing from the specified group.

You must specify either a thingGroupArn or a thingGroupName to identify the thing group and either a thingArn or a thingName to identify the thing to remove from the thing group.

Requires permission to access the RemoveThingFromThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.RemoveThingFromThingGroup(new RemoveThingFromThingGroupRequest
    {
        Body = new ThingGroupsRemoveThingFromThingGroupRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveThingFromThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveThingFromThingGroupRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/RemoveThingFromThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[RemoveThingFromThingGroupError](src/AmazonIotDeviceManagement/Errors/RemoveThingFromThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateThingGroupResponse&gt; UpdateThingGroup(UpdateThingGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a thing group.

Requires permission to access the UpdateThingGroup action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.UpdateThingGroup(new UpdateThingGroupRequest
    {
        ThingGroupName = "some example string",
        Body = new ThingGroupsRequestUpdateThingGroup { ThingGroupProperties = new ThingGroupProperties() },
    });
    // TODO: Handle 'response' of type UpdateThingGroupResponse
}
catch (ApiException<UpdateThingGroupError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingGroupRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/UpdateThingGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateThingGroupResponse](src/AmazonIotDeviceManagement/Models/UpdateThingGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateThingGroupError](src/AmazonIotDeviceManagement/Errors/UpdateThingGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThingGroupsForThing(UpdateThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the groups to which the thing belongs.

Requires permission to access the UpdateThingGroupsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingGroups.UpdateThingGroupsForThing(new UpdateThingGroupsForThingRequest
    {
        Body = new ThingGroupsUpdateThingGroupsForThingRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThingGroupsForThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingGroupsForThingRequest](src/AmazonIotDeviceManagement/Requests/ThingGroups/UpdateThingGroupsForThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateThingGroupsForThingError](src/AmazonIotDeviceManagement/Errors/UpdateThingGroupsForThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ThingRegistrationTasks

> Source: [ThingRegistrationTasks](src/AmazonIotDeviceManagement/Api/ThingRegistrationTasks.cs)

<details>
<summary><code>Task&lt;DescribeThingRegistrationTaskResponse&gt; DescribeThingRegistrationTask(DescribeThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a bulk thing provisioning task.

Requires permission to access the DescribeThingRegistrationTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.DescribeThingRegistrationTask(
        new DescribeThingRegistrationTaskRequest { TaskId = "some example string" });
    // TODO: Handle 'response' of type DescribeThingRegistrationTaskResponse
}
catch (ApiException<DescribeThingRegistrationTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingRegistrationTaskRequest](src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/DescribeThingRegistrationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingRegistrationTaskResponse](src/AmazonIotDeviceManagement/Models/DescribeThingRegistrationTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeThingRegistrationTaskError](src/AmazonIotDeviceManagement/Errors/DescribeThingRegistrationTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingRegistrationTaskReportsResponse&gt; ListThingRegistrationTaskReports(ListThingRegistrationTaskReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Information about the thing registration tasks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.ListThingRegistrationTaskReports(
        new ListThingRegistrationTaskReportsRequest { TaskId = "some example string", ReportType = ReportType.Errors });
    // TODO: Handle 'response' of type ListThingRegistrationTaskReportsResponse
}
catch (ApiException<ListThingRegistrationTaskReportsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingRegistrationTaskReportsRequest](src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/ListThingRegistrationTaskReportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingRegistrationTaskReportsResponse](src/AmazonIotDeviceManagement/Models/ListThingRegistrationTaskReportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingRegistrationTaskReportsError](src/AmazonIotDeviceManagement/Errors/ListThingRegistrationTaskReportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingRegistrationTasksResponse&gt; ListThingRegistrationTasks(ListThingRegistrationTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List bulk thing provisioning tasks.

Requires permission to access the ListThingRegistrationTasks action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.ListThingRegistrationTasks(
        new ListThingRegistrationTasksRequest());
    // TODO: Handle 'response' of type ListThingRegistrationTasksResponse
}
catch (ApiException<ListThingRegistrationTasksError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingRegistrationTasksRequest](src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/ListThingRegistrationTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingRegistrationTasksResponse](src/AmazonIotDeviceManagement/Models/ListThingRegistrationTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingRegistrationTasksError](src/AmazonIotDeviceManagement/Errors/ListThingRegistrationTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartThingRegistrationTaskResponse&gt; StartThingRegistrationTask(StartThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a bulk thing provisioning task.

Requires permission to access the StartThingRegistrationTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.StartThingRegistrationTask(new StartThingRegistrationTaskRequest
    {
        Body = new ThingRegistrationTasksRequest
        {
            TemplateBody = "some example string",
            InputFileBucket = "some example string",
            InputFileKey = "some example string",
            RoleArn = "some example string",
        },
    });
    // TODO: Handle 'response' of type StartThingRegistrationTaskResponse
}
catch (ApiException<StartThingRegistrationTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartThingRegistrationTaskRequest](src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/StartThingRegistrationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartThingRegistrationTaskResponse](src/AmazonIotDeviceManagement/Models/StartThingRegistrationTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[StartThingRegistrationTaskError](src/AmazonIotDeviceManagement/Errors/StartThingRegistrationTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopThingRegistrationTask(StopThingRegistrationTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a bulk thing provisioning task.

Requires permission to access the StopThingRegistrationTask action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingRegistrationTasks.StopThingRegistrationTask(new StopThingRegistrationTaskRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopThingRegistrationTaskError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopThingRegistrationTaskRequest](src/AmazonIotDeviceManagement/Requests/ThingRegistrationTasks/StopThingRegistrationTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[StopThingRegistrationTaskError](src/AmazonIotDeviceManagement/Errors/StopThingRegistrationTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ThingTypes

> Source: [ThingTypes](src/AmazonIotDeviceManagement/Api/ThingTypes.cs)

<details>
<summary><code>Task&lt;CreateThingTypeResponse&gt; CreateThingType(CreateThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new thing type.

Requires permission to access the CreateThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.CreateThingType(new CreateThingTypeRequest
    {
        ThingTypeName = "some example string",
        Body = new ThingTypesRequest(),
    });
    // TODO: Handle 'response' of type CreateThingTypeResponse
}
catch (ApiException<CreateThingTypeError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThingTypeRequest](src/AmazonIotDeviceManagement/Requests/ThingTypes/CreateThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThingTypeResponse](src/AmazonIotDeviceManagement/Models/CreateThingTypeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateThingTypeError](src/AmazonIotDeviceManagement/Errors/CreateThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThingType(DeleteThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified thing type. You cannot delete a thing type if it has things associated with it. To delete a thing type, first mark it as deprecated by calling DeprecateThingType, then remove any associated things by calling UpdateThing to change the thing type on any associated thing, and finally use DeleteThingType to delete the thing type.

Requires permission to access the DeleteThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.DeleteThingType(new DeleteThingTypeRequest
    {
        ThingTypeName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThingTypeError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThingTypeRequest](src/AmazonIotDeviceManagement/Requests/ThingTypes/DeleteThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteThingTypeError](src/AmazonIotDeviceManagement/Errors/DeleteThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeprecateThingType(DeprecateThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecates a thing type. You can not associate new things with deprecated thing type.

Requires permission to access the DeprecateThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.DeprecateThingType(new DeprecateThingTypeRequest
    {
        ThingTypeName = "some example string",
        Body = new ThingTypesDeprecateRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeprecateThingTypeError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeprecateThingTypeRequest](src/AmazonIotDeviceManagement/Requests/ThingTypes/DeprecateThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeprecateThingTypeError](src/AmazonIotDeviceManagement/Errors/DeprecateThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeThingTypeResponse&gt; DescribeThingType(DescribeThingTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified thing type.

Requires permission to access the DescribeThingType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.DescribeThingType(new DescribeThingTypeRequest
    {
        ThingTypeName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeThingTypeResponse
}
catch (ApiException<DescribeThingTypeError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingTypeRequest](src/AmazonIotDeviceManagement/Requests/ThingTypes/DescribeThingTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingTypeResponse](src/AmazonIotDeviceManagement/Models/DescribeThingTypeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeThingTypeError](src/AmazonIotDeviceManagement/Errors/DescribeThingTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingTypesResponse&gt; ListThingTypes(ListThingTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the existing thing types.

Requires permission to access the ListThingTypes action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ThingTypes.ListThingTypes(new ListThingTypesRequest());
    // TODO: Handle 'response' of type ListThingTypesResponse
}
catch (ApiException<ListThingTypesError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingTypesRequest](src/AmazonIotDeviceManagement/Requests/ThingTypes/ListThingTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingTypesResponse](src/AmazonIotDeviceManagement/Models/ListThingTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingTypesError](src/AmazonIotDeviceManagement/Errors/ListThingTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Things

> Source: [Things](src/AmazonIotDeviceManagement/Api/Things.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AttachThingPrincipal(AttachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches the specified principal to the specified thing. A principal can be X.509 certificates, Amazon Cognito identities or federated identities.

Requires permission to access the AttachThingPrincipal action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.AttachThingPrincipal(new AttachThingPrincipalRequest
    {
        ThingName = "some example string",
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AttachThingPrincipalError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachThingPrincipalRequest](src/AmazonIotDeviceManagement/Requests/Things/AttachThingPrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[AttachThingPrincipalError](src/AmazonIotDeviceManagement/Errors/AttachThingPrincipalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CancelJobExecution(CancelJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the execution of a job for a given thing.

Requires permission to access the CancelJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Things.CancelJobExecution(new CancelJobExecutionRequest
    {
        JobId = "some example string",
        ThingName = "some example string",
        Body = new ThingsJobsCancelRequest(),
    });
}
catch (ApiException<CancelJobExecutionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobExecutionRequest](src/AmazonIotDeviceManagement/Requests/Things/CancelJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CancelJobExecutionError](src/AmazonIotDeviceManagement/Errors/CancelJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateThingResponse&gt; CreateThing(CreateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a thing record in the registry. If this call is made multiple times using the same thing name and configuration, the call will succeed. If this call is made with the same thing name but different configuration a ResourceAlreadyExistsException is thrown.

This is a control plane operation. See Authorization for information about authorizing control plane actions.

Requires permission to access the CreateThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.CreateThing(new CreateThingRequest
    {
        ThingName = "some example string",
        Body = new ThingsRequest(),
    });
    // TODO: Handle 'response' of type CreateThingResponse
}
catch (ApiException<CreateThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateThingRequest](src/AmazonIotDeviceManagement/Requests/Things/CreateThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateThingResponse](src/AmazonIotDeviceManagement/Models/CreateThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[CreateThingError](src/AmazonIotDeviceManagement/Errors/CreateThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteJobExecution(DeleteJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a job execution.

Requires permission to access the DeleteJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Things.DeleteJobExecution(new DeleteJobExecutionRequest
    {
        JobId = "some example string",
        ThingName = "some example string",
        ExecutionNumber = 1,
    });
}
catch (ApiException<DeleteJobExecutionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobExecutionRequest](src/AmazonIotDeviceManagement/Requests/Things/DeleteJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteJobExecutionError](src/AmazonIotDeviceManagement/Errors/DeleteJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteThing(DeleteThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified thing. Returns successfully with no error if the deletion is successful or you specify a thing that doesn't exist.

Requires permission to access the DeleteThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DeleteThing(new DeleteThingRequest { ThingName = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteThingRequest](src/AmazonIotDeviceManagement/Requests/Things/DeleteThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteThingError](src/AmazonIotDeviceManagement/Errors/DeleteThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobExecutionResponse&gt; DescribeJobExecution(DescribeJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a job execution.

Requires permission to access the DescribeJobExecution action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DescribeJobExecution(new DescribeJobExecutionRequest
    {
        JobId = "some example string",
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobExecutionResponse
}
catch (ApiException<DescribeJobExecutionError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobExecutionRequest](src/AmazonIotDeviceManagement/Requests/Things/DescribeJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobExecutionResponse](src/AmazonIotDeviceManagement/Models/DescribeJobExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeJobExecutionError](src/AmazonIotDeviceManagement/Errors/DescribeJobExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeThingResponse&gt; DescribeThing(DescribeThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified thing.

Requires permission to access the DescribeThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DescribeThing(new DescribeThingRequest { ThingName = "some example string" });
    // TODO: Handle 'response' of type DescribeThingResponse
}
catch (ApiException<DescribeThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeThingRequest](src/AmazonIotDeviceManagement/Requests/Things/DescribeThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeThingResponse](src/AmazonIotDeviceManagement/Models/DescribeThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DescribeThingError](src/AmazonIotDeviceManagement/Errors/DescribeThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DetachThingPrincipal(DetachThingPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches the specified principal from the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities.

This call is asynchronous. It might take several seconds for the detachment to propagate.

Requires permission to access the DetachThingPrincipal action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.DetachThingPrincipal(new DetachThingPrincipalRequest
    {
        ThingName = "some example string",
        XAmznPrincipal = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DetachThingPrincipalError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachThingPrincipalRequest](src/AmazonIotDeviceManagement/Requests/Things/DetachThingPrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DetachThingPrincipalError](src/AmazonIotDeviceManagement/Errors/DetachThingPrincipalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobExecutionsForThingResponse&gt; ListJobExecutionsForThing(ListJobExecutionsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the job executions for the specified thing.

Requires permission to access the ListJobExecutionsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListJobExecutionsForThing(new ListJobExecutionsForThingRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListJobExecutionsForThingResponse
}
catch (ApiException<ListJobExecutionsForThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobExecutionsForThingRequest](src/AmazonIotDeviceManagement/Requests/Things/ListJobExecutionsForThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobExecutionsForThingResponse](src/AmazonIotDeviceManagement/Models/ListJobExecutionsForThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListJobExecutionsForThingError](src/AmazonIotDeviceManagement/Errors/ListJobExecutionsForThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingGroupsForThingResponse&gt; ListThingGroupsForThing(ListThingGroupsForThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the thing groups to which the specified thing belongs.

Requires permission to access the ListThingGroupsForThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThingGroupsForThing(new ListThingGroupsForThingRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingGroupsForThingResponse
}
catch (ApiException<ListThingGroupsForThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingGroupsForThingRequest](src/AmazonIotDeviceManagement/Requests/Things/ListThingGroupsForThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingGroupsForThingResponse](src/AmazonIotDeviceManagement/Models/ListThingGroupsForThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingGroupsForThingError](src/AmazonIotDeviceManagement/Errors/ListThingGroupsForThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingPrincipalsResponse&gt; ListThingPrincipals(ListThingPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the principals associated with the specified thing. A principal can be X.509 certificates, IAM users, groups, and roles, Amazon Cognito identities or federated identities.

Requires permission to access the ListThingPrincipals action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThingPrincipals(new ListThingPrincipalsRequest
    {
        ThingName = "some example string",
    });
    // TODO: Handle 'response' of type ListThingPrincipalsResponse
}
catch (ApiException<ListThingPrincipalsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingPrincipalsRequest](src/AmazonIotDeviceManagement/Requests/Things/ListThingPrincipalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingPrincipalsResponse](src/AmazonIotDeviceManagement/Models/ListThingPrincipalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingPrincipalsError](src/AmazonIotDeviceManagement/Errors/ListThingPrincipalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListThingsResponse&gt; ListThings(ListThingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your things. Use the attributeName and attributeValue parameters to filter your things. For example, calling ListThings with attributeName=Color and attributeValue=Red retrieves all things in the registry that contain an attribute Color with the value Red. For more information, see List Things from the Amazon Web Services IoT Core Developer Guide.

Requires permission to access the ListThings action.

You will not be charged for calling this API if an Access denied error is returned. You will also not be charged if no attributes or pagination token was provided in request and no pagination token and no results were returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.ListThings(new ListThingsRequest());
    // TODO: Handle 'response' of type ListThingsResponse
}
catch (ApiException<ListThingsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThingsRequest](src/AmazonIotDeviceManagement/Requests/Things/ListThingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListThingsResponse](src/AmazonIotDeviceManagement/Models/ListThingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListThingsError](src/AmazonIotDeviceManagement/Errors/ListThingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterThingResponse&gt; RegisterThing(RegisterThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a thing in the device registry. RegisterThing calls other IoT control plane APIs. These calls might exceed your account level IoT Throttling Limits and cause throttle errors. Please contact Amazon Web Services Customer Support to raise your throttling limits if necessary.

Requires permission to access the RegisterThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.RegisterThing(new RegisterThingRequest
    {
        Body = new ThingsRequestRegisterThing { TemplateBody = "some example string" },
    });
    // TODO: Handle 'response' of type RegisterThingResponse
}
catch (ApiException<RegisterThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterThingRequest](src/AmazonIotDeviceManagement/Requests/Things/RegisterThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterThingResponse](src/AmazonIotDeviceManagement/Models/RegisterThingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[RegisterThingError](src/AmazonIotDeviceManagement/Errors/RegisterThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateThing(UpdateThingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the data for a thing.

Requires permission to access the UpdateThing action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Things.UpdateThing(new UpdateThingRequest
    {
        ThingName = "some example string",
        Body = new ThingsRequestUpdateThing(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateThingError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateThingRequest](src/AmazonIotDeviceManagement/Requests/Things/UpdateThingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UpdateThingError](src/AmazonIotDeviceManagement/Errors/UpdateThingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TransferCertificate

> Source: [TransferCertificate](src/AmazonIotDeviceManagement/Api/TransferCertificate.cs)

<details>
<summary><code>Task&lt;TransferCertificateResponse&gt; TransferCertificateInvoke(TransferCertificateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Transfers the specified certificate to the specified Amazon Web Services account.

Requires permission to access the TransferCertificate action.

You can cancel the transfer until it is acknowledged by the recipient.

No notification is sent to the transfer destination's account. It is up to the caller to notify the transfer target.

The certificate being transferred must not be in the ACTIVE state. You can use the UpdateCertificate action to deactivate it.

The certificate must not have any policies attached to it. You can use the DetachPolicy action to detach them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TransferCertificate.TransferCertificateInvoke(new TransferCertificateRequest
    {
        CertificateId = "some example string",
        TargetAwsAccount = "some example string",
        Body = new TransferCertificateTargetAwsAccountRequest(),
    });
    // TODO: Handle 'response' of type TransferCertificateResponse
}
catch (ApiException<TransferCertificateError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TransferCertificateRequest](src/AmazonIotDeviceManagement/Requests/TransferCertificate/TransferCertificateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TransferCertificateResponse](src/AmazonIotDeviceManagement/Models/TransferCertificateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[TransferCertificateError](src/AmazonIotDeviceManagement/Errors/TransferCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Untag

> Source: [Untag](src/AmazonIotDeviceManagement/Api/Untag.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the given tags (metadata) from the resource.

Requires permission to access the UntagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Untag.UntagResource(new UntagResourceRequest
    {
        Body = new UntagRequest { ResourceArn = "some example string", TagKeys = ["some example string"] },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonIotDeviceManagement/Requests/Untag/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonIotDeviceManagement/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## V2LoggingLevel

> Source: [V2LoggingLevel](src/AmazonIotDeviceManagement/Api/V2LoggingLevel.cs)

<details>
<summary><code>Task DeleteV2LoggingLevel(DeleteV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a logging level.

Requires permission to access the DeleteV2LoggingLevel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.V2LoggingLevel.DeleteV2LoggingLevel(new DeleteV2LoggingLevelRequest
    {
        TargetType = LogTargetType.Default,
        TargetName = "some example string",
    });
}
catch (ApiException<DeleteV2LoggingLevelError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV2LoggingLevelRequest](src/AmazonIotDeviceManagement/Requests/V2LoggingLevel/DeleteV2LoggingLevelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[DeleteV2LoggingLevelError](src/AmazonIotDeviceManagement/Errors/DeleteV2LoggingLevelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListV2LoggingLevelsResponse&gt; ListV2LoggingLevels(ListV2LoggingLevelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists logging levels.

Requires permission to access the ListV2LoggingLevels action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.V2LoggingLevel.ListV2LoggingLevels(new ListV2LoggingLevelsRequest());
    // TODO: Handle 'response' of type ListV2LoggingLevelsResponse
}
catch (ApiException<ListV2LoggingLevelsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListV2LoggingLevelsRequest](src/AmazonIotDeviceManagement/Requests/V2LoggingLevel/ListV2LoggingLevelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListV2LoggingLevelsResponse](src/AmazonIotDeviceManagement/Models/ListV2LoggingLevelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListV2LoggingLevelsError](src/AmazonIotDeviceManagement/Errors/ListV2LoggingLevelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetV2LoggingLevel(SetV2LoggingLevelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging level.

Requires permission to access the SetV2LoggingLevel action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.V2LoggingLevel.SetV2LoggingLevel(new SetV2LoggingLevelRequest
    {
        Body = new V2LoggingLevelRequest
        {
            LogTarget = new LogTargetV2LoggingLevelRequest(),
            LogLevel = LogLevelV2LoggingLevelRequest.Debug,
        },
    });
}
catch (ApiException<SetV2LoggingLevelError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetV2LoggingLevelRequest](src/AmazonIotDeviceManagement/Requests/V2LoggingLevel/SetV2LoggingLevelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[SetV2LoggingLevelError](src/AmazonIotDeviceManagement/Errors/SetV2LoggingLevelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## V2LoggingOptions

> Source: [V2LoggingOptions](src/AmazonIotDeviceManagement/Api/V2LoggingOptions.cs)

<details>
<summary><code>Task&lt;GetV2LoggingOptionsResponse&gt; GetV2LoggingOptions(GetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the fine grained logging options.

Requires permission to access the GetV2LoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.V2LoggingOptions.GetV2LoggingOptions(new GetV2LoggingOptionsRequest());
    // TODO: Handle 'response' of type GetV2LoggingOptionsResponse
}
catch (ApiException<GetV2LoggingOptionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV2LoggingOptionsRequest](src/AmazonIotDeviceManagement/Requests/V2LoggingOptions/GetV2LoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetV2LoggingOptionsResponse](src/AmazonIotDeviceManagement/Models/GetV2LoggingOptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[GetV2LoggingOptionsError](src/AmazonIotDeviceManagement/Errors/GetV2LoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetV2LoggingOptions(SetV2LoggingOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the logging options for the V2 logging service.

Requires permission to access the SetV2LoggingOptions action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.V2LoggingOptions.SetV2LoggingOptions(new SetV2LoggingOptionsRequest
    {
        Body = new V2LoggingOptionsRequest(),
    });
}
catch (ApiException<SetV2LoggingOptionsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetV2LoggingOptionsRequest](src/AmazonIotDeviceManagement/Requests/V2LoggingOptions/SetV2LoggingOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[SetV2LoggingOptionsError](src/AmazonIotDeviceManagement/Errors/SetV2LoggingOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ViolationEvents

> Source: [ViolationEvents](src/AmazonIotDeviceManagement/Api/ViolationEvents.cs)

<details>
<summary><code>Task&lt;ListViolationEventsResponse&gt; ListViolationEvents(ListViolationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Device Defender security profile violations discovered during the given time period. You can use filters to limit the results to those alerts issued for a particular security profile, behavior, or thing (device).

Requires permission to access the ListViolationEvents action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ViolationEvents.ListViolationEvents(new ListViolationEventsRequest
    {
        StartTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        EndTime = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type ListViolationEventsResponse
}
catch (ApiException<ListViolationEventsError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListViolationEventsRequest](src/AmazonIotDeviceManagement/Requests/ViolationEvents/ListViolationEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListViolationEventsResponse](src/AmazonIotDeviceManagement/Models/ListViolationEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[ListViolationEventsError](src/AmazonIotDeviceManagement/Errors/ListViolationEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Violations

> Source: [Violations](src/AmazonIotDeviceManagement/Api/Violations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutVerificationStateOnViolation(PutVerificationStateOnViolationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Set a verification state and provide a description of that verification state on a violation (detect alarm).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Violations.PutVerificationStateOnViolation(new PutVerificationStateOnViolationRequest
    {
        ViolationId = "some example string",
        Body = new ViolationsVerificationStateRequest
        {
            VerificationState = VerificationStateAwsIoTViolationsApi.FalsePositive,
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutVerificationStateOnViolationError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutVerificationStateOnViolationRequest](src/AmazonIotDeviceManagement/Requests/Violations/PutVerificationStateOnViolationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonIotDeviceManagement/Core/Exceptions/ApiException.cs)&lt;[PutVerificationStateOnViolationError](src/AmazonIotDeviceManagement/Errors/PutVerificationStateOnViolationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

