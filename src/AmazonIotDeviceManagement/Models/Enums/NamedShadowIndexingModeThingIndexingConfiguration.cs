using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;Named shadow indexing mode. Valid values are:&lt;/p&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt;ON – Your thing index contains named shadow. To enable thing named shadow indexing, &lt;i&gt;namedShadowIndexingMode&lt;/i&gt; must not be set to OFF.&lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt;OFF - Named shadow indexing is disabled.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt; &lt;p&gt;For more information about Shadows, see &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/iot-device-shadows.html"&gt;IoT Device Shadow service.&lt;/a&gt; &lt;/p&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NamedShadowIndexingModeThingIndexingConfiguration>))]
public sealed class NamedShadowIndexingModeThingIndexingConfiguration : OpenStringEnum<NamedShadowIndexingModeThingIndexingConfiguration>
{
    private NamedShadowIndexingModeThingIndexingConfiguration(string value) : base(value)
    {
    }

    public static readonly NamedShadowIndexingModeThingIndexingConfiguration Off = new("OFF");

    public static readonly NamedShadowIndexingModeThingIndexingConfiguration On = new("ON");

    public TResult Match<TResult>(Func<TResult> onOff, Func<TResult> onOn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == On => onOn(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onOn, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == On) onOn();
        else otherwise(Value);
    }
}
