using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// A Boolean value that specifies the current state of the domain configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainConfigurationStatusDescribeDomainConfigurationResponse>))]
public sealed class DomainConfigurationStatusDescribeDomainConfigurationResponse : OpenStringEnum<DomainConfigurationStatusDescribeDomainConfigurationResponse>
{
    private DomainConfigurationStatusDescribeDomainConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly DomainConfigurationStatusDescribeDomainConfigurationResponse Enabled = new("ENABLED");

    public static readonly DomainConfigurationStatusDescribeDomainConfigurationResponse Disabled = new("DISABLED");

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
