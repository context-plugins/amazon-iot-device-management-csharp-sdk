using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;Thing connectivity indexing mode. Valid values are: &lt;/p&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt;STATUS – Your thing index contains connectivity status. To enable thing connectivity indexing, &lt;i&gt;thingIndexMode&lt;/i&gt; must not be set to OFF.&lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt;OFF - Thing connectivity status indexing is disabled.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThingConnectivityIndexingModeThingIndexingConfiguration>))]
public sealed class ThingConnectivityIndexingModeThingIndexingConfiguration : OpenStringEnum<ThingConnectivityIndexingModeThingIndexingConfiguration>
{
    private ThingConnectivityIndexingModeThingIndexingConfiguration(string value) : base(value)
    {
    }

    public static readonly ThingConnectivityIndexingModeThingIndexingConfiguration Off = new("OFF");

    public static readonly ThingConnectivityIndexingModeThingIndexingConfiguration Status = new("STATUS");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Status => onStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onStatus, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Status) onStatus();
        else otherwise(Value);
    }
}
