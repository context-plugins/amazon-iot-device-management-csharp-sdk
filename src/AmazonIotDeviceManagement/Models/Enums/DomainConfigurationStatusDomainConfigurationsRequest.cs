using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status to which the domain configuration should be updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainConfigurationStatusDomainConfigurationsRequest>))]
public sealed class DomainConfigurationStatusDomainConfigurationsRequest : OpenStringEnum<DomainConfigurationStatusDomainConfigurationsRequest>
{
    private DomainConfigurationStatusDomainConfigurationsRequest(string value) : base(value)
    {
    }

    public static readonly DomainConfigurationStatusDomainConfigurationsRequest Enabled = new("ENABLED");

    public static readonly DomainConfigurationStatusDomainConfigurationsRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
