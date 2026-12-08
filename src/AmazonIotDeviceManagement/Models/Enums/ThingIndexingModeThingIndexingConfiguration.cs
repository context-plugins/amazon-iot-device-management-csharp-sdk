using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;Thing indexing mode. Valid values are:&lt;/p&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt;REGISTRY – Your thing index contains registry data only.&lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt;REGISTRY_AND_SHADOW - Your thing index contains registry and shadow data.&lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt;OFF - Thing indexing is disabled.&lt;/p&gt; &lt;/li&gt; &lt;/ul&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThingIndexingModeThingIndexingConfiguration>))]
public sealed class ThingIndexingModeThingIndexingConfiguration : OpenStringEnum<ThingIndexingModeThingIndexingConfiguration>
{
    private ThingIndexingModeThingIndexingConfiguration(string value) : base(value)
    {
    }

    public static readonly ThingIndexingModeThingIndexingConfiguration Off = new("OFF");

    public static readonly ThingIndexingModeThingIndexingConfiguration Registry = new("REGISTRY");

    public static readonly ThingIndexingModeThingIndexingConfiguration RegistryAndShadow = new("REGISTRY_AND_SHADOW");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onRegistry,
        Func<TResult> onRegistryAndShadow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Registry => onRegistry(),
            _ when this == RegistryAndShadow => onRegistryAndShadow(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onRegistry, Action onRegistryAndShadow, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Registry) onRegistry();
        else if (this == RegistryAndShadow) onRegistryAndShadow();
        else otherwise(Value);
    }
}
