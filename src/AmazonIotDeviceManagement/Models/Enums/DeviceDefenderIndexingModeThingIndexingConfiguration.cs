using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;Device Defender indexing mode. Valid values are:&lt;/p&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt;VIOLATIONS – Your thing index contains Device Defender violations. To enable Device Defender indexing, &lt;i&gt;deviceDefenderIndexingMode&lt;/i&gt; must not be set to OFF.&lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt;OFF - Device Defender indexing is disabled.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt; &lt;p&gt;For more information about Device Defender violations, see &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/device-defender-detect.html"&gt;Device Defender Detect.&lt;/a&gt; &lt;/p&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceDefenderIndexingModeThingIndexingConfiguration>))]
public sealed class DeviceDefenderIndexingModeThingIndexingConfiguration : OpenStringEnum<DeviceDefenderIndexingModeThingIndexingConfiguration>
{
    private DeviceDefenderIndexingModeThingIndexingConfiguration(string value) : base(value)
    {
    }

    public static readonly DeviceDefenderIndexingModeThingIndexingConfiguration Off = new("OFF");

    public static readonly DeviceDefenderIndexingModeThingIndexingConfiguration Violations = new("VIOLATIONS");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onViolations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Violations => onViolations(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onViolations, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Violations) onViolations();
        else otherwise(Value);
    }
}
