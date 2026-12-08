using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;The type of service delivered by the endpoint.&lt;/p&gt; &lt;note&gt; &lt;p&gt;Amazon Web Services IoT Core currently supports only the &lt;code&gt;DATA&lt;/code&gt; service type.&lt;/p&gt; &lt;/note&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceTypeDomainConfigurationsRequest>))]
public sealed class ServiceTypeDomainConfigurationsRequest : OpenStringEnum<ServiceTypeDomainConfigurationsRequest>
{
    private ServiceTypeDomainConfigurationsRequest(string value) : base(value)
    {
    }

    public static readonly ServiceTypeDomainConfigurationsRequest Data = new("DATA");

    public static readonly ServiceTypeDomainConfigurationsRequest CredentialProvider = new("CREDENTIAL_PROVIDER");

    public static readonly ServiceTypeDomainConfigurationsRequest Jobs = new("JOBS");

    public TResult Match<TResult>(Func<TResult> onData,
        Func<TResult> onCredentialProvider,
        Func<TResult> onJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Data => onData(),
            _ when this == CredentialProvider => onCredentialProvider(),
            _ when this == Jobs => onJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onData, Action onCredentialProvider, Action onJobs, Action<string> otherwise)
    {
        if (this == Data) onData();
        else if (this == CredentialProvider) onCredentialProvider();
        else if (this == Jobs) onJobs();
        else otherwise(Value);
    }
}
